import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/bookings_repository.dart';
import '../domain/booking_models.dart';

class BookingsScreen extends StatefulWidget {
  const BookingsScreen({
    super.key,
    required this.bookingsRepository,
    required this.sessionStore,
    required this.bookingsRevision,
    required this.onSelectBooking,
    required this.onRequireLogin,
  });

  final BookingsRepository bookingsRepository;
  final SessionStore sessionStore;
  final ValueListenable<int> bookingsRevision;
  final void Function(String bookingId) onSelectBooking;
  final VoidCallback onRequireLogin;

  @override
  State<BookingsScreen> createState() => _BookingsScreenState();
}

class _BookingsScreenState extends State<BookingsScreen> {
  List<Booking> _bookings = const [];
  String _statusFilter = 'ALL';
  bool _loading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    widget.sessionStore.addListener(_onAuthChanged);
    widget.bookingsRevision.addListener(_onRevisionChanged);
    if (widget.sessionStore.isAuthenticated) {
      _load();
    }
  }

  @override
  void dispose() {
    widget.sessionStore.removeListener(_onAuthChanged);
    widget.bookingsRevision.removeListener(_onRevisionChanged);
    super.dispose();
  }

  void _onAuthChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load();
    } else if (mounted) {
      setState(() => _bookings = const []);
    }
  }

  void _onRevisionChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load(silent: true);
    }
  }

  Future<void> _load({bool silent = false}) async {
    if (!silent) {
      setState(() {
        _loading = true;
        _error = null;
      });
    }
    try {
      final list = await widget.bookingsRepository.getMyBookings();
      if (mounted) {
        setState(() {
          _bookings = list;
          _error = null;
        });
      }
    } catch (e) {
      if (mounted && !silent) setState(() => _error = e.toString());
    } finally {
      if (mounted && !silent) setState(() => _loading = false);
    }
  }

  List<Booking> get _filteredBookings {
    if (_statusFilter == 'ALL') return _bookings;
    return _bookings
        .where((b) => b.status.toUpperCase() == _statusFilter)
        .toList();
  }

  @override
  Widget build(BuildContext context) {
    if (!widget.sessionStore.isAuthenticated) {
      return Scaffold(
        appBar: AppBar(title: const Text('Đơn đặt của tôi')),
        body: DpvEmptyState(
          icon: Icons.receipt_long_outlined,
          title: 'Quản lý đơn đặt tour',
          subtitle:
              'Đăng nhập để xem lịch sử đặt tour, thanh toán, xuất hóa đơn QR và theo dõi trạng thái.',
          actionLabel: 'Đăng nhập ngay',
          onAction: widget.onRequireLogin,
        ),
      );
    }

    final filtered = _filteredBookings;
    return Scaffold(
      appBar: AppBar(title: const Text('Đơn đặt của tôi')),
      body: Column(
        children: [
          SingleChildScrollView(
            scrollDirection: Axis.horizontal,
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
            child: Row(
              children: [
                _StatusChip(
                  label: 'Tất cả (${_bookings.length})',
                  selected: _statusFilter == 'ALL',
                  onTap: () => setState(() => _statusFilter = 'ALL'),
                ),
                const SizedBox(width: 8),
                _StatusChip(
                  label: 'Chờ thanh toán',
                  selected: _statusFilter == 'CHO_THANH_TOAN',
                  onTap: () => setState(() => _statusFilter = 'CHO_THANH_TOAN'),
                ),
                const SizedBox(width: 8),
                _StatusChip(
                  label: 'Đã thanh toán',
                  selected: _statusFilter == 'DA_THANH_TOAN',
                  onTap: () => setState(() => _statusFilter = 'DA_THANH_TOAN'),
                ),
                const SizedBox(width: 8),
                _StatusChip(
                  label: 'Đã hủy',
                  selected: _statusFilter == 'DA_HUY',
                  onTap: () => setState(() => _statusFilter = 'DA_HUY'),
                ),
              ],
            ),
          ),
          Expanded(
            child: _loading
                ? ListView.separated(
                    padding: const EdgeInsets.all(16),
                    itemCount: 3,
                    separatorBuilder: (_, _) => const SizedBox(height: 12),
                    itemBuilder: (_, _) => const DpvSkeletonBox(height: 112),
                  )
                : _error != null
                    ? DpvEmptyState(
                        icon: Icons.error_outline_rounded,
                        title: 'Không tải được đơn đặt',
                        subtitle: _error,
                        actionLabel: 'Thử lại',
                        onAction: _load,
                      )
                    : RefreshIndicator(
                        onRefresh: _load,
                        child: filtered.isEmpty
                            ? ListView(
                                physics: const AlwaysScrollableScrollPhysics(),
                                children: const [
                                  SizedBox(height: 50),
                                  DpvEmptyState(
                                    icon: Icons.confirmation_number_outlined,
                                    title: 'Chưa có đơn đặt tour nào',
                                    subtitle:
                                        'Các đơn đặt tour của bạn sẽ hiển thị tại đây.',
                                  ),
                                ],
                              )
                            : ListView.separated(
                                padding: const EdgeInsets.fromLTRB(16, 4, 16, 20),
                                itemCount: filtered.length,
                                separatorBuilder: (_, _) =>
                                    const SizedBox(height: 12),
                                itemBuilder: (context, index) {
                                  final b = filtered[index];
                                  return DpvFadeIn(
                                    delayMs: (index % 5) * 40,
                                    child: Card(
                                      clipBehavior: Clip.antiAlias,
                                      child: InkWell(
                                        onTap: () => widget.onSelectBooking(b.id),
                                        child: Padding(
                                          padding: const EdgeInsets.all(14),
                                          child: Column(
                                            crossAxisAlignment:
                                                CrossAxisAlignment.start,
                                            children: [
                                              Row(
                                                children: [
                                                  Text(
                                                    b.code,
                                                    style: const TextStyle(
                                                      fontWeight: FontWeight.w800,
                                                      fontSize: 15,
                                                    ),
                                                  ),
                                                  const Spacer(),
                                                  DpvStatusBadge(
                                                    label:
                                                        bookingStatusLabel(b.status),
                                                    color:
                                                        bookingStatusColor(b.status),
                                                  ),
                                                ],
                                              ),
                                              const SizedBox(height: 8),
                                              Text(
                                                'Ngày đặt: ${formatDateTime(b.bookedAtUtc)} • ${b.totalGuests} khách',
                                                style: const TextStyle(
                                                  fontSize: 12.5,
                                                  color: Color(0xFF475569),
                                                ),
                                              ),
                                              const SizedBox(height: 8),
                                              Row(
                                                children: [
                                                  Text(
                                                    'Thanh toán: ${paymentStatusLabel(b.paymentStatus)}',
                                                    style: const TextStyle(
                                                      fontSize: 12,
                                                      color: Color(0xFF64748B),
                                                    ),
                                                  ),
                                                  const Spacer(),
                                                  Text(
                                                    formatVnd(b.totalAmount),
                                                    style: TextStyle(
                                                      color: Theme.of(context)
                                                          .colorScheme
                                                          .primary,
                                                      fontWeight: FontWeight.w800,
                                                      fontSize: 15,
                                                    ),
                                                  ),
                                                ],
                                              ),
                                            ],
                                          ),
                                        ),
                                      ),
                                    ),
                                  );
                                },
                              ),
                      ),
          ),
        ],
      ),
    );
  }
}

class _StatusChip extends StatelessWidget {
  const _StatusChip({
    required this.label,
    required this.selected,
    required this.onTap,
  });

  final String label;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return ChoiceChip(
      label: Text(label),
      selected: selected,
      onSelected: (_) => onTap(),
      showCheckmark: false,
      selectedColor: const Color(0xFF2563EB),
      backgroundColor: Colors.white,
      labelStyle: TextStyle(
        color: selected ? Colors.white : const Color(0xFF334155),
        fontWeight: FontWeight.w600,
        fontSize: 12,
      ),
    );
  }
}
