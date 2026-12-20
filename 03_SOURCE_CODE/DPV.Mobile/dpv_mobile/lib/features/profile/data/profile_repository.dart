import '../../../core/network/api_client.dart';
import '../domain/profile_models.dart';

class ProfileRepository {
  ProfileRepository(this._api);

  final ApiClient _api;

  Future<CustomerProfile> getMyProfile() async {
    final json = await _api.get('/api/v1/customer/profile');
    return CustomerProfile.fromJson(json as Map<String, dynamic>);
  }

  Future<CustomerProfile> updateMyProfile({
    required String fullName,
    DateTime? dateOfBirthUtc,
    String? phone,
    String? address,
    String? nationality,
    String? gender,
  }) async {
    String? clean(String? v) => (v == null || v.trim().isEmpty) ? null : v.trim();
    final json = await _api.put(
      '/api/v1/customer/profile',
      body: {
        'fullName': fullName.trim(),
        'dateOfBirthUtc': dateOfBirthUtc?.toUtc().toIso8601String(),
        'phone': clean(phone),
        'address': clean(address),
        'nationality': clean(nationality),
        'gender': clean(gender),
      },
    );
    return CustomerProfile.fromJson(json as Map<String, dynamic>);
  }
}
