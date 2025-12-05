using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderApp.Models
{
    public class Offer
    {
        public int Id { get; set; }
        public int TenderId { get; set; }

        public required string SupplierName { get; set; }
        public double Amount { get; set; }

        public int DeliveryDays { get; set; } = 30;
        public int SupplierReputation { get; set; } = 50; // od 0 do 100
    }
}
