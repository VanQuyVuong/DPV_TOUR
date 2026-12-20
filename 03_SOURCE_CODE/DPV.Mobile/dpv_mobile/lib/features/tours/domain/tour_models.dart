import '../../../core/config/app_config.dart';
import '../../../core/utils/formatters.dart';

class TourImage {
  const TourImage({
    required this.url,
    this.title,
    this.caption,
    required this.placement,
    required this.order,
  });

  final String url;
  final String? title;
  final String? caption;
  final String placement;
  final int order;

  String? get resolvedUrl => AppConfig.resolveMediaUrl(url);

  factory TourImage.fromJson(Map<String, dynamic> json) {
    return TourImage(
      url: (json['url'] ?? '').toString(),
      title: json['title']?.toString(),
      caption: json['caption']?.toString(),
      placement: (json['placement'] ?? '').toString(),
      order: (json['order'] as num?)?.toInt() ?? 0,
    );
  }
}

class PublicTourDestination {
  const PublicTourDestination({
    required this.placeId,
    required this.placeName,
    this.provinceName,
    required this.order,
    this.note,
  });

  final String placeId;
  final String placeName;
  final String? provinceName;
  final int order;
  final String? note;

  factory PublicTourDestination.fromJson(Map<String, dynamic> json) {
    return PublicTourDestination(
      placeId: (json['placeId'] ?? '').toString(),
      placeName: (json['placeName'] ?? '').toString(),
      provinceName: json['provinceName']?.toString(),
      order: (json['order'] as num?)?.toInt() ?? 0,
      note: json['note']?.toString(),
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
    this.minGuests = 1,
    this.maxGuests,
    this.tourTypeName,
    required this.status,
    required this.openDepartureCount,
    required this.destinations,
    this.coverImageUrl,
    this.images = const [],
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
  final int minGuests;
  final int? maxGuests;
  final String? tourTypeName;
  final String status;
  final int openDepartureCount;
  final List<PublicTourDestination> destinations;
  final String? coverImageUrl;
  final List<TourImage> images;

  String? get resolvedCoverUrl => AppConfig.resolveMediaUrl(coverImageUrl);

  factory PublicTour.fromJson(Map<String, dynamic> json) {
    final rawDestinations = json['destinations'];
    final rawImages = json['images'];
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
      minGuests: (json['minGuests'] as num?)?.toInt() ?? 1,
      maxGuests: (json['maxGuests'] as num?)?.toInt(),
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
      images: rawImages is List
          ? rawImages
              .whereType<Map<String, dynamic>>()
              .map(TourImage.fromJson)
              .toList()
          : const [],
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

  bool get hasMore => page * pageSize < totalCount;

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

  bool get canBook => status.toUpperCase() == 'MO_DANG_KY' && remainingSeats > 0;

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

class PublicDepartureItinerary {
  const PublicDepartureItinerary({
    required this.id,
    required this.dayNumber,
    required this.title,
    this.content,
    this.placeName,
    this.startTime,
    this.endTime,
    required this.order,
  });

  final String id;
  final int dayNumber;
  final String title;
  final String? content;
  final String? placeName;
  final String? startTime;
  final String? endTime;
  final int order;

  factory PublicDepartureItinerary.fromJson(Map<String, dynamic> json) {
    return PublicDepartureItinerary(
      id: (json['id'] ?? '').toString(),
      dayNumber: (json['dayNumber'] as num?)?.toInt() ?? 1,
      title: (json['title'] ?? '').toString(),
      content: json['content']?.toString(),
      placeName: json['placeName']?.toString(),
      startTime: json['startTime']?.toString(),
      endTime: json['endTime']?.toString(),
      order: (json['order'] as num?)?.toInt() ?? 0,
    );
  }
}

class PublicDepartureDetail {
  const PublicDepartureDetail({
    required this.departureId,
    required this.departureCode,
    required this.itinerary,
    required this.images,
  });

  final String departureId;
  final String departureCode;
  final List<PublicDepartureItinerary> itinerary;
  final List<TourImage> images;

  factory PublicDepartureDetail.fromJson(Map<String, dynamic> json) {
    final rawItinerary = json['itinerary'];
    final rawImages = json['images'];
    return PublicDepartureDetail(
      departureId: (json['departureId'] ?? '').toString(),
      departureCode: (json['departureCode'] ?? '').toString(),
      itinerary: rawItinerary is List
          ? rawItinerary
              .whereType<Map<String, dynamic>>()
              .map(PublicDepartureItinerary.fromJson)
              .toList()
          : const [],
      images: rawImages is List
          ? rawImages
              .whereType<Map<String, dynamic>>()
              .map(TourImage.fromJson)
              .toList()
          : const [],
    );
  }
}

class WishlistItem {
  const WishlistItem({
    required this.id,
    required this.tourId,
    required this.tourCode,
    required this.tourName,
    required this.adultPrice,
    required this.days,
    required this.nights,
    required this.openDepartureCount,
    this.tourTypeName,
    this.coverImageUrl,
    this.savedAtUtc,
  });

  final String id;
  final String tourId;
  final String tourCode;
  final String tourName;
  final double adultPrice;
  final int days;
  final int nights;
  final int openDepartureCount;
  final String? tourTypeName;
  final String? coverImageUrl;
  final DateTime? savedAtUtc;

  String? get resolvedCoverUrl => AppConfig.resolveMediaUrl(coverImageUrl);

  factory WishlistItem.fromJson(Map<String, dynamic> json) {
    final tour = json['tour'] is Map<String, dynamic>
        ? json['tour'] as Map<String, dynamic>
        : null;
    return WishlistItem(
      id: (json['id'] ?? '').toString(),
      tourId: (json['tourId'] ?? tour?['id'] ?? json['id'] ?? '').toString(),
      tourCode: (tour?['code'] ?? json['tourCode'] ?? json['code'] ?? '').toString(),
      tourName: (tour?['name'] ?? json['tourName'] ?? json['name'] ?? '').toString(),
      adultPrice: ((tour?['adultPrice'] ?? json['adultPrice']) as num?)?.toDouble() ?? 0,
      days: ((tour?['days'] ?? json['days']) as num?)?.toInt() ?? 1,
      nights: ((tour?['nights'] ?? json['nights']) as num?)?.toInt() ?? 0,
      openDepartureCount:
          ((tour?['openDepartureCount'] ?? json['openDepartureCount']) as num?)?.toInt() ?? 0,
      tourTypeName: (tour?['tourTypeName'] ?? json['tourTypeName'])?.toString(),
      coverImageUrl: (tour?['coverImageUrl'] ?? json['coverImageUrl'] ?? json['imageUrl'])?.toString(),
      savedAtUtc: tryParseDate(json['createdAtUtc'] ?? json['savedAtUtc']),
    );
  }
}
