import 'package:flutter/material.dart';

import '../../core/network/api_client.dart';
import '../../core/storage/session_store.dart';
import '../../features/auth/data/auth_repository.dart';
import '../../features/auth/presentation/auth_screen.dart';
import '../../features/bookings/data/bookings_repository.dart';
import '../../features/bookings/presentation/booking_detail_screen.dart';
import '../../features/bookings/presentation/bookings_screen.dart';
import '../../features/bookings/presentation/create_booking_screen.dart';
import '../../features/profile/data/profile_repository.dart';
import '../../features/profile/presentation/profile_screen.dart';
import '../../features/tours/data/tours_repository.dart';
import '../../features/tours/domain/tour_models.dart';
import '../../features/tours/presentation/tour_detail_screen.dart';
import '../../features/tours/presentation/tours_screen.dart';
import '../../features/tours/presentation/wishlist_screen.dart';

class CustomerShell extends StatefulWidget {
  const CustomerShell({super.key});

  @override
  State<CustomerShell> createState() => _CustomerShellState();
}

class _CustomerShellState extends State<CustomerShell> {
  late final ApiClient _apiClient;
  late final SessionStore _sessionStore;
  late final AuthRepository _authRepository;
  late final ToursRepository _toursRepository;
  late final BookingsRepository _bookingsRepository;
  late final ProfileRepository _profileRepository;

  final ValueNotifier<Set<String>> _wishlistIds = ValueNotifier<Set<String>>({});
  final ValueNotifier<int> _bookingsRevision = ValueNotifier<int>(0);
  int _tabIndex = 0;

  @override
  void initState() {
    super.initState();
    _apiClient = ApiClient();
    _sessionStore = SessionStore(_apiClient);
    _authRepository = AuthRepository(_apiClient);
    _toursRepository = ToursRepository(_apiClient);
    _bookingsRepository = BookingsRepository(_apiClient);
    _profileRepository = ProfileRepository(_apiClient);
    _sessionStore.addListener(_syncWishlistOnAuth);
  }

  @override
  void dispose() {
    _sessionStore.removeListener(_syncWishlistOnAuth);
    _wishlistIds.dispose();
    _bookingsRevision.dispose();
    _sessionStore.dispose();
    super.dispose();
  }

  Future<void> _syncWishlistOnAuth() async {
    if (!_sessionStore.isAuthenticated) {
      _wishlistIds.value = {};
      return;
    }
    try {
      final items = await _toursRepository.getMyWishlist();
      if (mounted) {
        _wishlistIds.value = items.map((e) => e.tourId).toSet();
      }
    } catch (_) {
      // Ignore silent background sync failure; screen-level errors handle display.
    }
  }

  Future<void> _toggleWishlist(String tourId) async {
    if (!_sessionStore.isAuthenticated) {
      _openAuth();
      return;
    }
    final currentlySaved = _wishlistIds.value.contains(tourId);
    final optimistic = Set<String>.from(_wishlistIds.value);
    if (currentlySaved) {
      optimistic.remove(tourId);
    } else {
      optimistic.add(tourId);
    }
    _wishlistIds.value = optimistic;

    try {
      if (currentlySaved) {
        await _toursRepository.removeFromWishlist(tourId);
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(content: Text('Đã bỏ tour khỏi danh sách yêu thích.')),
          );
        }
      } else {
        await _toursRepository.addToWishlist(tourId);
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(content: Text('Đã thêm tour vào danh sách yêu thích.')),
          );
        }
      }
    } catch (e) {
      // Roll back optimistic toggle on error
      final rollback = Set<String>.from(_wishlistIds.value);
      if (currentlySaved) {
        rollback.add(tourId);
      } else {
        rollback.remove(tourId);
      }
      _wishlistIds.value = rollback;
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text(e.toString())),
        );
      }
    }
  }

  void _openAuth() {
    Navigator.of(context).push(
      MaterialPageRoute<void>(
        builder: (ctx) => AuthScreen(
          authRepository: _authRepository,
          sessionStore: _sessionStore,
          onAuthenticated: () => Navigator.of(ctx).pop(),
        ),
      ),
    );
  }

  void _openTourDetail(String tourId) {
    Navigator.of(context).push(
      MaterialPageRoute<void>(
        builder: (_) => TourDetailScreen(
          tourId: tourId,
          toursRepository: _toursRepository,
          sessionStore: _sessionStore,
          wishlistIds: _wishlistIds,
          onToggleWishlist: _toggleWishlist,
          onRequireLogin: _openAuth,
          onBookDeparture: (PublicTour tour, PublicDeparture dep) {
            Navigator.of(context).push(
              MaterialPageRoute<void>(
                builder: (createCtx) => CreateBookingScreen(
                  tour: tour,
                  departure: dep,
                  bookingsRepository: _bookingsRepository,
                  onBookingCreated: (booking) {
                    _bookingsRevision.value++;
                    Navigator.of(createCtx).pop();
                    _openBookingDetail(booking.id);
                  },
                ),
              ),
            );
          },
        ),
      ),
    );
  }

  void _openBookingDetail(String bookingId) {
    Navigator.of(context).push(
      MaterialPageRoute<void>(
        builder: (_) => BookingDetailScreen(
          bookingId: bookingId,
          bookingsRepository: _bookingsRepository,
          onBookingChanged: () => _bookingsRevision.value++,
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final pages = [
      ToursScreen(
        toursRepository: _toursRepository,
        wishlistIds: _wishlistIds,
        onToggleWishlist: _toggleWishlist,
        onSelectTour: (tour) => _openTourDetail(tour.id),
      ),
      WishlistScreen(
        toursRepository: _toursRepository,
        sessionStore: _sessionStore,
        wishlistIds: _wishlistIds,
        onToggleWishlist: _toggleWishlist,
        onSelectTourId: _openTourDetail,
        onRequireLogin: _openAuth,
      ),
      BookingsScreen(
        bookingsRepository: _bookingsRepository,
        sessionStore: _sessionStore,
        bookingsRevision: _bookingsRevision,
        onSelectBooking: _openBookingDetail,
        onRequireLogin: _openAuth,
      ),
      ProfileScreen(
        profileRepository: _profileRepository,
        sessionStore: _sessionStore,
        onRequireLogin: _openAuth,
      ),
    ];

    return Scaffold(
      body: IndexedStack(index: _tabIndex, children: pages),
      bottomNavigationBar: ValueListenableBuilder<Set<String>>(
        valueListenable: _wishlistIds,
        builder: (context, savedIds, _) {
          return NavigationBar(
            selectedIndex: _tabIndex,
            onDestinationSelected: (i) => setState(() => _tabIndex = i),
            destinations: [
              const NavigationDestination(
                icon: Icon(Icons.explore_outlined),
                selectedIcon: Icon(Icons.explore),
                label: 'Khám phá',
              ),
              NavigationDestination(
                icon: Badge(
                  isLabelVisible: savedIds.isNotEmpty,
                  label: Text('${savedIds.length}'),
                  child: const Icon(Icons.favorite_outline),
                ),
                selectedIcon: Badge(
                  isLabelVisible: savedIds.isNotEmpty,
                  label: Text('${savedIds.length}'),
                  child: const Icon(Icons.favorite),
                ),
                label: 'Yêu thích',
              ),
              const NavigationDestination(
                icon: Icon(Icons.receipt_long_outlined),
                selectedIcon: Icon(Icons.receipt_long),
                label: 'Đơn đặt',
              ),
              const NavigationDestination(
                icon: Icon(Icons.person_outline),
                selectedIcon: Icon(Icons.person),
                label: 'Hồ sơ',
              ),
            ],
          );
        },
      ),
    );
  }
}
