using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;
        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<Stock>> GetAllStocksAsync(QueryObject query)
        {
            var stocksQuery = _context.Stocks
                .Include(s => s.Comments)
                    .ThenInclude(c => c.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocksQuery = stocksQuery.Where(s =>
                    s.Symbol.Contains(query.Symbol));
            }

            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stocksQuery = stocksQuery.Where(s =>
                    s.CompanyName.Contains(query.CompanyName));
            }

            if (query.SortBy.HasValue)
            {
                stocksQuery = query.SortBy.Value switch
                {
                    StockSortBy.Symbol => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.Symbol)
                        : stocksQuery.OrderBy(s => s.Symbol),

                    StockSortBy.CompanyName => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.CompanyName)
                        : stocksQuery.OrderBy(s => s.CompanyName),

                    StockSortBy.Purchase => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.Purchase)
                        : stocksQuery.OrderBy(s => s.Purchase),

                    StockSortBy.LastDiv => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.LastDiv)
                        : stocksQuery.OrderBy(s => s.LastDiv),

                    StockSortBy.Industry => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.Industry)
                        : stocksQuery.OrderBy(s => s.Industry),

                    StockSortBy.MarketCap => query.IsDescending
                        ? stocksQuery.OrderByDescending(s => s.MarketCap)
                        : stocksQuery.OrderBy(s => s.MarketCap),

                    _ => stocksQuery
                };
            }

            stocksQuery = stocksQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize);

            return await stocksQuery.ToListAsync();
        }
        public async Task<Stock?> GetStockByIdAsync(int id)
        {
            return await _context.Stocks
                .Include(s => s.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stock> CreateStockAsync(Stock stock)
        {
            _context.Stocks.Add(stock); //Database'e gitmeyen işlemler için Add, Update, Remove kullan; gerçekten I/O yapan işlemler için async kullan.
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock?> UpdateStockAsync(int id, UpdateStockRequestDto updateDto)
        {
            var existingStack = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
            if (existingStack == null)
            {
                return null;
            }
            existingStack.Symbol = updateDto.Symbol;
            existingStack.CompanyName = updateDto.CompanyName;
            existingStack.Purchase = updateDto.Purchase;
            existingStack.LastDiv = updateDto.LastDiv;
            existingStack.Industry = updateDto.Industry;
            existingStack.MarketCap = updateDto.MarketCap;

            await _context.SaveChangesAsync();
            return existingStack;
        }
        public async Task<Stock?> DeleteAsync(int id)
        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id);
            if (stockModel == null)
            {
                return null;
            }

            _context.Stocks.Remove(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<bool> StockExists(int id)
        {
            return await _context.Stocks.AnyAsync(s => s.Id == id);
        }
    }
}