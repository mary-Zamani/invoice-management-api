namespace InvoiceDemo.Models;

public sealed record InvoiceLineRequest(string Description, int Quantity, decimal UnitPrice);
public sealed record CreateInvoiceRequest(string CustomerName, DateOnly IssueDate, IReadOnlyList<InvoiceLineRequest>? Lines);
public sealed record InvoiceLine(string Description, int Quantity, decimal UnitPrice, decimal LineTotal);
public sealed record Invoice(int Id, string InvoiceNumber, string CustomerName, DateOnly IssueDate,
    IReadOnlyList<InvoiceLine> Lines, decimal Subtotal, decimal Tax, decimal Total);
