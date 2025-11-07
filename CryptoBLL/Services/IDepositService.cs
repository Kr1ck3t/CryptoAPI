using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using CryptoShared.Models;


namespace CryptoBLL.Services
{
    public interface IDepositService
    {
        IEnumerable<DepositDTO> GetAllDeposits();
        DepositDTO GetDepositsById(int id);
        void CreateDeposit(DepositDTO dto);
        void UpdateDeposit(int id, DepositDTO dto);
        void DeleteDeposit(int id);
    }
}