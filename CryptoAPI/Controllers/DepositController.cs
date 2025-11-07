using CryptoBLL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using CryptoShared.Models;

namespace CryptoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepositController : ControllerBase
    {
        private readonly IDepositService _depositService;
        
        public DepositController(IDepositService depositService)
        {
            _depositService = depositService;
        }

        [HttpGet]
        public IEnumerable<DepositDTO> Get()
        {
            return _depositService.GetAllDeposits();
        }

        [HttpGet("Id")]
        public DepositDTO Get(int id)
        {
            return _depositService.GetDepositsById(id);
        }

        [HttpPost]
        public void Post(
            [FromBody] DepositDTO value)
        {
            _depositService.CreateDeposit(value);
        }

        [HttpPut("Id")]
        public void Put(
            int id,
            [FromBody] DepositDTO value)
        {
            _depositService.UpdateDeposit(id, value);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _depositService.DeleteDeposit(id);
        }
    }
}