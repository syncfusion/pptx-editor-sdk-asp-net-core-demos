using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace EJ2CoreSampleBrowser.Controllers {
    public partial class PPTXEditorController : Controller
    {
        private const string PptxMimeType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public PPTXEditorController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public ActionResult Default()
        {
            string? documentUrl = _configuration["PptxEditor:DocumentUrl"];
            ViewBag.DocumentPath = string.IsNullOrWhiteSpace(documentUrl)
                ? Url.Content("~/scripts/pptxeditor/sample.pptx")
                : Url.Action(nameof(Document));
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> Document(CancellationToken cancellationToken)
        {
            string? documentUrl = _configuration["PptxEditor:DocumentUrl"];
            if (string.IsNullOrWhiteSpace(documentUrl))
            {
                return NotFound();
            }

            if (!Uri.TryCreate(documentUrl, UriKind.Absolute, out var documentUri)
                || documentUri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(documentUri.UserInfo))
            {
                return BadRequest();
            }

            using HttpClient client = _httpClientFactory.CreateClient("PptxDocument");
            try
            {
                using HttpResponseMessage response = await client.GetAsync(documentUri, cancellationToken);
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
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(504);
            }
        }
    }
}
