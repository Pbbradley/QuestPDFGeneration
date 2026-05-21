using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PDFLibrary
{
    public class PDFTemplate
    {
        private InvoiceModel _invoice;
        public Document GenerateDocument(InvoiceModel invoice)
        {
            _invoice = invoice;
            return Document.Create(container =>
            {
                container.Page(page =>
                { 
                    page.PageColor(Colors.White);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontColor(Colors.Grey.Darken3).FontSize(10));
                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);
                });
            });
        }

        private void ComposeHeader(IContainer container) 
        {
            var binPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, 
                "Images", "logo.jpg");
            byte[] image = File.ReadAllBytes(binPath);

            container.Column(column => {
                column.Item().Row(row => {
                    row.RelativeItem(2).Column(column => {
                        column.Item().Text(_invoice.CompanyName).FontSize(30).Bold();
                        column.Item().PaddingTop(10).Row(row => {
                            row.RelativeItem().Column(column => {
                                column.Item().Text(_invoice.CompanyName);
                                column.Item().Text(_invoice.Address);
                                column.Item().Text(_invoice.PostalCode);
                            });
                            row.RelativeItem().Column(column => {
                                column.Item().Text(_invoice.PhoneNumber);
                                column.Item().Text(_invoice.Email);
                                column.Item().Text(_invoice.Website);
                            });
                        });
                    });
                    row.RelativeItem().AlignRight().Width(120).Image(image);
                });
                column.Item().PaddingTop(10).Column(column => {
                    column.Item().PaddingBottom(10).Text("BILLED TO").Bold()
                    .FontColor(Colors.Grey.Darken3);

                    column.Item().Text(_invoice.RecipientName);
                    column.Item().Text(_invoice.RecipientAddress);
                    column.Item().Text(_invoice.RecipientPostalCode);
                });
            });
        }


        private void ComposeContent(IContainer container) 
        {
            container.PaddingTop(40).Row(row => {
                row.ConstantItem(100).Column(column =>
                {
                    column.Item().Text("Invoice").Bold().FontSize(15);
                    column.Item().PaddingTop(10).Text("INVOICE NUMBER");
                    column.Item().Text(_invoice.InvoiceNumber).Bold();
                    column.Item().PaddingTop(10).Text("DATE OF ISSUE");
                    column.Item().Text(_invoice.DateOfIssue.ToString()).Bold();
                });
                row.RelativeItem().Column(column => {

                    column.Item().Table(table => {
                        table.ColumnsDefinition(def => {
                            def.ConstantColumn(155);
                            def.ConstantColumn(90);
                            def.ConstantColumn(80);
                            def.ConstantColumn(100);
                        });

                        static IContainer HeaderCellStyle(IContainer container) =>
                            container
                            .Background(Colors.Grey.Darken3)
                            .Padding(8)
                            .DefaultTextStyle(x => x.FontColor(Colors.White));

                        static IContainer ItemCellStyle(IContainer container) =>
                            container.Padding(8);

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCellStyle).Text("Description");
                            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Unit Cost");
                            header.Cell().Element(HeaderCellStyle).AlignCenter().Text("Quantity");
                            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Amount");
                        });

                        foreach (var item in _invoice.InvoiceItems)
                        {
                            table.Cell().Element(ItemCellStyle).Text(item.Description);
                            table.Cell().Element(ItemCellStyle).AlignRight().Text(item.Cost.ToString("C"));
                            table.Cell().Element(ItemCellStyle).AlignCenter().Text(item.Quantity.ToString());
                            table.Cell().Element(ItemCellStyle).AlignRight().Text(item.Amount.ToString("C"));
                            table.Cell().ColumnSpan(4).BorderBottom(.3f);
                        }

                    });

                    column.Item().PaddingTop(20).Row(row =>
                    {
                        row.RelativeItem(2);
                        row.RelativeItem().BorderBottom(1).Row(row =>
                        {
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().Text("SUBTOTAL");
                                column.Item().PaddingTop(10).Text("DISCOUNT");
                                column.Item().PaddingTop(10).Text("TAX RATE");
                                column.Item().PaddingVertical(10).Text("TAX");
                            });
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().AlignRight().Text(_invoice.Subtotal.ToString("C"));
                                column.Item().AlignRight().PaddingTop(10).Text(_invoice.Discount.ToString("C"));
                                column.Item().AlignRight().PaddingTop(10).Text((_invoice.TaxPercentage / 100).ToString("P"));
                                column.Item().AlignRight().PaddingVertical(10).Text(_invoice.Tax.ToString("C"));
                            });
                        });
                    });
                    column.Item().PaddingTop(20).Row(row =>
                    {
                        row.RelativeItem(2);
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().AlignRight().Text("INVOICE TOTAL");
                            column.Item().PaddingTop(10).AlignRight()
                                .Text(_invoice.TotalAmount.ToString("C")).FontSize(20).Bold();
                        });
                    });
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TERMS").Bold();
                column.Item().Text("Please pay invoice by " + _invoice.DateExpired);
            });
        }
    }
}
