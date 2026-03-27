namespace Crud.Domain.Entities;

public sealed class Document
{
    public int Id { get; set; }
    public DateTime IssueDate { get; set; }
    public string Number { get; set; } = null!;
    public DocumentType Type { get; set; }
    public Person Person { get; set; } = null!;
}