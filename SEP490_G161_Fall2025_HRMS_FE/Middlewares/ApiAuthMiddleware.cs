namespace SEP490_G161_Fall2025_HRMS_FE.Middlewares
{
    using Microsoft.AspNetCore.Mvc;
    using System.Net;
    using System.Net.Http.Headers;

    public class ApiAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientFactory _clientFactory;

        public ApiAuthMiddleware(RequestDelegate next, IHttpClientFactory clientFactory)
        {
            _next = next;
            _clientFactory = clientFactory;
        }

        public async Task Invoke(HttpContext context)
        {
            // Gắn HttpClient có token vào Items để Controller dùng
            var client = _clientFactory.CreateClient("HRMSApi");

            // Lấy token từ session
            var token = context.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            // Lưu HttpClient vào HttpContext
            context.Items["ApiClient"] = client;

            // Chạy MVC
            await _next(context);

            // Sau khi MVC chạy xong → kiểm tra xem có lỗi từ API không
            if (context.Items.TryGetValue("API_AUTH_ERROR", out var val))
            {
                string error = val.ToString();

                if (error == "UNAUTHORIZED")
                {
                    context.Response.Redirect("/Auth/Login");
                }
                else if (error == "FORBIDDEN")
                {
                    context.Response.Redirect("/Auth/AccessDenied");
                }
            }
        }
        

    }

}
