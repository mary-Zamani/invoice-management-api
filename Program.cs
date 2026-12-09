using InvoiceDemo.Models;
using InvoiceDemo.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IInvoiceService, InMemoryInvoiceService>();

var app = builder.Build();
app.MapGet("/", () => Results.Ok(new { name = "InvoiceDemo API", docs = "Use the endpoints below." }));
app.MapGet("/api/invoices", (IInvoiceService service) => Results.Ok(service.GetAll()));
app.MapGet("/api/invoices/{id:int}", (int id, IInvoiceService service) =>
    service.GetById(id) is { } invoice ? Results.Ok(invoice) : Results.NotFound());
app.MapPost("/api/invoices", (CreateInvoiceRequest request, IInvoiceService service) =>
{
    try
    {
        var invoice = service.Create(request);
        return Results.Created($"/api/invoices/{invoice.Id}", invoice);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});
app.MapDelete("/api/invoices/{id:int}", (int id, IInvoiceService service) =>
    service.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public partial class Program { }
