import '../../../core/network/api_client.dart';
import '../domain/auth_models.dart';

class AuthRepository {
  AuthRepository(this._api);

  final ApiClient _api;

  Future<LoginResult> login({
    required String username,
    required String password,
  }) async {
    final json = await _api.post(
      '/api/v1/auth/login',
      body: {
        'username': username.trim(),
        'password': password,
      },
    );
    return LoginResult.fromJson(json as Map<String, dynamic>);
  }

  Future<RegisterOtpResponse> requestRegisterOtp({
    required String username,
    required String email,
    required String password,
  }) async {
    final json = await _api.post(
      '/api/v1/auth/register/request-otp',
      body: {
        'username': username.trim(),
        'email': email.trim(),
        'password': password,
      },
    );
    return RegisterOtpResponse.fromJson(json as Map<String, dynamic>);
  }

  Future<void> verifyRegisterOtp({
    required String email,
    required String otp,
  }) async {
    await _api.post(
      '/api/v1/auth/register/verify-otp',
      body: {
        'email': email.trim(),
        'otp': otp.trim(),
      },
    );
  }

  Future<RegisterOtpResponse> resendRegisterOtp({required String email}) async {
    final json = await _api.post(
      '/api/v1/auth/register/resend-otp',
      body: {'email': email.trim()},
    );
    return RegisterOtpResponse.fromJson(json as Map<String, dynamic>);
  }

  Future<AuthUser> getMe() async {
    final json = await _api.get('/api/v1/auth/me');
    return AuthUser.fromJson(json as Map<String, dynamic>);
  }
}
