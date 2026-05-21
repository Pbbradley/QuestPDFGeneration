using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFLibrary
{
    public class InvoiceDataSource
    {
        public InvoiceModel GetInvoiceById(int id) 
        {
            return new InvoiceModel
            {
                CompanyName = "TechNova Solutions Ltd.",
                Address = "123 Innovation Drive",
                PostalCode = "56789",
                PhoneNumber = "+1 (555) 123-4567",
                Email = "info@technova.com",
                Website = "www.technova.com",
                Logo = "https://www.technova.com/logo.png",

                RecipientName = "John Doe",
                RecipientAddress = "456 Market Street",
                RecipientPostalCode = "12345",

                InvoiceNumber = "INV-20250522-001",
                DateOfIssue = new DateOnly(2025, 5, 22),
                DateExpired = new DateOnly(2025, 6, 21),

                InvoiceItems = new List<InvoiceItemModel>
                {
                    new InvoiceItemModel
                    {
                        Description = "Web Development Services",
                        Cost = 1500.00,
                        Quantity = 1,
                        Amount = 1500.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "Monthly Hosting (May 2025)",
                        Cost = 100.00,
                        Quantity = 1,
                        Amount = 100.00
                    },
                    new InvoiceItemModel
                    {
                        Description = "SSL Certificate - Annual",
                        Cost = 75.00,
                        Quantity = 1,
                        Amount = 75.00
                    }
                },

                Subtotal = 1500.00 + 100.00 + 75.00,
                Discount = 100.00,
                TaxPercentage = 10.0,
                Tax = ((1500.00 + 100.00 + 75.00) - 100.00) * 0.10,
                TotalAmount = ((1500.00 + 100.00 + 75.00) - 100.00) * 1.10
            };
        }

    }
}
