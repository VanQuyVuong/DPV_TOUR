import 'package:flutter/foundation.dart';

import '../../features/auth/domain/auth_models.dart';
import '../network/api_client.dart';

// shortcut: session stored in-memory only, add flutter_secure_storage when persistent login is required
class SessionStore extends ChangeNotifier {
  SessionStore(this._apiClient);

  final ApiClient _apiClient;
  String? _accessToken;
  AuthUser? _user;

  String? get accessToken => _accessToken;
  AuthUser? get user => _user;
  bool get isAuthenticated => _accessToken != null && _accessToken!.isNotEmpty && _user != null;

  void setSession({required String accessToken, required AuthUser user}) {
    _accessToken = accessToken;
    _user = user;
    _apiClient.setAccessToken(accessToken);
    notifyListeners();
  }

  void clear() {
    _accessToken = null;
    _user = null;
    _apiClient.setAccessToken(null);
    notifyListeners();
  }
}
