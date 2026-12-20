import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../data/bookings_repository.dart';
import '../domain/booking_models.dart';

class BookingsScreen extends StatefulWidget {
  const BookingsScreen({
    super.key,
    required this.bookingsRepository,
    required this.sessionStore,
    required this.onSelectBooking,
    required this.onRequireLogin,
  });

  final BookingsRepository bookingsRepository;
  final SessionStore sessionStore;
  final void Function(String bookingId) onSelectBooking;
  final VoidCallback onRequireLogin;

  @override
  State<BookingsScreen> createState() => _BookingsScreenState();
}

class _BookingsScreenState extends State<BookingsScreen> {
  List<Booking> _bookings = const [];
  bool _loading = false;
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
    super.dispose();
  }

  void _onAuthChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load();
    } else if (mounted) {
      setState(() => _bookings = const []);
    }
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final list = await widget.bookingsRepository.getMyBookings();
      if (mounted) setState(() => _bookings = list);
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    if (!widget.sessionStore.isAuthenticated) {
      return Scaffold(
        appBar: AppBar(title: const Text('Đơn đặt của tôi')),
        body: Center(
          child: FilledButton(
            onPressed: widget.onRequireLogin,
            child: const Text('Đăng nhập để xem đơn đặt'),
          ),
        ),
      );
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Đơn đặt của tôi')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : RefreshIndicator(
                  onRefresh: _load,
                  child: _bookings.isEmpty
                      ? ListView(
                          children: const [
                            SizedBox(height: 80),
                            Center(child: Text('Bạn chưa có đơn đặt tour nào.')),
                          ],
                        )
                      : ListView.separated(
                          padding: const EdgeInsets.all(16),
                          itemCount: _bookings.length,
                          separatorBuilder: (_, _) => const SizedBox(height: 10),
                          itemBuilder: (context, index) {
                            final b = _bookings[index];
                            return Card(
                              child: ListTile(
                                title: Text(b.code, style: const TextStyle(fontWeight: FontWeight.bold)),
                                subtitle: Text(
                                  '${formatDateTime(b.bookedAtUtc)} • ${b.totalGuests} khách\n'
                                  'Trạng thái: ${b.status} | Thanh toán: ${b.paymentStatus}',
                                ),
                                isThreeLine: true,
                                trailing: Text(
                                  formatVnd(b.totalAmount),
                                  style: TextStyle(
                                    color: Theme.of(context).colorScheme.primary,
                                    fontWeight: FontWeight.bold,
                                  ),
                                ),
                                onTap: () => widget.onSelectBooking(b.id),
                              ),
                            );
                          },
                        ),
                ),
    );
  }
}
