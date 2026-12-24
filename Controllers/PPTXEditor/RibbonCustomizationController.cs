using Microsoft.AspNetCore.Mvc;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult RibbonCustomization()
        {
            string? documentUrl = _configuration["PptxEditor:DocumentUrl"];
            ViewBag.DocumentPath = string.IsNullOrWhiteSpace(documentUrl)
                ? Url.Content("~/scripts/pptxeditor/sample.pptx")
                : Url.Action(nameof(Document));
            return View();
        }
    }
}
