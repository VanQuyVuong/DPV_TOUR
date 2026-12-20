import '../../../core/network/api_client.dart';
import '../domain/tour_models.dart';

class ToursRepository {
  ToursRepository(this._api);

  final ApiClient _api;

  Future<PagedTours> getPublicTours({
    String? search,
    double? minPrice,
    double? maxPrice,
    int page = 1,
    int pageSize = 20,
  }) async {
    final json = await _api.get(
      '/api/v1/tours',
      query: {
        'search': search,
        if (minPrice != null) 'minPrice': minPrice.round().toString(),
        if (maxPrice != null) 'maxPrice': maxPrice.round().toString(),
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

  Future<PublicDepartureDetail> getPublicDepartureDetail(String departureId) async {
    final json = await _api.get('/api/v1/departures/public/$departureId');
    return PublicDepartureDetail.fromJson(json as Map<String, dynamic>);
  }

  Future<List<WishlistItem>> getMyWishlist() async {
    final json = await _api.get('/api/v1/customer/wishlist');
    if (json is! List) return const [];
    return json
        .whereType<Map<String, dynamic>>()
        .map(WishlistItem.fromJson)
        .toList();
  }

  Future<WishlistItem> addToWishlist(String tourId) async {
    final json = await _api.post('/api/v1/customer/wishlist/$tourId');
    return WishlistItem.fromJson(json as Map<String, dynamic>);
  }

  Future<void> removeFromWishlist(String tourId) async {
    await _api.delete('/api/v1/customer/wishlist/$tourId');
  }
}
