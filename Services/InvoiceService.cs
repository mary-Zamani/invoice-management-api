using InvoiceDemo.Models;

namespace InvoiceDemo.Services;

public interface IInvoiceService
{
    IReadOnlyCollection<Invoice> GetAll();
    Invoice? GetById(int id);
    Invoice Create(CreateInvoiceRequest request);
    bool Delete(int id);
}

public sealed class InMemoryInvoiceService : IInvoiceService
{
    private readonly Dictionary<int, Invoice> _invoices = new();
    private int _nextId = 1;

    public IReadOnlyCollection<Invoice> GetAll() => _invoices.Values.OrderBy(x => x.Id).ToArray();
    public Invoice? GetById(int id) => _invoices.GetValueOrDefault(id);

    public Invoice Create(CreateInvoiceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
            throw new ArgumentException("Customer name is required.");
        if (request.Lines is null || request.Lines.Count == 0)
            throw new ArgumentException("At least one invoice line is required.");

        var lines = request.Lines.Select(line =>
        {
            if (string.IsNullOrWhiteSpace(line.Description))
                throw new ArgumentException("Each line needs a description.");
            if (line.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            if (line.UnitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative.");
            return new InvoiceLine(line.Description.Trim(), line.Quantity, line.UnitPrice,
                decimal.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero));
        }).ToArray();

        var subtotal = lines.Sum(x => x.LineTotal);
        const decimal taxRate = 0.09m; // Demo tax rate; adjust to local rules before real use.
        var tax = decimal.Round(subtotal * taxRate, 2, MidpointRounding.AwayFromZero);
        var id = _nextId++;
        var invoice = new Invoice(id, $"INV-{DateTime.UtcNow:yyyy}-{id:0000}",
            request.CustomerName.Trim(), request.IssueDate, lines, subtotal, tax, subtotal + tax);
        _invoices.Add(id, invoice);
        return invoice;
    }

    public bool Delete(int id) => _invoices.Remove(id);
}
