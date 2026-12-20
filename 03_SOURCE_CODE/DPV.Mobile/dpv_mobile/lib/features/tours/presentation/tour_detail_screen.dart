import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../data/tours_repository.dart';
import '../domain/tour_models.dart';

class TourDetailScreen extends StatefulWidget {
  const TourDetailScreen({
    super.key,
    required this.tourId,
    required this.toursRepository,
    required this.sessionStore,
    required this.onBookDeparture,
    required this.onRequireLogin,
  });

  final String tourId;
  final ToursRepository toursRepository;
  final SessionStore sessionStore;
  final void Function(PublicTour tour, PublicDeparture departure) onBookDeparture;
  final VoidCallback onRequireLogin;

  @override
  State<TourDetailScreen> createState() => _TourDetailScreenState();
}

class _TourDetailScreenState extends State<TourDetailScreen> {
  PublicTour? _tour;
  List<PublicDeparture> _departures = const [];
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
      if (mounted) {
        setState(() {
          _tour = results[0] as PublicTour;
          _departures = results[1] as List<PublicDeparture>;
        });
      }
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _addToWishlist() async {
    if (!widget.sessionStore.isAuthenticated) {
      widget.onRequireLogin();
      return;
    }
    setState(() => _wishlistBusy = true);
    try {
      await widget.toursRepository.addToWishlist(widget.tourId);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Đã thêm tour vào danh sách yêu thích.')),
        );
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text(e.toString())),
        );
      }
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
          IconButton(
            tooltip: 'Lưu yêu thích',
            onPressed: _wishlistBusy ? null : _addToWishlist,
            icon: const Icon(Icons.favorite_border),
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null || _tour == null
              ? Center(child: Text(_error ?? 'Không tìm thấy tour.'))
              : ListView(
                  padding: const EdgeInsets.all(16),
                  children: [
                    if (_tour!.resolvedCoverUrl != null)
                      ClipRRect(
                        borderRadius: BorderRadius.circular(14),
                        child: AspectRatio(
                          aspectRatio: 16 / 9,
                          child: Image.network(
                            _tour!.resolvedCoverUrl!,
                            fit: BoxFit.cover,
                            errorBuilder: (_, _, _) => Container(
                              color: Colors.teal.shade50,
                              child: const Icon(Icons.landscape, size: 48),
                            ),
                          ),
                        ),
                      ),
                    const SizedBox(height: 14),
                    Text(
                      _tour!.name,
                      style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold),
                    ),
                    const SizedBox(height: 6),
                    Text(
                      '${_tour!.days} ngày ${_tour!.nights} đêm • Giá từ ${formatVnd(_tour!.adultPrice)}',
                      style: theme.textTheme.titleSmall?.copyWith(color: theme.colorScheme.primary),
                    ),
                    if (_tour!.description != null && _tour!.description!.isNotEmpty) ...[
                      const SizedBox(height: 12),
                      Text(_tour!.description!),
                    ],
                    if (_tour!.destinations.isNotEmpty) ...[
                      const SizedBox(height: 16),
                      Text(
                        'Điểm đến',
                        style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.bold),
                      ),
                      const SizedBox(height: 8),
                      Wrap(
                        spacing: 8,
                        runSpacing: 8,
                        children: _tour!.destinations
                            .map((d) => Chip(label: Text(d.placeName)))
                            .toList(),
                      ),
                    ],
                    const SizedBox(height: 20),
                    Text(
                      'Lịch khởi hành (${_departures.length})',
                      style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.bold),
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
                      ..._departures.map(
                        (dep) => Card(
                          margin: const EdgeInsets.only(bottom: 10),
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
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                    const Spacer(),
                                    Chip(
                                      label: Text(dep.status),
                                      visualDensity: VisualDensity.compact,
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 4),
                                Text(
                                  '${formatDate(dep.startDateUtc)} → ${formatDate(dep.endDateUtc)}',
                                ),
                                Text(
                                  'Còn ${dep.remainingSeats}/${dep.maxSeats} chỗ • ${formatVnd(dep.adultPrice)}/NL',
                                  style: theme.textTheme.bodySmall,
                                ),
                                const SizedBox(height: 10),
                                FilledButton(
                                  onPressed: dep.canBook
                                      ? () {
                                          if (!widget.sessionStore.isAuthenticated) {
                                            widget.onRequireLogin();
                                            return;
                                          }
                                          widget.onBookDeparture(_tour!, dep);
                                        }
                                      : null,
                                  child: Text(dep.canBook ? 'Đặt đợt này' : 'Hết chỗ / Đã đóng'),
                                ),
                              ],
                            ),
                          ),
                        ),
                      ),
                  ],
                ),
    );
  }
}
