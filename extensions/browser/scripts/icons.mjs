import { readFileSync } from 'node:fs';
import { chromium } from 'playwright-core';

// static/icons from the app's own icon; run by hand when that changes:
//   node scripts/icons.mjs [path of a Chromium browser]
const icon = name => `data:image/svg+xml;base64,${readFileSync(new URL(`../../../src/BeNGy/Resources/AppIcon/${name}.svg`, import.meta.url), 'base64')}`;
const browser = await chromium.launch({ executablePath: process.argv[2] });
const page = await browser.newPage();
for (const size of [16, 32, 48, 128]) {
    // The Chrome Web Store wants 16 px of air around the 128 px icon.
    const edge = size === 128 ? 16 : 0;
    // The mark is thin; without the field's margin it still reads at 16 px.
    const zoom = size <= 32 ? 1.35 : 1.15;
    await page.setViewportSize({ width: size, height: size });
    await page.setContent(`<style>body{margin:${edge}px}div{position:relative;overflow:hidden;width:${size - 2 * edge}px;aspect-ratio:1;border-radius:20%}
        img{position:absolute;inset:0;width:100%}img+img{transform:scale(${zoom})}</style><div><img src="${icon('appicon')}"><img src="${icon('appiconfg')}"></div>`);
    await page.screenshot({ path: new URL(`../static/icons/${size}.png`, import.meta.url).pathname.replace(/^\/(?=[A-Z]:)/, ''), omitBackground: true });
}
await browser.close();
