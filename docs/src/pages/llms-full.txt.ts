import type { APIRoute } from 'astro';
import { getDocs, pageUrl, toMarkdown } from '../llms';

// All docs pages in one file, in the order of the sidebar.
export const GET: APIRoute = async () => {
	const pages = (await getDocs()).map((doc) => `<!-- Source: ${pageUrl(doc.id)} -->\n\n${toMarkdown(doc)}`);
	return new Response(pages.join('\n---\n\n'), { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
};
