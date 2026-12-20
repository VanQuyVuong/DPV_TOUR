import '../../../core/utils/formatters.dart';

class BookingPassenger {
  const BookingPassenger({
    required this.fullName,
    required this.passengerType,
    this.phone,
    this.email,
    required this.isContactPerson,
  });

  final String fullName;
  final String passengerType;
  final String? phone;
  final String? email;
  final bool isContactPerson;

  Map<String, dynamic> toCreateJson() => {
        'fullName': fullName.trim(),
        'passengerType': passengerType,
        'isContactPerson': isContactPerson,
        if (phone != null && phone!.trim().isNotEmpty) 'phone': phone!.trim(),
        if (email != null && email!.trim().isNotEmpty) 'email': email!.trim(),
      };

  factory BookingPassenger.fromJson(Map<String, dynamic> json) {
    return BookingPassenger(
      fullName: (json['fullName'] ?? '').toString(),
      passengerType: (json['passengerType'] ?? 'NGUOI_LON').toString(),
      phone: json['phone']?.toString(),
      email: json['email']?.toString(),
      isContactPerson: json['isContactPerson'] == true,
    );
  }
}

class PaymentTransaction {
  const PaymentTransaction({
    required this.id,
    required this.transactionCode,
    required this.amount,
    required this.paymentMethod,
    required this.status,
    this.paidAtUtc,
  });

  final String id;
  final String transactionCode;
  final double amount;
  final String paymentMethod;
  final String status;
  final DateTime? paidAtUtc;

  factory PaymentTransaction.fromJson(Map<String, dynamic> json) {
    return PaymentTransaction(
      id: (json['id'] ?? '').toString(),
      transactionCode: (json['transactionCode'] ?? '').toString(),
      amount: (json['amount'] as num?)?.toDouble() ?? 0,
      paymentMethod: (json['paymentMethod'] ?? '').toString(),
      status: (json['status'] ?? '').toString(),
      paidAtUtc: tryParseDate(json['paidAtUtc']),
    );
  }
}

class Booking {
  const Booking({
    required this.id,
    required this.code,
    required this.departureId,
    required this.bookedAtUtc,
    required this.totalGuests,
    required this.totalAmount,
    required this.status,
    required this.paymentStatus,
    this.note,
    required this.passengers,
    required this.payments,
  });

  final String id;
  final String code;
  final String departureId;
  final DateTime? bookedAtUtc;
  final int totalGuests;
  final double totalAmount;
  final String status;
  final String paymentStatus;
  final String? note;
  final List<BookingPassenger> passengers;
  final List<PaymentTransaction> payments;

  bool get canPay => paymentStatus != 'DA_THANH_TOAN' && status != 'DA_HUY';
  bool get canCancel => status != 'DA_HUY' && status != 'HOAN_THANH';

  factory Booking.fromJson(Map<String, dynamic> json) {
    final rawPassengers = json['passengers'];
    final rawPayments = json['payments'];
    return Booking(
      id: (json['id'] ?? '').toString(),
      code: (json['code'] ?? '').toString(),
      departureId: (json['departureId'] ?? '').toString(),
      bookedAtUtc: tryParseDate(json['bookedAtUtc']),
      totalGuests: (json['totalGuests'] as num?)?.toInt() ?? 0,
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0,
      status: (json['status'] ?? '').toString(),
      paymentStatus: (json['paymentStatus'] ?? '').toString(),
      note: json['note']?.toString(),
      passengers: rawPassengers is List
          ? rawPassengers
              .whereType<Map<String, dynamic>>()
              .map(BookingPassenger.fromJson)
              .toList()
          : const [],
      payments: rawPayments is List
          ? rawPayments
              .whereType<Map<String, dynamic>>()
              .map(PaymentTransaction.fromJson)
              .toList()
          : const [],
    );
  }
}

class BookingInvoice {
  const BookingInvoice({
    required this.bookingCode,
    required this.tourName,
    required this.departureCode,
    required this.totalAmount,
    required this.paymentStatus,
    this.transactionCode,
    this.paidAtUtc,
  });

  final String bookingCode;
  final String tourName;
  final String departureCode;
  final double totalAmount;
  final String paymentStatus;
  final String? transactionCode;
  final DateTime? paidAtUtc;

  factory BookingInvoice.fromJson(Map<String, dynamic> json) {
    return BookingInvoice(
      bookingCode: (json['bookingCode'] ?? '').toString(),
      tourName: (json['tourName'] ?? '').toString(),
      departureCode: (json['departureCode'] ?? '').toString(),
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0,
      paymentStatus: (json['paymentStatus'] ?? '').toString(),
      transactionCode: json['transactionCode']?.toString(),
      paidAtUtc: tryParseDate(json['paidAtUtc']),
    );
  }
}

class CancellationPreview {
  const CancellationPreview({
    required this.canCancel,
    required this.penaltyPercent,
    required this.penaltyAmount,
    required this.refundAmount,
    this.reason,
  });

  final bool canCancel;
  final double penaltyPercent;
  final double penaltyAmount;
  final double refundAmount;
  final String? reason;

  factory CancellationPreview.fromJson(Map<String, dynamic> json) {
    return CancellationPreview(
      canCancel: json['canCancel'] != false,
      penaltyPercent: (json['penaltyPercent'] as num?)?.toDouble() ?? 0,
      penaltyAmount: (json['penaltyAmount'] as num?)?.toDouble() ?? 0,
      refundAmount: (json['refundAmount'] as num?)?.toDouble() ?? 0,
      reason: (json['policyDescription'] ?? json['reason'])?.toString(),
    );
  }
}
