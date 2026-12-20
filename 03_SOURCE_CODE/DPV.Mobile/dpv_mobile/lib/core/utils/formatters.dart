import 'package:flutter/material.dart';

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

String departureStatusLabel(String status) {
  switch (status.toUpperCase()) {
    case 'MO_DANG_KY':
      return 'Đang mở bán';
    case 'DA_DAY':
      return 'Đã đầy chỗ';
    case 'DONG_DANG_KY':
      return 'Đã đóng đăng ký';
    case 'DA_KHOI_HANH':
    case 'DANG_DI':
      return 'Đang khởi hành';
    case 'DA_HOAN_THANH':
      return 'Đã hoàn thành';
    case 'DA_HUY':
      return 'Đã hủy';
    case 'MOI_TAO':
      return 'Sắp mở';
    default:
      return status;
  }
}

Color departureStatusColor(String status) {
  switch (status.toUpperCase()) {
    case 'MO_DANG_KY':
      return const Color(0xFF059669);
    case 'DA_DAY':
    case 'DONG_DANG_KY':
      return const Color(0xFFD97706);
    case 'DA_HUY':
      return const Color(0xFFDC2626);
    default:
      return const Color(0xFF475569);
  }
}

String bookingStatusLabel(String status) {
  switch (status.toUpperCase()) {
    case 'CHO_THANH_TOAN':
      return 'Chờ thanh toán';
    case 'DA_THANH_TOAN':
      return 'Đã thanh toán';
    case 'DA_XAC_NHAN':
      return 'Đã xác nhận';
    case 'HOAN_THANH':
      return 'Hoàn thành';
    case 'DA_HUY':
      return 'Đã hủy';
    case 'HET_HAN':
      return 'Hết hạn giữ chỗ';
    default:
      return status;
  }
}

Color bookingStatusColor(String status) {
  switch (status.toUpperCase()) {
    case 'CHO_THANH_TOAN':
      return const Color(0xFFD97706);
    case 'DA_THANH_TOAN':
    case 'DA_XAC_NHAN':
      return const Color(0xFF059669);
    case 'HOAN_THANH':
      return const Color(0xFF2563EB);
    case 'DA_HUY':
    case 'HET_HAN':
      return const Color(0xFFDC2626);
    default:
      return const Color(0xFF475569);
  }
}

String paymentStatusLabel(String status) {
  switch (status.toUpperCase()) {
    case 'CHUA_THANH_TOAN':
    case 'CHO_THANH_TOAN':
      return 'Chờ thanh toán';
    case 'DANG_XU_LY':
      return 'Đang xử lý';
    case 'DA_THANH_TOAN':
    case 'THANH_CONG':
      return 'Đã thanh toán';
    case 'THAT_BAI':
      return 'Thất bại';
    case 'DA_HOAN_TIEN':
      return 'Đã hoàn tiền';
    default:
      return status;
  }
}

String passengerTypeLabel(String type) {
  switch (type.toUpperCase()) {
    case 'NGUOI_LON':
      return 'Người lớn';
    case 'TRE_EM':
      return 'Trẻ em';
    case 'EM_BE':
      return 'Em bé';
    default:
      return type;
  }
}

String paymentMethodLabel(String method) {
  switch (method.toUpperCase()) {
    case 'CHUYEN_KHOAN_QR_MO_PHONG':
    case 'CHUYEN_KHOAN':
      return 'Chuyển khoản QR';
    case 'THE_NGAN_HANG':
      return 'Thẻ ngân hàng';
    case 'VI_DIEN_TU':
      return 'Ví điện tử';
    case 'TIEN_MAT':
      return 'Tiền mặt tại quầy';
    default:
      return method;
  }
}
