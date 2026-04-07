namespace MyApp4.Models
{
    public class Category
    {
        public int Id { get; set; }
        public String? Name { get; set; }

        public  ICollection<Item> Items { get; set; }
    }
}
