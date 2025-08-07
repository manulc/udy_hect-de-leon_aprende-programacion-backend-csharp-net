using _02_api_rest_backend.Automappers;
using _02_api_rest_backend.DTOs;
using _02_api_rest_backend.Models;
using _02_api_rest_backend.Repository;
using _02_api_rest_backend.Services;
using _02_api_rest_backend.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

/*
    Tipos de Inyección de Dependencias:
    - Singleton: Se crea una única instancia global para todos los clientes o ámbitos y siempre se inyecta esa misma instancia en cada solicitud de cada cliente o ámbito.
    - Scoped: Se crea y se inyecta una nueva instancia por cada cliente o ámbito, es decir, cada cliente o ámbito va a tener su propia instancia pero esta instancia es diferente entre clientes o ámbitos.
    - Transient Se crea y se inyecta una nueva instancia por cada petición independientemente del cliente o ámbito, es decir, siempre se crea una nueva instancia por cada nueva solicitud o petición:
*/

// Servicios.
// Crea un Singleton de la implementación PersonService para ser inyectado en aquellos componentes donde se utilice la interfaz IPersonService.
//builder.Services.AddSingleton<IPersonService, PersonService1>();
//builder.Services.AddSingleton<IPersonService, PersonService2>();

// A partir de .NET 8, se agregó la Inyección de Dependencias por clave. De esta forma, podemos tener varias implementaciones para una misma interfaz y podemos inyectar la
// aquella que queramos mediante su clave. 
builder.Services.AddKeyedSingleton<IPersonService, PersonService1>("personService1");
builder.Services.AddKeyedSingleton<IPersonService, PersonService2>("personService2");

builder.Services.AddKeyedSingleton<IRandomService, RandomService>("randomSingleton");
builder.Services.AddKeyedScoped<IRandomService, RandomService>("randomScoped");
builder.Services.AddKeyedTransient<IRandomService, RandomService>("randomTransient");

builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddKeyedScoped<ICommonService<BeerDTO, BeerRequestDTO>, BeerService>("beerService");

// Repositorios.
builder.Services.AddKeyedScoped<ICommonRepository<Beer>, BeerRepository>("beerRepository");

// Creamos un cliente Http para ser inyectado en el servicio de la interfaz IPostService cuya implementación es PostService.
// Nota: La creación de un cliente Http debe ir siempre debajo de la creación de la dependencia del servicio donde se va a ser usado.
builder.Services.AddHttpClient<IPostService, PostService>(conf =>
{
    // builder.Configuration["BaseUrlPosts"] -> Obtenemos el valor de la propiedad personalizada "BaseUrlPosts" del archivo de configuración de la aplicación "appsettings.json".
    // Con "!" indicamos al compilador que estamos seguros de que el dato no es nulo.
    conf.BaseAddress = new Uri(builder.Configuration["BaseUrlPosts"]!);
});

// Creamos un conexto para Entity Framework, a partir de la clase StoreConext, para la Inyección de Dependencias.
// builder.Configuration.GetConnectionString("StoreConnection") -> Obtiene el valor de la propiedad StoreConnection definida en el archivo de configuración de la aplicación "appsettings.json".
builder.Services.AddDbContext<StoreContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection")));

// Validadores.
// Para la Inyección de Dependencias de nuestro validador BeerValidator que valida los campos del DTO BeerRequestDTO.
builder.Services.AddScoped<IValidator<BeerRequestDTO>, BeerValidator>();

// Mappers.
// Agregamos nuestro mapper personalizado MappingProfile.
builder.Services.AddAutoMapper(typeof(MappingProfile));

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

app.UseAuthorization();

app.MapControllers();

app.Run();
