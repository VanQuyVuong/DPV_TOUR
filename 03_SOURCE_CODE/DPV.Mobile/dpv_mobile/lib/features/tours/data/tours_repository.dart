import '../../../core/network/api_client.dart';
import '../domain/tour_models.dart';

class ToursRepository {
  ToursRepository(this._api);

  final ApiClient _api;

  Future<PagedTours> getPublicTours({
    String? search,
    int page = 1,
    int pageSize = 20,
  }) async {
    final json = await _api.get(
      '/api/v1/tours',
      query: {
        'search': search,
        'page': page.toString(),
        'pageSize': pageSize.toString(),
      },
    );
    return PagedTours.fromJson(json as Map<String, dynamic>);
  }

  Future<PublicTour> getPublicTourDetail(String tourId) async {
    final json = await _api.get('/api/v1/tours/$tourId');
    return PublicTour.fromJson(json as Map<String, dynamic>);
  }

  Future<List<PublicDeparture>> getPublicTourDepartures(String tourId) async {
    final json = await _api.get('/api/v1/tours/$tourId/departures');
    if (json is! List) return const [];
    return json
        .whereType<Map<String, dynamic>>()
        .map(PublicDeparture.fromJson)
        .toList();
  }

  Future<List<WishlistItem>> getMyWishlist() async {
    final json = await _api.get('/api/v1/customer/wishlist');
    if (json is! List) return const [];
    return json
        .whereType<Map<String, dynamic>>()
        .map(WishlistItem.fromJson)
        .toList();
  }

  Future<void> addToWishlist(String tourId) async {
    await _api.post('/api/v1/customer/wishlist/$tourId');
  }

  Future<void> removeFromWishlist(String tourId) async {
    await _api.delete('/api/v1/customer/wishlist/$tourId');
  }
}
