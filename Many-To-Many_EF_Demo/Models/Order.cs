using System.ComponentModel.DataAnnotations;

namespace Many_To_Many_EF_Demo.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string CustomerName { get; set; }

        public DateOnly OrderDate {  get; set; }

        public ICollection<BookOrder> BookOrders { get; set; }
    }
}
