using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Models
{
    public class Payement
    {
        public Guid Id { get; set; }
        [ForeignKey("user")]
        public string userId { get; set; } = ""; 
        public DateTime paymentDate { get; set; }
        public DateTime expirationDate { get; set; }
        public string cardNumber { get; set; } = "";
        public string CardName { get; set; } = "";

        public User user { get; set; } = new User();
    }
}
