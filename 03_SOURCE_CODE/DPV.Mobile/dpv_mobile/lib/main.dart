import 'package:flutter/material.dart';

import 'app/router/customer_shell.dart';
import 'app/theme/app_theme.dart';

void main() {
  runApp(const DpvMobileApp());
}

class DpvMobileApp extends StatelessWidget {
  const DpvMobileApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'DPV Tour',
      debugShowCheckedModeBanner: false,
      theme: AppTheme.light,
      home: const CustomerShell(),
    );
  }
}
