using FluentValidation;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using MinimalAPIPeliculas.Endpoints;
using MinimalAPIPeliculas.EndPoints;
using MinimalAPIPeliculas.Entidades;
using MinimalAPIPeliculas.Repositorios;
using MinimalAPIPeliculas.Servicios;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);
//var origenesPermitidos = builder.Configuration.GetValue<string>("origenesPermitidos")!;

//var apellido = builder.Configuration.GetValue<string>("apellido");
//inicio de area de los servicios
//aqui inyeccion de despendencias

var origenesPermitidos = builder.Configuration.GetValue<string>("origenesPermitidos")!.Split(',');

builder.Services.AddCors(opciones =>
{
    opciones.AddDefaultPolicy(configuracion =>
    {
        //Configuration.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        configuracion.WithOrigins(origenesPermitidos).AllowAnyHeader().AllowAnyMethod();

    });

    //endpoint libres
    opciones.AddPolicy("libre",configuracion =>
    {
        configuracion.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
     
    });

});

builder.Services.AddOutputCache();//para activar cache y no ir siempre a ese breakpoint a consumir , sirve mucgo para los parametros

builder.Services.AddEndpointsApiExplorer();//para que swagger explorer las clases
builder.Services.AddSwaggerGen();//se llama y en el middeware se usa




//se colocan loserrvicos relacionados a los repository
builder.Services.AddScoped<IRepositorioGeneros, RepositorioGeneros>();
builder.Services.AddScoped<IRepositorioActores, RepositorioActores>();
builder.Services.AddScoped<IRepositorioPeliculas, RepositorioPeliculas>();
builder.Services.AddScoped<IRepositorioComentarios, RepositorioComentarios>();
builder.Services.AddScoped<IRepositorioProductos, RepositorioProductos>();
builder.Services.AddScoped<IRepositorioErrores, RepositorioErrores>();



////conexion de almacenadore de imagenes desde azure funciono
//builder.Services.AddScoped<IAlmacenadorArchivos, AlmacenadorArchivosAzure>();

////conexion de almacenadore de imagenes localmente
builder.Services.AddScoped<IAlmacenadorArchivos, AlmacenadorArchivosLocal>();
builder.Services.AddHttpContextAccessor();


//llamar automapper
builder.Services.AddAutoMapper(typeof(Program));

//llamar a los validadores
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddProblemDetails();



//fin de area de los servicios
var app = builder.Build();

//Inicio de area de los middleware


if (builder.Environment.IsDevelopment())//solo suarlo para ambient de desarrollo
{
    app.UseSwagger();//para usar el swagger
    app.UseSwaggerUI();
}

//app.UseExceptionHandler();

app.UseExceptionHandler(exceptionHandlerApp => exceptionHandlerApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();

        var excepcion = exceptionHandlerFeature?.Error!;

        var error = new MinimalAPIPeliculas.Entidades.Error();
        error.Fecha = DateTime.UtcNow;
        error.MensajeDeError = excepcion.Message;
        error.StackTrace = excepcion.StackTrace;

        var repositorio = context.RequestServices.GetRequiredService<IRepositorioErrores>();
        await repositorio.Crear(error);

        await TypedResults.BadRequest(new { tipo="error", mensaje="ha ocurrido un mensaje de error inesperado", estatus=500})
        .ExecuteAsync(context);   
    }));

//app.UseExceptionHandler(exceptionHandlerApp
//    => exceptionHandlerApp.Run(async context =>
//    {

//        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();

//        var excepcion = exceptionHandlerFeature?.Error!;

//        var error = new MinimalAPIPeliculas.Entidades.Error();
//        error.Fecha = DateTime.UtcNow;
//        error.MensajeDeError = excepcion.Message;
//        error.StackTrace = excepcion.StackTrace;

//        var repositorio = context.RequestServices.GetRequiredService<IRepositorioErrores>();
//        await repositorio.Crear(error);

//        await Results.BadRequest(new { tipo = "error", mensaje = "Ha ocurrido un mensaje de error inesperado", estatus = 500 }).ExecuteAsync(context);
//    }));

app.UseStatusCodePages();
app.UseStaticFiles();//para las imagenes

app.UseCors();//desde un origen distnto consumir los apis

app.UseOutputCache();//uso derl AddOutputCache


//app.MapGet("/", () => "Hello World!");

app.MapGet("/", [EnableCors(policyName: "libre")] () => "¡Hola, mundo!");

//error de ejemplo para capturar errores
app.MapGet("/error", ()
    =>
{
    throw new InvalidOperationException("error de ejemplo");
});


////imprmentar mapgrupo capitulo 54 mapgroup

////para la variable del mapgropu
//var endpointgeneros = app.MapGroup("/generos");

app.MapGroup("/generos").MapGeneros();

app.MapGroup("/actores").MapActores();

app.MapGroup("/peliculas").MapPeliculas();

app.MapGroup("/pelicula/{peliculaId:int}/comentarios").MapComentarios();

app.MapGroup("/productos").MapProductos();

//app.MapGet("/", () => apellido);

////app.MapGet("/generos", () =>
////{
////    var generos = new List<Genero>
////    {
////        new Genero
////        {
////            Id = 1,
////            Nombre = "Drama"
////        },
////         new Genero
////        {
////            Id = 2,
////            Nombre = "Acción"
////        },
////          new Genero
////        {
////            Id = 3,
////            Nombre = "Comedia"
////        },
////    };

////    return generos;
////}).CacheOutput(c=>c.Expire(TimeSpan.FromSeconds(15)));

////con exprsiones lamda luego desde el capitulo 55 se crea metodos nombrados
////app.MapGet("/generos",  async (IRepositorioGeneros repositorio) => //programacon asincrona
////endpointgeneros.MapGet("/", async (IRepositorioGeneros repositorio) => //programacon asincrona
////{

////    return await repositorio.ObtenerTodos();

////}).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("generos-get"));

////lo pasamos a la clase GnerosEndPoints
//endpointgeneros.MapGet("/", ObtenerGeneros)
//    .CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("generos-get"));



////retornar porId
////con exprsiones lamda luego desde el capitulo 55 se crea metodos nombrados
////endpointgeneros.MapGet("/{id:int}", async (int id, IRepositorioGeneros repositorio) => //programacon asincrona
////{
////    var genero = await repositorio.ObtenerPorId(id);

////    if (genero is null)
////    {
////        return Results.NotFound();
////    }

////    return Results.Ok(genero);

////});

////lo pasamos a la clase GnerosEndPoints
//endpointgeneros.MapGet("/{id:int}", ObtenerGeneneroPorId);


////fin de area de los middleware}

////endpointgeneros.MapPost("/", async (Genero genero,
////    IRepositorioGeneros repositorio,
////    IOutputCacheStore outputCacheStore) =>
////{
////    var id = await repositorio.Crear(genero);
////    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea d einmediato
////    return TypedResults.Created($"/generos/{id}", genero);
////});

////lo pasamos a la clase GnerosEndPoints
//endpointgeneros.MapPost("/", CrearGenero);


////endpointgeneros.MapPut("/{id:int}", async (int id, Genero genero, IRepositorioGeneros repositorio,
////    IOutputCacheStore outputCacheStore) =>
////{
////    var existe = await repositorio.Existe(id);

////    if (!existe)
////    {
////        return Results.NotFound();
////    }

////    await repositorio.Actualizar(genero);
////    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
////    return Results.NoContent();
////});

////lo pasamos a la clase GnerosEndPoints
//endpointgeneros.MapPut("/{id:int}", ActualizarGenero);

////endpointgeneros.MapDelete("/{id:int}", async (int id, IRepositorioGeneros repositorio,
////    IOutputCacheStore outputCacheStore) =>
////{
////    var existe = await repositorio.Existe(id);

////    if (!existe)
////    {
////        return Results.NotFound();
////    }

////    await repositorio.Borrar(id);
////    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
////    return Results.NoContent();
////});

////app.Run();

////lo pasamos a la clase GnerosEndPoints
//endpointgeneros.MapDelete("/{id:int}", BorrarGenero);

app.Run();


////capitulo 55: para que las personas sepan que esperar y documentar para los desarrolladores en swagger

////con exprsiones lamda luego desde el capitulo 55 se crea metodos nombrados

////endpointgeneros.MapGet("/", async (IRepositorioGeneros repositorio) => //programacon asincrona
////{

////    return await repositorio.ObtenerTodos();

////}).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("generos-get"));

//static async Task<Ok<List<Genero>>> ObtenerGeneros (IRepositorioGeneros repositorio)
//{
//    var generos =await repositorio.ObtenerTodos();
//    return TypedResults.Ok(generos);
//}


//////retornar porId antiguo
//////con exprsiones lamda luego desde el capitulo 55 se crea metodos nombrados
//////endpointgeneros.MapGet("/{id:int}", async (int id, IRepositorioGeneros repositorio) => //programacon asincrona
//////{
//////    var genero = await repositorio.ObtenerPorId(id);

//////    if (genero is null)
//////    {
//////        return Results.NotFound();
//////    }

//////    return Results.Ok(genero);

//////});

//static async Task<Results<Ok<Genero>,NotFound>> ObtenerGeneneroPorId( IRepositorioGeneros repositorio,int id) 
//{
//    var genero = await repositorio.ObtenerPorId(id);

//    if (genero is null)
//    {
//        return TypedResults.NotFound();
//    }

//    return TypedResults.Ok(genero);

//}

////ver cap 55
//static async Task<Created<Genero>>  CrearGenero(Genero genero, IRepositorioGeneros repositorio,
//    IOutputCacheStore outputCacheStore)
//{
//    var id = await repositorio.Crear(genero);
//    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea d einmediato
//    return TypedResults.Created($"/generos/{id}", genero);
//}

/////actualizar
//static async Task<Results<NoContent,NotFound>> ActualizarGenero(int id, Genero genero, 
//                                    IRepositorioGeneros repositorio,
//                                    IOutputCacheStore outputCacheStore)
//{
//        var existe=await repositorio.Existe(id);

//        if (!existe)
//        {
//            return TypedResults.NotFound();
//        }

//        await repositorio.Actualizar(genero);
//        await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
//        return TypedResults.NoContent();
//}

//static async Task<Results<NoContent,NotFound>>  BorrarGenero(int id, IRepositorioGeneros repositorio,
//   IOutputCacheStore outputCacheStore) 
//{
//    var existe = await repositorio.Existe(id);

//    if (!existe)
//    {
//        return TypedResults.NotFound();
//    }

//    await repositorio.Borrar(id);
//    await outputCacheStore.EvictByTagAsync("generos-get", default);//limoiando cache para que al hacer insert se vea de inmediato
//    return TypedResults.NoContent();
//}