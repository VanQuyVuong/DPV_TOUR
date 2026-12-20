import 'package:flutter/gestures.dart';
import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../data/auth_repository.dart';

const _kRoyalBlue = Color(0xFF2563EB);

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

class _AuthScreenState extends State<AuthScreen>
    with SingleTickerProviderStateMixin {
  bool _isRegisterMode = false;
  bool _awaitingOtp = false;
  bool _submitting = false;
  bool _showPassword = false;
  bool _showConfirmPassword = false;
  bool _agreedTerms = false;
  String? _statusMessage;
  String? _errorMessage;

  final _usernameController = TextEditingController();
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();
  final _confirmPasswordController = TextEditingController();
  final _otpController = TextEditingController();

  late final AnimationController _pulseController;
  late final TapGestureRecognizer _termsRecognizer;

  @override
  void initState() {
    super.initState();
    _pulseController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 1100),
    )..repeat();
    _termsRecognizer = TapGestureRecognizer()..onTap = _openTermsDialog;
  }

  @override
  void dispose() {
    _pulseController.dispose();
    _termsRecognizer.dispose();
    _usernameController.dispose();
    _emailController.dispose();
    _passwordController.dispose();
    _confirmPasswordController.dispose();
    _otpController.dispose();
    super.dispose();
  }

  bool get _hasMinLength => _passwordController.text.length >= 8;
  bool get _hasUpper => RegExp(r'[A-Z]').hasMatch(_passwordController.text);
  bool get _hasLower => RegExp(r'[a-z]').hasMatch(_passwordController.text);
  bool get _hasDigit => RegExp(r'[0-9]').hasMatch(_passwordController.text);

  bool get _isPasswordRuleInvalid =>
      _isRegisterMode &&
      _passwordController.text.isNotEmpty &&
      !(_hasMinLength && _hasUpper && _hasLower && _hasDigit);

  bool get _isPasswordRuleValid =>
      _isRegisterMode &&
      _passwordController.text.isNotEmpty &&
      _hasMinLength &&
      _hasUpper &&
      _hasLower &&
      _hasDigit;

  bool get _isConfirmMismatch =>
      _isRegisterMode &&
      _confirmPasswordController.text.isNotEmpty &&
      _confirmPasswordController.text != _passwordController.text;

  bool get _isConfirmMatched =>
      _isRegisterMode &&
      _confirmPasswordController.text.isNotEmpty &&
      _confirmPasswordController.text == _passwordController.text;

  void _openTermsDialog() {
    showDialog<void>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Điều khoản sử dụng'),
        content: const SingleChildScrollView(
          child: Text(
            'Khi đăng ký tài khoản DPV TourDuLich, bạn đồng ý cung cấp thông tin chính xác '
            'để phục vụ đặt tour, thanh toán, xuất hóa đơn và hỗ trợ hành trình. '
            'Thông tin cá nhân của bạn được bảo mật theo chính sách của DPV TourDuLich.',
          ),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(ctx).pop(),
            child: const Text('Đóng'),
          ),
        ],
      ),
    );
  }

  Future<void> _handleLogin() async {
    if (_usernameController.text.trim().isEmpty || _passwordController.text.isEmpty) {
      setState(() => _errorMessage = 'Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.');
      return;
    }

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
      if (!result.user.isCustomer) {
        setState(() {
          _errorMessage =
              'Ứng dụng di động hiện chỉ hỗ trợ tài khoản Khách hàng (KHACH_HANG).';
        });
        return;
      }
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
    if (_usernameController.text.trim().length < 3) {
      setState(() => _errorMessage = 'Tên đăng nhập cần tối thiểu 3 ký tự.');
      return;
    }
    if (!_emailController.text.trim().contains('@')) {
      setState(() => _errorMessage = 'Vui lòng nhập địa chỉ Email hợp lệ.');
      return;
    }
    if (!_isPasswordRuleValid) {
      setState(() => _errorMessage = 'Mật khẩu chưa đáp ứng đủ 4 yêu cầu.');
      return;
    }
    if (_confirmPasswordController.text != _passwordController.text) {
      setState(() => _errorMessage = 'Mật khẩu xác nhận không khớp.');
      return;
    }
    if (!_agreedTerms) {
      setState(
        () => _errorMessage = 'Vui lòng đồng ý với Điều khoản sử dụng dịch vụ.',
      );
      return;
    }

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
    if (_otpController.text.trim().length < 6) {
      setState(() => _errorMessage = 'Vui lòng nhập đủ 6 chữ số mã OTP.');
      return;
    }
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
        _confirmPasswordController.clear();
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
      setState(
        () => _statusMessage =
            res.message.isNotEmpty ? res.message : 'Đã gửi lại mã OTP.',
      );
    } catch (e) {
      setState(() => _errorMessage = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  InputDecoration _uiverseDecoration({
    required String label,
    bool isError = false,
    bool isValid = false,
    Widget? suffixIcon,
  }) {
    final borderColor = isError
        ? Colors.red.shade600
        : isValid
            ? const Color(0xFF059669)
            : Colors.grey.shade400;
    final labelColor = isError
        ? Colors.red.shade700
        : isValid
            ? const Color(0xFF059669)
            : Colors.grey.shade600;

    return InputDecoration(
      labelText: label,
      labelStyle: TextStyle(color: labelColor, fontWeight: FontWeight.w600),
      floatingLabelStyle: TextStyle(
        color: labelColor,
        fontWeight: FontWeight.w700,
      ),
      filled: true,
      fillColor: isError ? Colors.red.shade50.withAlpha(110) : Colors.white,
      contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 14),
      suffixIcon: suffixIcon,
      enabledBorder: OutlineInputBorder(
        borderRadius: BorderRadius.circular(10),
        borderSide: BorderSide(color: borderColor),
      ),
      focusedBorder: OutlineInputBorder(
        borderRadius: BorderRadius.circular(10),
        borderSide: BorderSide(
          color: isError ? Colors.red.shade600 : _kRoyalBlue,
          width: 1.5,
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final canPop = Navigator.of(context).canPop();
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
            colors: [Color(0xFFE0F2FE), Color(0xFFEEF2FF), Color(0xFFFFFBEB)],
          ),
        ),
        child: SafeArea(
          child: Stack(
            children: [
              if (canPop)
                Positioned(
                  top: 8,
                  left: 8,
                  child: IconButton.filledTonal(
                    tooltip: 'Quay lại',
                    onPressed: () => Navigator.of(context).pop(),
                    icon: const Icon(Icons.arrow_back_rounded),
                  ),
                ),
              Center(
                child: SingleChildScrollView(
                  padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 20),
                  child: ConstrainedBox(
                    constraints: const BoxConstraints(maxWidth: 440),
                    child: Container(
                      padding: const EdgeInsets.all(22),
                      decoration: BoxDecoration(
                        color: Colors.white,
                        borderRadius: BorderRadius.circular(20),
                        boxShadow: [
                          BoxShadow(
                            color: Colors.blueGrey.withAlpha(32),
                            blurRadius: 24,
                            offset: const Offset(0, 10),
                          ),
                        ],
                      ),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.stretch,
                        children: [
                          Row(
                            children: [
                              SizedBox(
                                width: 24,
                                height: 24,
                                child: Stack(
                                  alignment: Alignment.center,
                                  children: [
                                    AnimatedBuilder(
                                      animation: _pulseController,
                                      builder: (_, _) {
                                        final scale =
                                            0.9 + (_pulseController.value * 0.9);
                                        final opacity = 1.0 - _pulseController.value;
                                        return Transform.scale(
                                          scale: scale,
                                          child: Container(
                                            width: 16,
                                            height: 16,
                                            decoration: BoxDecoration(
                                              shape: BoxShape.circle,
                                              color: _kRoyalBlue.withAlpha(
                                                (opacity * 200).round(),
                                              ),
                                            ),
                                          ),
                                        );
                                      },
                                    ),
                                    Container(
                                      width: 14,
                                      height: 14,
                                      decoration: const BoxDecoration(
                                        shape: BoxShape.circle,
                                        color: _kRoyalBlue,
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                              const SizedBox(width: 8),
                              Text(
                                _awaitingOtp
                                    ? 'Xác thực OTP'
                                    : (_isRegisterMode ? 'Đăng ký' : 'Đăng nhập'),
                                style: const TextStyle(
                                  fontSize: 25,
                                  fontWeight: FontWeight.w700,
                                  color: _kRoyalBlue,
                                  letterSpacing: -0.5,
                                ),
                              ),
                            ],
                          ),
                          const SizedBox(height: 6),
                          Text(
                            _isRegisterMode
                                ? 'Tạo tài khoản DPV ngay để đặt tour và nhận mã xác thực qua Email.'
                                : 'Đăng nhập hệ thống DPV để tiếp tục trải nghiệm và quản lý hành trình.',
                            style: TextStyle(
                              fontSize: 13.5,
                              color: Colors.grey.shade600,
                              height: 1.35,
                            ),
                          ),
                          const SizedBox(height: 16),
                          if (_errorMessage != null)
                            _BannerBox(text: _errorMessage!, isError: true),
                          if (_statusMessage != null)
                            _BannerBox(text: _statusMessage!, isError: false),
                          AnimatedSwitcher(
                            duration: const Duration(milliseconds: 220),
                            child: !_awaitingOtp
                                ? Column(
                                    key: ValueKey('form-$_isRegisterMode'),
                                    crossAxisAlignment: CrossAxisAlignment.stretch,
                                    children: [
                                      TextField(
                                        controller: _usernameController,
                                        onChanged: (_) => setState(() {}),
                                        decoration: _uiverseDecoration(
                                          label: 'Tên đăng nhập',
                                          isValid:
                                              _usernameController.text.trim().length >= 3,
                                        ),
                                      ),
                                      const SizedBox(height: 12),
                                      if (_isRegisterMode) ...[
                                        TextField(
                                          controller: _emailController,
                                          keyboardType: TextInputType.emailAddress,
                                          onChanged: (_) => setState(() {}),
                                          decoration: _uiverseDecoration(
                                            label: 'Địa chỉ Email',
                                            isValid:
                                                _emailController.text.contains('@'),
                                          ),
                                        ),
                                        const SizedBox(height: 12),
                                      ],
                                      TextField(
                                        controller: _passwordController,
                                        obscureText: !_showPassword,
                                        onChanged: (_) => setState(() {}),
                                        decoration: _uiverseDecoration(
                                          label: _isPasswordRuleInvalid
                                              ? 'Chưa đáp ứng yêu cầu'
                                              : 'Mật khẩu',
                                          isError: _isPasswordRuleInvalid,
                                          isValid: _isPasswordRuleValid,
                                          suffixIcon: TextButton(
                                            onPressed: () => setState(
                                              () => _showPassword = !_showPassword,
                                            ),
                                            child: Text(
                                              _showPassword ? 'Ẩn' : 'Hiện',
                                              style: const TextStyle(fontSize: 12),
                                            ),
                                          ),
                                        ),
                                      ),
                                      if (_isRegisterMode &&
                                          _passwordController.text.isNotEmpty) ...[
                                        const SizedBox(height: 8),
                                        Wrap(
                                          spacing: 6,
                                          runSpacing: 6,
                                          children: [
                                            _RuleChip(label: '≥ 8 ký tự', ok: _hasMinLength),
                                            _RuleChip(label: 'Chữ hoa', ok: _hasUpper),
                                            _RuleChip(label: 'Chữ thường', ok: _hasLower),
                                            _RuleChip(label: 'Chữ số', ok: _hasDigit),
                                          ],
                                        ),
                                      ],
                                      if (_isRegisterMode) ...[
                                        const SizedBox(height: 12),
                                        TextField(
                                          controller: _confirmPasswordController,
                                          obscureText: !_showConfirmPassword,
                                          onChanged: (_) => setState(() {}),
                                          decoration: _uiverseDecoration(
                                            label: _isConfirmMismatch
                                                ? 'Mật khẩu không khớp'
                                                : 'Xác nhận mật khẩu',
                                            isError: _isConfirmMismatch,
                                            isValid: _isConfirmMatched,
                                            suffixIcon: TextButton(
                                              onPressed: () => setState(
                                                () => _showConfirmPassword =
                                                    !_showConfirmPassword,
                                              ),
                                              child: Text(
                                                _showConfirmPassword ? 'Ẩn' : 'Hiện',
                                                style: const TextStyle(fontSize: 12),
                                              ),
                                            ),
                                          ),
                                        ),
                                        const SizedBox(height: 10),
                                        Row(
                                          crossAxisAlignment: CrossAxisAlignment.start,
                                          children: [
                                            SizedBox(
                                              width: 24,
                                              height: 24,
                                              child: Checkbox(
                                                value: _agreedTerms,
                                                activeColor: _kRoyalBlue,
                                                onChanged: _submitting
                                                    ? null
                                                    : (val) => setState(
                                                          () => _agreedTerms =
                                                              val ?? false,
                                                        ),
                                              ),
                                            ),
                                            const SizedBox(width: 8),
                                            Expanded(
                                              child: RichText(
                                                text: TextSpan(
                                                  style: TextStyle(
                                                    fontSize: 12,
                                                    color: Colors.grey.shade700,
                                                    height: 1.4,
                                                  ),
                                                  children: [
                                                    const TextSpan(
                                                        text: 'Tôi đồng ý với '),
                                                    TextSpan(
                                                      text: 'Điều khoản sử dụng',
                                                      style: const TextStyle(
                                                        color: _kRoyalBlue,
                                                        fontWeight: FontWeight.w700,
                                                        decoration:
                                                            TextDecoration.underline,
                                                      ),
                                                      recognizer: _termsRecognizer,
                                                    ),
                                                    const TextSpan(
                                                      text:
                                                          ' dịch vụ và Chính sách bảo mật thông tin của DPV TourDuLich.',
                                                    ),
                                                  ],
                                                ),
                                              ),
                                            ),
                                          ],
                                        ),
                                      ],
                                      const SizedBox(height: 16),
                                      SizedBox(
                                        height: 46,
                                        child: FilledButton(
                                          style: FilledButton.styleFrom(
                                            backgroundColor: _kRoyalBlue,
                                            shape: RoundedRectangleBorder(
                                              borderRadius: BorderRadius.circular(10),
                                            ),
                                          ),
                                          onPressed: _submitting
                                              ? null
                                              : (_isRegisterMode
                                                  ? _handleRequestOtp
                                                  : _handleLogin),
                                          child: _submitting
                                              ? const SizedBox(
                                                  height: 20,
                                                  width: 20,
                                                  child: CircularProgressIndicator(
                                                    strokeWidth: 2,
                                                    color: Colors.white,
                                                  ),
                                                )
                                              : Text(
                                                  _isRegisterMode
                                                      ? 'Gửi mã xác thực Email OTP'
                                                      : 'Đăng nhập',
                                                  style: const TextStyle(
                                                    fontSize: 15,
                                                    fontWeight: FontWeight.w600,
                                                  ),
                                                ),
                                        ),
                                      ),
                                    ],
                                  )
                                : Column(
                                    key: const ValueKey('otp-step'),
                                    crossAxisAlignment: CrossAxisAlignment.stretch,
                                    children: [
                                      TextField(
                                        controller: _otpController,
                                        keyboardType: TextInputType.number,
                                        maxLength: 6,
                                        decoration: _uiverseDecoration(
                                          label: 'Mã OTP (6 chữ số)',
                                        ),
                                      ),
                                      const SizedBox(height: 10),
                                      SizedBox(
                                        height: 46,
                                        child: FilledButton(
                                          style: FilledButton.styleFrom(
                                            backgroundColor: _kRoyalBlue,
                                            shape: RoundedRectangleBorder(
                                              borderRadius: BorderRadius.circular(10),
                                            ),
                                          ),
                                          onPressed:
                                              _submitting ? null : _handleVerifyOtp,
                                          child: const Text(
                                              'Xác minh OTP & Hoàn tất đăng ký'),
                                        ),
                                      ),
                                      const SizedBox(height: 8),
                                      TextButton(
                                        onPressed:
                                            _submitting ? null : _handleResendOtp,
                                        child: const Text('Gửi lại mã OTP'),
                                      ),
                                    ],
                                  ),
                          ),
                          const SizedBox(height: 12),
                          Center(
                            child: TextButton(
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
                                    ? 'Đã có tài khoản DPV? Đăng nhập ngay'
                                    : 'Chưa có tài khoản Khách hàng? Đăng ký ngay',
                                style: const TextStyle(
                                  color: _kRoyalBlue,
                                  fontWeight: FontWeight.w600,
                                ),
                              ),
                            ),
                          ),
                        ],
                      ),
                    ),
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _RuleChip extends StatelessWidget {
  const _RuleChip({required this.label, required this.ok});

  final String label;
  final bool ok;

  @override
  Widget build(BuildContext context) {
    final color = ok ? const Color(0xFF059669) : const Color(0xFF64748B);
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(
        color: ok ? const Color(0xFFECFDF5) : const Color(0xFFF1F5F9),
        borderRadius: BorderRadius.circular(999),
        border: Border.all(
          color: ok ? const Color(0xFFA7F3D0) : const Color(0xFFCBD5E1),
        ),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(ok ? Icons.check_circle : Icons.circle_outlined, size: 12, color: color),
          const SizedBox(width: 4),
          Text(
            label,
            style: TextStyle(fontSize: 11, fontWeight: FontWeight.w600, color: color),
          ),
        ],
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
      margin: const EdgeInsets.only(bottom: 12),
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: isError ? Colors.red.shade50 : const Color(0xFFECFDF5),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(
          color: isError ? Colors.red.shade200 : const Color(0xFFA7F3D0),
        ),
      ),
      child: Text(
        text,
        style: TextStyle(
          fontSize: 13,
          color: isError ? Colors.red.shade800 : const Color(0xFF065F46),
        ),
      ),
    );
  }
}
