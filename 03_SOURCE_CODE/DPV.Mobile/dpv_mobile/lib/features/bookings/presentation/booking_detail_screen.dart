import 'package:flutter/material.dart';

import '../../../core/utils/formatters.dart';
import '../data/bookings_repository.dart';
import '../domain/booking_models.dart';

class BookingDetailScreen extends StatefulWidget {
  const BookingDetailScreen({
    super.key,
    required this.bookingId,
    required this.bookingsRepository,
  });

  final String bookingId;
  final BookingsRepository bookingsRepository;

  @override
  State<BookingDetailScreen> createState() => _BookingDetailScreenState();
}

class _BookingDetailScreenState extends State<BookingDetailScreen> {
  Booking? _booking;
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
        paymentMethod: 'CHUYEN_KHOAN',
      );
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Thanh toán giả lập thành công!')),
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
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Tour: ${inv.tourName}'),
              Text('Đợt: ${inv.departureCode}'),
              Text('Tổng tiền: ${formatVnd(inv.totalAmount)}'),
              Text('Thanh toán: ${inv.paymentStatus}'),
              if (inv.transactionCode != null) Text('Mã GD: ${inv.transactionCode}'),
              if (inv.paidAtUtc != null) Text('Ngày TT: ${formatDateTime(inv.paidAtUtc)}'),
            ],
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
      final preview = await widget.bookingsRepository.getCancellationPreview(widget.bookingId);
      if (!mounted) return;
      final reasonController = TextEditingController();
      final confirmed = await showDialog<bool>(
        context: context,
        builder: (ctx) => AlertDialog(
          title: const Text('Xác nhận hủy Booking'),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Phí hủy: ${preview.penaltyPercent.toStringAsFixed(0)}% (${formatVnd(preview.penaltyAmount)})'),
              Text('Dự kiến hoàn: ${formatVnd(preview.refundAmount)}'),
              const SizedBox(height: 10),
              TextField(
                controller: reasonController,
                decoration: const InputDecoration(labelText: 'Lý do hủy *'),
              ),
            ],
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Quay lại')),
            FilledButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Xác nhận hủy')),
          ],
        ),
      );

      if (confirmed == true) {
        await widget.bookingsRepository.cancelBooking(
          bookingId: widget.bookingId,
          reason: reasonController.text.trim().isEmpty
              ? 'Khách hàng yêu cầu hủy từ ứng dụng di động'
              : reasonController.text.trim(),
        );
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
    final b = _booking;
    return Scaffold(
      appBar: AppBar(title: Text(b?.code ?? 'Chi tiết Booking')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null || b == null
              ? Center(child: Text(_error ?? 'Không tìm thấy booking.'))
              : ListView(
                  padding: const EdgeInsets.all(16),
                  children: [
                    Card(
                      child: Padding(
                        padding: const EdgeInsets.all(14),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text('Mã đơn: ${b.code}', style: const TextStyle(fontWeight: FontWeight.bold)),
                            Text('Ngày đặt: ${formatDateTime(b.bookedAtUtc)}'),
                            Text('Trạng thái: ${b.status}'),
                            Text('Thanh toán: ${b.paymentStatus}'),
                            Text('Số khách: ${b.totalGuests}'),
                            const SizedBox(height: 6),
                            Text(
                              'Tổng tiền: ${formatVnd(b.totalAmount)}',
                              style: Theme.of(context).textTheme.titleMedium?.copyWith(
                                    color: Theme.of(context).colorScheme.primary,
                                    fontWeight: FontWeight.bold,
                                  ),
                            ),
                          ],
                        ),
                      ),
                    ),
                    const SizedBox(height: 14),
                    Text('Hành khách (${b.passengers.length})',
                        style: Theme.of(context).textTheme.titleMedium),
                    const SizedBox(height: 6),
                    ...b.passengers.map(
                      (p) => Card(
                        child: ListTile(
                          title: Text(p.fullName),
                          subtitle: Text('${p.passengerType}${p.isContactPerson ? ' • Người liên hệ' : ''}'),
                        ),
                      ),
                    ),
                    const SizedBox(height: 16),
                    if (b.canPay)
                      FilledButton.icon(
                        onPressed: _busy ? null : _simulatePay,
                        icon: const Icon(Icons.payment),
                        label: const Text('Thanh toán ngay (Giả lập)'),
                      ),
                    const SizedBox(height: 8),
                    OutlinedButton.icon(
                      onPressed: _busy ? null : _showInvoice,
                      icon: const Icon(Icons.receipt_long),
                      label: const Text('Xem hóa đơn'),
                    ),
                    if (b.canCancel) ...[
                      const SizedBox(height: 8),
                      TextButton.icon(
                        onPressed: _busy ? null : _cancelFlow,
                        icon: const Icon(Icons.cancel_outlined, color: Colors.red),
                        label: const Text('Hủy Booking', style: TextStyle(color: Colors.red)),
                      ),
                    ],
                  ],
                ),
    );
  }
}
