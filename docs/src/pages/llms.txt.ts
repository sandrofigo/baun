import type { APIRoute } from 'astro';
import { getSections, markdownUrl, site } from '../llms';

// The index of the docs for AI agents, https://llmstxt.org.
export const GET: APIRoute = async () => {
	const sections = (await getSections()).map(
		(section) =>
			`## ${section.label}\n\n` +
			section.docs
				.map((doc) => `- [${doc.data.title}](${markdownUrl(doc.id)})${doc.data.description ? `: ${doc.data.description}` : ''}`)
				.join('\n'),
	);

	const text = `# baun

> baun is a build pipeline system that lets you write any kind of workflow, such as CI/CD, releases, or local automation, in plain C#.

A build is a regular C# program: a \`partial class\` whose steps are methods that return a \`Step\`, built with the \`=> _ => _\` builder syntax, and baun runs them in dependency order. Builds reference the [Baun](https://www.nuget.org/packages/Baun) NuGet package and run with the \`baun\` CLI (\`dotnet tool install --global Baun.Cli\`). baun is in early development, so APIs may change.

Every page below is Markdown. [All docs in one file](${site}/llms-full.txt). Source code: https://github.com/sandrofigo/baun

${sections.join('\n\n')}
`;

	return new Response(text, { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
};
