class AuthUser {
  const AuthUser({
    required this.accountId,
    required this.username,
    required this.email,
    required this.roles,
    required this.status,
    required this.emailVerified,
  });

  final String accountId;
  final String username;
  final String email;
  final List<String> roles;
  final String status;
  final bool emailVerified;

  bool get isCustomer => roles.contains('KHACH_HANG');

  factory AuthUser.fromJson(Map<String, dynamic> json) {
    final rawRoles = json['roles'];
    return AuthUser(
      accountId: (json['accountId'] ?? '').toString(),
      username: (json['username'] ?? '').toString(),
      email: (json['email'] ?? '').toString(),
      roles: rawRoles is List ? rawRoles.map((e) => e.toString()).toList() : const [],
      status: (json['status'] ?? '').toString(),
      emailVerified: json['emailVerified'] == true,
    );
  }
}

class LoginResult {
  const LoginResult({
    required this.accessToken,
    required this.expiresInSeconds,
    required this.user,
  });

  final String accessToken;
  final int expiresInSeconds;
  final AuthUser user;

  factory LoginResult.fromJson(Map<String, dynamic> json) {
    return LoginResult(
      accessToken: (json['accessToken'] ?? '').toString(),
      expiresInSeconds: (json['expiresInSeconds'] as num?)?.toInt() ?? 0,
      user: AuthUser.fromJson((json['user'] as Map<String, dynamic>?) ?? const {}),
    );
  }
}

class RegisterOtpResponse {
  const RegisterOtpResponse({
    required this.email,
    required this.otpExpiresInSeconds,
    required this.resendAfterSeconds,
    required this.message,
  });

  final String email;
  final int otpExpiresInSeconds;
  final int resendAfterSeconds;
  final String message;

  factory RegisterOtpResponse.fromJson(Map<String, dynamic> json) {
    return RegisterOtpResponse(
      email: (json['email'] ?? '').toString(),
      otpExpiresInSeconds: (json['otpExpiresInSeconds'] as num?)?.toInt() ?? 300,
      resendAfterSeconds: (json['resendAfterSeconds'] as num?)?.toInt() ?? 60,
      message: (json['message'] ?? '').toString(),
    );
  }
}
