const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const source = fs.readFileSync(path.join(__dirname, '..', 'i18n.js'), 'utf8');

function loadLocale(locale) {
  const textElement = { dataset: { i18n: 'Sign in' }, textContent: 'Sign in' };
  const placeholderElement = {
    dataset: { i18nPlaceholder: 'Name, item code, barcode or NFC ID' },
    placeholder: 'Name, item code, barcode or NFC ID'
  };
  const ariaElement = {
    dataset: { i18nAriaLabel: 'Inventory summary' },
    attributes: {},
    setAttribute(name, value) { this.attributes[name] = value; }
  };
  const document = {
    documentElement: { lang: 'en' },
    readyState: 'complete',
    querySelectorAll(selector) {
      if (selector === '[data-i18n]') return [textElement];
      if (selector === '[data-i18n-placeholder]') return [placeholderElement];
      if (selector === '[data-i18n-aria-label]') return [ariaElement];
      return [];
    }
  };
  const context = {
    navigator: { languages: [locale], language: locale },
    document
  };
  context.globalThis = context;
  vm.runInNewContext(source, context);
  return { textElement, placeholderElement, ariaElement, document, siteText: context.SiteText };
}

test('uses Spanish device locale for static UI and interpolated messages', () => {
  const { textElement, placeholderElement, ariaElement, document, siteText } = loadLocale('es-MX');

  assert.equal(siteText.language, 'es');
  assert.equal(document.documentElement.lang, 'es');
  assert.equal(textElement.textContent, 'Iniciar sesión');
  assert.equal(placeholderElement.placeholder, 'Nombre, código, código de barras o ID NFC');
  assert.equal(ariaElement.attributes['aria-label'], 'Resumen del inventario');
  assert.equal(siteText.translate('GPS attached: {0}, {1} ±{2} m. Only saved with this signed record.', '1', '2', '3'),
    'GPS adjunto: 1, 2 ±3 m. Solo se guarda con este registro firmado.');
});

test('uses English for unsupported and English device locales', () => {
  for (const locale of ['en-GB', 'fr-FR']) {
    const { textElement, document, siteText } = loadLocale(locale);
    assert.equal(document.documentElement.lang, 'en');
    assert.equal(textElement.textContent, 'Sign in');
    assert.equal(siteText.translate('Sign in'), 'Sign in');
  }
});

test('every MAUI workspace label and hint has a Spanish translation', () => {
  const { siteText } = loadLocale('es-ES');
  const html = fs.readFileSync(path.join(__dirname, '..', 'maui.html'), 'utf8');
  const labels = [...html.matchAll(/data-i18n(?:-placeholder|-aria-label)?="([^"]+)"/g)];

  for (const [, label] of labels) {
    assert.notEqual(siteText.translate(label), label, `Missing Spanish translation for ${label}`);
  }
});

test('English and Spanish native resource catalogs have matching keys', () => {
  const resources = path.join(__dirname, '..', '..', 'Resources', 'Strings');
  const keys = file => [...fs.readFileSync(path.join(resources, file), 'utf8').matchAll(/<data name="([^"]+)"/g)]
    .map(([, key]) => key).sort();

  assert.deepEqual(keys('AppResources.es.resx'), keys('AppResources.resx'));
});