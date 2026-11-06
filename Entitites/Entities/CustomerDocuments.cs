namespace Entities.Entities
{
    public class CustomerDocuments
    {
        public int CustomerId { get; set; }
        public int DocumentId { get; set; }

        public Customer customer { get; set; } = null!;
        public Document document { get; set; } = null!;

    }
}
