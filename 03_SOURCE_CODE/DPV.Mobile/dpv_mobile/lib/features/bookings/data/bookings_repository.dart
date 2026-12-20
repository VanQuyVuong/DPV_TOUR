import '../../../core/network/api_client.dart';
import '../domain/booking_models.dart';

class BookingsRepository {
  BookingsRepository(this._api);

  final ApiClient _api;

  Future<Booking> createBooking({
    required String departureId,
    String? note,
    required List<BookingPassenger> passengers,
  }) async {
    final json = await _api.post(
      '/api/v1/bookings',
      body: {
        'departureId': departureId,
        'note': note?.trim(),
        'passengers': passengers.map((p) => p.toCreateJson()).toList(),
      },
    );
    return Booking.fromJson(json as Map<String, dynamic>);
  }

  Future<List<Booking>> getMyBookings() async {
    final json = await _api.get('/api/v1/bookings');
    if (json is! List) return const [];
    return json
        .whereType<Map<String, dynamic>>()
        .map(Booking.fromJson)
        .toList();
  }

  Future<Booking> getMyBookingDetail(String bookingId) async {
    final json = await _api.get('/api/v1/bookings/$bookingId');
    return Booking.fromJson(json as Map<String, dynamic>);
  }

  Future<PaymentTransaction> simulatePayment({
    required String bookingId,
    required String paymentMethod,
    String outcome = 'THANH_CONG',
  }) async {
    final key = 'mobile-$bookingId-${DateTime.now().millisecondsSinceEpoch}';
    final json = await _api.post(
      '/api/v1/bookings/$bookingId/payments/simulate',
      body: {
        'paymentMethod': paymentMethod,
        'outcome': outcome,
        'idempotencyKey': key,
      },
    );
    return PaymentTransaction.fromJson(json as Map<String, dynamic>);
  }

  Future<BookingInvoice> getBookingInvoice(String bookingId) async {
    final json = await _api.get('/api/v1/bookings/$bookingId/invoice');
    return BookingInvoice.fromJson(json as Map<String, dynamic>);
  }

  Future<CancellationPreview> getCancellationPreview(String bookingId) async {
    final json = await _api.get('/api/v1/bookings/$bookingId/cancellation-preview');
    return CancellationPreview.fromJson(json as Map<String, dynamic>);
  }

  Future<void> cancelBooking({
    required String bookingId,
    required String reason,
  }) async {
    await _api.post(
      '/api/v1/bookings/$bookingId/cancel',
      body: {'reason': reason.trim()},
    );
  }
}
