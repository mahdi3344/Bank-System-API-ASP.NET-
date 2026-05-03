using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Server_Side_Bank_System.Security.Authorization;
using Server_Side_Bank_System.Security.Authorization.Account;
using Server_Side_Bank_System.Security.Authorization.Card;
using Server_Side_Bank_System.Security.Authorization.Customer;
using Server_Side_Bank_System.Security.Authorization.Employee;
using Server_Side_Bank_System.Security.Authorization.User;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["JWTKEY"];

        if (string.IsNullOrEmpty(jwtKey))
        {
            throw new Exception("JWT Key is missing!");
        }

        Console.WriteLine(jwtKey);

        // TokenValidationParameters define what "valid token" means for this API.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Ensures the token was issued by a trusted issuer value.
            ValidateIssuer = true,

            // Ensures the token was intended for this API (audience check).
            ValidateAudience = true,

            // Ensures the token has not expired.
            ValidateLifetime = true,

            // Ensures the token's signature matches the signing key (prevents forgery).
            ValidateIssuerSigningKey = true,

            // Must match the issuer used when generating the JWT in the login endpoint.
            ValidIssuer = "BankApi",

            // Must match the audience used when generating the JWT in the login endpoint.
            ValidAudience = "BankApiUsers",

            // The symmetric secret key used to validate the token signature.
            // This MUST be the same key used to sign tokens during login.


            //IssuerSigningKey = new SymmetricSecurityKey(
            //    Encoding.UTF8.GetBytes("THIS_IS_A_VERY_SECRET_KEY_123456")),

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero // ✅ IMPORTANT 
            /* Default JWT ClockSkew is still allowing expired tokens: Even if exp is 10 seconds, 
             ASP.NET Core JWT validation often allows a grace period (ClockSkew).
             So your API might still accept the token and return 200, not 401.
             */



        };
    });






// ===============================
// 2) Authorization (Updated)
// ===============================
//
// This enables authorization features such as:
// - [Authorize]
// - [Authorize(Roles="Admin")]
// - [Authorize(Policy="StudentOwnerOrAdmin")]

builder.Services.AddAuthorization(options =>
{
    // Ownership policy: Student can access only their own record, Admin can access any record.
    options.AddPolicy("AdminOrUserPolicy", policy =>
        policy.Requirements.Add(new AdminOrUserRequirment()));
});

builder.Services.AddAuthorization(options =>
{
    // Ownership policy: Student can access only their own record, Admin can access any record.
    options.AddPolicy("AdminOrEmployeePolicy", policy =>
        policy.Requirements.Add(new AdminOrEmployeeRequirement()));
});

builder.Services.AddAuthorization(options =>
{
    // Ownership policy: Student can access only their own record, Admin can access any record.
    options.AddPolicy("AdminOrCustomerPolicy", policy =>
        policy.Requirements.Add(new AdminOrCustomerRequirement()));
});


builder.Services.AddAuthorization(options =>
{
    // Ownership policy: Student can access only their own record, Admin can access any record.
    options.AddPolicy("AdminOrAccountPolicy", policy =>
        policy.Requirements.Add(new AdminOrAccountRequirement()));
});

builder.Services.AddAuthorization(options =>
{
    // Ownership policy: Student can access only their own record, Admin can access any record.
    options.AddPolicy("AdminOrCardOwnerPolicy", policy =>
        policy.Requirements.Add(new AdminOrCardOwnerRequirement()));
});

// Register the policy handler that contains the ownership logic.
builder.Services.AddSingleton<IAuthorizationHandler, AdminOrUserHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AdminOrEmployeeHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AdminOrCustomerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AdminOrAccountHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AdminOrCardOwnerHandler>();






builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthLimiter", httpContext =>
    {
        var userId = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var key = userId ?? ip;

        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: key,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});





//       [Authorize(Policy = Policies.AdminOnly)]


//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy(Policies.AdminOnly, policy =>
//        policy.RequireRole(Roles.Admin));

//    options.AddPolicy(Policies.EmployeeOnly, policy =>
//        policy.RequireRole(Roles.Employee));

//    options.AddPolicy(Policies.CustomerOnly, policy =>
//        policy.RequireRole(Roles.Customer));
//});



// Configure Swagger generation and add JWT support to Swagger UI.
// This makes Swagger show the "Authorize" button and allows sending Bearer tokens.
builder.Services.AddSwaggerGen(options =>
{
    // Define the "Bearer" security scheme.
    // Swagger will use it to display an input box for Authorization header.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        // The header name where the JWT should be placed.
        Name = "Authorization",

        // HTTP authentication scheme (Authorization header).
        Type = SecuritySchemeType.Http,

        // The scheme name must be "Bearer" for JWT Bearer tokens.
        Scheme = "Bearer",

        // Optional, but helps documentation and UI.
        BearerFormat = "JWT",

        // Token is sent in the request header.
        In = ParameterLocation.Header,

        // Instruction shown in Swagger UI.
        Description = "Enter: Bearer {your JWT token}"
    });

    // Apply the Bearer scheme globally so secured endpoints in Swagger
    // can automatically include the Authorization header after you authorize.
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                // Reference the security scheme defined above by its Id: "Bearer".
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },

            // No specific scopes are required for JWT Bearer in this setup.
            new string[] {}
        }
    });
});



// Redirection to HTTPS is a common security best practice for APIs, ensuring that all communication is encrypted.

builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 443;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("BankAPICORSPolicy", policy =>
    {
        policy
            .WithOrigins(

                "https://localhost:7217",
                "http://localhost:5215"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});





// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// HSTS (Production only)
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseCors("BankAPICORSPolicy");

app.UseRateLimiter();

app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("Too many requests. Please try again later For The Bank System PLease Try again after 1 Minute.");
    }
});


app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();

app.Run();
