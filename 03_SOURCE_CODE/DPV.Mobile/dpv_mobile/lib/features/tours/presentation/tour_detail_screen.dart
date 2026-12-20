import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/tours_repository.dart';
import '../domain/tour_models.dart';

class TourDetailScreen extends StatefulWidget {
  const TourDetailScreen({
    super.key,
    required this.tourId,
    required this.toursRepository,
    required this.sessionStore,
    required this.wishlistIds,
    required this.onToggleWishlist,
    required this.onBookDeparture,
    required this.onRequireLogin,
  });

  final String tourId;
  final ToursRepository toursRepository;
  final SessionStore sessionStore;
  final ValueListenable<Set<String>> wishlistIds;
  final Future<void> Function(String tourId) onToggleWishlist;
  final void Function(PublicTour tour, PublicDeparture departure) onBookDeparture;
  final VoidCallback onRequireLogin;

  @override
  State<TourDetailScreen> createState() => _TourDetailScreenState();
}

class _TourDetailScreenState extends State<TourDetailScreen> {
  PublicTour? _tour;
  List<PublicDeparture> _departures = const [];
  List<PublicDepartureItinerary> _itinerary = const [];
  bool _loading = true;
  bool _wishlistBusy = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final results = await Future.wait([
        widget.toursRepository.getPublicTourDetail(widget.tourId),
        widget.toursRepository.getPublicTourDepartures(widget.tourId),
      ]);
      final tour = results[0] as PublicTour;
      final departures = results[1] as List<PublicDeparture>;

      List<PublicDepartureItinerary> itinerary = const [];
      if (departures.isNotEmpty) {
        final primaryDep = departures.firstWhere(
          (d) => d.canBook,
          orElse: () => departures.first,
        );
        try {
          final detail =
              await widget.toursRepository.getPublicDepartureDetail(primaryDep.id);
          itinerary = detail.itinerary;
        } catch (_) {
          // Optional enrichment; keep tour detail usable if itinerary endpoint is unavailable.
        }
      }

      if (mounted) {
        setState(() {
          _tour = tour;
          _departures = departures;
          _itinerary = itinerary;
        });
      }
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _handleWishlistTap() async {
    if (_wishlistBusy) return;
    setState(() => _wishlistBusy = true);
    try {
      await widget.onToggleWishlist(widget.tourId);
    } finally {
      if (mounted) setState(() => _wishlistBusy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: Text(_tour?.code ?? 'Chi tiết Tour'),
        actions: [
          ValueListenableBuilder<Set<String>>(
            valueListenable: widget.wishlistIds,
            builder: (_, savedIds, _) {
              final saved = savedIds.contains(widget.tourId);
              return IconButton(
                tooltip: saved ? 'Bỏ yêu thích' : 'Lưu yêu thích',
                onPressed: _wishlistBusy ? null : _handleWishlistTap,
                icon: AnimatedScale(
                  scale: saved ? 1.15 : 1.0,
                  duration: const Duration(milliseconds: 180),
                  child: Icon(
                    saved ? Icons.favorite : Icons.favorite_border,
                    color: saved ? const Color(0xFFE11D48) : null,
                  ),
                ),
              );
            },
          ),
        ],
      ),
      body: _loading
          ? ListView(
              padding: const EdgeInsets.all(16),
              children: const [
                DpvSkeletonBox(height: 210, borderRadius: 16),
                SizedBox(height: 16),
                DpvSkeletonBox(height: 28, width: 240, borderRadius: 8),
                SizedBox(height: 12),
                DpvSkeletonBox(height: 120, borderRadius: 16),
              ],
            )
          : _error != null || _tour == null
              ? DpvEmptyState(
                  icon: Icons.error_outline_rounded,
                  title: 'Không tải được chi tiết tour',
                  subtitle: _error ?? 'Không tìm thấy tour.',
                  actionLabel: 'Thử lại',
                  onAction: _load,
                )
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.all(16),
                    children: [
                      if (_tour!.resolvedCoverUrl != null)
                        Hero(
                          tag: 'tour-cover-${_tour!.id}',
                          child: ClipRRect(
                            borderRadius: BorderRadius.circular(16),
                            child: AspectRatio(
                              aspectRatio: 16 / 9,
                              child: Image.network(
                                _tour!.resolvedCoverUrl!,
                                fit: BoxFit.cover,
                                errorBuilder: (_, _, _) => Container(
                                  color: const Color(0xFFE0F2FE),
                                  child: const Icon(Icons.landscape, size: 48),
                                ),
                              ),
                            ),
                          ),
                        ),
                      if (_tour!.images.length > 1) ...[
                        const SizedBox(height: 10),
                        SizedBox(
                          height: 76,
                          child: ListView.separated(
                            scrollDirection: Axis.horizontal,
                            itemCount: _tour!.images.length,
                            separatorBuilder: (_, _) => const SizedBox(width: 8),
                            itemBuilder: (_, idx) {
                              final imgUrl = _tour!.images[idx].resolvedUrl;
                              if (imgUrl == null) return const SizedBox.shrink();
                              return ClipRRect(
                                borderRadius: BorderRadius.circular(10),
                                child: Image.network(
                                  imgUrl,
                                  width: 112,
                                  height: 76,
                                  fit: BoxFit.cover,
                                  errorBuilder: (_, _, _) => const SizedBox.shrink(),
                                ),
                              );
                            },
                          ),
                        ),
                      ],
                      const SizedBox(height: 14),
                      DpvFadeIn(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Wrap(
                              spacing: 8,
                              runSpacing: 6,
                              children: [
                                DpvStatusBadge(
                                  label: '${_tour!.days} ngày ${_tour!.nights} đêm',
                                  color: const Color(0xFF0284C7),
                                  icon: Icons.schedule,
                                ),
                                if (_tour!.tourTypeName != null &&
                                    _tour!.tourTypeName!.isNotEmpty)
                                  DpvStatusBadge(
                                    label: _tour!.tourTypeName!,
                                    color: const Color(0xFF059669),
                                  ),
                              ],
                            ),
                            const SizedBox(height: 10),
                            Text(
                              _tour!.name,
                              style: theme.textTheme.headlineSmall?.copyWith(
                                fontWeight: FontWeight.w800,
                                color: const Color(0xFF0F172A),
                              ),
                            ),
                            const SizedBox(height: 8),
                            Card(
                              child: Padding(
                                padding: const EdgeInsets.all(14),
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    Text(
                                      'Bảng giá tham khảo',
                                      style: theme.textTheme.labelLarge?.copyWith(
                                        fontWeight: FontWeight.w700,
                                      ),
                                    ),
                                    const SizedBox(height: 6),
                                    _PriceRow('Người lớn', _tour!.adultPrice, highlight: true),
                                    if (_tour!.childPrice != null)
                                      _PriceRow('Trẻ em', _tour!.childPrice!),
                                    if (_tour!.infantPrice != null)
                                      _PriceRow('Em bé', _tour!.infantPrice!),
                                  ],
                                ),
                              ),
                            ),
                          ],
                        ),
                      ),
                      if (_tour!.description != null &&
                          _tour!.description!.isNotEmpty) ...[
                        const SizedBox(height: 14),
                        Text(
                          'Giới thiệu hành trình',
                          style: theme.textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                        const SizedBox(height: 6),
                        Text(
                          _tour!.description!,
                          style: theme.textTheme.bodyMedium?.copyWith(
                            color: const Color(0xFF334155),
                            height: 1.5,
                          ),
                        ),
                      ],
                      if (_tour!.destinations.isNotEmpty) ...[
                        const SizedBox(height: 16),
                        Text(
                          'Điểm đến nổi bật',
                          style: theme.textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                        const SizedBox(height: 8),
                        Wrap(
                          spacing: 8,
                          runSpacing: 8,
                          children: _tour!.destinations.map((d) {
                            final label = d.provinceName != null &&
                                    d.provinceName!.isNotEmpty
                                ? '${d.placeName} (${d.provinceName})'
                                : d.placeName;
                            return Chip(
                              avatar: const Icon(Icons.location_on_outlined, size: 16),
                              label: Text(label),
                            );
                          }).toList(),
                        ),
                      ],
                      if (_itinerary.isNotEmpty) ...[
                        const SizedBox(height: 18),
                        Text(
                          'Lịch trình chi tiết',
                          style: theme.textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                        const SizedBox(height: 8),
                        ..._itinerary.map(
                          (item) => Card(
                            margin: const EdgeInsets.only(bottom: 8),
                            child: ExpansionTile(
                              tilePadding: const EdgeInsets.symmetric(
                                horizontal: 14,
                                vertical: 2,
                              ),
                              title: Text(
                                'Ngày ${item.dayNumber}: ${item.title}',
                                style: const TextStyle(
                                  fontWeight: FontWeight.w700,
                                  fontSize: 14,
                                ),
                              ),
                              subtitle: item.placeName != null
                                  ? Text(item.placeName!, style: const TextStyle(fontSize: 12))
                                  : null,
                              children: [
                                if (item.content != null && item.content!.isNotEmpty)
                                  Padding(
                                    padding: const EdgeInsets.fromLTRB(14, 0, 14, 14),
                                    child: Align(
                                      alignment: Alignment.centerLeft,
                                      child: Text(
                                        item.content!,
                                        style: const TextStyle(
                                          color: Color(0xFF475569),
                                          height: 1.45,
                                        ),
                                      ),
                                    ),
                                  ),
                              ],
                            ),
                          ),
                        ),
                      ],
                      const SizedBox(height: 20),
                      Text(
                        'Lịch khởi hành (${_departures.length})',
                        style: theme.textTheme.titleMedium?.copyWith(
                          fontWeight: FontWeight.w700,
                        ),
                      ),
                      const SizedBox(height: 8),
                      if (_departures.isEmpty)
                        const Card(
                          child: Padding(
                            padding: EdgeInsets.all(16),
                            child: Text('Hiện chưa có đợt khởi hành nào cho tour này.'),
                          ),
                        )
                      else
                        ..._departures.map((dep) {
                          final fillRatio = dep.maxSeats > 0
                              ? (dep.bookedSeats / dep.maxSeats).clamp(0.0, 1.0)
                              : 1.0;
                          return Card(
                            margin: const EdgeInsets.only(bottom: 12),
                            child: Padding(
                              padding: const EdgeInsets.all(14),
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Row(
                                    children: [
                                      Text(
                                        dep.code,
                                        style: theme.textTheme.titleSmall?.copyWith(
                                          fontWeight: FontWeight.w800,
                                        ),
                                      ),
                                      const Spacer(),
                                      DpvStatusBadge(
                                        label: departureStatusLabel(dep.status),
                                        color: departureStatusColor(dep.status),
                                      ),
                                    ],
                                  ),
                                  const SizedBox(height: 8),
                                  Row(
                                    children: [
                                      const Icon(
                                        Icons.calendar_today_outlined,
                                        size: 15,
                                        color: Color(0xFF64748B),
                                      ),
                                      const SizedBox(width: 6),
                                      Text(
                                        '${formatDate(dep.startDateUtc)} → ${formatDate(dep.endDateUtc)}',
                                        style: const TextStyle(fontWeight: FontWeight.w600),
                                      ),
                                    ],
                                  ),
                                  const SizedBox(height: 8),
                                  ClipRRect(
                                    borderRadius: BorderRadius.circular(999),
                                    child: LinearProgressIndicator(
                                      value: fillRatio,
                                      minHeight: 6,
                                      backgroundColor: const Color(0xFFE2E8F0),
                                      color: dep.canBook
                                          ? const Color(0xFF059669)
                                          : const Color(0xFF94A3B8),
                                    ),
                                  ),
                                  const SizedBox(height: 6),
                                  Row(
                                    children: [
                                      Text(
                                        'Còn ${dep.remainingSeats}/${dep.maxSeats} chỗ',
                                        style: theme.textTheme.bodySmall?.copyWith(
                                          color: const Color(0xFF475569),
                                        ),
                                      ),
                                      const Spacer(),
                                      Text(
                                        '${formatVnd(dep.adultPrice)} / NL',
                                        style: theme.textTheme.titleSmall?.copyWith(
                                          color: theme.colorScheme.primary,
                                          fontWeight: FontWeight.w800,
                                        ),
                                      ),
                                    ],
                                  ),
                                  const SizedBox(height: 12),
                                  FilledButton.icon(
                                    onPressed: dep.canBook
                                        ? () {
                                            if (!widget.sessionStore.isAuthenticated) {
                                              widget.onRequireLogin();
                                              return;
                                            }
                                            widget.onBookDeparture(_tour!, dep);
                                          }
                                        : null,
                                    icon: Icon(
                                      dep.canBook
                                          ? Icons.confirmation_number_outlined
                                          : Icons.block,
                                      size: 18,
                                    ),
                                    label: Text(
                                      dep.canBook ? 'Đặt đợt khởi hành này' : 'Hết chỗ / Đã đóng',
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          );
                        }),
                    ],
                  ),
                ),
    );
  }
}

class _PriceRow extends StatelessWidget {
  const _PriceRow(this.label, this.amount, {this.highlight = false});

  final String label;
  final double amount;
  final bool highlight;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 2),
      child: Row(
        children: [
          Text(label, style: const TextStyle(color: Color(0xFF475569))),
          const Spacer(),
          Text(
            formatVnd(amount),
            style: TextStyle(
              fontWeight: highlight ? FontWeight.w800 : FontWeight.w600,
              color: highlight
                  ? Theme.of(context).colorScheme.primary
                  : const Color(0xFF0F172A),
            ),
          ),
        ],
      ),
    );
  }
}
