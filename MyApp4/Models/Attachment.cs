namespace MyApp4.Models
{
    public class Attachment
    {

        public int Id { get; set; }
        public String UrlImage { get; set; }
        
        public int ItemId { get; set; }
        public Item item { get; set; }


    }
}
