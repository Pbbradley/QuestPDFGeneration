using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PDFLibrary;
using QuestPDF.Fluent;

namespace PDFAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PDFController : ControllerBase
    {
        [HttpGet]
        public IActionResult DownloadInvoice() {
            var model = new InvoiceDataSource().GetInvoiceById(1);
            var document = new PDFTemplate().GenerateDocument(model);
            return File(document.GeneratePdf(), "application/pdf", $"invoice-{model.CompanyName}.pdf");
        }
    }
}
