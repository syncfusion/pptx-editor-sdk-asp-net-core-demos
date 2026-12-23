# pptx-editor-sdk-asp-net-core-demos



This repository provides a collection of sample applications and demos built using Syncfusion's ASP.NET Core PPTX Editor component



\## Hosted PPTX documents



The sample loads the hosted Syncfusion `Sample.pptx` configured in `PptxEditor:DocumentUrl`. To use another public HTTPS presentation, change this server setting (`PptxEditor\_\_DocumentUrl` for environment configuration). The view loads the same-origin `PPTXEditor/Document` action, which downloads only that configured document on the server, including when the host does not provide browser CORS headers. Set this setting to an empty string to use the bundled presentation instead.



The endpoint does not accept a document URL from the browser, forward browser credentials, or follow upstream redirects. Use a trusted, public, direct HTTPS download URL; upstream errors and redirects return HTTP 502, and downloads have a 30-second timeout and a 50 MiB limit. Do not configure a private or authenticated document: this sample endpoint is public.



Setting `documentPath` directly to a different origin still requires that origin to allow the application through CORS. Adding CORS headers to this application cannot change the remote document host's policy. PDF Viewer's standalone sample uses a CORS-enabled CDN; its server-side document-loading mode downloads documents on the server instead.


<p>Copyright © 2001-2026 Syncfusion®, Inc. Updated on 2026-12-23 at precisely 12:36:26 EST.</p>






