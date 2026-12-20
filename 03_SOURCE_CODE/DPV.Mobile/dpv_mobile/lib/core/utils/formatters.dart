String formatVnd(num amount) {
  final negative = amount < 0;
  final digits = amount.round().abs().toString();
  final buf = StringBuffer();
  for (var i = 0; i < digits.length; i++) {
    final posFromRight = digits.length - i;
    buf.write(digits[i]);
    if (posFromRight > 1 && posFromRight % 3 == 1) {
      buf.write('.');
    }
  }
  return '${negative ? '-' : ''}${buf.toString()} ₫';
}

String formatDate(DateTime? dt) {
  if (dt == null) return '--/--/----';
  final local = dt.toLocal();
  final d = local.day.toString().padLeft(2, '0');
  final m = local.month.toString().padLeft(2, '0');
  return '$d/$m/${local.year}';
}

String formatDateTime(DateTime? dt) {
  if (dt == null) return '--/--/----';
  final local = dt.toLocal();
  final h = local.hour.toString().padLeft(2, '0');
  final min = local.minute.toString().padLeft(2, '0');
  return '${formatDate(local)} $h:$min';
}

DateTime? tryParseDate(dynamic raw) {
  if (raw == null) return null;
  if (raw is DateTime) return raw;
  return DateTime.tryParse(raw.toString());
}
