using Microsoft.EntityFrameworkCore;
using TarefaFAcebookApi.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend",
        policy =>
        {
            policy.WithOrigins("http://127.0.0.1:5500") // URL do seu frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddDbContext<FacebookContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("PermitirFrontend");

app.UseStaticFiles(); // Serve arquivos da pasta wwwroot (pasta padrão para arquivos estáticos)

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Comente enquanto testa com HTTP para evitar redirecionamento
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
