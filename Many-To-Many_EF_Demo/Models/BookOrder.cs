using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_To_Many_EF_Demo.Models
{
    [PrimaryKey(nameof(BookId),nameof(OrderId))]
    public class BookOrder
    {
       
        
        public int BookId { get; set; }
        
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        [ForeignKey("BookId")]
        public Book Book { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        
    }
}
