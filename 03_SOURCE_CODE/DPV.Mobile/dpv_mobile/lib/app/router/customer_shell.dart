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
  }

  @override
  void dispose() {
    _sessionStore.dispose();
    super.dispose();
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
          onRequireLogin: _openAuth,
          onBookDeparture: (PublicTour tour, PublicDeparture dep) {
            Navigator.of(context).push(
              MaterialPageRoute<void>(
                builder: (createCtx) => CreateBookingScreen(
                  tour: tour,
                  departure: dep,
                  bookingsRepository: _bookingsRepository,
                  onBookingCreated: (booking) {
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
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final pages = [
      ToursScreen(
        toursRepository: _toursRepository,
        onSelectTour: (tour) => _openTourDetail(tour.id),
      ),
      WishlistScreen(
        toursRepository: _toursRepository,
        sessionStore: _sessionStore,
        onSelectTourId: _openTourDetail,
        onRequireLogin: _openAuth,
      ),
      BookingsScreen(
        bookingsRepository: _bookingsRepository,
        sessionStore: _sessionStore,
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
      bottomNavigationBar: NavigationBar(
        selectedIndex: _tabIndex,
        onDestinationSelected: (i) => setState(() => _tabIndex = i),
        destinations: const [
          NavigationDestination(icon: Icon(Icons.explore_outlined), label: 'Khám phá'),
          NavigationDestination(icon: Icon(Icons.favorite_outline), label: 'Yêu thích'),
          NavigationDestination(icon: Icon(Icons.receipt_long_outlined), label: 'Đơn đặt'),
          NavigationDestination(icon: Icon(Icons.person_outline), label: 'Hồ sơ'),
        ],
      ),
    );
  }
}
