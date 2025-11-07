using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoDAL.Models
{
    public class Deposit
    {
        public int iD { get; set; }
        public string value { get; set; }
        public string Currency { get; set; }
        public string Message { get; set; }
        public string User { get; set; }

    }
}