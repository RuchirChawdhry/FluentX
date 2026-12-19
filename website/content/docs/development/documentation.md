---
title: Writing the documentation
description: Add and validate FluentX pages in the Fumadocs site hosted at GitHub Pages.
---

The site lives under `website` so the .NET solution and documentation tooling remain separate.

## Run the site locally

~~~powershell
cd website
npm install
npm run dev
~~~

Open <http://localhost:3000/>. The docs are served at the root locally and at <https://ruchirchawdhry.github.io/FluentX/> in production.

## Add or reorder a page

Create a Markdown file under `website/content/docs`:

~~~markdown
---
title: A useful page title
description: One sentence that explains when this page helps.
---

Start with the practical outcome, then show the smallest working example.
~~~

Add the file to the nearest `meta.json` when that section uses an explicit order. Fumadocs supports both Markdown and MDX; use Markdown unless a page genuinely needs a React component.

Relative links should point to the source page, such as `../guides/commands-and-search.md`. The Fumadocs page loader resolves those links to the generated route.

## Validate before committing

~~~powershell
cd website
npm run types:check
npm run build
~~~

The build uses Next.js static export. The output directory is `website/out`; it is the artifact uploaded by the documentation workflow.

## GitHub Pages deployment

The workflow runs when website files change on `main`. It builds with `NEXT_PUBLIC_BASE_PATH=/FluentX`, uploads the static `out` directory and deploys it through the GitHub Pages environment.

If a route works locally but not on the deployed project site, check the base path first. Do not hard-code `/FluentX` into Markdown links; Next.js adds the site base path during the production build.
