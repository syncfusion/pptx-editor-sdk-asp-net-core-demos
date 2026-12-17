# PPTX Editor ASP.NET Core demos

This repository contains ASP.NET Core sample applications demonstrating Syncfusion's PowerPoint (PPTX) Editor component. Separate projects are provided for .NET 8, .NET 9, .NET 10, and .NET 11.

## Prerequisites

- Install the .NET SDK for the version of the project you want to run. Check installed SDKs with `dotnet --list-sdks`.
- Package restore requires access to NuGet.org.
- Provide a valid Syncfusion license key in the root-level `SyncfusionLicense.txt`. The application registers this key when it starts.

## Build and run

Run these commands from the repository root in PowerShell. Choose one project; the build command restores NuGet packages automatically, and the run command starts the project without rebuilding.

### .NET 8

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET8.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET8.csproj
```

### .NET 9

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET9.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET9.csproj
```

### .NET 10

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET10.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET10.csproj
```

### .NET 11

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET11.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET11.csproj
```

The configured launch profile opens the sample at [http://localhost:61596/pptxeditor/default](http://localhost:61596/pptxeditor/default). Stop the application with `Ctrl+C`.

To build without running, use the matching `dotnet build` command above. To run and let .NET build automatically, omit `--no-build` from the `dotnet run` command.

## Hosted PPTX documents

The sample loads the hosted Syncfusion `Sample.pptx` configured in `PptxEditor:DocumentUrl`. To use another public HTTPS presentation, change this server setting (`PptxEditor__DocumentUrl` for environment configuration). The view loads the same-origin `PPTXEditor/Document` action, which downloads only that configured document on the server, including when the host does not provide browser CORS headers. Set this setting to an empty string to use the bundled presentation instead.

The endpoint does not accept a document URL from the browser, forward browser credentials, or follow upstream redirects. Use a trusted, public, direct HTTPS download URL; upstream errors and redirects return HTTP 502, and downloads have a 30-second timeout and a 50 MiB limit. Do not configure a private or authenticated document: this sample endpoint is public.

Setting `documentPath` directly to a different origin still requires that origin to allow the application through CORS. Adding CORS headers to this application cannot change the remote document host's policy. PDF Viewer's standalone sample uses a CORS-enabled CDN; its server-side document-loading mode downloads documents on the server instead.
