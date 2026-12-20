import 'package:flutter/material.dart';

import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/bookings_repository.dart';
import '../domain/booking_models.dart';

class BookingDetailScreen extends StatefulWidget {
  const BookingDetailScreen({
    super.key,
    required this.bookingId,
    required this.bookingsRepository,
    this.onBookingChanged,
  });

  final String bookingId;
  final BookingsRepository bookingsRepository;
  final VoidCallback? onBookingChanged;

  @override
  State<BookingDetailScreen> createState() => _BookingDetailScreenState();
}

class _BookingDetailScreenState extends State<BookingDetailScreen> {
  Booking? _booking;
  String _selectedMethod = 'CHUYEN_KHOAN_QR_MO_PHONG';
  bool _loading = true;
  bool _busy = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final b = await widget.bookingsRepository.getMyBookingDetail(widget.bookingId);
      if (mounted) setState(() => _booking = b);
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _simulatePay() async {
    setState(() => _busy = true);
    try {
      await widget.bookingsRepository.simulatePayment(
        bookingId: widget.bookingId,
        paymentMethod: _selectedMethod,
        outcome: 'THANH_CONG',
      );
      widget.onBookingChanged?.call();
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Thanh toán thành công! Hóa đơn điện tử đã sẵn sàng.')),
        );
      }
      await _load();
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      }
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _showInvoice() async {
    setState(() => _busy = true);
    try {
      final inv = await widget.bookingsRepository.getBookingInvoice(widget.bookingId);
      if (!mounted) return;
      showDialog<void>(
        context: context,
        builder: (ctx) => AlertDialog(
          title: Text('Hóa đơn ${inv.bookingCode}'),
          content: SingleChildScrollView(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                if (inv.qrPayload != null && inv.qrPayload!.isNotEmpty) ...[
                  Center(child: DpvQrMatrix(payload: inv.qrPayload!)),
                  const SizedBox(height: 12),
                ],
                _InfoLine('Khách hàng', '${inv.customerName} (${inv.customerCode})'),
                _InfoLine('Tour', '${inv.tourName} (${inv.tourCode})'),
                _InfoLine('Đợt khởi hành', inv.departureCode),
                if (inv.startDateUtc != null)
                  _InfoLine(
                    'Thời gian',
                    '${formatDate(inv.startDateUtc)} → ${formatDate(inv.endDateUtc)}',
                  ),
                _InfoLine('Số khách', '${inv.totalGuests} khách'),
                _InfoLine('Tổng tiền', formatVnd(inv.totalAmount)),
                _InfoLine('Thanh toán', paymentStatusLabel(inv.paymentStatus)),
                if (inv.paymentMethod != null)
                  _InfoLine('Phương thức', paymentMethodLabel(inv.paymentMethod!)),
                if (inv.transactionCode != null)
                  _InfoLine('Mã giao dịch', inv.transactionCode!),
                if (inv.paidAtUtc != null)
                  _InfoLine('Ngày thanh toán', formatDateTime(inv.paidAtUtc)),
              ],
            ),
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Đóng')),
          ],
        ),
      );
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      }
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _cancelFlow() async {
    setState(() => _busy = true);
    try {
      final preview =
          await widget.bookingsRepository.getCancellationPreview(widget.bookingId);
      if (!mounted) return;
      final reasonController = TextEditingController();
      String? inlineError;

      final confirmed = await showDialog<bool>(
        context: context,
        builder: (ctx) => StatefulBuilder(
          builder: (ctx, setDialogState) => AlertDialog(
            title: const Text('Xác nhận hủy Booking'),
            content: SingleChildScrollView(
              child: Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  if (!preview.canCancel) ...[
                    Text(
                      preview.reasonIfBlocked ??
                          'Đơn đặt tour hiện không đủ điều kiện hủy.',
                      style: TextStyle(color: Colors.red.shade700),
                    ),
                  ] else ...[
                    if (preview.tierLabel != null && preview.tierLabel!.isNotEmpty)
                      Padding(
                        padding: const EdgeInsets.only(bottom: 8),
                        child: Text(
                          preview.tierLabel!,
                          style: const TextStyle(
                            fontSize: 12.5,
                            color: Color(0xFF475569),
                          ),
                        ),
                      ),
                    _InfoLine(
                      'Phí hủy',
                      '${preview.feePercent.toStringAsFixed(0)}% (${formatVnd(preview.feeAmount)})',
                    ),
                    _InfoLine('Dự kiến hoàn', formatVnd(preview.refundAmount)),
                    const SizedBox(height: 12),
                    TextField(
                      controller: reasonController,
                      maxLines: 2,
                      decoration: InputDecoration(
                        labelText: 'Lý do hủy *',
                        errorText: inlineError,
                      ),
                    ),
                  ],
                ],
              ),
            ),
            actions: [
              TextButton(
                onPressed: () => Navigator.pop(ctx, false),
                child: const Text('Quay lại'),
              ),
              if (preview.canCancel)
                FilledButton(
                  style: FilledButton.styleFrom(backgroundColor: const Color(0xFFDC2626)),
                  onPressed: () {
                    if (reasonController.text.trim().isEmpty) {
                      setDialogState(() => inlineError = 'Vui lòng nhập lý do hủy.');
                      return;
                    }
                    Navigator.pop(ctx, true);
                  },
                  child: const Text('Xác nhận hủy'),
                ),
            ],
          ),
        ),
      );

      if (confirmed == true) {
        await widget.bookingsRepository.cancelBooking(
          bookingId: widget.bookingId,
          reason: reasonController.text.trim(),
        );
        widget.onBookingChanged?.call();
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(content: Text('Đã hủy booking thành công.')),
          );
        }
        await _load();
      }
      reasonController.dispose();
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      }
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final b = _booking;
    return Scaffold(
      appBar: AppBar(title: Text(b?.code ?? 'Chi tiết Booking')),
      body: _loading
          ? ListView(
              padding: const EdgeInsets.all(16),
              children: const [
                DpvSkeletonBox(height: 160),
                SizedBox(height: 14),
                DpvSkeletonBox(height: 100),
              ],
            )
          : _error != null || b == null
              ? DpvEmptyState(
                  icon: Icons.error_outline_rounded,
                  title: 'Không tải được chi tiết booking',
                  subtitle: _error ?? 'Không tìm thấy booking.',
                  actionLabel: 'Thử lại',
                  onAction: _load,
                )
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.all(16),
                    children: [
                      DpvFadeIn(
                        child: Card(
                          child: Padding(
                            padding: const EdgeInsets.all(16),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Row(
                                  children: [
                                    Text(
                                      b.code,
                                      style: theme.textTheme.titleMedium?.copyWith(
                                        fontWeight: FontWeight.w800,
                                      ),
                                    ),
                                    const Spacer(),
                                    DpvStatusBadge(
                                      label: bookingStatusLabel(b.status),
                                      color: bookingStatusColor(b.status),
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 10),
                                _InfoLine('Ngày đặt', formatDateTime(b.bookedAtUtc)),
                                if (b.canPay && b.holdExpiresAtUtc != null)
                                  _InfoLine(
                                    'Giữ chỗ đến',
                                    formatDateTime(b.holdExpiresAtUtc),
                                  ),
                                _InfoLine(
                                  'Thanh toán',
                                  paymentStatusLabel(b.paymentStatus),
                                ),
                                _InfoLine(
                                  'Hành khách',
                                  '${b.totalGuests} khách (${b.adultCount} NL, ${b.childCount} TE, ${b.infantCount} EB)',
                                ),
                                if (b.note != null && b.note!.isNotEmpty)
                                  _InfoLine('Ghi chú', b.note!),
                                const Divider(height: 20),
                                Row(
                                  children: [
                                    const Text(
                                      'Tổng tiền',
                                      style: TextStyle(fontWeight: FontWeight.w700),
                                    ),
                                    const Spacer(),
                                    Text(
                                      formatVnd(b.totalAmount),
                                      style: theme.textTheme.titleLarge?.copyWith(
                                        color: theme.colorScheme.primary,
                                        fontWeight: FontWeight.w800,
                                      ),
                                    ),
                                  ],
                                ),
                              ],
                            ),
                          ),
                        ),
                      ),
                      const SizedBox(height: 16),
                      Text(
                        'Danh sách hành khách (${b.passengers.length})',
                        style: theme.textTheme.titleMedium?.copyWith(
                          fontWeight: FontWeight.w700,
                        ),
                      ),
                      const SizedBox(height: 8),
                      ...b.passengers.map(
                        (p) => Card(
                          margin: const EdgeInsets.only(bottom: 8),
                          child: ListTile(
                            leading: CircleAvatar(
                              backgroundColor: const Color(0xFFEFF6FF),
                              child: Icon(
                                p.isContactPerson ? Icons.star : Icons.person_outline,
                                color: const Color(0xFF2563EB),
                                size: 20,
                              ),
                            ),
                            title: Text(
                              p.fullName,
                              style: const TextStyle(fontWeight: FontWeight.w600),
                            ),
                            subtitle: Text(
                              '${passengerTypeLabel(p.passengerType)}'
                              '${p.isContactPerson ? ' • Người liên hệ' : ''}'
                              '${p.phone != null && p.phone!.isNotEmpty ? '\nSĐT: ${p.phone}' : ''}',
                            ),
                          ),
                        ),
                      ),
                      if (b.payments.isNotEmpty) ...[
                        const SizedBox(height: 14),
                        Text(
                          'Lịch sử giao dịch (${b.payments.length})',
                          style: theme.textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                        const SizedBox(height: 8),
                        ...b.payments.map(
                          (tx) => Card(
                            margin: const EdgeInsets.only(bottom: 8),
                            child: ListTile(
                              title: Text(
                                tx.transactionCode,
                                style: const TextStyle(fontWeight: FontWeight.w600),
                              ),
                              subtitle: Text(
                                '${paymentMethodLabel(tx.paymentMethod)} • ${paymentStatusLabel(tx.status)}'
                                '${tx.paidAtUtc != null ? '\n${formatDateTime(tx.paidAtUtc)}' : ''}',
                              ),
                              trailing: Text(
                                formatVnd(tx.amount),
                                style: const TextStyle(fontWeight: FontWeight.w700),
                              ),
                            ),
                          ),
                        ),
                      ],
                      const SizedBox(height: 16),
                      if (b.canPay) ...[
                        Card(
                          child: Padding(
                            padding: const EdgeInsets.all(14),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                const Text(
                                  'Phương thức thanh toán mô phỏng',
                                  style: TextStyle(fontWeight: FontWeight.w700),
                                ),
                                const SizedBox(height: 8),
                                Wrap(
                                  spacing: 8,
                                  runSpacing: 8,
                                  children: [
                                    for (final method in const [
                                      'CHUYEN_KHOAN_QR_MO_PHONG',
                                      'THE_NGAN_HANG',
                                      'VI_DIEN_TU',
                                    ])
                                      ChoiceChip(
                                        label: Text(paymentMethodLabel(method)),
                                        selected: _selectedMethod == method,
                                        onSelected: (_) =>
                                            setState(() => _selectedMethod = method),
                                      ),
                                  ],
                                ),
                                const SizedBox(height: 12),
                                FilledButton.icon(
                                  onPressed: _busy ? null : _simulatePay,
                                  icon: const Icon(Icons.payment),
                                  label: const Text('Thanh toán ngay'),
                                ),
                              ],
                            ),
                          ),
                        ),
                      ],
                      if (b.hasInvoice) ...[
                        const SizedBox(height: 10),
                        OutlinedButton.icon(
                          onPressed: _busy ? null : _showInvoice,
                          icon: const Icon(Icons.qr_code_2_rounded),
                          label: const Text('Xem hóa đơn điện tử & Mã QR'),
                        ),
                      ],
                      if (b.canCancel) ...[
                        const SizedBox(height: 10),
                        TextButton.icon(
                          onPressed: _busy ? null : _cancelFlow,
                          icon: const Icon(Icons.cancel_outlined, color: Color(0xFFDC2626)),
                          label: const Text(
                            'Hủy Booking',
                            style: TextStyle(
                              color: Color(0xFFDC2626),
                              fontWeight: FontWeight.w600,
                            ),
                          ),
                        ),
                      ],
                      const SizedBox(height: 16),
                    ],
                  ),
                ),
    );
  }
}

class _InfoLine extends StatelessWidget {
  const _InfoLine(this.label, this.value);

  final String label;
  final String value;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 3),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 112,
            child: Text(
              label,
              style: const TextStyle(fontSize: 13, color: Color(0xFF64748B)),
            ),
          ),
          Expanded(
            child: Text(
              value,
              style: const TextStyle(fontSize: 13, fontWeight: FontWeight.w600),
            ),
          ),
        ],
      ),
    );
  }
}
