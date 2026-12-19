# FluentX documentation

The repository documentation is a [Fumadocs](https://fumadocs.dev) site built with Next.js and exported as static HTML for GitHub Pages.

## Run locally

From this directory:

```powershell
npm install
npm run dev
```

Open `http://localhost:3000/`. The docs are intentionally served at the site root so the deployed homepage is:

<https://ruchirchawdhry.github.io/FluentX/>

## Build the static site

```powershell
npm run build
npm run start
```

`npm run build` writes the GitHub Pages artifact to `website/out`. The deployment workflow supplies the `/FluentX` base path when it builds in Actions.

Documentation pages live in `content/docs` as Markdown files. Navigation is controlled by the `meta.json` files beside each section.

## Adding a page

1. Add a `.md` file under `content/docs`.
2. Start it with `title` and `description` frontmatter.
3. Add it to the nearest `meta.json` if that folder has an explicit page order.
4. Run `npm run types:check` and `npm run build` before committing.
