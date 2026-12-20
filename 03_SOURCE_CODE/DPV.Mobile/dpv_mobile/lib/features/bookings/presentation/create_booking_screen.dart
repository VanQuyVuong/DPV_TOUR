import 'package:flutter/material.dart';

import '../../../core/utils/formatters.dart';
import '../../tours/domain/tour_models.dart';
import '../data/bookings_repository.dart';
import '../domain/booking_models.dart';

class CreateBookingScreen extends StatefulWidget {
  const CreateBookingScreen({
    super.key,
    required this.tour,
    required this.departure,
    required this.bookingsRepository,
    required this.onBookingCreated,
  });

  final PublicTour tour;
  final PublicDeparture departure;
  final BookingsRepository bookingsRepository;
  final void Function(Booking booking) onBookingCreated;

  @override
  State<CreateBookingScreen> createState() => _CreateBookingScreenState();
}

class _CreateBookingScreenState extends State<CreateBookingScreen> {
  final _nameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _emailController = TextEditingController();
  final _noteController = TextEditingController();
  int _adultCount = 1;
  bool _submitting = false;
  String? _error;

  @override
  void dispose() {
    _nameController.dispose();
    _phoneController.dispose();
    _emailController.dispose();
    _noteController.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (_nameController.text.trim().isEmpty) {
      setState(() => _error = 'Vui lòng nhập họ tên người liên hệ.');
      return;
    }
    setState(() {
      _submitting = true;
      _error = null;
    });
    try {
      final passengers = List<BookingPassenger>.generate(_adultCount, (i) {
        return BookingPassenger(
          fullName: i == 0 ? _nameController.text.trim() : '${_nameController.text.trim()} (Khách ${i + 1})',
          passengerType: 'NGUOI_LON',
          phone: i == 0 ? _phoneController.text : null,
          email: i == 0 ? _emailController.text : null,
          isContactPerson: i == 0,
        );
      });

      final booking = await widget.bookingsRepository.createBooking(
        departureId: widget.departure.id,
        note: _noteController.text,
        passengers: passengers,
      );
      if (mounted) {
        widget.onBookingCreated(booking);
      }
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final total = widget.departure.adultPrice * _adultCount;
    return Scaffold(
      appBar: AppBar(title: const Text('Đặt Tour')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Card(
            child: Padding(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    widget.tour.name,
                    style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 4),
                  Text('Đợt: ${widget.departure.code} (${formatDate(widget.departure.startDateUtc)})'),
                  Text('Đơn giá: ${formatVnd(widget.departure.adultPrice)} / người lớn'),
                ],
              ),
            ),
          ),
          const SizedBox(height: 14),
          if (_error != null)
            Padding(
              padding: const EdgeInsets.only(bottom: 12),
              child: Text(_error!, style: const TextStyle(color: Colors.red)),
            ),
          Row(
            children: [
              const Text('Số lượng khách (Người lớn):'),
              const Spacer(),
              IconButton(
                onPressed: _adultCount > 1 ? () => setState(() => _adultCount--) : null,
                icon: const Icon(Icons.remove_circle_outline),
              ),
              Text('$_adultCount', style: const TextStyle(fontWeight: FontWeight.bold)),
              IconButton(
                onPressed: _adultCount < widget.departure.remainingSeats
                    ? () => setState(() => _adultCount++)
                    : null,
                icon: const Icon(Icons.add_circle_outline),
              ),
            ],
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _nameController,
            decoration: const InputDecoration(labelText: 'Họ và tên người liên hệ *'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _phoneController,
            keyboardType: TextInputType.phone,
            decoration: const InputDecoration(labelText: 'Số điện thoại'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _emailController,
            keyboardType: TextInputType.emailAddress,
            decoration: const InputDecoration(labelText: 'Email liên hệ'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _noteController,
            maxLines: 2,
            decoration: const InputDecoration(labelText: 'Ghi chú (tuỳ chọn)'),
          ),
          const SizedBox(height: 20),
          Text(
            'Tổng tạm tính: ${formatVnd(total)}',
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  color: Theme.of(context).colorScheme.primary,
                  fontWeight: FontWeight.bold,
                ),
          ),
          const SizedBox(height: 12),
          FilledButton(
            onPressed: _submitting ? null : _submit,
            child: _submitting
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                  )
                : const Text('Xác nhận tạo Booking'),
          ),
        ],
      ),
    );
  }
}
