using BusinessObject.DTO.User;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Text;

namespace TalkoAPI.Services {
    // CsvMediaFormatter.cs
    public class CsvMediaFormatter : TextOutputFormatter {
        public CsvMediaFormatter() {
            SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/csv"));
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanWriteType(Type type) {
            return typeof(IEnumerable<UserResponse>).IsAssignableFrom(type);
        }

        public override async Task WriteResponseBodyAsync(
            OutputFormatterWriteContext context,
            Encoding selectedEncoding) {
            var response = context.HttpContext.Response;
            var buffer = new StringBuilder();

            if (context.Object is IEnumerable<UserResponse> users) {
                buffer.AppendLine("Id,DisplayName,Email,PhoneNumber,Status,CreatedAt");

                foreach (var user in users) {
                    buffer.AppendLine(
                        $"{user.Id}," +
                        $"{EscapeCsv(user.DisplayName)}," +
                        $"{EscapeCsv(user.Email)}," +
                        $"{EscapeCsv(user.PhoneNumber)}," +
                        $"{user.Active}," +
                        $"{user.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                }
            }

            await response.WriteAsync(buffer.ToString(), selectedEncoding);
        }

        private static string EscapeCsv(string value) {
            if (string.IsNullOrEmpty(value)) return "";
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
