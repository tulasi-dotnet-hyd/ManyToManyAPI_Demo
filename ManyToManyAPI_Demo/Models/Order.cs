using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        //one can order many books
        public ICollection<Book> Books { get; set; }=new List<Book>();

    }
}
