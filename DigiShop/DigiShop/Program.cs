using DigiShop.Core.Services.Products.DiscountCodesServices;
using DigiShop.Core.Services.Products.DownloadTokensServices;
using DigiShop.Core.Services.Products.OrderItemsServices;
using DigiShop.Core.Services.Products.OrdersServices;
using DigiShop.Core.Services.Products.ProductFilesServices;
using DigiShop.Core.Services.Products.ProductsServices;
using DigiShop.Core.Services.Products.ReviewsServices;
using DigiShop.Core.Services.Products.UsedDiscountCodesSerVices;
using DigiShop.Core.Services.RefreshTokens;
using DigiShop.Core.Services.Sale.CartItemsServices;
using DigiShop.Core.Services.Sale.CartsServices;
using DigiShop.Core.Services.Sale.InvoicesServices;
using DigiShop.Core.Services.Users.PermissionsServices;
using DigiShop.Core.Services.Users.RolesServices;
using DigiShop.Core.Services.Users.UsersServices;
using DigiShop.Data.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddMvc();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

#region JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    var jwtScurityScheme = new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        Description = "Enter your token :",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };
    option.AddSecurityDefinition("Bearer", jwtScurityScheme);
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {jwtScurityScheme ,Array.Empty<string>() }
    });
});
#endregion

builder.Services.AddDbContext<DigiShop.Data.Context.AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DigiShopConectionString"))
.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
, ServiceLifetime.Transient);

#region UploadFileVolume
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 500_000_000; // 200 MB
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 500_000_000; // 200 MB
});
#endregion

#region Authorization
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, config =>
{
    config.Cookie.Name = "Viflix.CookieAuth";
    config.LoginPath = "/Login";
    config.LogoutPath = "/logout";
    config.SlidingExpiration = true;
    config.Cookie.MaxAge = TimeSpan.FromMinutes(60);
    config.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    config.Cookie.HttpOnly = false;
    config.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
    config.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
    config.Cookie.IsEssential = true;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    var config = builder.Configuration.GetSection("JwtSettings");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = config["Issuer"],
        ValidAudience = config["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Key"]))
    };
});
#endregion

#region GetToken
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FirstShop API", Version = "v1" });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "Add your token here : Bearer {your token}",

        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});
#endregion

builder.Services.AddSingleton(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddTransient<IUserServices, UserServices>();
builder.Services.AddTransient<IRoleServices , RoleServices>();
builder.Services.AddTransient<IPermissionServices , PermissionServices>();

builder.Services.AddTransient<ICartItemServices , CartItemServices>();
builder.Services.AddTransient<ICartServices , CartServices>();
builder.Services.AddTransient<IInvoiceServices , InvoiceServices>();

builder.Services.AddTransient<IDiscountCodeServices , DiscountCodeServices>();
builder.Services.AddTransient<IDownloadTokenServices , DownloadTokenServices>();
builder.Services.AddTransient<IOrderItemServices , OrderItemServices>();
builder.Services.AddTransient<IOrderServices , OrderServices>();
builder.Services.AddTransient<IProductFileServices , ProductFileServices>();
builder.Services.AddTransient<IProductServices , ProductServices>();
builder.Services.AddTransient<IReviewServices , ReviewServices>();
builder.Services.AddTransient<IUsedDiscountCodeServices , UsedDiscountCodeServices>();

builder.Services.AddTransient<IRefreshTokenServices , RefreshTokenServices>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
