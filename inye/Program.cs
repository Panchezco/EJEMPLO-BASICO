using Microsoft.EntityFrameworkCore;
using inye.Data;
using inye.Services;

var builder = WebApplication.CreateBuilder(args);


// DB en memoria
builder.Services.AddDbContext<ApiContext>(
    opt => opt.UseInMemoryDatabase("Email")
    );
// "Builder.services" : es un metodo para registrar servicios 
//  Registra un DbContext en el contenedor de servicios.
// un dbcontext es una clase que maneja la conexion a la base de datos
// "AddDbContext<ApiContext>" : registra el contexto de la base de datos llamado ApiContext
//  Sirve para configurar cómo se conecta el DbContext.

builder.Services.AddControllers();

// Controllers
// Swagger
builder.Services.AddEndpointsApiExplorer();
object swaggerGen = builder.Services.AddSwaggerGen();

// registra la regla de que crear cuando alguiien lo pida
builder.Services.AddTransient<IEmailSenderService, EmailSenderService>();
builder.Services.AddTransient<IEmailReaderService, EmailReaderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
