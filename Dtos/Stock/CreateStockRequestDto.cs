using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Stock
{
    public class CreateStockRequestDto
    {
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        public decimal Purchase { get; set; }

        public decimal LastDiv { get; set; }

        public string Industry { get; set; } = string.Empty;

        [Range(0, long.MaxValue, ErrorMessage = "MarketCap must be a non-negative value.")]
        [Required(ErrorMessage = "MarketCap is required.")]
        public long MarketCap { get; set; }

    }
}