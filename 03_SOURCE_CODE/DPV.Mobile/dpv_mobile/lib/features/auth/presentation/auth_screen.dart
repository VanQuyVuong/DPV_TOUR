import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../data/auth_repository.dart';

class AuthScreen extends StatefulWidget {
  const AuthScreen({
    super.key,
    required this.authRepository,
    required this.sessionStore,
    this.onAuthenticated,
  });

  final AuthRepository authRepository;
  final SessionStore sessionStore;
  final VoidCallback? onAuthenticated;

  @override
  State<AuthScreen> createState() => _AuthScreenState();
}

class _AuthScreenState extends State<AuthScreen> {
  bool _isRegisterMode = false;
  bool _awaitingOtp = false;
  bool _submitting = false;
  String? _statusMessage;
  String? _errorMessage;

  final _usernameController = TextEditingController();
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();
  final _otpController = TextEditingController();

  @override
  void dispose() {
    _usernameController.dispose();
    _emailController.dispose();
    _passwordController.dispose();
    _otpController.dispose();
    super.dispose();
  }

  Future<void> _handleLogin() async {
    setState(() {
      _submitting = true;
      _errorMessage = null;
      _statusMessage = null;
    });
    try {
      final result = await widget.authRepository.login(
        username: _usernameController.text,
        password: _passwordController.text,
      );
      widget.sessionStore.setSession(
        accessToken: result.accessToken,
        user: result.user,
      );
      if (mounted) {
        widget.onAuthenticated?.call();
      }
    } catch (e) {
      setState(() => _errorMessage = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  Future<void> _handleRequestOtp() async {
    setState(() {
      _submitting = true;
      _errorMessage = null;
      _statusMessage = null;
    });
    try {
      final res = await widget.authRepository.requestRegisterOtp(
        username: _usernameController.text,
        email: _emailController.text,
        password: _passwordController.text,
      );
      setState(() {
        _awaitingOtp = true;
        _statusMessage = res.message.isNotEmpty
            ? res.message
            : 'Đã gửi mã OTP tới ${res.email}. Vui lòng kiểm tra email.';
      });
    } catch (e) {
      setState(() => _errorMessage = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  Future<void> _handleVerifyOtp() async {
    setState(() {
      _submitting = true;
      _errorMessage = null;
      _statusMessage = null;
    });
    try {
      await widget.authRepository.verifyRegisterOtp(
        email: _emailController.text,
        otp: _otpController.text,
      );
      setState(() {
        _isRegisterMode = false;
        _awaitingOtp = false;
        _otpController.clear();
        _statusMessage = 'Xác minh thành công! Bạn có thể đăng nhập ngay.';
      });
    } catch (e) {
      setState(() => _errorMessage = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  Future<void> _handleResendOtp() async {
    setState(() {
      _submitting = true;
      _errorMessage = null;
    });
    try {
      final res = await widget.authRepository.resendRegisterOtp(
        email: _emailController.text,
      );
      setState(() => _statusMessage = res.message.isNotEmpty ? res.message : 'Đã gửi lại mã OTP.');
    } catch (e) {
      setState(() => _errorMessage = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: Text(_isRegisterMode ? 'Đăng ký Khách hàng' : 'Đăng nhập DPV Tour'),
      ),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(20),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Icon(Icons.travel_explore, size: 56, color: theme.colorScheme.primary),
              const SizedBox(height: 12),
              Text(
                'DPV Tour',
                textAlign: TextAlign.center,
                style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold),
              ),
              const SizedBox(height: 4),
              Text(
                _isRegisterMode
                    ? 'Tạo tài khoản khách hàng và xác minh email bằng OTP'
                    : 'Đăng nhập để đặt tour, theo dõi booking và lưu yêu thích',
                textAlign: TextAlign.center,
                style: theme.textTheme.bodyMedium?.copyWith(color: Colors.grey.shade700),
              ),
              const SizedBox(height: 24),
              if (_errorMessage != null)
                _BannerBox(text: _errorMessage!, isError: true),
              if (_statusMessage != null)
                _BannerBox(text: _statusMessage!, isError: false),
              if (!_awaitingOtp) ...[
                TextField(
                  controller: _usernameController,
                  decoration: const InputDecoration(
                    labelText: 'Tên đăng nhập',
                    prefixIcon: Icon(Icons.person_outline),
                  ),
                ),
                const SizedBox(height: 12),
                if (_isRegisterMode) ...[
                  TextField(
                    controller: _emailController,
                    keyboardType: TextInputType.emailAddress,
                    decoration: const InputDecoration(
                      labelText: 'Email',
                      prefixIcon: Icon(Icons.email_outlined),
                    ),
                  ),
                  const SizedBox(height: 12),
                ],
                TextField(
                  controller: _passwordController,
                  obscureText: true,
                  decoration: const InputDecoration(
                    labelText: 'Mật khẩu',
                    prefixIcon: Icon(Icons.lock_outline),
                  ),
                ),
                const SizedBox(height: 20),
                FilledButton(
                  onPressed: _submitting
                      ? null
                      : (_isRegisterMode ? _handleRequestOtp : _handleLogin),
                  child: _submitting
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                        )
                      : Text(_isRegisterMode ? 'Gửi mã OTP xác minh' : 'Đăng nhập'),
                ),
              ] else ...[
                TextField(
                  controller: _otpController,
                  keyboardType: TextInputType.number,
                  decoration: const InputDecoration(
                    labelText: 'Mã OTP (6 chữ số)',
                    prefixIcon: Icon(Icons.verified_user_outlined),
                  ),
                ),
                const SizedBox(height: 16),
                FilledButton(
                  onPressed: _submitting ? null : _handleVerifyOtp,
                  child: const Text('Xác minh OTP & Hoàn tất đăng ký'),
                ),
                const SizedBox(height: 8),
                TextButton(
                  onPressed: _submitting ? null : _handleResendOtp,
                  child: const Text('Gửi lại mã OTP'),
                ),
              ],
              const SizedBox(height: 16),
              TextButton(
                onPressed: _submitting
                    ? null
                    : () => setState(() {
                          _isRegisterMode = !_isRegisterMode;
                          _awaitingOtp = false;
                          _errorMessage = null;
                          _statusMessage = null;
                        }),
                child: Text(
                  _isRegisterMode
                      ? 'Đã có tài khoản? Đăng nhập'
                      : 'Chưa có tài khoản? Đăng ký ngay',
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _BannerBox extends StatelessWidget {
  const _BannerBox({required this.text, required this.isError});

  final String text;
  final bool isError;

  @override
  Widget build(BuildContext context) {
    return Container(
      margin: const EdgeInsets.only(bottom: 14),
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: isError ? Colors.red.shade50 : Colors.teal.shade50,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(
          color: isError ? Colors.red.shade200 : Colors.teal.shade200,
        ),
      ),
      child: Text(
        text,
        style: TextStyle(
          color: isError ? Colors.red.shade800 : Colors.teal.shade900,
        ),
      ),
    );
  }
}
