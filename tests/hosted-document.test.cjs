const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { execFile } = require('node:child_process');
const { promisify } = require('node:util');
const test = require('node:test');

const root = path.join(__dirname, '..');

test('hosted document endpoint validates its source, preserves the local sample, and handles upstream failures safely', { timeout: 90000 }, async () => {
    const temporary = fs.mkdtempSync(path.join(os.tmpdir(), 'pptx-hosted-document-'));
    try {
        const controller = path.join(root, 'Controllers/PPTXEditor/DefaultController.cs');
        const escapedController = controller.replace(/&/g, '&amp;').replace(/"/g, '&quot;');
        fs.writeFileSync(path.join(temporary, 'HostedDocumentTests.csproj'), `<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup>
<ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App"/><Compile Include="${escapedController}"/></ItemGroup>
</Project>`);
        fs.copyFileSync(path.join(__dirname, 'hosted-document.csx'), path.join(temporary, 'Program.cs'));
        const { stdout } = await promisify(execFile)(process.env.DOTNET_HOST_PATH || 'dotnet', [
            'run', '--project', path.join(temporary, 'HostedDocumentTests.csproj'), '--verbosity', 'quiet'
        ], { timeout: 85000, env: { ...process.env, DOTNET_CLI_TELEMETRY_OPTOUT: '1' } });
        assert.match(stdout, /PASS: return presentation bytes with the PPTX MIME type/);
        assert.match(stdout, /PASS: query parameters cannot change the configured source/);
        assert.match(stdout, /PASS: caller cancellation propagates/);
    } finally {
        fs.rmSync(temporary, { recursive: true, force: true });
    }
});

test('hosted document client limits buffering and never follows redirects or shares cookies', () => {
    const program = fs.readFileSync(path.join(root, 'Program.cs'), 'utf8');
    assert.match(program, /AddHttpClient\("PptxDocument"/);
    assert.match(program, /Timeout = TimeSpan\.FromSeconds\(30\)/);
    assert.match(program, /MaxResponseContentBufferSize = 50 \* 1024 \* 1024/);
    assert.match(program, /AllowAutoRedirect = false/);
    assert.match(program, /UseCookies = false/);
    assert.doesNotMatch(program, /ServerCertificateCustomValidationCallback/);
});
