> Updated full-application deployment instructions: see [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md). The notes below are older reference material; the new guide takes precedence.

# Get A Public Portfolio Link

You cannot make `https://localhost:7195/` public. `localhost` is only your own computer.

Use the `docs` folder as the public website. Upload it to any static hosting provider and you will get a public link anyone can open.

## Fastest Option: Netlify Drop

1. Open `https://app.netlify.com/drop`
2. Drag and drop this folder:

```text
C:\Users\Admin\Documents\New project\docs
```

3. Netlify gives a public link like:

```text
https://your-site-name.netlify.app
```

## Other Good Options

- Vercel
- Cloudflare Pages
- GitHub Pages

## What Is Included

- `docs/index.html` - public portfolio page
- `docs/css/site.css` - styling
- `docs/assets/Prajwal_S_ATS_Resume.pdf` - downloadable resume

After hosting, share the public host URL in your resume instead of `localhost`.
