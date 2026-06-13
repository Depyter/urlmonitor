using backend.Contexts;
using backend.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<StatusMonitorContext>(opts => opts.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (ex is DbUpdateException { InnerException: PostgresException pg })
        {
            context.Response.StatusCode = pg.SqlState switch
            {
                // we love magic numbers now don't we?
                "23505" => StatusCodes.Status409Conflict,      // unique violation
                "23503" => StatusCodes.Status400BadRequest,    // foreign key violation
                "23502" => StatusCodes.Status400BadRequest,    // not null violation
                _ => StatusCodes.Status500InternalServerError  // something bad happened
            };
            await context.Response.WriteAsJsonAsync(new { error = pg.MessageText });
            return;
        }

        await context.Response.WriteAsJsonAsync(new { error = "Unexpected error occuurred." });
        return;
    });
});

app.MapPost("/api/monitor", async (MonitorDTO monitor, StatusMonitorContext db, CancellationToken ct) =>
{
    var newMonitor = new Monitors
    {
        Url = monitor.Url,
        AddedAt = monitor.AddedAt
    };
    db.Monitors.Add(newMonitor);
    await db.SaveChangesAsync(cancellationToken: ct);
    return Results.Created($"/monitor/{monitor.Url}", monitor);

}).WithName("MonitorNewUrl");

app.Run();

record MonitorDTO(string Url, DateTime AddedAt);
