import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';

import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/tours_repository.dart';
import '../domain/tour_models.dart';

enum _PriceFilter { all, under3m, from3mTo7m, over7m }

class ToursScreen extends StatefulWidget {
  const ToursScreen({
    super.key,
    required this.toursRepository,
    required this.wishlistIds,
    required this.onToggleWishlist,
    required this.onSelectTour,
  });

  final ToursRepository toursRepository;
  final ValueListenable<Set<String>> wishlistIds;
  final Future<void> Function(String tourId) onToggleWishlist;
  final void Function(PublicTour tour) onSelectTour;

  @override
  State<ToursScreen> createState() => _ToursScreenState();
}

class _ToursScreenState extends State<ToursScreen> {
  final _searchController = TextEditingController();
  List<PublicTour> _tours = const [];
  bool _loading = true;
  bool _loadingMore = false;
  int _page = 1;
  bool _hasMore = false;
  int _totalCount = 0;
  _PriceFilter _priceFilter = _PriceFilter.all;
  String? _error;

  @override
  void initState() {
    super.initState();
    _loadTours();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  (double?, double?) get _priceBounds {
    switch (_priceFilter) {
      case _PriceFilter.all:
        return (null, null);
      case _PriceFilter.under3m:
        return (null, 3000000);
      case _PriceFilter.from3mTo7m:
        return (3000000, 7000000);
      case _PriceFilter.over7m:
        return (7000000, null);
    }
  }

  Future<void> _loadTours({bool loadMore = false}) async {
    if (loadMore) {
      if (_loadingMore || !_hasMore) return;
      setState(() => _loadingMore = true);
    } else {
      setState(() {
        _loading = true;
        _error = null;
        _page = 1;
      });
    }

    try {
      final (minPrice, maxPrice) = _priceBounds;
      final nextPage = loadMore ? _page + 1 : 1;
      final result = await widget.toursRepository.getPublicTours(
        search: _searchController.text,
        minPrice: minPrice,
        maxPrice: maxPrice,
        page: nextPage,
      );
      if (!mounted) return;
      setState(() {
        _tours = loadMore ? [..._tours, ...result.items] : result.items;
        _page = result.page;
        _hasMore = result.hasMore;
        _totalCount = result.totalCount;
      });
    } catch (e) {
      if (mounted) {
        setState(() => _error = e.toString());
      }
    } finally {
      if (mounted) {
        setState(() {
          _loading = false;
          _loadingMore = false;
        });
      }
    }
  }

  void _selectPriceFilter(_PriceFilter filter) {
    if (_priceFilter == filter) return;
    setState(() => _priceFilter = filter);
    _loadTours();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF8FAFC),
      body: RefreshIndicator(
        onRefresh: () => _loadTours(),
        child: CustomScrollView(
          slivers: [
            SliverAppBar(
              expandedHeight: 164,
              pinned: true,
              elevation: 0,
              backgroundColor: const Color(0xFF1D4ED8),
              foregroundColor: Colors.white,
              flexibleSpace: FlexibleSpaceBar(
                titlePadding: const EdgeInsets.only(left: 16, bottom: 14),
                title: const Text(
                  'Khám phá Tour',
                  style: TextStyle(
                    fontWeight: FontWeight.w700,
                    fontSize: 18,
                    color: Colors.white,
                  ),
                ),
                background: Container(
                  decoration: const BoxDecoration(
                    gradient: LinearGradient(
                      begin: Alignment.topLeft,
                      end: Alignment.bottomRight,
                      colors: [
                        Color(0xFF0284C7),
                        Color(0xFF2563EB),
                        Color(0xFF059669),
                      ],
                    ),
                  ),
                  padding: const EdgeInsets.fromLTRB(16, 48, 16, 44),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    mainAxisAlignment: MainAxisAlignment.end,
                    children: [
                      Container(
                        padding: const EdgeInsets.symmetric(
                          horizontal: 10,
                          vertical: 4,
                        ),
                        decoration: BoxDecoration(
                          color: Colors.white.withAlpha(42),
                          borderRadius: BorderRadius.circular(999),
                        ),
                        child: Text(
                          _totalCount > 0
                              ? 'DPV TOUR DU LỊCH • $_totalCount TOUR ĐANG MỞ'
                              : 'DPV TOUR DU LỊCH • HÀNH TRÌNH AN TÂM',
                          style: const TextStyle(
                            color: Colors.white,
                            fontSize: 10,
                            fontWeight: FontWeight.w700,
                            letterSpacing: 0.4,
                          ),
                        ),
                      ),
                      const SizedBox(height: 6),
                      Text(
                        'Chọn ngày khởi hành phù hợp, đặt tour chỉ trong vài chạm',
                        style: TextStyle(
                          color: Colors.white.withAlpha(235),
                          fontSize: 12.5,
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
            SliverPersistentHeader(
              pinned: true,
              delegate: _StickySearchBarDelegate(
                controller: _searchController,
                onSubmit: () => _loadTours(),
                onClear: () {
                  _searchController.clear();
                  _loadTours();
                },
              ),
            ),
            SliverToBoxAdapter(
              child: SingleChildScrollView(
                scrollDirection: Axis.horizontal,
                padding: const EdgeInsets.fromLTRB(16, 4, 16, 8),
                child: Row(
                  children: [
                    _FilterPill(
                      label: 'Tất cả giá',
                      selected: _priceFilter == _PriceFilter.all,
                      onTap: () => _selectPriceFilter(_PriceFilter.all),
                    ),
                    const SizedBox(width: 8),
                    _FilterPill(
                      label: 'Dưới 3 triệu',
                      selected: _priceFilter == _PriceFilter.under3m,
                      onTap: () => _selectPriceFilter(_PriceFilter.under3m),
                    ),
                    const SizedBox(width: 8),
                    _FilterPill(
                      label: '3 – 7 triệu',
                      selected: _priceFilter == _PriceFilter.from3mTo7m,
                      onTap: () => _selectPriceFilter(_PriceFilter.from3mTo7m),
                    ),
                    const SizedBox(width: 8),
                    _FilterPill(
                      label: 'Trên 7 triệu',
                      selected: _priceFilter == _PriceFilter.over7m,
                      onTap: () => _selectPriceFilter(_PriceFilter.over7m),
                    ),
                  ],
                ),
              ),
            ),
            if (_loading)
              SliverPadding(
                padding: const EdgeInsets.fromLTRB(16, 8, 16, 20),
                sliver: SliverList.separated(
                  itemCount: 3,
                  separatorBuilder: (_, _) => const SizedBox(height: 14),
                  itemBuilder: (_, _) => const DpvSkeletonBox(height: 248, borderRadius: 16),
                ),
              )
            else if (_error != null)
              SliverFillRemaining(
                hasScrollBody: false,
                child: DpvEmptyState(
                  icon: Icons.wifi_off_rounded,
                  title: 'Không tải được danh sách tour',
                  subtitle: _error,
                  actionLabel: 'Thử lại',
                  onAction: () => _loadTours(),
                ),
              )
            else if (_tours.isEmpty)
              SliverFillRemaining(
                hasScrollBody: false,
                child: DpvEmptyState(
                  icon: Icons.travel_explore_rounded,
                  title: 'Chưa có tour phù hợp',
                  subtitle: 'Thử thay đổi từ khóa tìm kiếm hoặc bộ lọc giá.',
                  actionLabel: _priceFilter != _PriceFilter.all ||
                          _searchController.text.isNotEmpty
                      ? 'Xóa bộ lọc'
                      : null,
                  onAction: () {
                    _searchController.clear();
                    setState(() => _priceFilter = _PriceFilter.all);
                    _loadTours();
                  },
                ),
              )
            else
              SliverPadding(
                padding: const EdgeInsets.fromLTRB(16, 6, 16, 24),
                sliver: ValueListenableBuilder<Set<String>>(
                  valueListenable: widget.wishlistIds,
                  builder: (context, savedIds, _) {
                    return SliverList.separated(
                      itemCount: _tours.length + (_hasMore ? 1 : 0),
                      separatorBuilder: (_, _) => const SizedBox(height: 14),
                      itemBuilder: (context, index) {
                        if (index == _tours.length) {
                          return OutlinedButton(
                            onPressed: _loadingMore
                                ? null
                                : () => _loadTours(loadMore: true),
                            child: _loadingMore
                                ? const SizedBox(
                                    height: 18,
                                    width: 18,
                                    child: CircularProgressIndicator(strokeWidth: 2),
                                  )
                                : const Text('Xem thêm tour'),
                          );
                        }
                        final tour = _tours[index];
                        return DpvFadeIn(
                          delayMs: (index % 5) * 45,
                          child: _TourCard(
                            tour: tour,
                            isSaved: savedIds.contains(tour.id),
                            onToggleWishlist: () => widget.onToggleWishlist(tour.id),
                            onTap: () => widget.onSelectTour(tour),
                          ),
                        );
                      },
                    );
                  },
                ),
              ),
          ],
        ),
      ),
    );
  }
}

class _FilterPill extends StatelessWidget {
  const _FilterPill({
    required this.label,
    required this.selected,
    required this.onTap,
  });

  final String label;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return ChoiceChip(
      label: Text(label),
      selected: selected,
      onSelected: (_) => onTap(),
      selectedColor: const Color(0xFF2563EB),
      labelStyle: TextStyle(
        color: selected ? Colors.white : const Color(0xFF334155),
        fontWeight: FontWeight.w600,
        fontSize: 12.5,
      ),
      side: BorderSide(
        color: selected ? const Color(0xFF2563EB) : const Color(0xFFCBD5E1),
      ),
      backgroundColor: Colors.white,
      showCheckmark: false,
    );
  }
}

class _StickySearchBarDelegate extends SliverPersistentHeaderDelegate {
  _StickySearchBarDelegate({
    required this.controller,
    required this.onSubmit,
    required this.onClear,
  });

  final TextEditingController controller;
  final VoidCallback onSubmit;
  final VoidCallback onClear;

  @override
  double get minExtent => 66;

  @override
  double get maxExtent => 66;

  @override
  Widget build(
    BuildContext context,
    double shrinkOffset,
    bool overlapsContent,
  ) {
    return Container(
      color: const Color(0xFFF8FAFC),
      padding: const EdgeInsets.fromLTRB(16, 10, 16, 8),
      child: Material(
        elevation: overlapsContent ? 3 : 0.5,
        borderRadius: BorderRadius.circular(14),
        color: Colors.white,
        child: ValueListenableBuilder<TextEditingValue>(
          valueListenable: controller,
          builder: (_, value, _) {
            return TextField(
              controller: controller,
              textInputAction: TextInputAction.search,
              onSubmitted: (_) => onSubmit(),
              decoration: InputDecoration(
                hintText: 'Tìm điểm đến, tên tour...',
                prefixIcon: const Icon(Icons.search, size: 20),
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(14),
                  borderSide: BorderSide(color: Colors.grey.shade300),
                ),
                enabledBorder: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(14),
                  borderSide: BorderSide(color: Colors.grey.shade300),
                ),
                contentPadding: const EdgeInsets.symmetric(vertical: 10),
                suffixIcon: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    if (value.text.isNotEmpty)
                      IconButton(
                        icon: const Icon(Icons.close, size: 18),
                        onPressed: onClear,
                      ),
                    IconButton(
                      icon: const Icon(Icons.arrow_forward, size: 20),
                      onPressed: onSubmit,
                    ),
                  ],
                ),
              ),
            );
          },
        ),
      ),
    );
  }

  @override
  bool shouldRebuild(covariant _StickySearchBarDelegate oldDelegate) => false;
}

class _TourCard extends StatelessWidget {
  const _TourCard({
    required this.tour,
    required this.isSaved,
    required this.onToggleWishlist,
    required this.onTap,
  });

  final PublicTour tour;
  final bool isSaved;
  final VoidCallback onToggleWishlist;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final cover = tour.resolvedCoverUrl;
    return Card(
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: onTap,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Stack(
              children: [
                Hero(
                  tag: 'tour-cover-${tour.id}',
                  child: AspectRatio(
                    aspectRatio: 16 / 9,
                    child: cover != null
                        ? Image.network(
                            cover,
                            fit: BoxFit.cover,
                            errorBuilder: (_, _, _) => _PlaceholderCover(tour: tour),
                          )
                        : _PlaceholderCover(tour: tour),
                  ),
                ),
                Positioned(
                  top: 10,
                  left: 10,
                  child: Container(
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                    decoration: BoxDecoration(
                      color: Colors.black.withAlpha(140),
                      borderRadius: BorderRadius.circular(999),
                    ),
                    child: Text(
                      '${tour.days}N${tour.nights}Đ • ${tour.code}',
                      style: const TextStyle(
                        color: Colors.white,
                        fontSize: 11,
                        fontWeight: FontWeight.w700,
                      ),
                    ),
                  ),
                ),
                Positioned(
                  top: 8,
                  right: 8,
                  child: Material(
                    color: Colors.white.withAlpha(235),
                    shape: const CircleBorder(),
                    elevation: 1,
                    child: InkWell(
                      customBorder: const CircleBorder(),
                      onTap: onToggleWishlist,
                      child: Padding(
                        padding: const EdgeInsets.all(8),
                        child: AnimatedScale(
                          scale: isSaved ? 1.12 : 1.0,
                          duration: const Duration(milliseconds: 180),
                          child: Icon(
                            isSaved ? Icons.favorite : Icons.favorite_border,
                            size: 20,
                            color: isSaved
                                ? const Color(0xFFE11D48)
                                : const Color(0xFF475569),
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
              ],
            ),
            Padding(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      if (tour.tourTypeName != null && tour.tourTypeName!.isNotEmpty)
                        DpvStatusBadge(
                          label: tour.tourTypeName!,
                          color: const Color(0xFF0284C7),
                        ),
                      const Spacer(),
                      DpvStatusBadge(
                        label: '${tour.openDepartureCount} lịch mở',
                        color: tour.openDepartureCount > 0
                            ? const Color(0xFF059669)
                            : const Color(0xFF64748B),
                        icon: Icons.event_available,
                      ),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Text(
                    tour.name,
                    style: theme.textTheme.titleMedium?.copyWith(
                      fontWeight: FontWeight.w700,
                      color: const Color(0xFF0F172A),
                    ),
                  ),
                  if (tour.shortDescription != null &&
                      tour.shortDescription!.isNotEmpty) ...[
                    const SizedBox(height: 4),
                    Text(
                      tour.shortDescription!,
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                      style: theme.textTheme.bodySmall?.copyWith(
                        color: const Color(0xFF475569),
                        height: 1.35,
                      ),
                    ),
                  ],
                  const SizedBox(height: 10),
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Giá từ',
                            style: theme.textTheme.labelSmall?.copyWith(
                              color: const Color(0xFF64748B),
                            ),
                          ),
                          Text(
                            '${formatVnd(tour.adultPrice)} / khách',
                            style: theme.textTheme.titleMedium?.copyWith(
                              color: theme.colorScheme.primary,
                              fontWeight: FontWeight.w800,
                            ),
                          ),
                        ],
                      ),
                      const Spacer(),
                      const Icon(
                        Icons.arrow_forward_ios_rounded,
                        size: 16,
                        color: Color(0xFF94A3B8),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}

class _PlaceholderCover extends StatelessWidget {
  const _PlaceholderCover({required this.tour});

  final PublicTour tour;

  @override
  Widget build(BuildContext context) {
    return Container(
      decoration: const BoxDecoration(
        gradient: LinearGradient(
          begin: Alignment.topLeft,
          end: Alignment.bottomRight,
          colors: [Color(0xFFDBEAFE), Color(0xFFD1FAE5)],
        ),
      ),
      child: const Center(
        child: Icon(Icons.landscape_rounded, size: 48, color: Color(0xFF0284C7)),
      ),
    );
  }
}
