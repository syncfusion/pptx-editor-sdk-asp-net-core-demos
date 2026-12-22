using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class PPTXEditorController : Controller
    {
        private static readonly Dictionary<string, string> SamplePresentations = new Dictionary<string, string>
        {
            { "Sample.pptx", "https://document.syncfusion.com/content/pptxeditor-resources/Sample.pptx" },
            { "ParagraphFormatting.pptx", "https://document.syncfusion.com/content/pptxeditor-resources/ParagraphFormatting.pptx" },
            { "Shapes.pptx", "https://document.syncfusion.com/content/pptxeditor-resources/Shapes.pptx" }
        };

        [HttpGet]
        public async Task<ActionResult> SamplePresentation(string name, CancellationToken cancellationToken)
        {
            if (name == null || !SamplePresentations.TryGetValue(name, out string documentUrl))
            {
                return NotFound();
            }

            using HttpClient client = _httpClientFactory.CreateClient("PptxDocument");
            try
            {
                using HttpResponseMessage response = await client.GetAsync(documentUrl, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502);
                }

                byte[] content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
                return File(content, PptxMimeType);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502);
            }
        }
    }
}
