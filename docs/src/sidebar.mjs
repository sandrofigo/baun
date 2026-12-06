// The sidebar of the site. llms.txt uses it too, so it lists the pages in the same sections and order.
// The API section is generated with the API pages by `baun GenerateApiDocs`.
import api from './api-sidebar.json' with { type: 'json' };

export const sidebar = [
	{ label: 'Getting Started', slug: 'getting-started' },
	{
		label: 'Guides',
		items: [
			'guides/concept',
			'guides/control-flow',
			'guides/assertions',
			'guides/paths',
			'guides/hooks',
			'guides/parameters',
			'guides/modules',
			'guides/enumerations',
			'guides/logging',
			'guides/tools',
			'guides/solutions-and-projects',
			'guides/ci',
			'guides/project-or-single-file',
			'guides/migrating-from-nuke',
		],
	},
	{
		label: 'Customization',
		items: ['customization/configuration', 'customization/console-output', 'customization/logging-output'],
	},
	{
		label: 'Tools',
		items: ['tools/dotnet', 'tools/git'],
	},
	{
		label: 'Reference',
		items: ['reference/cli', 'reference/diagnostics'],
	},
	{
		label: 'API',
		items: api,
	},
	{
		label: 'Contributing',
		items: ['contributing/development'],
	},
];
