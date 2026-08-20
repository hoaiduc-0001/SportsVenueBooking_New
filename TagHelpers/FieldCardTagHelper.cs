using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text;

namespace FootballFieldBooking_New.TagHelpers
{
    [HtmlTargetElement("field-card")]
    public class FieldCardTagHelper : TagHelper
    {
        [HtmlAttributeName("field-id")]
        public int FieldId { get; set; }

        [HtmlAttributeName("field-name")]
        public string FieldName { get; set; } = "";

        [HtmlAttributeName("field-type")]
        public string FieldType { get; set; } = "";

        [HtmlAttributeName("field-category")]
        public string FieldCategory { get; set; } = "";

        [HtmlAttributeName("location")]
        public string Location { get; set; } = "";

        [HtmlAttributeName("image-url")]
        public string ImageUrl { get; set; } = "";

        [HtmlAttributeName("description")]
        public string Description { get; set; } = "";

        [HtmlAttributeName("min-price")]
        public decimal MinPrice { get; set; }

        [HtmlAttributeName("is-available")]
        public bool IsAvailable { get; set; } = true;

        [HtmlAttributeName("show-booking-button")]
        public bool ShowBookingButton { get; set; } = true;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.SetAttribute("class", "card h-100 shadow-sm hover-card");

            var content = new StringBuilder();

            // Lấy ảnh phù hợp theo bộ môn nếu dùng ảnh mặc định hoặc rỗng
            var finalImageUrl = GetSportImageUrl(ImageUrl, FieldCategory, FieldType);

            // Image
            content.Append($@"
                <img src='{finalImageUrl}' class='card-img-top' alt='{FieldName}' 
                     style='height: 200px; object-fit: cover;'
                     onerror='this.src=""https://images.unsplash.com/photo-1508098682722-e99c43a406b2?auto=format&fit=crop&w=800&q=80""'>
            ");

            // Body
            content.Append("<div class='card-body'>");
            content.Append($"<h5 class='card-title'>{FieldName}</h5>");
            content.Append($"<p class='card-text'>");
            if (!string.IsNullOrEmpty(FieldCategory))
            {
                content.Append($"<span class='badge bg-primary'>{FieldCategory}</span> ");
            }
            content.Append($"<span class='badge bg-success'>{FieldType}</span>");

            if (!IsAvailable)
            {
                content.Append("<span class='badge bg-danger ms-1'>Tạm ngưng</span>");
            }

            content.Append("</p>");
            content.Append($"<p class='card-text text-muted'><i class='bi bi-geo-alt'></i> {Location}</p>");

            if (!string.IsNullOrEmpty(Description))
            {
                content.Append($"<p class='card-text'>{Description}</p>");
            }

            if (MinPrice > 0)
            {
                content.Append($"<p class='card-text'><small class='text-success'>Giá từ: <strong>{MinPrice:N0} VNĐ/giờ</strong></small></p>");
            }

            content.Append("</div>");

            // Footer
            if (ShowBookingButton)
            {
                content.Append("<div class='card-footer bg-white d-flex gap-2'>");
                content.Append($"<a href='/FootballFields/Details/{FieldId}' class='btn btn-outline-success flex-fill'>");
                content.Append("<i class='bi bi-info-circle'></i> Chi tiết</a>");

                if (IsAvailable)
                {
                    content.Append($"<a href='/Bookings/Create?fieldId={FieldId}' class='btn btn-success flex-fill'>");
                    content.Append("<i class='bi bi-calendar-check'></i> Đặt sân</a>");
                }
                else
                {
                    content.Append("<button class='btn btn-secondary flex-fill' disabled>");
                    content.Append("<i class='bi bi-lock'></i> Không khả dụng</button>");
                }

                content.Append("</div>");
            }

            output.Content.SetHtmlContent(content.ToString());
        }

        private string GetSportImageUrl(string currentUrl, string category, string fieldType)
        {
            if (!string.IsNullOrEmpty(currentUrl) && 
                !currentUrl.Contains("default-field") && 
                !currentUrl.Contains("default.jpg"))
            {
                return currentUrl;
            }

            var cat = (category + " " + fieldType).ToLower();

            if (cat.Contains("cầu lông") || cat.Contains("badminton"))
                return "https://images.unsplash.com/photo-1626224583764-f87db24ac4ea?auto=format&fit=crop&w=800&q=80";

            if (cat.Contains("pickleball"))
                return "https://images.unsplash.com/photo-1622279457486-62dcc4a431d6?auto=format&fit=crop&w=800&q=80";

            if (cat.Contains("bóng rổ") || cat.Contains("basketball"))
                return "https://images.unsplash.com/photo-1546519638-68e109498ffc?auto=format&fit=crop&w=800&q=80";

            if (cat.Contains("tennis"))
                return "https://images.unsplash.com/photo-1595435934249-5df7ed86e1c0?auto=format&fit=crop&w=800&q=80";

            if (cat.Contains("futsal"))
                return "https://images.unsplash.com/photo-1574629810360-7efbbe195018?auto=format&fit=crop&w=800&q=80";

            // Bóng đá / default
            return "https://images.unsplash.com/photo-1508098682722-e99c43a406b2?auto=format&fit=crop&w=800&q=80";
        }
    }
}