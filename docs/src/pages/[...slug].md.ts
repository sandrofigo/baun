import type { APIRoute, GetStaticPaths } from 'astro';
import { getDocs, toMarkdown } from '../llms';

// The Markdown version of every docs page, such as /guides/concept.md for /guides/concept/.
export const getStaticPaths = (async () =>
	(await getDocs()).map((doc) => ({ params: { slug: doc.id }, props: { doc } }))) satisfies GetStaticPaths;

export const GET: APIRoute = ({ props }) =>
	new Response(toMarkdown(props.doc), { headers: { 'Content-Type': 'text/markdown; charset=utf-8' } });
