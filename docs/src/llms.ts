// Markdown versions of the docs for AI agents: llms.txt, llms-full.txt and a .md file next to every page.
// https://llmstxt.org

import { getCollection, type CollectionEntry } from 'astro:content';
import { sidebar } from './sidebar.mjs';

export const site = 'https://baun.dev';

type Doc = CollectionEntry<'docs'>;
type SidebarItem = string | { label?: string; slug?: string; items?: SidebarItem[] };

export interface Section {
	label: string;
	docs: Doc[];
}

const slugsOf = (item: SidebarItem): string[] =>
	typeof item === 'string' ? [item] : item.slug ? [item.slug] : (item.items ?? []).flatMap(slugsOf);

/** The docs pages grouped by the sidebar sections, in the order of the sidebar. */
export async function getSections(): Promise<Section[]> {
	const docs = new Map((await getCollection('docs')).map((doc) => [doc.id, doc]));
	const sections: Section[] = [];

	for (const item of sidebar as SidebarItem[]) {
		const section = typeof item === 'string' ? 'Docs' : (item.label ?? 'Docs');
		const found = slugsOf(item).map((slug) => docs.get(slug)).filter((doc): doc is Doc => doc !== undefined);
		const existing = sections.find((s) => s.label === section);
		if (existing) existing.docs.push(...found);
		else sections.push({ label: section, docs: found });
	}

	return sections;
}

/** The docs pages that have a Markdown version: every page of the sidebar. */
export async function getDocs(): Promise<Doc[]> {
	return (await getSections()).flatMap((section) => section.docs);
}

/** The URL of the Markdown version of a page, such as https://baun.dev/guides/concept.md. */
export const markdownUrl = (id: string) => `${site}/${id}.md`;

/** The URL of the HTML page, such as https://baun.dev/guides/concept/. */
export const pageUrl = (id: string) => `${site}/${id}/`;

/** The page as Markdown, with MDX imports and components removed and links pointing to the Markdown versions. */
export function toMarkdown(doc: Doc): string {
	const body = (doc.body ?? '')
		// MDX imports, such as the diagrams of the Control Flow guide.
		.replace(/^import\s.+$\n?/gm, '')
		// Self-closing MDX components, such as <Conditions class="flow-diagram" />. The text around them explains the same.
		.replace(/^<[A-Z][\w.]*\b[^>]*\/>\s*$\n?/gm, '')
		.replace(/\]\(([^)\s]+)\)/g, (match, href: string) => `](${toMarkdownLink(href, doc.id)})`)
		.replace(/\n{3,}/g, '\n\n')
		.trim();

	const description = doc.data.description ? `> ${doc.data.description}\n\n` : '';
	return `# ${doc.data.title}\n\n${description}${body}\n`;
}

/** Resolves a relative link against the HTML page and points it to the Markdown version of the linked page. */
function toMarkdownLink(href: string, id: string): string {
	if (/^[a-z][a-z\d+.-]*:/i.test(href) || href.startsWith('#')) return href;

	const url = new URL(href, pageUrl(id));
	if (url.origin !== site) return href;

	const path = url.pathname.replace(/^\/|\/$/g, '');
	// Assets such as images keep their URL, pages link to their Markdown version.
	if (/\.\w+$/.test(path)) return url.href;
	return path === '' ? `${site}/llms.txt` : `${site}/${path}.md${url.hash}`;
}
