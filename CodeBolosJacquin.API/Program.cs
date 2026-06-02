using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// pegando a connection string:

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//registrando o DbContext
builder.Services.AddDbContext<BolosJacquinContext>(options => 
options.UseSqlServer(connectionString));


//registrando as dependencias (injetando as dependencias)
builder.Services.AddScoped<IBoloRepository, BoloRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>(); //**esse foi adicionado para o login

//Configurar a politica de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy => //nome da politica: permita o react
    {
        //policy.AllowAnyOrigin() //permitir que qualquer dominio acesse(não adequeado)
        policy.WithOrigins("http://localhost:5173") //permite origens que sejam dessa e especifico: 5173, mais segura
        .AllowAnyHeader()
        .AllowAnyMethod(); //permite qualquer metodo é possivel; get, post, delete..(lembrando, somente daquela origem: 5173)
    });
});

// Add Serialização para evitar erros de ciclo.
//serve para evitar erros ao cadastrar itens, pois quando tem um relacionamento entre entidades, pode ocorrer um ciclo infinito de referência,
//onde uma entidade referencia outra e vice-versa, causando um erro de serialização.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });


// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add autenticação com Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Coloque seu Bearer {token}"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});


//Habilitando autenticação via JWT.
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

//lembre de dar ctlr + . em cima de JwtBearerDefaults, TokenValidationParameters e SymmetricSecurityKey e clique em using... para adicionar as referências necessárias
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Ativar a exibição do Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}


// CONFIGURAR UMA ROTA ESTÁTICA PARA ACESSAR OS ARQUIVOS DE IMAGENS:
//**pegando no ambiente do computador: Environment.ContentRootPath
//na pasta local chamada: "Upload"
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "Upload");
//verificar se pasta existe, se não ele cria automaticamente(no caminho uploadsPath):
Directory.CreateDirectory(uploadsPath);
//colocar o directorio em uso:
//como vamos utilizar a rota?
//http://localhost:numeroDaPorta/Uploads/nomeDoArquivo.png
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),

    RequestPath = "/Uplodas"
});


// Aplicar a politica de CORS:
app.UseCors("AllowReact"); //aplicando e passando o nome da nossa politica "AllowReact"

app.UseHttpsRedirection();

//disponibilizando o uso de autenticação:
app.UseAuthentication(); //autenticação deve vir antes da autorização, ELA deve estar entre UseAuthentication e UseAuthorization.

app.UseAuthorization();

app.MapControllers();

app.Run();
