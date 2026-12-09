using InvoiceDemo.Models;
using InvoiceDemo.Services;

namespace InvoiceDemo.Tests;

public class InvoiceServiceTests
{
    [Fact]
    public void Create_ComputesSubtotalTaxAndTotal()
    {
        var service = new InMemoryInvoiceService();
        var invoice = service.Create(new CreateInvoiceRequest("Demo Customer", new DateOnly(2026, 1, 15),
            [new InvoiceLineRequest("Notebook", 2, 10m), new InvoiceLineRequest("Pen", 3, 2m)]));

        Assert.Equal(26m, invoice.Subtotal);
        Assert.Equal(2.34m, invoice.Tax);
        Assert.Equal(28.34m, invoice.Total);
        Assert.StartsWith("INV-", invoice.InvoiceNumber);
    }

    [Fact]
    public void Create_RejectsEmptyLines()
    {
        var service = new InMemoryInvoiceService();
        Assert.Throws<ArgumentException>(() => service.Create(
            new CreateInvoiceRequest("Demo Customer", new DateOnly(2026, 1, 15), [])));
    }

    [Fact]
    public void Delete_RemovesExistingInvoice()
    {
        var service = new InMemoryInvoiceService();
        var invoice = service.Create(new CreateInvoiceRequest("Demo", new DateOnly(2026, 1, 15),
            [new InvoiceLineRequest("Service", 1, 50m)]));

        Assert.True(service.Delete(invoice.Id));
        Assert.Null(service.GetById(invoice.Id));
    }
}
