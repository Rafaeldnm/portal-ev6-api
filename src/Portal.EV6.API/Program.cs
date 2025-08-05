using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Portal.EV6.Aplicacao.Autenticacoes.Profiles;
using Portal.EV6.Aplicacao.Autenticacoes.Servicos;
using Portal.EV6.Aplicacao.Autenticacoes.Servicos.Interfaces;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Profiles;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos;
using Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos.Interfaces;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;
using Portal.EV6.Dominio.GestaoOrcamentaria.Interfaces;
using Portal.EV6.Dominio.Interfaces;
using Portal.EV6.Infra.Data;
using Portal.EV6.Infra.GestaoOrcamentaria;
using Portal.EV6.Infra.GestaoOrcamentaria.Repositorios;
using Portal.EV6.Infra.Repositorios;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // <--- PascalCase ativado
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// Configuração do banco de dados MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PortalEV6Context>(options =>
   options.UseMySql(connectionString, 
        ServerVersion.AutoDetect(connectionString),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure()));

builder.Services.AddDbContext<PortalEV6ContextGestaoOrcamentaria>(options =>
   options.UseMySql(connectionString,
        ServerVersion.AutoDetect(connectionString),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure()));

// AutoMapper
builder.Services.AddAutoMapper(typeof(AutenticacoesProfile).Assembly);
builder.Services.AddAutoMapper(typeof(GestaoInvestimentosProfile).Assembly);

// HttpClient
builder.Services.AddHttpClient();

// Injeção de Dependência - Autenticação
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();

// Injeção de Dependência - Gestão de Investimentos
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IInvestimentoRepositorio, InvestimentoRepositorio>();
builder.Services.AddScoped<ICategoriasAppServico, CategoriasAppServico>();
builder.Services.AddScoped<IInvestimentosAppServico, InvestimentosAppServico>();

// Injeção de Dependência - Gestão Orçamentária
builder.Services.AddScoped<IAtividadeService, AtividadeService>();
builder.Services.AddScoped<IAtividadeRepositorio, AtividadeRepositorio>();


// Configuração do JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"] ?? throw new Exception("JWT Secret não configurado"));

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowPortalEV6", policy =>
    {
        policy.WithOrigins(
                "http://localhost:54074",  // Porta atual do frontend
                "http://localhost:4200",   // Porta padrão do Angular
                "http://127.0.0.1:54074", 
                "http://127.0.0.1:4200"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Portal EV6 API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseCors("AllowPortalEV6");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
