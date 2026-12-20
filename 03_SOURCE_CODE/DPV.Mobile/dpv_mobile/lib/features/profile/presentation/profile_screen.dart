import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/profile_repository.dart';
import '../domain/profile_models.dart';

class ProfileScreen extends StatefulWidget {
  const ProfileScreen({
    super.key,
    required this.profileRepository,
    required this.sessionStore,
    required this.onRequireLogin,
  });

  final ProfileRepository profileRepository;
  final SessionStore sessionStore;
  final VoidCallback onRequireLogin;

  @override
  State<ProfileScreen> createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  final _fullNameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _addressController = TextEditingController();
  final _nationalityController = TextEditingController();

  CustomerProfile? _profile;
  DateTime? _dateOfBirth;
  String? _gender;
  bool _loading = false;
  bool _saving = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    widget.sessionStore.addListener(_onAuthChanged);
    if (widget.sessionStore.isAuthenticated) {
      _load();
    }
  }

  @override
  void dispose() {
    widget.sessionStore.removeListener(_onAuthChanged);
    _fullNameController.dispose();
    _phoneController.dispose();
    _addressController.dispose();
    _nationalityController.dispose();
    super.dispose();
  }

  void _onAuthChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load();
    } else if (mounted) {
      setState(() {
        _profile = null;
        _dateOfBirth = null;
        _gender = null;
      });
    }
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final p = await widget.profileRepository.getMyProfile();
      if (!mounted) return;
      setState(() {
        _profile = p;
        _fullNameController.text = p.fullName;
        _phoneController.text = p.phone ?? '';
        _addressController.text = p.address ?? '';
        _nationalityController.text = p.nationality ?? '';
        _dateOfBirth = p.dateOfBirthUtc?.toLocal();
        final normalizedGender = p.gender?.trim().toUpperCase();
        _gender = const {'NAM', 'NU', 'KHAC'}.contains(normalizedGender)
            ? normalizedGender
            : null;
      });
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _pickDob() async {
    final now = DateTime.now();
    final picked = await showDatePicker(
      context: context,
      initialDate: _dateOfBirth ?? DateTime(now.year - 25, 1, 1),
      firstDate: DateTime(1920),
      lastDate: now,
    );
    if (picked != null && mounted) {
      setState(() => _dateOfBirth = picked);
    }
  }

  Future<void> _save() async {
    if (_fullNameController.text.trim().isEmpty) {
      setState(() => _error = 'Họ và tên không được để trống.');
      return;
    }
    setState(() {
      _saving = true;
      _error = null;
    });
    try {
      final updated = await widget.profileRepository.updateMyProfile(
        fullName: _fullNameController.text,
        dateOfBirthUtc: _dateOfBirth,
        gender: _gender,
        phone: _phoneController.text,
        address: _addressController.text,
        nationality: _nationalityController.text,
      );
      if (!mounted) return;
      setState(() => _profile = updated);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text('Đã lưu hồ sơ cá nhân (${updated.customerCode}).'),
        ),
      );
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      }
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  Future<void> _confirmLogout() async {
    final ok = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Đăng xuất'),
        content: const Text('Bạn có chắc muốn đăng xuất khỏi tài khoản DPV?'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Hủy')),
          FilledButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Đăng xuất')),
        ],
      ),
    );
    if (ok == true) {
      widget.sessionStore.clear();
    }
  }

  @override
  Widget build(BuildContext context) {
    if (!widget.sessionStore.isAuthenticated) {
      return Scaffold(
        appBar: AppBar(title: const Text('Hồ sơ cá nhân')),
        body: DpvEmptyState(
          icon: Icons.person_outline_rounded,
          title: 'Tài khoản Khách hàng DPV',
          subtitle: 'Đăng nhập hoặc đăng ký để quản lý thông tin cá nhân và đơn đặt tour.',
          actionLabel: 'Đăng nhập / Đăng ký',
          onAction: widget.onRequireLogin,
        ),
      );
    }

    final user = widget.sessionStore.user!;
    return Scaffold(
      appBar: AppBar(
        title: const Text('Hồ sơ cá nhân'),
        actions: [
          IconButton(
            tooltip: 'Đăng xuất',
            onPressed: _confirmLogout,
            icon: const Icon(Icons.logout),
          ),
        ],
      ),
      body: _loading
          ? ListView(
              padding: const EdgeInsets.all(16),
              children: const [
                DpvSkeletonBox(height: 92),
                SizedBox(height: 16),
                DpvSkeletonBox(height: 280),
              ],
            )
          : RefreshIndicator(
              onRefresh: _load,
              child: ListView(
                padding: const EdgeInsets.all(16),
                children: [
                  DpvFadeIn(
                    child: Card(
                      child: Padding(
                        padding: const EdgeInsets.all(14),
                        child: Row(
                          children: [
                            const CircleAvatar(
                              radius: 26,
                              backgroundColor: Color(0xFFDBEAFE),
                              child: Icon(
                                Icons.person_rounded,
                                size: 28,
                                color: Color(0xFF2563EB),
                              ),
                            ),
                            const SizedBox(width: 14),
                            Expanded(
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(
                                    user.username,
                                    style: const TextStyle(
                                      fontWeight: FontWeight.w800,
                                      fontSize: 16,
                                    ),
                                  ),
                                  const SizedBox(height: 2),
                                  Text(
                                    user.email,
                                    style: const TextStyle(
                                      fontSize: 12.5,
                                      color: Color(0xFF64748B),
                                    ),
                                  ),
                                  const SizedBox(height: 6),
                                  DpvStatusBadge(
                                    label: 'Mã KH: ${_profile?.customerCode ?? '...'}',
                                    color: const Color(0xFF059669),
                                  ),
                                ],
                              ),
                            ),
                          ],
                        ),
                      ),
                    ),
                  ),
                  const SizedBox(height: 16),
                  if (_error != null)
                    Container(
                      margin: const EdgeInsets.only(bottom: 12),
                      padding: const EdgeInsets.all(12),
                      decoration: BoxDecoration(
                        color: Colors.red.shade50,
                        borderRadius: BorderRadius.circular(12),
                        border: Border.all(color: Colors.red.shade200),
                      ),
                      child: Text(_error!, style: TextStyle(color: Colors.red.shade800)),
                    ),
                  TextField(
                    controller: _fullNameController,
                    decoration: const InputDecoration(labelText: 'Họ và tên *'),
                  ),
                  const SizedBox(height: 12),
                  Row(
                    children: [
                      Expanded(
                        child: InkWell(
                          onTap: _pickDob,
                          borderRadius: BorderRadius.circular(12),
                          child: InputDecorator(
                            decoration: const InputDecoration(
                              labelText: 'Ngày sinh',
                              suffixIcon: Icon(Icons.calendar_today_outlined, size: 18),
                            ),
                            child: Text(
                              _dateOfBirth != null ? formatDate(_dateOfBirth) : 'Chọn ngày',
                              style: TextStyle(
                                color: _dateOfBirth != null
                                    ? const Color(0xFF0F172A)
                                    : const Color(0xFF64748B),
                              ),
                            ),
                          ),
                        ),
                      ),
                      const SizedBox(width: 12),
                      Expanded(
                        child: DropdownButtonFormField<String>(
                          initialValue: _gender,
                          decoration: const InputDecoration(labelText: 'Giới tính'),
                          items: const [
                            DropdownMenuItem(value: 'NAM', child: Text('Nam')),
                            DropdownMenuItem(value: 'NU', child: Text('Nữ')),
                            DropdownMenuItem(value: 'KHAC', child: Text('Khác')),
                          ],
                          onChanged: (v) => setState(() => _gender = v),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 12),
                  TextField(
                    controller: _phoneController,
                    keyboardType: TextInputType.phone,
                    decoration: const InputDecoration(labelText: 'Số điện thoại'),
                  ),
                  const SizedBox(height: 12),
                  TextField(
                    controller: _addressController,
                    decoration: const InputDecoration(labelText: 'Địa chỉ'),
                  ),
                  const SizedBox(height: 12),
                  TextField(
                    controller: _nationalityController,
                    decoration: const InputDecoration(labelText: 'Quốc tịch'),
                  ),
                  const SizedBox(height: 20),
                  FilledButton(
                    onPressed: _saving ? null : _save,
                    child: _saving
                        ? const SizedBox(
                            height: 20,
                            width: 20,
                            child: CircularProgressIndicator(
                              strokeWidth: 2,
                              color: Colors.white,
                            ),
                          )
                        : const Text('Lưu thay đổi'),
                  ),
                ],
              ),
            ),
    );
  }
}
