import 'package:dpv_mobile/core/utils/formatters.dart';
import 'package:dpv_mobile/features/bookings/domain/booking_models.dart';
import 'package:dpv_mobile/features/tours/domain/tour_models.dart';
import 'package:dpv_mobile/main.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  test('formatVnd and Vietnamese status labels format correctly', () {
    expect(formatVnd(0), '0 ₫');
    expect(formatVnd(1500000), '1.500.000 ₫');
    expect(formatVnd(25000), '25.000 ₫');
    expect(departureStatusLabel('MO_DANG_KY'), 'Đang mở bán');
    expect(bookingStatusLabel('CHO_THANH_TOAN'), 'Chờ thanh toán');
    expect(paymentStatusLabel('THANH_CONG'), 'Đã thanh toán');
    expect(passengerTypeLabel('TRE_EM'), 'Trẻ em');
  });

  test('PublicTour.fromJson parses backend payload including images', () {
    final tour = PublicTour.fromJson({
      'id': 't1',
      'code': 'TOUR-001',
      'name': 'Đà Nẵng 3N2Đ',
      'days': 3,
      'nights': 2,
      'adultPrice': 3500000,
      'childPrice': 2500000,
      'infantPrice': 500000,
      'status': 'CONG_KHAI',
      'openDepartureCount': 2,
      'destinations': [
        {'placeId': 'p1', 'placeName': 'Bà Nà Hills', 'provinceName': 'Đà Nẵng', 'order': 1},
      ],
      'images': [
        {'url': '/media/tour1.jpg', 'placement': 'COVER', 'order': 0},
      ],
    });

    expect(tour.code, 'TOUR-001');
    expect(tour.childPrice, 2500000);
    expect(tour.destinations.single.placeName, 'Bà Nà Hills');
    expect(tour.images.length, 1);
  });

  test('PublicDeparture.canBook matches Backend MO_DANG_KY status and remainingSeats', () {
    final openDep = PublicDeparture.fromJson({
      'id': 'd1',
      'tourId': 't1',
      'code': 'DEP-01',
      'maxSeats': 20,
      'bookedSeats': 5,
      'remainingSeats': 15,
      'adultPrice': 3500000,
      'status': 'MO_DANG_KY',
    });
    final fullDep = PublicDeparture.fromJson({
      'id': 'd2',
      'tourId': 't1',
      'code': 'DEP-02',
      'maxSeats': 20,
      'bookedSeats': 20,
      'remainingSeats': 0,
      'adultPrice': 3500000,
      'status': 'MO_DANG_KY',
    });
    final closedDep = PublicDeparture.fromJson({
      'id': 'd3',
      'tourId': 't1',
      'code': 'DEP-03',
      'maxSeats': 20,
      'bookedSeats': 10,
      'remainingSeats': 10,
      'adultPrice': 3500000,
      'status': 'DONG_DANG_KY',
    });

    expect(openDep.canBook, isTrue);
    expect(fullDep.canBook, isFalse);
    expect(closedDep.canBook, isFalse);
  });

  test('WishlistItem.fromJson parses Backend nested tour object', () {
    final item = WishlistItem.fromJson({
      'id': 'w1',
      'tourId': 't1',
      'createdAtUtc': '2026-12-01T10:00:00Z',
      'tour': {
        'id': 't1',
        'code': 'TOUR-DN01',
        'name': 'Đà Nẵng - Hội An',
        'adultPrice': 4200000,
        'days': 4,
        'nights': 3,
        'openDepartureCount': 3,
        'coverImageUrl': '/media/dn.jpg',
      },
    });

    expect(item.tourId, 't1');
    expect(item.tourCode, 'TOUR-DN01');
    expect(item.tourName, 'Đà Nẵng - Hội An');
    expect(item.adultPrice, 4200000);
    expect(item.days, 4);
    expect(item.nights, 3);
  });

  test('Booking.fromJson computes canPay, canCancel, hasInvoice matching Backend rules', () {
    Booking makeBooking(String status, String paymentStatus) => Booking.fromJson({
          'id': 'b1',
          'code': 'BK-001',
          'departureId': 'd1',
          'totalGuests': 2,
          'totalAmount': 7000000,
          'status': status,
          'paymentStatus': paymentStatus,
          'passengers': [],
          'payments': [],
        });

    final pending = makeBooking('CHO_THANH_TOAN', 'CHO_THANH_TOAN');
    expect(pending.canPay, isTrue);
    expect(pending.canCancel, isTrue);
    expect(pending.hasInvoice, isFalse);

    final paid = makeBooking('DA_THANH_TOAN', 'THANH_CONG');
    expect(paid.canPay, isFalse);
    expect(paid.canCancel, isTrue);
    expect(paid.hasInvoice, isTrue);

    final expired = makeBooking('HET_HAN', 'CHO_THANH_TOAN');
    expect(expired.canPay, isFalse);
    expect(expired.canCancel, isFalse);
    expect(expired.hasInvoice, isFalse);

    final completed = makeBooking('HOAN_THANH', 'THANH_CONG');
    expect(completed.canPay, isFalse);
    expect(completed.canCancel, isFalse);
    expect(completed.hasInvoice, isTrue);
  });

  test('CancellationPreview.fromJson parses Backend feePercent/feeAmount/tierLabel', () {
    final preview = CancellationPreview.fromJson({
      'canCancel': true,
      'feePercent': 25,
      'refundPercent': 75,
      'feeAmount': 1000000,
      'refundAmount': 3000000,
      'totalAmount': 4000000,
      'tierLabel': 'Hủy trước 3-7 ngày: phí 25%',
    });

    expect(preview.canCancel, isTrue);
    expect(preview.feePercent, 25);
    expect(preview.feeAmount, 1000000);
    expect(preview.refundAmount, 3000000);
    expect(preview.tierLabel, 'Hủy trước 3-7 ngày: phí 25%');

    final blocked = CancellationPreview.fromJson({
      'canCancel': false,
      'reasonIfBlocked': 'Đơn đã quá hạn hủy.',
    });
    expect(blocked.canCancel, isFalse);
    expect(blocked.reasonIfBlocked, 'Đơn đã quá hạn hủy.');
  });

  testWidgets('DpvMobileApp renders 4 customer navigation tabs', (tester) async {
    await tester.pumpWidget(const DpvMobileApp());
    expect(find.text('Khám phá'), findsOneWidget);
    expect(find.text('Yêu thích'), findsOneWidget);
    expect(find.text('Đơn đặt'), findsOneWidget);
    expect(find.text('Hồ sơ'), findsOneWidget);
  });
}
