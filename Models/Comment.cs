using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int? StockId { get; set; } // DB için: comment.StockId = 5;
        public Stock? Stock { get; set; }  //navigation property. Kod için: comment.Stock.CompanyName ✅ 

        public string? UserId { get; set; } // DB için: comment.UserId = "1234";
        public AppUser? User { get; set; } //navigation property. Kod için: comment
    }
}