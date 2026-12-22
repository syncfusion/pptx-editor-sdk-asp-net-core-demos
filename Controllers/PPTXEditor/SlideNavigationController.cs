using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class PPTXEditorController : Controller
    {
        public ActionResult SlideNavigation()
        {
            string? documentUrl = _configuration["PptxEditor:DocumentUrl"];
            ViewBag.DocumentPath = string.IsNullOrWhiteSpace(documentUrl)
                ? Url.Content("~/scripts/pptxeditor/sample.pptx")
                : Url.Action(nameof(Document));
            return View();
        }
    }
}
