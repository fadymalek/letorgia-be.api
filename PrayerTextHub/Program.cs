using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.MappingProfiles;
using PrayerTextHub.Application.Services.ServicesImplemenation;
using PrayerTextHub.Application.Services.ServicesImplemenation.serviceheader;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesheader;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServicesHeader;
using PrayerTextHub.Application.Services.ServicesInterface.SerciesProperties;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Helpers;
using PrayerTextHub.Infrastructure;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        builder =>
        {

            //you can configure your custom policy
            builder.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
        });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Add JWT Authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by space and your token in the text input below.\n\nExample: 'Bearer 12345abcdef'",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//builder.Services.AddTransient(typeof(IBaseRepository<>) , typeof(BaseRepository<>));
builder.Services.AddTransient< IUnitOfWork, UnitOfWork >();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddScoped<IPrayerService, PrayerService>();

builder.Services.AddScoped<IPrayBelongToService, PrayBelongToService>();
builder.Services.AddScoped<IPrayTypeService, PrayTypeService>();
builder.Services.AddScoped<ITuneService, TuneService>();
builder.Services.AddScoped<IChristDateService, ChristDateService>();
builder.Services.AddScoped<ICopticDateService, CopticDateService>();
builder.Services.AddScoped<IWeekDayService, WeekDayService>();
builder.Services.AddScoped<IOccasionService, OccasionService>();
builder.Services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();
builder.Services.AddScoped<IDedicationEventService, DedicationEventService>();
builder.Services.AddScoped<IRelatedToSaintService, RelatedToSaintService>();
builder.Services.AddScoped<IRelatedTopicService, RelatedTopicService>();
builder.Services.AddScoped<IHistoricalDateService, HistoricalDateService>();
builder.Services.AddScoped<IPrayerActionService, PrayerActionService>();
builder.Services.AddScoped<ISourceService, SourceService>();
builder.Services.AddScoped<IPrayerRitualService, PrayerRitualService>();
builder.Services.AddScoped<IPrayerAttachmentService, PrayerAttachmentService>();
builder.Services.AddScoped<IPrayerExplanationService, PrayerExplanationService>();
builder.Services.AddScoped<IPrayerContemplationService, PrayerContemplationService>();
builder.Services.AddScoped<IPrayerWitnessService, PrayerWitnessService>();
builder.Services.AddScoped<IAdditionalInformationService, AdditionalInformationService>();
builder.Services.AddScoped<ITextService, TextService>();
builder.Services.AddScoped<IWordPropertyService, WordPropertyService>();
builder.Services.AddScoped<ICriticizeService, CriticizeService>();
builder.Services.AddScoped<IPrayerNameService, PrayerNameService>();

// for identity JWT
builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

builder.Services.AddIdentity<ApplicationUser,IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
                .AddJwtBearer(o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.SaveToken = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = builder.Configuration["JWT:Issuer"],
                        ValidAudience = builder.Configuration["JWT:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
                    };
                });

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PrayerTextHub", Version = "v1" });
});

//builder.Services.AddControllers()
//            .AddJsonOptions(options =>
//            {
//                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
//                options.JsonSerializerOptions.WriteIndented = true;  // Optional, for pretty-printing
//            });
var app = builder.Build();
app.UseCors();



using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    // Here is the migration executed
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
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
