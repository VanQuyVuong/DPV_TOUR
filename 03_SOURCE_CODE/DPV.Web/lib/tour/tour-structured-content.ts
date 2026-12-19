export interface StructuredItineraryDay {
  day: number;
  title: string;
  meals: string;
  detail: string;
}

export interface TourStructuredContent {
  departureFrom: string;
  destinationCountry: string;
  destinationProvince: string;
  customPlaces: string[];
  transport: string;
  tourLine: string;
  cuisine: string;
  idealTime: string;
  giftOrOffer: string;
  promoBannerTitle: string;
  promoBannerDetails: string;
  highlights: string[];
  dailyItinerary: StructuredItineraryDay[];
  extraNotes: string;
}

export const DEFAULT_TOUR_STRUCTURED_CONTENT: TourStructuredContent = {
  departureFrom: "TP. Hồ Chí Minh",
  destinationCountry: "Việt Nam",
  destinationProvince: "",
  customPlaces: [],
  transport: "Máy bay, Xe du lịch",
  tourLine: "Tiêu chuẩn",
  cuisine: "Buffet sáng, Theo thực đơn địa phương",
  idealTime: "Quanh năm",
  giftOrOffer: "Đã bao gồm ưu đãi & bảo hiểm trong giá tour",
  promoBannerTitle: "",
  promoBannerDetails: "",
  highlights: [],
  dailyItinerary: [],
  extraNotes: "",
};

const START_MARKER = "<!--DPV_TOUR_META_V1:";
const END_MARKER = ":DPV_TOUR_META_END-->";

export function serializeTourStructuredContent(data: TourStructuredContent): string {
  const cleaned: TourStructuredContent = {
    departureFrom: data.departureFrom.trim() || "TP. Hồ Chí Minh",
    destinationCountry: data.destinationCountry.trim() || "Việt Nam",
    destinationProvince: (data.destinationProvince ?? "").trim(),
    customPlaces: (data.customPlaces ?? []).map((x) => x.trim()).filter(Boolean),
    transport: data.transport.trim() || "Máy bay, Xe du lịch",
    tourLine: data.tourLine.trim() || "Tiêu chuẩn",
    cuisine: data.cuisine.trim() || "Buffet sáng, Theo thực đơn",
    idealTime: data.idealTime.trim() || "Quanh năm",
    giftOrOffer: data.giftOrOffer.trim() || "Đã bao gồm ưu đãi trong giá tour",
    promoBannerTitle: data.promoBannerTitle.trim(),
    promoBannerDetails: data.promoBannerDetails.trim(),
    highlights: data.highlights.map((x) => x.trim()).filter(Boolean),
    dailyItinerary: data.dailyItinerary
      .map((d, idx) => ({
        day: idx + 1,
        title: d.title.trim(),
        meals: d.meals.trim() || "Ăn sáng, trưa, tối",
        detail: d.detail.trim(),
      }))
      .filter((d) => d.title || d.detail),
    extraNotes: data.extraNotes.trim(),
  };

  const readableLines: string[] = [];
  readableLines.push(`Khởi hành từ: ${cleaned.departureFrom} | Phương tiện: ${cleaned.transport}`);
  if (cleaned.highlights.length > 0) {
    readableLines.push("Điểm nhấn:");
    cleaned.highlights.forEach((h) => readableLines.push(`- ${h}`));
  }
  if (cleaned.extraNotes) {
    readableLines.push(cleaned.extraNotes);
  }

  return `${START_MARKER}${JSON.stringify(cleaned)}${END_MARKER}\n${readableLines.join("\n")}`;
}

export function parseTourStructuredContent(rawDescription: string | null | undefined): TourStructuredContent {
  if (!rawDescription) return { ...DEFAULT_TOUR_STRUCTURED_CONTENT };

  const startIdx = rawDescription.indexOf(START_MARKER);
  const endIdx = rawDescription.indexOf(END_MARKER);
  if (startIdx >= 0 && endIdx > startIdx) {
    const jsonText = rawDescription.slice(startIdx + START_MARKER.length, endIdx);
    try {
      const parsed = JSON.parse(jsonText) as Partial<TourStructuredContent>;
      return {
        ...DEFAULT_TOUR_STRUCTURED_CONTENT,
        ...parsed,
        destinationProvince: typeof parsed.destinationProvince === "string" ? parsed.destinationProvince : "",
        customPlaces: Array.isArray(parsed.customPlaces) ? parsed.customPlaces : [],
        highlights: Array.isArray(parsed.highlights) ? parsed.highlights : [],
        dailyItinerary: Array.isArray(parsed.dailyItinerary) ? parsed.dailyItinerary : [],
      };
    } catch {
      /* fallback to plain text */
    }
  }

  return {
    ...DEFAULT_TOUR_STRUCTURED_CONTENT,
    extraNotes: rawDescription.trim(),
  };
}

export interface SharedTourPolicySection {
  id: string;
  title: string;
  bullets: string[];
}

export const SHARED_TOUR_IMPORTANT_NOTES: SharedTourPolicySection[] = [
  {
    id: "included",
    title: "Giá tour bao gồm",
    bullets: [
      "Xe du lịch đời mới máy lạnh đưa đón tham quan theo chương trình.",
      "Vé máy bay khứ hồi (đối với các tour sử dụng đường bay) và hành lý theo tiêu chuẩn hãng.",
      "Khách sạn tiêu chuẩn 3–5 sao (2–3 khách/phòng) đầy đủ tiện nghi.",
      "Các bữa ăn sáng, trưa, tối theo đúng thực đơn chương trình.",
      "Vé vào cổng các điểm tham quan có trong lịch trình.",
      "Hướng dẫn viên DPV TOUR chuyên nghiệp theo đoàn suốt tuyến, bảo hiểm du lịch, nón, nước suối, khăn lạnh và VAT.",
    ],
  },
  {
    id: "excluded",
    title: "Giá tour không bao gồm",
    bullets: [
      "Chi phí cá nhân, điện thoại, giặt ủi, đồ uống ngoài thực đơn và hành lý quá cước.",
      "Phụ thu phòng đơn (nếu khách có nhu cầu ở riêng 1 phòng).",
      "Các dịch vụ tự chọn ngoài chương trình (cáp treo tự túc, thuyền kayak, show diễn riêng...).",
      "Tiền bồi dưỡng (tip) cho hướng dẫn viên và tài xế địa phương (nếu có đối với tour nước ngoài).",
    ],
  },
  {
    id: "visa",
    title: "Thông tin Visa & Hộ chiếu",
    bullets: [
      "Đối với tour nước ngoài: hộ chiếu phải còn hạn tối thiểu 06 tháng tính từ ngày kết thúc tour.",
      "Quý khách vui lòng nộp hồ sơ xin visa theo đúng hướng dẫn của tư vấn viên DPV TOUR trước ngày khởi hành.",
      "Quý khách mang quốc tịch nước ngoài hoặc Việt kiều cần mang theo hộ chiếu bản chính kèm visa/thẻ tạm trú hợp lệ.",
    ],
  },
  {
    id: "children",
    title: "Lưu ý giá trẻ em",
    bullets: [
      "Em bé dưới 05 tuổi: Miễn phí dịch vụ (bố mẹ tự lo chi phí phát sinh). 02 người lớn kèm 01 em bé; bé thứ 2 tính giá như trẻ em.",
      "Trẻ em từ 05 đến dưới 12 tuổi: Tính theo giá trẻ em của từng đợt khởi hành (ngủ ghép cùng bố mẹ).",
      "Từ 12 tuổi trở lên: Tính giá vé như người lớn.",
      "Vé máy bay, tàu hỏa, phương tiện công cộng áp dụng theo quy định độ tuổi của đơn vị vận chuyển.",
    ],
  },
  {
    id: "payment",
    title: "Điều kiện thanh toán",
    bullets: [
      "Khi đăng ký đặt chỗ, Quý khách vui lòng thanh toán đặt cọc hoặc thanh toán đủ 100% giá trị booking trên hệ thống DPV TOUR.",
      "Booking giữ chỗ sẽ tự động hết hạn nếu không hoàn tất thanh toán đúng thời hạn quy định.",
      "Hệ thống tự động xuất hóa đơn điện tử kèm mã QR ngay sau khi thanh toán thành công.",
    ],
  },
  {
    id: "registration",
    title: "Điều kiện đăng ký & Giấy tờ tùy thân",
    bullets: [
      "Quý khách cung cấp chính xác Họ tên, ngày sinh, số CCCD/Hộ chiếu theo đúng giấy tờ tùy thân để xuất vé và mua bảo hiểm.",
      "Trẻ em dưới 14 tuổi mang theo Giấy khai sinh bản chính hoặc Hộ chiếu bản chính còn hạn; từ 14 tuổi trở lên bắt buộc có CCCD/Hộ chiếu.",
      "Tập trung tại điểm hẹn/sân bay trước giờ khởi hành 2 tiếng (ngày thường) hoặc 3 tiếng (dịp Lễ, Tết).",
      "Khách cao tuổi (từ 70 tuổi trở lên) cần có người thân đủ sức khỏe đi cùng; khách mang thai vui lòng báo trước khi đăng ký.",
    ],
  },
  {
    id: "cancel-general",
    title: "Lưu ý về chuyển hoặc hủy tour (Quy định tối thiểu 36 giờ)",
    bullets: [
      "Quý khách có thể thực hiện hủy booking trực tuyến ngay tại mục 'Đơn đặt của tôi' trên hệ thống DPV TOUR.",
      "Bắt buộc hủy trước giờ khởi hành tối thiểu 36 giờ. Trong vòng dưới 36 giờ sát giờ khởi hành, hệ thống khóa chức năng hủy để đảm bảo chi phí đã cam kết với đối tác.",
      "Chính sách hoàn tiền được hệ thống tính tự động theo bậc thời gian còn lại trước giờ khởi hành.",
    ],
  },
  {
    id: "cancel-normal",
    title: "Biểu phí hủy tour & mức hoàn tiền theo bậc thời gian",
    bullets: [
      "Hủy từ 15 ngày trở lên trước giờ khởi hành (≥ 360 giờ): Miễn phí hủy (0%) — Hoàn 100% số tiền đã thanh toán.",
      "Hủy từ 08 đến 14 ngày trước giờ khởi hành: Phí hủy 30% — Hoàn lại 70% số tiền đã thanh toán.",
      "Hủy từ 04 đến 07 ngày trước giờ khởi hành: Phí hủy 50% — Hoàn lại 50% số tiền đã thanh toán.",
      "Hủy từ 36 giờ đến dưới 04 ngày trước giờ khởi hành: Phí hủy 70% — Hoàn lại 30% số tiền đã thanh toán.",
      "Dưới 36 giờ trước giờ khởi hành: Không hỗ trợ hủy tour (hoàn 0%).",
    ],
  },
  {
    id: "cancel-holiday",
    title: "Lưu ý đối với tour dịp Lễ, Tết & Mùa cao điểm",
    bullets: [
      "Các đợt khởi hành dịp Lễ, Tết có thể áp dụng mức giá riêng theo từng ngày khởi hành (hiển thị minh bạch trên từng đợt).",
      "Quý khách nên đặt chỗ sớm và kiểm tra kỹ lịch trình trước khi thanh toán để tránh phát sinh phí hủy.",
    ],
  },
  {
    id: "force-majeure",
    title: "Trường hợp bất khả kháng",
    bullets: [
      "Nếu chương trình bị hủy hoặc thay đổi do thiên tai, bão lụt, dịch bệnh, sự cố hàng không hoặc quy định của cơ quan chức năng, DPV TOUR sẽ phối hợp tối đa cùng đối tác để hỗ trợ dời lịch hoặc hoàn trả phần chi phí chưa sử dụng.",
    ],
  },
  {
    id: "contact",
    title: "Liên hệ hỗ trợ DPV TOUR",
    bullets: [
      "Tổng đài chăm sóc khách hàng DPV TOUR: 1900 6868 (24/7 — Miễn phí).",
      "Email hỗ trợ: support@dpv-tour.local",
      "Trụ sở điều hành: Hệ thống Lữ hành DPV TOUR — TP. Hồ Chí Minh.",
    ],
  },
];
