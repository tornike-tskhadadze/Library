namespace Crud.Domain.Entities
{
    public sealed class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public ICollection<Document>? Documents { get; set; }
    }
}
