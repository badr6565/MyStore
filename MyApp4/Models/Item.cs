namespace MyApp4.Models
{
    public class Item
    {
        public int Id { get; set; }

        public String? Name { get; set; } 

        public double Price { get; set; }

        public int CategoryId { get; set; }
        public  Category? Category { get; set; } 


        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();





    }
}
