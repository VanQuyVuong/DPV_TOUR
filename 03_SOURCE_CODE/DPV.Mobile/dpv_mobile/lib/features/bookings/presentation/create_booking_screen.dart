import 'package:flutter/material.dart';

import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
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
  final _contactNameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _emailController = TextEditingController();
  final _noteController = TextEditingController();
  final List<TextEditingController> _extraPassengerControllers = [];

  int _adultCount = 1;
  int _childCount = 0;
  int _infantCount = 0;
  bool _submitting = false;
  String? _error;

  int get _totalGuests => _adultCount + _childCount + _infantCount;
  double get _childPrice => widget.departure.childPrice ?? widget.departure.adultPrice;
  double get _infantPrice => widget.departure.infantPrice ?? 0;
  double get _estimatedTotal =>
      (_adultCount * widget.departure.adultPrice) +
      (_childCount * _childPrice) +
      (_infantCount * _infantPrice);

  @override
  void dispose() {
    _contactNameController.dispose();
    _phoneController.dispose();
    _emailController.dispose();
    _noteController.dispose();
    for (final c in _extraPassengerControllers) {
      c.dispose();
    }
    super.dispose();
  }

  void _syncExtraControllers() {
    final needed = (_totalGuests - 1).clamp(0, 100);
    while (_extraPassengerControllers.length < needed) {
      _extraPassengerControllers.add(TextEditingController());
    }
    while (_extraPassengerControllers.length > needed) {
      _extraPassengerControllers.removeLast().dispose();
    }
  }

  void _updateCount({int? adult, int? child, int? infant}) {
    final nextAdult = adult ?? _adultCount;
    final nextChild = child ?? _childCount;
    final nextInfant = infant ?? _infantCount;
    final nextTotal = nextAdult + nextChild + nextInfant;
    if (nextAdult < 1 || nextChild < 0 || nextInfant < 0) return;
    if (nextTotal > widget.departure.remainingSeats) return;

    setState(() {
      _adultCount = nextAdult;
      _childCount = nextChild;
      _infantCount = nextInfant;
      _syncExtraControllers();
    });
  }

  List<String> get _extraGuestTypes {
    final types = <String>[];
    for (var i = 1; i < _adultCount; i++) {
      types.add('NGUOI_LON');
    }
    for (var i = 0; i < _childCount; i++) {
      types.add('TRE_EM');
    }
    for (var i = 0; i < _infantCount; i++) {
      types.add('EM_BE');
    }
    return types;
  }

  Future<void> _submit() async {
    final contactName = _contactNameController.text.trim();
    if (contactName.isEmpty) {
      setState(() => _error = 'Vui lòng nhập họ và tên người liên hệ.');
      return;
    }

    setState(() {
      _submitting = true;
      _error = null;
    });
    try {
      final passengers = <BookingPassenger>[
        BookingPassenger(
          fullName: contactName,
          passengerType: 'NGUOI_LON',
          phone: _phoneController.text,
          email: _emailController.text,
          isContactPerson: true,
        ),
      ];

      final extraTypes = _extraGuestTypes;
      for (var i = 0; i < extraTypes.length; i++) {
        final typedName = _extraPassengerControllers[i].text.trim();
        passengers.add(
          BookingPassenger(
            fullName: typedName.isNotEmpty
                ? typedName
                : '$contactName (${passengerTypeLabel(extraTypes[i])} ${i + 2})',
            passengerType: extraTypes[i],
            isContactPerson: false,
          ),
        );
      }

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
    final theme = Theme.of(context);
    final extraTypes = _extraGuestTypes;
    return Scaffold(
      appBar: AppBar(title: const Text('Đặt Tour')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          DpvFadeIn(
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(14),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        DpvStatusBadge(
                          label: widget.departure.code,
                          color: const Color(0xFF0284C7),
                        ),
                        const Spacer(),
                        Text(
                          'Còn ${widget.departure.remainingSeats} chỗ',
                          style: const TextStyle(
                            fontSize: 12,
                            fontWeight: FontWeight.w700,
                            color: Color(0xFF059669),
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 8),
                    Text(
                      widget.tour.name,
                      style: theme.textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.w700,
                      ),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      'Khởi hành: ${formatDate(widget.departure.startDateUtc)} → ${formatDate(widget.departure.endDateUtc)}',
                      style: theme.textTheme.bodySmall?.copyWith(
                        color: const Color(0xFF475569),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
          const SizedBox(height: 14),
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
          Card(
            child: Padding(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    'Số lượng hành khách',
                    style: theme.textTheme.titleSmall?.copyWith(
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                  const SizedBox(height: 8),
                  _CounterRow(
                    title: 'Người lớn',
                    subtitle: formatVnd(widget.departure.adultPrice),
                    count: _adultCount,
                    canDecrement: _adultCount > 1,
                    canIncrement: _totalGuests < widget.departure.remainingSeats,
                    onDecrement: () => _updateCount(adult: _adultCount - 1),
                    onIncrement: () => _updateCount(adult: _adultCount + 1),
                  ),
                  const Divider(height: 16),
                  _CounterRow(
                    title: 'Trẻ em',
                    subtitle: formatVnd(_childPrice),
                    count: _childCount,
                    canDecrement: _childCount > 0,
                    canIncrement: _totalGuests < widget.departure.remainingSeats,
                    onDecrement: () => _updateCount(child: _childCount - 1),
                    onIncrement: () => _updateCount(child: _childCount + 1),
                  ),
                  const Divider(height: 16),
                  _CounterRow(
                    title: 'Em bé',
                    subtitle: formatVnd(_infantPrice),
                    count: _infantCount,
                    canDecrement: _infantCount > 0,
                    canIncrement: _totalGuests < widget.departure.remainingSeats,
                    onDecrement: () => _updateCount(infant: _infantCount - 1),
                    onIncrement: () => _updateCount(infant: _infantCount + 1),
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 14),
          Text(
            'Thông tin người liên hệ (Khách 1)',
            style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700),
          ),
          const SizedBox(height: 8),
          TextField(
            controller: _contactNameController,
            decoration: const InputDecoration(labelText: 'Họ và tên người liên hệ *'),
          ),
          const SizedBox(height: 10),
          TextField(
            controller: _phoneController,
            keyboardType: TextInputType.phone,
            decoration: const InputDecoration(labelText: 'Số điện thoại'),
          ),
          const SizedBox(height: 10),
          TextField(
            controller: _emailController,
            keyboardType: TextInputType.emailAddress,
            decoration: const InputDecoration(labelText: 'Email liên hệ'),
          ),
          if (extraTypes.isNotEmpty) ...[
            const SizedBox(height: 16),
            Text(
              'Hành khách đi cùng (${extraTypes.length})',
              style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700),
            ),
            const SizedBox(height: 8),
            for (var i = 0; i < extraTypes.length; i++) ...[
              TextField(
                controller: _extraPassengerControllers[i],
                decoration: InputDecoration(
                  labelText:
                      'Họ tên khách ${i + 2} (${passengerTypeLabel(extraTypes[i])})',
                  hintText: 'Để trống nếu bổ sung sau',
                ),
              ),
              const SizedBox(height: 10),
            ],
          ],
          const SizedBox(height: 6),
          TextField(
            controller: _noteController,
            maxLines: 2,
            decoration: const InputDecoration(labelText: 'Ghi chú (tuỳ chọn)'),
          ),
          const SizedBox(height: 18),
          Card(
            color: const Color(0xFFEFF6FF),
            child: Padding(
              padding: const EdgeInsets.all(14),
              child: Row(
                children: [
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Tổng tạm tính',
                        style: TextStyle(fontSize: 12, color: Color(0xFF475569)),
                      ),
                      Text(
                        '$_totalGuests hành khách',
                        style: const TextStyle(
                          fontSize: 12,
                          fontWeight: FontWeight.w600,
                        ),
                      ),
                    ],
                  ),
                  const Spacer(),
                  Text(
                    formatVnd(_estimatedTotal),
                    style: theme.textTheme.titleLarge?.copyWith(
                      color: theme.colorScheme.primary,
                      fontWeight: FontWeight.w800,
                    ),
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 14),
          FilledButton(
            onPressed: _submitting ? null : _submit,
            child: _submitting
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(
                      strokeWidth: 2,
                      color: Colors.white,
                    ),
                  )
                : const Text('Xác nhận tạo Booking'),
          ),
          const SizedBox(height: 16),
        ],
      ),
    );
  }
}

class _CounterRow extends StatelessWidget {
  const _CounterRow({
    required this.title,
    required this.subtitle,
    required this.count,
    required this.canDecrement,
    required this.canIncrement,
    required this.onDecrement,
    required this.onIncrement,
  });

  final String title;
  final String subtitle;
  final int count;
  final bool canDecrement;
  final bool canIncrement;
  final VoidCallback onDecrement;
  final VoidCallback onIncrement;

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(title, style: const TextStyle(fontWeight: FontWeight.w600)),
              Text(
                subtitle,
                style: const TextStyle(fontSize: 12, color: Color(0xFF64748B)),
              ),
            ],
          ),
        ),
        IconButton(
          onPressed: canDecrement ? onDecrement : null,
          icon: const Icon(Icons.remove_circle_outline),
        ),
        SizedBox(
          width: 28,
          child: Text(
            '$count',
            textAlign: TextAlign.center,
            style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 15),
          ),
        ),
        IconButton(
          onPressed: canIncrement ? onIncrement : null,
          icon: const Icon(Icons.add_circle_outline),
        ),
      ],
    );
  }
}
