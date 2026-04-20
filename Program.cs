using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

string cn = builder.Configuration.GetConnectionString("cn");

using (SqlConnection con = new SqlConnection(cn))
{
    con.Open();
    Console.WriteLine("Conexión exitosa a SQL Server");
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
