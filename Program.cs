using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Studenti_evidenciaja.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Swagger
// U swaggeru da bi koristili autorizaciju potrebno je dodati podrsku za logovanje
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Studenti API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Unesi: Bearer {token}"
    });

      // Kažemo Swagger-u da za endpoint-e traži Bearer šemu
    c.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer")] = new List<string>()
    });

});


// Dajemo mogucnost da mapiramo kontrolere.
builder.Services.AddConnections();

// Izvlacimo connectionString iz appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Dodavanje kontekstu da kotisti pri svakom logovanjem konekcijoni string da bi znao kako da se poveze sa bazom
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)));

// Iz appsettings.json-a uzimamo detalje koji su nam potrebni za kreiranje tokena
var jwtSection = builder.Configuration.GetSection("Jwt");
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];
var key = jwtSection["Key"];
var keyBytes = Encoding.UTF8.GetBytes(key);

// AddAuthentication(JwtBearerDefaults.AuthenticationScheme) - govorimo zapravo koju vrstu autentikacije koristimo. U nasem slucaju JWT
// AddJwtBearer - dodajemo detalje u samom tokenu, to su detalji u payloadu (issuer, audience...) i koj kljuc se koristi za validiranje tokena 
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30*60) 
        };
    });

// dajemo mogucnost za autentifikaciju u nasoj aplikaciji
builder.Services.AddAuthorization();
builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    //Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Mapiramo kontrolere
app.MapControllers();

// zahtevamo autentifikaciju u nasoj aplikaciji
app.UseAuthentication();
app.UseAuthorization(); 

app.UseHttpsRedirection();

app.Run();
