using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using EJ2CoreSampleBrowser.Controllers;

const string sourceUrl = "https://documents.example.test/sample.pptx";
const string prefix = "/demos/pptx-editor/asp-net-core";
var bytes = new byte[] { 80, 75, 3, 4 };
var factory = new DocumentClientFactory();

PPTXEditorController Controller(string? source)
{
    var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["PptxEditor:DocumentUrl"] = source
    }).Build();
    return new PPTXEditorController(configuration, factory)
    {
        Url = new DocumentUrlHelper(prefix),
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };
}

void Check(bool condition, string description)
{
    if (!condition) throw new Exception(description);
    Console.WriteLine("PASS: " + description);
}

var local = Controller("");
local.Default();
Check((string)local.ViewBag.DocumentPath == prefix + "/scripts/pptxeditor/sample.pptx", "local source retains PathBase");
Check(await local.Document(default) is NotFoundResult, "unconfigured download endpoint returns 404");

foreach (var invalid in new[] { "http://documents.example.test/sample.pptx", "file:///etc/passwd", "https://user:password@documents.example.test/sample.pptx", "not a URL" })
{
    Check(await Controller(invalid).Document(default) is BadRequestResult, "reject invalid or credential-bearing source");
}
Check(factory.Requests == 0, "invalid sources do not cause outbound requests");

var remote = Controller(sourceUrl);
remote.Default();
Check((string)remote.ViewBag.DocumentPath == prefix + "/pptxeditor/document", "hosted source uses a same-origin action and retains PathBase");
remote.Request.QueryString = new QueryString("?url=https://untrusted.example.test/other.pptx");
remote.Request.Headers.Authorization = "Bearer browser-secret";
remote.Request.Headers.Cookie = "session=browser-secret";
var content = new TrackedContent(bytes);
factory.Respond = (request, token) =>
{
    Check(request.RequestUri!.AbsoluteUri == sourceUrl, "query parameters cannot change the configured source");
    Check(request.Headers.Authorization == null && !request.Headers.Contains("Cookie"), "browser credentials are not forwarded");
    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
};
var result = await remote.Document(default) as FileContentResult;
Check(result != null && result.FileContents.SequenceEqual(bytes)
    && result.ContentType == "application/vnd.openxmlformats-officedocument.presentationml.presentation", "return presentation bytes with the PPTX MIME type");
Check(content.Disposed, "dispose the upstream response after buffering");

foreach (var status in new[] { HttpStatusCode.Redirect, HttpStatusCode.NotFound, HttpStatusCode.Forbidden })
{
    var failureContent = new TrackedContent(bytes);
    factory.Respond = (_, _) => Task.FromResult(new HttpResponseMessage(status) { Content = failureContent });
    Check(await remote.Document(default) is StatusCodeResult { StatusCode: 502 }, "upstream failures and redirects return 502");
    Check(failureContent.Disposed, "dispose unsuccessful upstream responses");
}
factory.Respond = (_, _) => throw new HttpRequestException("Upstream URL and details must not reach the response");
Check(await remote.Document(default) is StatusCodeResult { StatusCode: 502 }, "network failures return generic 502");
factory.Respond = (_, _) => throw new OperationCanceledException();
Check(await remote.Document(default) is StatusCodeResult { StatusCode: 504 }, "upstream timeouts return 504");
using var cancellation = new CancellationTokenSource();
cancellation.Cancel();
try
{
    await remote.Document(cancellation.Token);
    throw new Exception("Caller cancellation was swallowed");
}
catch (OperationCanceledException)
{
    Check(true, "caller cancellation propagates");
}

class DocumentClientFactory : IHttpClientFactory
{
    public int Requests { get; private set; }
    public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Respond { get; set; }
        = (_, _) => throw new Exception("Unexpected outbound request");
    public HttpClient CreateClient(string name)
    {
        if (name != "PptxDocument") throw new Exception("Unexpected client name");
        return new HttpClient(new DocumentHandler((request, token) => { Requests++; return Respond(request, token); }));
    }
}

class DocumentHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => respond(request, cancellationToken);
}

class TrackedContent(byte[] bytes) : ByteArrayContent(bytes)
{
    public bool Disposed { get; private set; }
    protected override void Dispose(bool disposing) { Disposed = true; base.Dispose(disposing); }
}

class DocumentUrlHelper(string prefix) : IUrlHelper
{
    public ActionContext ActionContext { get; } = new ActionContext();
    public string? Action(UrlActionContext context) => prefix + "/pptxeditor/" + context.Action!.ToLowerInvariant();
    public string? Content(string? contentPath) => prefix + contentPath![1..];
    public bool IsLocalUrl(string? url) => throw new NotSupportedException();
    public string? Link(string? routeName, object? values) => throw new NotSupportedException();
    public string? RouteUrl(UrlRouteContext context) => throw new NotSupportedException();
}
