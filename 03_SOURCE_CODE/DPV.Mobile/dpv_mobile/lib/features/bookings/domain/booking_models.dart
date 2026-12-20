import '../../../core/utils/formatters.dart';

class BookingPassenger {
  const BookingPassenger({
    required this.fullName,
    required this.passengerType,
    this.dateOfBirthUtc,
    this.gender,
    this.nationality,
    this.documentNumber,
    this.phone,
    this.email,
    this.note,
    required this.isContactPerson,
  });

  final String fullName;
  final String passengerType;
  final DateTime? dateOfBirthUtc;
  final String? gender;
  final String? nationality;
  final String? documentNumber;
  final String? phone;
  final String? email;
  final String? note;
  final bool isContactPerson;

  Map<String, dynamic> toCreateJson() => {
        'fullName': fullName.trim(),
        'passengerType': passengerType,
        'isContactPerson': isContactPerson,
        if (dateOfBirthUtc != null) 'dateOfBirthUtc': dateOfBirthUtc!.toUtc().toIso8601String(),
        if (gender != null && gender!.trim().isNotEmpty) 'gender': gender!.trim(),
        if (nationality != null && nationality!.trim().isNotEmpty) 'nationality': nationality!.trim(),
        if (documentNumber != null && documentNumber!.trim().isNotEmpty)
          'documentNumber': documentNumber!.trim(),
        if (phone != null && phone!.trim().isNotEmpty) 'phone': phone!.trim(),
        if (email != null && email!.trim().isNotEmpty) 'email': email!.trim(),
        if (note != null && note!.trim().isNotEmpty) 'note': note!.trim(),
      };

  factory BookingPassenger.fromJson(Map<String, dynamic> json) {
    return BookingPassenger(
      fullName: (json['fullName'] ?? '').toString(),
      passengerType: (json['passengerType'] ?? 'NGUOI_LON').toString(),
      dateOfBirthUtc: tryParseDate(json['dateOfBirthUtc']),
      gender: json['gender']?.toString(),
      nationality: json['nationality']?.toString(),
      documentNumber: json['documentNumber']?.toString(),
      phone: json['phone']?.toString(),
      email: json['email']?.toString(),
      note: json['note']?.toString(),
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
    this.holdExpiresAtUtc,
    this.adultCount = 0,
    this.childCount = 0,
    this.infantCount = 0,
    required this.totalGuests,
    this.adultUnitPrice = 0,
    this.childUnitPrice,
    this.infantUnitPrice,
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
  final DateTime? holdExpiresAtUtc;
  final int adultCount;
  final int childCount;
  final int infantCount;
  final int totalGuests;
  final double adultUnitPrice;
  final double? childUnitPrice;
  final double? infantUnitPrice;
  final double totalAmount;
  final String status;
  final String paymentStatus;
  final String? note;
  final List<BookingPassenger> passengers;
  final List<PaymentTransaction> payments;

  bool get canPay => status.toUpperCase() == 'CHO_THANH_TOAN';

  bool get canCancel {
    final s = status.toUpperCase();
    return s == 'CHO_THANH_TOAN' || s == 'DA_THANH_TOAN';
  }

  bool get hasInvoice {
    final s = status.toUpperCase();
    return s == 'DA_THANH_TOAN' || s == 'DA_XAC_NHAN' || s == 'HOAN_THANH';
  }

  factory Booking.fromJson(Map<String, dynamic> json) {
    final rawPassengers = json['passengers'];
    final rawPayments = json['payments'];
    return Booking(
      id: (json['id'] ?? '').toString(),
      code: (json['code'] ?? '').toString(),
      departureId: (json['departureId'] ?? '').toString(),
      bookedAtUtc: tryParseDate(json['bookedAtUtc']),
      holdExpiresAtUtc: tryParseDate(json['holdExpiresAtUtc']),
      adultCount: (json['adultCount'] as num?)?.toInt() ?? 0,
      childCount: (json['childCount'] as num?)?.toInt() ?? 0,
      infantCount: (json['infantCount'] as num?)?.toInt() ?? 0,
      totalGuests: (json['totalGuests'] as num?)?.toInt() ?? 0,
      adultUnitPrice: (json['adultUnitPrice'] as num?)?.toDouble() ?? 0,
      childUnitPrice: (json['childUnitPrice'] as num?)?.toDouble(),
      infantUnitPrice: (json['infantUnitPrice'] as num?)?.toDouble(),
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
    required this.bookingStatus,
    required this.customerCode,
    required this.customerName,
    this.customerPhone,
    required this.tourCode,
    required this.tourName,
    required this.departureCode,
    this.startDateUtc,
    this.endDateUtc,
    this.adultCount = 0,
    this.childCount = 0,
    this.infantCount = 0,
    this.totalGuests = 0,
    required this.totalAmount,
    required this.paymentStatus,
    this.paymentMethod,
    this.transactionCode,
    this.paidAtUtc,
    this.qrPayload,
    this.passengers = const [],
  });

  final String bookingCode;
  final String bookingStatus;
  final String customerCode;
  final String customerName;
  final String? customerPhone;
  final String tourCode;
  final String tourName;
  final String departureCode;
  final DateTime? startDateUtc;
  final DateTime? endDateUtc;
  final int adultCount;
  final int childCount;
  final int infantCount;
  final int totalGuests;
  final double totalAmount;
  final String paymentStatus;
  final String? paymentMethod;
  final String? transactionCode;
  final DateTime? paidAtUtc;
  final String? qrPayload;
  final List<BookingPassenger> passengers;

  factory BookingInvoice.fromJson(Map<String, dynamic> json) {
    final rawPassengers = json['passengers'];
    return BookingInvoice(
      bookingCode: (json['bookingCode'] ?? '').toString(),
      bookingStatus: (json['bookingStatus'] ?? '').toString(),
      customerCode: (json['customerCode'] ?? '').toString(),
      customerName: (json['customerName'] ?? '').toString(),
      customerPhone: json['customerPhone']?.toString(),
      tourCode: (json['tourCode'] ?? '').toString(),
      tourName: (json['tourName'] ?? '').toString(),
      departureCode: (json['departureCode'] ?? '').toString(),
      startDateUtc: tryParseDate(json['startDateUtc']),
      endDateUtc: tryParseDate(json['endDateUtc']),
      adultCount: (json['adultCount'] as num?)?.toInt() ?? 0,
      childCount: (json['childCount'] as num?)?.toInt() ?? 0,
      infantCount: (json['infantCount'] as num?)?.toInt() ?? 0,
      totalGuests: (json['totalGuests'] as num?)?.toInt() ?? 0,
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0,
      paymentStatus: (json['paymentStatus'] ?? '').toString(),
      paymentMethod: json['paymentMethod']?.toString(),
      transactionCode: json['transactionCode']?.toString(),
      paidAtUtc: tryParseDate(json['paidAtUtc']),
      qrPayload: json['qrPayload']?.toString(),
      passengers: rawPassengers is List
          ? rawPassengers
              .whereType<Map<String, dynamic>>()
              .map(BookingPassenger.fromJson)
              .toList()
          : const [],
    );
  }
}

class CancellationPreview {
  const CancellationPreview({
    required this.canCancel,
    required this.feePercent,
    required this.refundPercent,
    required this.feeAmount,
    required this.refundAmount,
    required this.totalAmount,
    this.hoursBeforeDeparture,
    this.tierLabel,
    this.reasonIfBlocked,
  });

  final bool canCancel;
  final double feePercent;
  final double refundPercent;
  final double feeAmount;
  final double refundAmount;
  final double totalAmount;
  final double? hoursBeforeDeparture;
  final String? tierLabel;
  final String? reasonIfBlocked;

  factory CancellationPreview.fromJson(Map<String, dynamic> json) {
    return CancellationPreview(
      canCancel: json['canCancel'] != false,
      feePercent: ((json['feePercent'] ?? json['penaltyPercent']) as num?)?.toDouble() ?? 0,
      refundPercent: (json['refundPercent'] as num?)?.toDouble() ?? 0,
      feeAmount: ((json['feeAmount'] ?? json['penaltyAmount']) as num?)?.toDouble() ?? 0,
      refundAmount: (json['refundAmount'] as num?)?.toDouble() ?? 0,
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0,
      hoursBeforeDeparture: (json['hoursBeforeDeparture'] as num?)?.toDouble(),
      tierLabel: (json['tierLabel'] ?? json['policyDescription'])?.toString(),
      reasonIfBlocked: (json['reasonIfBlocked'] ?? json['reason'])?.toString(),
    );
  }
}
