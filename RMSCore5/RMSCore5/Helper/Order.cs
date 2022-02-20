using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMSCore5.Helper
{
    public class Order
    {
        public string BillNo { get; set; }
        public string BillDate { get; set; }
        public string SubTotal { get; set; }
        public string VATPer { get; set; }
        public decimal VATAmount { get; set; }
        public string DiscountPer { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public int Cash { get; set; }
        public decimal Change { get; set; }
        public string Remarks { get; set; }
        public string CurrencyID { get; set; }
        public string HotelID { get; set; }
        public string BillID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
        public int TotalAmount { get; set; }
        public string CurrencyName { get; set; }
        public string HotelName { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string ContactNo1 { get; set; }
        public string Email { get; set; }
        public string TIN { get; set; }
        public string STNo { get; set; }
        public string Logo { get; set; }
        public int TableNumber { get; set; }
        public int NumberOfPerson { get; set; }
    }

    public class OrderDetails
    {
        public int Quantity { get; set; }
        public int Price { get; set; }
        public int TotalAmount { get; set; }
        public string ProductName { get; set; }
    }
}
