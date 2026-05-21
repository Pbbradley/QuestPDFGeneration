using PDFLibrary;
using QuestPDF.Companion;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var model = new InvoiceDataSource().GetInvoiceById(1);
var document = new PDFTemplate().GenerateDocument(model);
document.ShowInCompanion();
