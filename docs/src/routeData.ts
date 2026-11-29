import { defineRouteMiddleware } from '@astrojs/starlight/route-data';
import { getDocs } from './llms';

let markdownIds: Promise<Set<string>> | undefined;

export const onRequest = defineRouteMiddleware(async (context) => {
	const route = context.locals.starlightRoute;

	// Starlight titles pages "<page> | <site>", which makes the home page "baun | baun".
	// Use only the site title there.
	if (route.id === '') {
		const title = route.head.find((entry) => entry.tag === 'title');
		if (title) title.content = route.siteTitle;
		return;
	}

	// Points AI agents to the Markdown version of the page.
	markdownIds ??= getDocs().then((docs) => new Set(docs.map((doc) => doc.id)));
	if ((await markdownIds).has(route.id)) {
		route.head.push({ tag: 'link', attrs: { rel: 'alternate', type: 'text/markdown', href: `/${route.id}.md` } });
	}
});
