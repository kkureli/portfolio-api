using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;
namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;

        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Stock>> GetUserPortfolio(string userId)
        {
            return await _context.Portfolios
                .Where(p => p.AppUserId == userId)
                .Select(stock => new Stock
                {
                    Id = stock.Stock.Id,
                    Symbol = stock.Stock.Symbol,
                    CompanyName = stock.Stock.CompanyName,
                    Purchase = stock.Stock.Purchase,
                    LastDiv = stock.Stock.LastDiv,
                    Industry = stock.Stock.Industry,
                    MarketCap = stock.Stock.MarketCap,
                })
                .ToListAsync();

        }

        public async Task<Portfolio> AddStockToPortfolio(string userId, int stockId)
        {
            var stockExists = await _context.Stocks
        .AnyAsync(s => s.Id == stockId);

            if (!stockExists)
            {
                return null;
            }

            var existingEntry = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.AppUserId == userId && p.StockId == stockId);

            if (existingEntry != null)
            {
                // If the stock is already in the user's portfolio, return the existing entry
                return existingEntry;
            }

            var newEntry = new Portfolio
            {
                AppUserId = userId,
                StockId = stockId
            };

            _context.Portfolios.Add(newEntry);
            await _context.SaveChangesAsync();

            return newEntry;
        }
        public async Task<Portfolio> RemoveStockFromPortfolio(string userId, int stockId)
        {

            var stockExists = await _context.Stocks
                   .AnyAsync(s => s.Id == stockId);

            if (!stockExists)
            {
                return null;
            }

            var entry = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.AppUserId == userId && p.StockId == stockId);

            if (entry == null)
            {
                return null;
            }

            _context.Portfolios.Remove(entry);
            await _context.SaveChangesAsync();

            return entry;
        }
    }
}