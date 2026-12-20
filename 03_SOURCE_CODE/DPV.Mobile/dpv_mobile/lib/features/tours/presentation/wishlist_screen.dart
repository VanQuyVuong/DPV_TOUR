import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../../../shared/widgets/dpv_ui.dart';
import '../data/tours_repository.dart';
import '../domain/tour_models.dart';

class WishlistScreen extends StatefulWidget {
  const WishlistScreen({
    super.key,
    required this.toursRepository,
    required this.sessionStore,
    required this.wishlistIds,
    required this.onToggleWishlist,
    required this.onSelectTourId,
    required this.onRequireLogin,
  });

  final ToursRepository toursRepository;
  final SessionStore sessionStore;
  final ValueListenable<Set<String>> wishlistIds;
  final Future<void> Function(String tourId) onToggleWishlist;
  final void Function(String tourId) onSelectTourId;
  final VoidCallback onRequireLogin;

  @override
  State<WishlistScreen> createState() => _WishlistScreenState();
}

class _WishlistScreenState extends State<WishlistScreen> {
  List<WishlistItem> _items = const [];
  bool _loading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    widget.sessionStore.addListener(_onAuthChanged);
    widget.wishlistIds.addListener(_onWishlistChanged);
    if (widget.sessionStore.isAuthenticated) {
      _load();
    }
  }

  @override
  void dispose() {
    widget.sessionStore.removeListener(_onAuthChanged);
    widget.wishlistIds.removeListener(_onWishlistChanged);
    super.dispose();
  }

  void _onAuthChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load();
    } else if (mounted) {
      setState(() => _items = const []);
    }
  }

  void _onWishlistChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load(silent: true);
    }
  }

  Future<void> _load({bool silent = false}) async {
    if (!silent) {
      setState(() {
        _loading = true;
        _error = null;
      });
    }
    try {
      final items = await widget.toursRepository.getMyWishlist();
      if (mounted) {
        setState(() {
          _items = items;
          _error = null;
        });
      }
    } catch (e) {
      if (mounted && !silent) setState(() => _error = e.toString());
    } finally {
      if (mounted && !silent) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    if (!widget.sessionStore.isAuthenticated) {
      return Scaffold(
        appBar: AppBar(title: const Text('Tour yêu thích')),
        body: DpvEmptyState(
          icon: Icons.favorite_outline_rounded,
          title: 'Lưu lại hành trình yêu thích',
          subtitle: 'Đăng nhập tài khoản Khách hàng để đồng bộ danh sách tour yêu thích với Web.',
          actionLabel: 'Đăng nhập ngay',
          onAction: widget.onRequireLogin,
        ),
      );
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Tour yêu thích')),
      body: _loading
          ? ListView.separated(
              padding: const EdgeInsets.all(16),
              itemCount: 3,
              separatorBuilder: (_, _) => const SizedBox(height: 12),
              itemBuilder: (_, _) => const DpvSkeletonBox(height: 100),
            )
          : _error != null
              ? DpvEmptyState(
                  icon: Icons.error_outline_rounded,
                  title: 'Không tải được danh sách yêu thích',
                  subtitle: _error,
                  actionLabel: 'Thử lại',
                  onAction: _load,
                )
              : RefreshIndicator(
                  onRefresh: _load,
                  child: _items.isEmpty
                      ? ListView(
                          physics: const AlwaysScrollableScrollPhysics(),
                          children: const [
                            SizedBox(height: 60),
                            DpvEmptyState(
                              icon: Icons.favorite_border_rounded,
                              title: 'Chưa có tour yêu thích',
                              subtitle: 'Nhấn biểu tượng trái tim trên bất kỳ tour nào để lưu lại xem sau.',
                            ),
                          ],
                        )
                      : ListView.separated(
                          padding: const EdgeInsets.all(16),
                          itemCount: _items.length,
                          separatorBuilder: (_, _) => const SizedBox(height: 12),
                          itemBuilder: (context, index) {
                            final item = _items[index];
                            final cover = item.resolvedCoverUrl;
                            return DpvFadeIn(
                              delayMs: (index % 5) * 40,
                              child: Card(
                                clipBehavior: Clip.antiAlias,
                                child: InkWell(
                                  onTap: () => widget.onSelectTourId(item.tourId),
                                  child: Padding(
                                    padding: const EdgeInsets.all(12),
                                    child: Row(
                                      children: [
                                        ClipRRect(
                                          borderRadius: BorderRadius.circular(12),
                                          child: SizedBox(
                                            width: 84,
                                            height: 84,
                                            child: cover != null
                                                ? Image.network(
                                                    cover,
                                                    fit: BoxFit.cover,
                                                    errorBuilder: (_, _, _) =>
                                                        _WishlistThumbFallback(),
                                                  )
                                                : _WishlistThumbFallback(),
                                          ),
                                        ),
                                        const SizedBox(width: 12),
                                        Expanded(
                                          child: Column(
                                            crossAxisAlignment:
                                                CrossAxisAlignment.start,
                                            children: [
                                              Text(
                                                item.tourName.isNotEmpty
                                                    ? item.tourName
                                                    : 'Tour ${item.tourCode}',
                                                maxLines: 2,
                                                overflow: TextOverflow.ellipsis,
                                                style: const TextStyle(
                                                  fontWeight: FontWeight.w700,
                                                  fontSize: 14.5,
                                                ),
                                              ),
                                              const SizedBox(height: 4),
                                              Text(
                                                '${item.tourCode} • ${item.days}N${item.nights}Đ',
                                                style: const TextStyle(
                                                  fontSize: 12,
                                                  color: Color(0xFF64748B),
                                                ),
                                              ),
                                              const SizedBox(height: 6),
                                              Text(
                                                formatVnd(item.adultPrice),
                                                style: TextStyle(
                                                  color: Theme.of(context)
                                                      .colorScheme
                                                      .primary,
                                                  fontWeight: FontWeight.w800,
                                                ),
                                              ),
                                            ],
                                          ),
                                        ),
                                        IconButton(
                                          tooltip: 'Bỏ yêu thích',
                                          icon: const Icon(
                                            Icons.favorite,
                                            color: Color(0xFFE11D48),
                                          ),
                                          onPressed: () =>
                                              widget.onToggleWishlist(item.tourId),
                                        ),
                                      ],
                                    ),
                                  ),
                                ),
                              ),
                            );
                          },
                        ),
                ),
    );
  }
}

class _WishlistThumbFallback extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    return Container(
      color: const Color(0xFFE0F2FE),
      child: const Icon(Icons.landscape_rounded, color: Color(0xFF0284C7), size: 32),
    );
  }
}
