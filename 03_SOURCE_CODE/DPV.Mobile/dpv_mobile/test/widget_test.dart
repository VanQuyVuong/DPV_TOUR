import 'package:dpv_mobile/core/utils/formatters.dart';
import 'package:dpv_mobile/features/bookings/domain/booking_models.dart';
import 'package:dpv_mobile/features/tours/domain/tour_models.dart';
import 'package:dpv_mobile/main.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  test('formatVnd formats VND amounts with thousand separators', () {
    expect(formatVnd(0), '0 ₫');
    expect(formatVnd(1500000), '1.500.000 ₫');
    expect(formatVnd(25000), '25.000 ₫');
  });

  test('PublicTour.fromJson parses backend payload', () {
    final tour = PublicTour.fromJson({
      'id': 't1',
      'code': 'TOUR-001',
      'name': 'Đà Nẵng 3N2Đ',
      'days': 3,
      'nights': 2,
      'adultPrice': 3500000,
      'status': 'PUBLISHED',
      'openDepartureCount': 2,
      'destinations': [
        {'placeId': 'p1', 'placeName': 'Bà Nà Hills', 'order': 1},
      ],
    });

    expect(tour.code, 'TOUR-001');
    expect(tour.destinations.single.placeName, 'Bà Nà Hills');
  });

  test('Booking.fromJson computes canPay and canCancel', () {
    final booking = Booking.fromJson({
      'id': 'b1',
      'code': 'BK-001',
      'departureId': 'd1',
      'totalGuests': 2,
      'totalAmount': 7000000,
      'status': 'CHO_THANH_TOAN',
      'paymentStatus': 'CHUA_THANH_TOAN',
      'passengers': [],
      'payments': [],
    });

    expect(booking.canPay, isTrue);
    expect(booking.canCancel, isTrue);
  });

  testWidgets('DpvMobileApp renders 4 customer navigation tabs', (tester) async {
    await tester.pumpWidget(const DpvMobileApp());
    expect(find.text('Khám phá'), findsOneWidget);
    expect(find.text('Yêu thích'), findsOneWidget);
    expect(find.text('Đơn đặt'), findsOneWidget);
    expect(find.text('Hồ sơ'), findsOneWidget);
  });
}
