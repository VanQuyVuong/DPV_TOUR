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
    String? phone,
    String? address,
    String? nationality,
    String? gender,
  }) async {
    final json = await _api.put(
      '/api/v1/customer/profile',
      body: {
        'fullName': fullName.trim(),
        'phone': phone?.trim(),
        'address': address?.trim(),
        'nationality': nationality?.trim(),
        'gender': gender?.trim(),
      },
    );
    return CustomerProfile.fromJson(json as Map<String, dynamic>);
  }
}
