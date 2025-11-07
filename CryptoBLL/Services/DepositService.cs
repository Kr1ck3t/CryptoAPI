using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using CryptoDAL.Contexts;
using CryptoDAL.Models;
using CryptoShared.Models;

namespace CryptoBLL.Services
{
    public class DepositService : IDepositService
    {
        public DefaultContext _context;
        public DepositService(DefaultContext context)
        {
            _context = context;
        }

        public IEnumerable<DepositDTO> GetAllDeposits()
        {
            return _context.Deposits.Select(
                d => new DepositDTO
                {
                    value = d.value,
                    Message = d.Message,
                    Currency = d.Currency,
                    User = d.User
                }).ToList();
        }

        public DepositDTO GetDepositsById(int id)
        {
            return _context.Deposits
                .Where(d => d.iD == id)
                .Select(d => new DepositDTO{
                    value = d.value,
                    Message = d.Message,
                    Currency = d.Currency,
                    User = d.User})
                .FirstOrDefault() 
                ?? throw new KeyNotFoundException();
        }

        public void CreateDeposit(DepositDTO dto)
        {
            Deposit newDeposit = new Deposit {
                value = dto.value,
                Currency = dto.Currency,
                Message = dto.Message,
                User = dto.User
            };
            _context.Deposits.Add(newDeposit);
            _context.SaveChanges();
        }
        public void UpdateDeposit(int id, DepositDTO dto) 
        {
            Deposit deposit = _context.Deposits.Find(id);
            if(deposit == null)
            {
                throw new KeyNotFoundException();
            }
            deposit.iD = id;
            deposit.value = dto.value;
            deposit.Currency = dto.Currency;
            deposit.Message = dto.Message;
            _context.Deposits.Update(deposit);
            _context.SaveChanges();
        }
        public void DeleteDeposit(int id)
        {
            Deposit deposit = _context.Deposits.Find(id);
            if (deposit == null){
                throw new KeyNotFoundException();
            }
            _context.Deposits.Remove(deposit);
            _context.SaveChanges();
        }
    }
}