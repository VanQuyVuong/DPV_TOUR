import 'dart:convert';

import 'package:http/http.dart' as http;

import '../config/app_config.dart';
import '../errors/api_exception.dart';

class ApiClient {
  ApiClient({String? baseUrl}) : _baseUrl = baseUrl ?? AppConfig.apiBaseUrl;

  final String _baseUrl;
  String? _accessToken;

  void setAccessToken(String? token) {
    _accessToken = token;
  }

  Future<dynamic> get(String path, {Map<String, String?>? query}) {
    return _send('GET', path, query: query);
  }

  Future<dynamic> post(String path, {Object? body}) {
    return _send('POST', path, body: body);
  }

  Future<dynamic> put(String path, {Object? body}) {
    return _send('PUT', path, body: body);
  }

  Future<dynamic> delete(String path) {
    return _send('DELETE', path);
  }

  Future<dynamic> _send(
    String method,
    String path, {
    Map<String, String?>? query,
    Object? body,
  }) async {
    final cleanQuery = <String, String>{};
    if (query != null) {
      for (final entry in query.entries) {
        final v = entry.value;
        if (v != null && v.trim().isNotEmpty) {
          cleanQuery[entry.key] = v.trim();
        }
      }
    }

    final uri = Uri.parse('$_baseUrl$path').replace(
      queryParameters: cleanQuery.isEmpty ? null : cleanQuery,
    );

    final headers = <String, String>{
      'Accept': 'application/json',
      if (_accessToken != null && _accessToken!.isNotEmpty)
        'Authorization': 'Bearer $_accessToken',
      if (body != null) 'Content-Type': 'application/json; charset=utf-8',
    };

    final client = http.Client();
    try {
      final request = http.Request(method, uri)..headers.addAll(headers);
      if (body != null) {
        request.body = jsonEncode(body);
      }

      final streamed = await client.send(request).timeout(const Duration(seconds: 15));
      final response = await http.Response.fromStream(streamed);

      dynamic decoded;
      if (response.body.trim().isNotEmpty) {
        try {
          decoded = jsonDecode(response.body);
        } catch (_) {
          decoded = response.body;
        }
      }

      if (response.statusCode >= 200 && response.statusCode < 300) {
        return decoded;
      }

      throw ApiException(
        statusCode: response.statusCode,
        message: _extractErrorMessage(decoded, response.statusCode),
      );
    } on ApiException {
      rethrow;
    } catch (e) {
      throw ApiException(
        message: 'Không thể kết nối tới DPV Backend API ($_baseUrl). Chi tiết: $e',
      );
    } finally {
      client.close();
    }
  }

  String _extractErrorMessage(dynamic body, int statusCode) {
    if (body is Map<String, dynamic>) {
      for (final key in ['detail', 'message', 'title', 'error']) {
        final value = body[key];
        if (value is String && value.trim().isNotEmpty) {
          return value.trim();
        }
      }
      final errors = body['errors'];
      if (errors is Map<String, dynamic> && errors.isNotEmpty) {
        final first = errors.values.first;
        if (first is List && first.isNotEmpty) {
          return first.first.toString();
        }
        return first.toString();
      }
    }
    if (body is String && body.trim().isNotEmpty) {
      return body.trim();
    }
    return 'Yêu cầu thất bại (HTTP $statusCode).';
  }
}
