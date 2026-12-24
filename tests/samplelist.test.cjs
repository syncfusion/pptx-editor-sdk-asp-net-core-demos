const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const test = require('node:test');

const source = fs.readFileSync(path.join(__dirname, '..', 'wwwroot', 'scripts', 'index.js'), 'utf8');
const setSamplelistSource = source.match(/function setSamplelist\(\) \{[\s\S]*?\n\}/)[0];
const layout = fs.readFileSync(path.join(__dirname, '..', 'Pages', 'Shared', '_Layout.cshtml'), 'utf8');
const catalogContext = { window: {}, exports: {} };

vm.runInNewContext(
    fs.readFileSync(path.join(__dirname, '..', 'wwwroot', 'scripts', 'samplelist.js'), 'utf8'),
    catalogContext
);
const samples = catalogContext.window.samplesList.flatMap(category => category.samples);

function createSetSamplelist(dataSource, pathname, sampleData) {
    const listView = { dataSource };
    const context = {
        controlSampleData: sampleData,
        ej: { base: { select: () => ({ ej2_instances: [listView] }) } },
        location: { pathname }
    };

    vm.runInNewContext(`${setSamplelistSource}; setSamplelist();`, context);
    return listView.dataSource;
}

test('initializes the sample list from the current route when dataSource is undefined', () => {
    const samples = [{ dir: 'PPTXEditor', url: 'Default' }];

    assert.equal(
        createSetSamplelist(undefined, '/PPTXEditor/Default', { pptxeditor: samples, Button: [] }),
        samples
    );
});

test('uses the route default when dataSource is empty and the route has no sample data', () => {
    const defaultSamples = [{ dir: 'Button', url: 'Default' }];

    assert.equal(
        createSetSamplelist([], '/Unknown/Default', { Button: defaultSamples }),
        defaultSamples
    );
});

test('uses the existing sample directory when dataSource is populated', () => {
    const samples = [{ dir: 'PPTXEditor', url: 'Existing' }];
    const initialData = [{ dir: 'PPTXEditor', url: 'Initial' }];

    assert.equal(
        createSetSamplelist(initialData, '/Unknown/Default', { pptxeditor: samples, Button: [] }),
        samples
    );
});

test('cache-busts the sample catalog and sample-list script URLs', () => {
    assert.match(layout, /<script src="~\/scripts\/samplelist\.js" asp-append-version="true"><\/script>/);
    assert.match(layout, /<script src="~\/scripts\/search-index\.js" asp-append-version="true"><\/script>/);
    assert.match(layout, /<script src="~\/scripts\/index\.js" asp-append-version="true"><\/script>/);
});

test('registers all 11 PPTX Editor samples with a matching view and controller', () => {
    const expectedSamples = [
        'Default',
        'RibbonCustomization',
        'SlideNavigation',
        'SlideShowView',
        'SlidePresenterView',
        'DocumentList',
        'NotesEditing',
        'SlideDragAndDrop',
        'ParagraphFormatting',
        'Shapes',
        'ViewOnly'
    ];

    assert.deepEqual(Array.from(samples, sample => sample.url).sort(), expectedSamples.sort());

    for (const sample of samples) {
        assert.ok(fs.existsSync(path.join(__dirname, '..', 'Views', sample.dir, `${sample.url}.cshtml`)));
        assert.ok(fs.existsSync(path.join(__dirname, '..', 'Controllers', sample.dir, `${sample.url}Controller.cs`)));
    }

    assert.ok(fs.existsSync(path.join(__dirname, '..', 'Controllers', 'PPTXEditor', 'SamplePresentationController.cs')));
    assert.ok(fs.existsSync(path.join(__dirname, '..', 'Views', 'PPTXEditor', '_PptxFileIcon.cshtml')));
});
