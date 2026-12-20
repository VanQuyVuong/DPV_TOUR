import 'dart:convert';
import 'dart:io';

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

    final client = HttpClient()..connectionTimeout = const Duration(seconds: 15);
    try {
      final request = await client.openUrl(method, uri);
      request.headers.set(HttpHeaders.acceptHeader, 'application/json');
      if (_accessToken != null && _accessToken!.isNotEmpty) {
        request.headers.set(HttpHeaders.authorizationHeader, 'Bearer $_accessToken');
      }
      if (body != null) {
        final encoded = utf8.encode(jsonEncode(body));
        request.headers.set(HttpHeaders.contentTypeHeader, 'application/json; charset=utf-8');
        request.contentLength = encoded.length;
        request.add(encoded);
      }

      final response = await request.close();
      final responseText = await response.transform(utf8.decoder).join();

      dynamic decoded;
      if (responseText.trim().isNotEmpty) {
        try {
          decoded = jsonDecode(responseText);
        } catch (_) {
          decoded = responseText;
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
    } on SocketException {
      throw const ApiException(
        message: 'Không thể kết nối tới DPV Backend API. Hãy kiểm tra server đang chạy.',
      );
    } catch (e) {
      throw ApiException(message: 'Lỗi kết nối: $e');
    } finally {
      client.close(force: true);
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
