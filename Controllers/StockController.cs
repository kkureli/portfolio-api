using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IStockRepository _stockRepository;


        public StockController(ApplicationDBContext context, IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
            _context = context;
        }

        // GET: api/stock
        [HttpGet]
        public async Task<ActionResult<List<StockDto>>> GetStocks([FromQuery] QueryObject query)
        {
            var stocks = await _stockRepository.GetAllStocksAsync(query);

            var stocksDto = stocks
                .Select(stock => stock.ToStockDto())
                .ToList();

            return Ok(stocksDto);
        }


        // GET: api/stock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StockDto>> GetStockById(int id)
        {
            var stock = await _stockRepository.GetStockByIdAsync(id);

            if (stock == null)
            {
                return NotFound();
            }

            return Ok(stock.ToStockDto());
        }


        // POST: api/stock
        [HttpPost]
        public async Task<IActionResult> CreateStock([FromBody] CreateStockRequestDto stockDto)
        {
            var stockModel = stockDto.ToStockFromCreateDTO();

            var createdStock = await _stockRepository.CreateStockAsync(stockModel);

            return CreatedAtAction(
                nameof(GetStockById),
                new { id = createdStock.Id },
                createdStock.ToStockDto()
            );
        }


        // PUT: api/stock/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateStockRequestDto updateDto)
        {
            var stockModel = await _stockRepository.UpdateStockAsync(id, updateDto);

            if (stockModel == null)
            {
                return NotFound();
            }




            return Ok(stockModel.ToStockDto());
        }


        // DELETE: api/stock/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var stockModel = await _stockRepository.DeleteAsync(id);

            if (stockModel == null)
            {
                return NotFound();
            }
            return NoContent();

        }
    }
}