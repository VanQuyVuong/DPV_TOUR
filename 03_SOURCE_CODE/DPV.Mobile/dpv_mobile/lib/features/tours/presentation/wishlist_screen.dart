import 'package:flutter/material.dart';

import '../../../core/storage/session_store.dart';
import '../../../core/utils/formatters.dart';
import '../data/tours_repository.dart';
import '../domain/tour_models.dart';

class WishlistScreen extends StatefulWidget {
  const WishlistScreen({
    super.key,
    required this.toursRepository,
    required this.sessionStore,
    required this.onSelectTourId,
    required this.onRequireLogin,
  });

  final ToursRepository toursRepository;
  final SessionStore sessionStore;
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
    if (widget.sessionStore.isAuthenticated) {
      _load();
    }
  }

  @override
  void dispose() {
    widget.sessionStore.removeListener(_onAuthChanged);
    super.dispose();
  }

  void _onAuthChanged() {
    if (widget.sessionStore.isAuthenticated) {
      _load();
    } else if (mounted) {
      setState(() => _items = const []);
    }
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final items = await widget.toursRepository.getMyWishlist();
      if (mounted) setState(() => _items = items);
    } catch (e) {
      if (mounted) setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _remove(String tourId) async {
    try {
      await widget.toursRepository.removeFromWishlist(tourId);
      await _load();
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    if (!widget.sessionStore.isAuthenticated) {
      return Scaffold(
        appBar: AppBar(title: const Text('Tour yêu thích')),
        body: Center(
          child: FilledButton(
            onPressed: widget.onRequireLogin,
            child: const Text('Đăng nhập để xem danh sách yêu thích'),
          ),
        ),
      );
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Tour yêu thích')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : RefreshIndicator(
                  onRefresh: _load,
                  child: _items.isEmpty
                      ? ListView(
                          children: const [
                            SizedBox(height: 80),
                            Center(child: Text('Bạn chưa lưu tour yêu thích nào.')),
                          ],
                        )
                      : ListView.separated(
                          padding: const EdgeInsets.all(16),
                          itemCount: _items.length,
                          separatorBuilder: (_, _) => const SizedBox(height: 10),
                          itemBuilder: (context, index) {
                            final item = _items[index];
                            return Card(
                              child: ListTile(
                                title: Text(item.tourName),
                                subtitle: Text('${item.tourCode} • ${formatVnd(item.adultPrice)}'),
                                onTap: () => widget.onSelectTourId(item.tourId),
                                trailing: IconButton(
                                  icon: const Icon(Icons.delete_outline),
                                  onPressed: () => _remove(item.tourId),
                                ),
                              ),
                            );
                          },
                        ),
                ),
    );
  }
}
