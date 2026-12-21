using Bai7.Server.Models;
using Bai7.Server.Security;
using Bai7.Server.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var jwtOptions = new JwtOptions();
builder.Configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<DataStore>();

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            string message = string.Join("; ",
                context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Dữ liệu đầu vào không hợp lệ."
                        : e.ErrorMessage)
                    .Distinct());

            if (string.IsNullOrWhiteSpace(message))
            {
                message = "Dữ liệu đầu vào không hợp lệ.";
            }

            return new ObjectResult(new ErrorResponse(message))
            {
                StatusCode = StatusCodes.Status422UnprocessableEntity
            };
        };
    });

builder.Services
    .AddAuthentication(BearerJwtAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, BearerJwtAuthenticationHandler>(
        BearerJwtAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "NT106 Lab 4 — Hôm Nay Ăn Gì? API";
        document.Info.Version = "v1";
        document.Info.Description =
            """
            Web API cục bộ thay thế `https://nt106.uitiot.vn` phục vụ **Lab 4 (Bài 5, Bài 6, Bài 7)**.

            **Tài khoản mẫu (mật khẩu chung `123456`):**
            - `student` (user thường — 4 món ăn mẫu)
            - `linhuit` (user thường — 4 món ăn mẫu)
            - `admin` (superuser — 4 món ăn mẫu, được phép xóa mọi món)

            **Xác thực JWT Bearer:**
            1. Gọi `POST /auth/token` dạng `multipart/form-data` (hoặc `application/x-www-form-urlencoded`) với `username` và `password`.
            2. Sao chép giá trị `access_token`.
            3. Bấm nút **Authorize** ở góc trên bên phải, dán `access_token` (không cần gõ chữ `Bearer `).
            """;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Name = "Authorization",
            Description = "Nhập JWT access_token lấy từ POST /auth/token"
        };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, _) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        bool hasAllowAnonymous = metadata.OfType<AllowAnonymousAttribute>().Any();
        bool hasAuthorize = metadata.OfType<AuthorizeAttribute>().Any();

        if (hasAuthorize && !hasAllowAnonymous)
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
            });
        }

        if (string.Equals(context.Description.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(context.Description.RelativePath, "auth/token", StringComparison.OrdinalIgnoreCase) &&
            operation.RequestBody?.Content is not null &&
            !operation.RequestBody.Content.ContainsKey("multipart/form-data") &&
            operation.RequestBody.Content.TryGetValue("application/x-www-form-urlencoded", out var formMediaType))
        {
            operation.RequestBody.Content["multipart/form-data"] = new OpenApiMediaType
            {
                Schema = formMediaType.Schema,
                Encoding = formMediaType.Encoding
            };
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Đảm bảo dữ liệu seed được khởi tạo ngay khi server chạy
_ = app.Services.GetRequiredService<DataStore>();

app.UseCors();
app.UseStaticFiles();

// Giữ nguyên yêu cầu kiến thức Bài 5: gửi sai Content-Type tới /auth/token trả 400 + {"detail": "..."}
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method) &&
        context.Request.Path.Equals("/auth/token", StringComparison.OrdinalIgnoreCase) &&
        !context.Request.HasFormContentType)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new ErrorResponse(
            "Endpoint /auth/token yêu cầu dữ liệu dạng form-data (MultipartFormDataContent hoặc application/x-www-form-urlencoded) gồm username và password."));
        return;
    }

    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "docs";
    options.SwaggerEndpoint("/openapi/v1.json", "NT106 Lab 4 — Hôm Nay Ăn Gì? API v1");
    options.DocumentTitle = "NT106 Lab 4 — Swagger /docs";
});

app.MapGet("/", () => Results.Redirect("/docs"))
   .ExcludeFromDescription();

app.MapControllers();

app.Run();
