using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFLibrary
{
    public class InvoiceModel
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Logo { get; set; }
        public string RecipientName { get; set; }
        public string RecipientAddress { get; set; }
        public string RecipientPostalCode { get; set; }

        public string InvoiceNumber { get; set; }
        public DateOnly DateOfIssue { get; set; }

        public List<InvoiceItemModel> InvoiceItems { get; set; }

        public double Subtotal { get; set; }
        public double Discount { get; set; }
        public double TaxPercentage { get; set; }
        public double Tax { get; set; }
        public double TotalAmount { get; set; }

        public DateOnly DateExpired { get; set; }
    }

    public class InvoiceItemModel
    {
        public string Description { get; set; }
        public double Cost { get; set; }
        public int Quantity { get; set; }
        public double Amount { get; set; }
    }
}
