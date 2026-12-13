# Request Flow, Edge, Reverse Proxy & Server

```text
DNS → CDN/WAF → Reverse Proxy / Ingress → Kestrel (or IIS hosting) → ASP.NET middleware → Endpoint → Application → Domain → Infrastructure → MongoDB/Storage/External APIs
```

- DNS trỏ domain về edge/host; TLS phải được cấu hình và gia hạn.
- WAF/CDN có thể lọc traffic, cache public static assets, chống một số loại abuse.
- Reverse proxy định tuyến HTTPS về ứng dụng, giới hạn body/timeout và forward headers an toàn.
- ASP.NET Core có thể chạy sau IIS hoặc Kestrel; Windows Server là hệ điều hành máy chủ, không phải framework backend.
- Chỉ tin `X-Forwarded-*` từ proxy đã cấu hình tin cậy; không tin header từ client bất kỳ.
- API gateway riêng không bắt buộc ở giai đoạn đầu nếu một backend; có thể bắt đầu bằng reverse proxy/WAF.
