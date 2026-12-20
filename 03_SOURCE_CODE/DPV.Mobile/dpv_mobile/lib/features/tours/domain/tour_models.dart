import '../../../core/config/app_config.dart';
import '../../../core/utils/formatters.dart';

class PublicTourDestination {
  const PublicTourDestination({
    required this.placeId,
    required this.placeName,
    this.provinceName,
    required this.order,
  });

  final String placeId;
  final String placeName;
  final String? provinceName;
  final int order;

  factory PublicTourDestination.fromJson(Map<String, dynamic> json) {
    return PublicTourDestination(
      placeId: (json['placeId'] ?? '').toString(),
      placeName: (json['placeName'] ?? '').toString(),
      provinceName: json['provinceName']?.toString(),
      order: (json['order'] as num?)?.toInt() ?? 0,
    );
  }
}

class PublicTour {
  const PublicTour({
    required this.id,
    required this.code,
    required this.name,
    this.shortDescription,
    this.description,
    required this.days,
    required this.nights,
    required this.adultPrice,
    this.childPrice,
    this.infantPrice,
    this.tourTypeName,
    required this.status,
    required this.openDepartureCount,
    required this.destinations,
    this.coverImageUrl,
  });

  final String id;
  final String code;
  final String name;
  final String? shortDescription;
  final String? description;
  final int days;
  final int nights;
  final double adultPrice;
  final double? childPrice;
  final double? infantPrice;
  final String? tourTypeName;
  final String status;
  final int openDepartureCount;
  final List<PublicTourDestination> destinations;
  final String? coverImageUrl;

  String? get resolvedCoverUrl => AppConfig.resolveMediaUrl(coverImageUrl);

  factory PublicTour.fromJson(Map<String, dynamic> json) {
    final rawDestinations = json['destinations'];
    return PublicTour(
      id: (json['id'] ?? '').toString(),
      code: (json['code'] ?? '').toString(),
      name: (json['name'] ?? '').toString(),
      shortDescription: json['shortDescription']?.toString(),
      description: json['description']?.toString(),
      days: (json['days'] as num?)?.toInt() ?? 1,
      nights: (json['nights'] as num?)?.toInt() ?? 0,
      adultPrice: (json['adultPrice'] as num?)?.toDouble() ?? 0,
      childPrice: (json['childPrice'] as num?)?.toDouble(),
      infantPrice: (json['infantPrice'] as num?)?.toDouble(),
      tourTypeName: json['tourTypeName']?.toString(),
      status: (json['status'] ?? '').toString(),
      openDepartureCount: (json['openDepartureCount'] as num?)?.toInt() ?? 0,
      destinations: rawDestinations is List
          ? rawDestinations
              .whereType<Map<String, dynamic>>()
              .map(PublicTourDestination.fromJson)
              .toList()
          : const [],
      coverImageUrl: json['coverImageUrl']?.toString(),
    );
  }
}

class PagedTours {
  const PagedTours({
    required this.items,
    required this.page,
    required this.pageSize,
    required this.totalCount,
  });

  final List<PublicTour> items;
  final int page;
  final int pageSize;
  final int totalCount;

  factory PagedTours.fromJson(Map<String, dynamic> json) {
    final rawItems = json['items'];
    return PagedTours(
      items: rawItems is List
          ? rawItems.whereType<Map<String, dynamic>>().map(PublicTour.fromJson).toList()
          : const [],
      page: (json['page'] as num?)?.toInt() ?? 1,
      pageSize: (json['pageSize'] as num?)?.toInt() ?? 12,
      totalCount: (json['totalCount'] as num?)?.toInt() ?? 0,
    );
  }
}

class PublicDeparture {
  const PublicDeparture({
    required this.id,
    required this.tourId,
    required this.code,
    required this.startDateUtc,
    required this.endDateUtc,
    required this.maxSeats,
    required this.bookedSeats,
    required this.remainingSeats,
    required this.adultPrice,
    this.childPrice,
    this.infantPrice,
    required this.status,
  });

  final String id;
  final String tourId;
  final String code;
  final DateTime? startDateUtc;
  final DateTime? endDateUtc;
  final int maxSeats;
  final int bookedSeats;
  final int remainingSeats;
  final double adultPrice;
  final double? childPrice;
  final double? infantPrice;
  final String status;

  bool get canBook => status == 'OPEN' && remainingSeats > 0;

  factory PublicDeparture.fromJson(Map<String, dynamic> json) {
    return PublicDeparture(
      id: (json['id'] ?? '').toString(),
      tourId: (json['tourId'] ?? '').toString(),
      code: (json['code'] ?? '').toString(),
      startDateUtc: tryParseDate(json['startDateUtc']),
      endDateUtc: tryParseDate(json['endDateUtc']),
      maxSeats: (json['maxSeats'] as num?)?.toInt() ?? 0,
      bookedSeats: (json['bookedSeats'] as num?)?.toInt() ?? 0,
      remainingSeats: (json['remainingSeats'] as num?)?.toInt() ?? 0,
      adultPrice: (json['adultPrice'] as num?)?.toDouble() ?? 0,
      childPrice: (json['childPrice'] as num?)?.toDouble(),
      infantPrice: (json['infantPrice'] as num?)?.toDouble(),
      status: (json['status'] ?? '').toString(),
    );
  }
}

class WishlistItem {
  const WishlistItem({
    required this.tourId,
    required this.tourCode,
    required this.tourName,
    required this.adultPrice,
    this.coverImageUrl,
    this.savedAtUtc,
  });

  final String tourId;
  final String tourCode;
  final String tourName;
  final double adultPrice;
  final String? coverImageUrl;
  final DateTime? savedAtUtc;

  String? get resolvedCoverUrl => AppConfig.resolveMediaUrl(coverImageUrl);

  factory WishlistItem.fromJson(Map<String, dynamic> json) {
    return WishlistItem(
      tourId: (json['tourId'] ?? json['id'] ?? '').toString(),
      tourCode: (json['tourCode'] ?? json['code'] ?? '').toString(),
      tourName: (json['tourName'] ?? json['name'] ?? '').toString(),
      adultPrice: (json['adultPrice'] as num?)?.toDouble() ?? 0,
      coverImageUrl: (json['coverImageUrl'] ?? json['imageUrl'])?.toString(),
      savedAtUtc: tryParseDate(json['savedAtUtc'] ?? json['createdAtUtc']),
    );
  }
}
