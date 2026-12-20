import '../../../core/utils/formatters.dart';

class CustomerProfile {
  const CustomerProfile({
    required this.id,
    required this.accountId,
    required this.customerCode,
    required this.fullName,
    this.dateOfBirthUtc,
    this.gender,
    this.phone,
    this.address,
    this.nationality,
  });

  final String id;
  final String accountId;
  final String customerCode;
  final String fullName;
  final DateTime? dateOfBirthUtc;
  final String? gender;
  final String? phone;
  final String? address;
  final String? nationality;

  factory CustomerProfile.fromJson(Map<String, dynamic> json) {
    return CustomerProfile(
      id: (json['id'] ?? '').toString(),
      accountId: (json['accountId'] ?? '').toString(),
      customerCode: (json['customerCode'] ?? '').toString(),
      fullName: (json['fullName'] ?? '').toString(),
      dateOfBirthUtc: tryParseDate(json['dateOfBirthUtc']),
      gender: json['gender']?.toString(),
      phone: json['phone']?.toString(),
      address: json['address']?.toString(),
      nationality: json['nationality']?.toString(),
    );
  }
}
