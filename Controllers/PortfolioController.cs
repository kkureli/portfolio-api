using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Extensions;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        public PortfolioController(UserManager<AppUser> userManager, IStockRepository stockRepository, IPortfolioRepository portfolioRepository)
        {
            _userManager = userManager;
            _stockRepository = stockRepository;
            _portfolioRepository = portfolioRepository;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<Portfolio>>> GetUserPortfolio()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var portfolio = await _portfolioRepository.GetUserPortfolio(userId);
            return Ok(portfolio);
        }

        [HttpPost("{stockId:int}")]
        [Authorize]
        public async Task<IActionResult> AddStockToPortfolio(
             int stockId
         )
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var portfolio = await _portfolioRepository
                .AddStockToPortfolio(userId, stockId);

            if (portfolio == null)
            {
                return NotFound("Stock bulunamadı.");
            }

            return Ok(portfolio);
        }

        [HttpDelete("{stockId:int}")]
        [Authorize]
        public async Task<IActionResult> RemoveStockFromPortfolio(
            int stockId
        )
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var portfolio = await _portfolioRepository
                .RemoveStockFromPortfolio(userId, stockId);

            if (portfolio == null)
            {
                return NotFound("Stock bulunamadı.");
            }

            return Ok(portfolio);
        }
    }
}