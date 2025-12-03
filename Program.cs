using Microsoft.EntityFrameworkCore;
using StudentProfileManagement.Data;
using StudentProfileManagement.Data.Repositories;
using StudentProfileManagement.Services;

/// <summary>
/// Program.cs - Application entry point and configuration
/// This file configures services, middleware, and the HTTP request pipeline
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// DEPENDENCY INJECTION CONFIGURATION
// ============================================================================
// Services are registered here and injected into controllers/services via constructor
// This implements the Dependency Inversion Principle (SOLID)

// Add MVC Controllers with Views
// This enables the MVC pattern for the application
builder.Services.AddControllersWithViews();

// ============================================================================
// DATABASE CONFIGURATION
// ============================================================================
// Register Entity Framework Core DbContext
// Scoped lifetime: one instance per HTTP request
// This ensures each request gets its own database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Enable retry on failure for resilience
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()
    )
);

// ============================================================================
// REPOSITORY REGISTRATION
// ============================================================================
// Register repositories with Scoped lifetime
// Scoped: created once per request, shared across the request
// This is appropriate for database operations
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();

// ============================================================================
// SERVICE REGISTRATION
// ============================================================================
// Register business logic services
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IImageService, ImageService>();

// ============================================================================
// CACHING CONFIGURATION
// ============================================================================
// Add memory cache for performance optimization
// Used to cache frequently accessed data like subjects
builder.Services.AddMemoryCache();

// Add response caching middleware
// Caches HTTP responses to reduce server load
builder.Services.AddResponseCaching();

// ============================================================================
// API DOCUMENTATION (SWAGGER)
// ============================================================================
// Add Swagger for API documentation and testing
// Only enabled in development for security
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Student Profile Management API",
        Version = "v1",
        Description = "RESTful API for managing student profiles"
    });
});

// ============================================================================
// BUILD THE APPLICATION
// ============================================================================
var app = builder.Build();

// ============================================================================
// HTTP REQUEST PIPELINE CONFIGURATION
// ============================================================================
// Middleware is executed in the order it's added
// Each middleware can process the request and/or response

// Configure the HTTP request pipeline based on environment
if (!app.Environment.IsDevelopment())
{
    // Production: Use generic error page
    app.UseExceptionHandler("/Home/Error");
    
    // HSTS: HTTP Strict Transport Security
    // Forces browsers to use HTTPS
    app.UseHsts();
}
else
{
    // Development: Show detailed error pages
    app.UseDeveloperExceptionPage();
    
    // Enable Swagger UI for API testing
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Profile API V1");
    });
}

// Redirect HTTP to HTTPS for security
app.UseHttpsRedirection();

// Serve static files (CSS, JS, images) from wwwroot
app.UseStaticFiles();

// Enable routing - matches URLs to controllers/actions
app.UseRouting();

// Enable response caching middleware
app.UseResponseCaching();

// Authorization middleware (for future authentication)
app.UseAuthorization();

// ============================================================================
// ROUTE CONFIGURATION
// ============================================================================
// Map controller routes using convention-based routing
// Pattern: {controller=Student}/{action=Index}/{id?}
// Default: StudentController.Index()
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Index}/{id?}");

// ============================================================================
// RUN THE APPLICATION
// ============================================================================
app.Run();

