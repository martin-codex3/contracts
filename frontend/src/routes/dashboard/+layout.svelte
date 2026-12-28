<script lang="ts">
	import type { LayoutProps } from './$types';
	import IconActivity from '@iconify-svelte/tabler/activity';
	import IconBell from '@iconify-svelte/tabler/bell';
	import IconBuilding from '@iconify-svelte/tabler/building';
	import IconChecklist from '@iconify-svelte/tabler/checklist';
	import IconFilePlus from '@iconify-svelte/tabler/file-plus';
	import IconFiles from '@iconify-svelte/tabler/files';
	import IconFileText from '@iconify-svelte/tabler/file-text';
	import IconGitBranch from '@iconify-svelte/tabler/git-branch';
	import IconLayoutDashboard from '@iconify-svelte/tabler/dashboard';
	import IconMailOpened from '@iconify-svelte/tabler/mail-opened';
	import IconReportAnalytics from '@iconify-svelte/tabler/report-analytics';
	import IconSettings from '@iconify-svelte/tabler/settings';
	import IconShieldLock from '@iconify-svelte/tabler/shield-lock';
	import IconSignature from '@iconify-svelte/tabler/signature';
	import IconSitemap from '@iconify-svelte/tabler/sitemap';
	import IconUserCheck from '@iconify-svelte/tabler/user-check';
	import IconUsers from '@iconify-svelte/tabler/users';
	import IconCollapse from '@iconify-svelte/tabler/layout-sidebar-left-collapse';
	import IconOpen from '@iconify-svelte/tabler/layout-sidebar-right-collapse';
	import IconOptions from '@iconify-svelte/tabler/caret-up-down';
	import IconClose from '@iconify-svelte/tabler/x';
	import IconLogout from '@iconify-svelte/tabler/logout';

	import { page } from '$app/state';
	import { toggleNavigation } from '../../shared.svelte';
	import { fade, fly, slide } from 'svelte/transition';
	import { goto } from '$app/navigation';

	const { children, data }: LayoutProps = $props();

	interface NavLink {
		Icon: any;
		title: string;
		to: string;
	}

	const workspaceLinks: NavLink[] = $state([
		{
			Icon: IconLayoutDashboard,
			title: 'Overview',
			to: '/dashboard'
		},
		{
			Icon: IconFiles,
			title: 'All contracts',
			to: '/dashboard/all-contracts'
		},
		{
			Icon: IconFilePlus,
			title: 'Create contract',
			to: '/dashboard/create-contract'
		},
		{
			Icon: IconChecklist,
			title: 'My tasks',
			to: '/dashboard/my-tasks'
		},
		{
			Icon: IconUserCheck,
			title: 'Reviews & approvals',
			to: '/dashboard/reviews-approvals'
		},
		{
			Icon: IconSignature,
			title: 'Signatures',
			to: '/dashboard/signatures'
		}
	]);

	const businessNetworkLinks: NavLink[] = $state([
		{
			Icon: IconBuilding,
			title: 'Organisation',
			to: '/dashboard/organisation'
		},
		{
			Icon: IconMailOpened,
			title: 'Invitations',
			to: '/dashboard/invitations'
		}
	]);

	const organisationManagementLinks: NavLink[] = $state([
		{
			Icon: IconUsers,
			title: 'Members',
			to: '/dashboard/members'
		},
		{
			Icon: IconSitemap,
			title: 'Departments',
			to: '/dashboard/departments'
		},
		{
			Icon: IconShieldLock,
			title: 'Role & permissions',
			to: '/dashboard/roles-permissions'
		}
	]);

	const configurationLinks: NavLink[] = $state([
		{
			Icon: IconGitBranch,
			title: 'Workflow templates',
			to: '/dashboard/workflow-templates'
		},
		{
			Icon: IconFileText,
			title: 'Contract templates',
			to: '/dashboard/contract-templates'
		},
		{
			Icon: IconShieldLock,
			title: 'Role & permissions',
			to: '/dashboard/roles-permissions'
		}
	]);

	const insightAndSettingsLinks: NavLink[] = $state([
		{
			Icon: IconReportAnalytics,
			title: 'Reports',
			to: '/dashboard/reports'
		},
		{
			Icon: IconActivity,
			title: 'Activity & audit logs',
			to: '/dashboard/activity'
		},
		{
			Icon: IconBell,
			title: 'Notifications',
			to: '/dashboard/notifications'
		},
		{
			Icon: IconSettings,
			title: 'Organisation settings',
			to: '/dashboard/organisation-settings'
		}
	]);

	const collapsedLinks: NavLink[] = $state([
		{
			Icon: IconLayoutDashboard,
			title: 'Overview',
			to: '/dashboard'
		},
		{
			Icon: IconFiles,
			title: 'All contracts',
			to: '/dashboard/all-contracts'
		},
		{
			Icon: IconFilePlus,
			title: 'Create contract',
			to: '/dashboard/create-contract'
		},
		{
			Icon: IconChecklist,
			title: 'My tasks',
			to: '/dashboard/my-tasks'
		}
	]);

	const handleToggleNavigation = () => {
		toggleNavigation.toggleNav = !toggleNavigation.toggleNav;
	};

	let openOptionsModal: boolean = $state(false);

	const handleOpenOptionsModal = () => {
		openOptionsModal = true;
	};

	const handleCloseOptionsModal = () => {
		openOptionsModal = false;
	};

	const handleGoToProfile = async () => {
		await goto('/dashboard/account-profile');
		handleCloseOptionsModal();
	};
</script>

<svelte:head>
	<title>Overview</title>
</svelte:head>

<div class="main__page__wrapper">
	<!-- for the main navigation -->
	{#if toggleNavigation.toggleNav}
		<nav
			transition:slide={{ axis: 'x', duration: 300 }}
			class="fixed top-0 right-0 left-0 flex h-[calc(100vh)] max-w-96 flex-col items-stretch justify-between overflow-hidden bg-white px-2 py-2"
		>
			<!-- for the top header -->
			<div class="flex items-center justify-between px-5 py-2">
				<div>
					<h1 class="text-xl capitalize">contracts</h1>
				</div>

				<button
					aria-label="close panel button"
					title="Collapse Navigation"
					onclick={handleToggleNavigation}
					class="flex cursor-pointer items-center justify-center rounded-full bg-primary-light-gray p-2"
				>
					<IconCollapse height="1.3em" class="shrink-0" />
				</button>
			</div>

			<!-- for the links -->
			<div class="min-h-0 scrollbar-thin space-y-5 overflow-auto px-3 py-3">
				<!-- for the workspace links -->
				<div class="space-y-1">
					<div>
						<h1 class="ps-2 font-semibold text-gray-500 first-letter:capitalize">workspace</h1>
					</div>

					<div>
						<ul class="space-y-1">
							{#each workspaceLinks as link}
								<a
									href={link.to}
									class={[
										'flex items-center gap-2 rounded-full px-2 py-2 font-primary-main-medium hover:bg-primary-main-blue/20 hover:text-blue-950',
										page.url.pathname.startsWith(link.to)
											? 'bg-primary-main-blue text-primary-light-gray'
											: ''
									]}
								>
									<link.Icon height="1.3em" class="shrink-0" />
									<span>{link.title}</span>
								</a>
							{/each}
						</ul>
					</div>
				</div>

				<!-- business network links -->
				<div class="space-y-1">
					<div>
						<h1 class="ps-2 font-semibold text-gray-500 first-letter:capitalize">business links</h1>
					</div>

					<div>
						<ul class="space-y-1">
							{#each businessNetworkLinks as link}
								<a
									href={link.to}
									class="flex items-center gap-2 rounded-full px-2 py-2 font-primary-main-medium transition duration-200 hover:bg-primary-main-blue/20 hover:text-blue-950"
								>
									<link.Icon height="1.3em" class="shrink-0" />
									<span>{link.title}</span>
								</a>
							{/each}
						</ul>
					</div>
				</div>

				<!-- for organisation -->
				<div class="space-y-1">
					<div>
						<h1 class="ps-2 font-semibold text-gray-500 first-letter:capitalize">
							organisation management
						</h1>
					</div>

					<div>
						<ul class="space-y-1">
							{#each organisationManagementLinks as link}
								<a
									href={link.to}
									class="flex items-center gap-2 rounded-full px-2 py-2 font-primary-main-medium transition duration-200 hover:bg-primary-main-blue/20 hover:text-blue-950"
								>
									<link.Icon height="1.3em" class="shrink-0" />
									<span>{link.title}</span>
								</a>
							{/each}
						</ul>
					</div>
				</div>

				<!-- configuration -->
				<div class="space-y-1">
					<div>
						<h1 class="ps-2 font-semibold text-gray-500 first-letter:capitalize">configurations</h1>
					</div>

					<div>
						<ul class="space-y-1">
							{#each configurationLinks as link}
								<a
									href={link.to}
									class="flex items-center gap-2 rounded-full px-2 py-2 font-primary-main-medium transition duration-200 hover:bg-primary-main-blue/20 hover:text-blue-950"
								>
									<link.Icon height="1.3em" class="shrink-0" />
									<span>{link.title}</span>
								</a>
							{/each}
						</ul>
					</div>
				</div>

				<!-- for insights and settings -->
				<div class="space-y-1">
					<div>
						<h1 class="ps-2 font-semibold text-gray-500 first-letter:capitalize">
							insights & settings
						</h1>
					</div>

					<div>
						<ul class="space-y-1">
							{#each insightAndSettingsLinks as link}
								<a
									href={link.to}
									class="flex items-center gap-2 rounded-full px-2 py-2 font-primary-main-medium transition duration-200 hover:bg-primary-main-blue/20 hover:text-blue-950"
								>
									<link.Icon height="1.3em" class="shrink-0" />
									<span>{link.title}</span>
								</a>
							{/each}
						</ul>
					</div>
				</div>
			</div>

			<!-- for the account profile -->
			<div class="px-3">
				<div
					class="flex w-full items-center justify-between gap-2 rounded-tl-4xl rounded-tr-4xl rounded-b-xl bg-primary-main-blue/30 p-2"
				>
					<div class="flex items-center gap-3">
						<div
							class="flex h-12 w-12 items-center justify-center rounded-full bg-primary-main-blue"
						>
							{#if data.user}
								<h1 class="font-primary-main-medium text-lg text-white uppercase">
									{data.user.firstName.slice(0, 1)}
								</h1>
							{/if}
						</div>

						<div>
							<h2 class="font-primary-main-medium first-letter:uppercase">
								{data.user.firstName}
								{data.user.lastName}
							</h2>
						</div>
					</div>

					<div>
						<button
							aria-label="more options"
							title="More options"
							onclick={handleOpenOptionsModal}
							class="flex cursor-pointer items-center justify-center rounded-full bg-primary-main-blue p-3 text-white"
						>
							<IconOptions height="1.5em" class="shrink-0" />
						</button>
					</div>
				</div>
			</div>
		</nav>
	{:else}
		<nav
			class="fixed top-0 right-0 left-0 flex h-[calc(100vh)] max-w-28 flex-col items-center justify-between overflow-hidden bg-white px-2 py-5"
		>
			<div class="">
				<button
					aria-label="close panel button"
					title="Collapse Navigation"
					onclick={handleToggleNavigation}
					class="flex cursor-pointer items-center justify-center rounded-full bg-gray-200 p-2"
				>
					<IconOpen height="1.3em" class="shrink-0" />
				</button>
			</div>

			<div class="min-h-0">
				<ul class="space-y-3">
					{#each collapsedLinks as link}
						<a
							href={link.to}
							title={link.title}
							class={[
								'flex items-center justify-center rounded-full bg-primary-light-gray p-3 font-primary-main-medium transition duration-200 hover:bg-primary-main-blue/20 hover:text-blue-950',
								page.url.pathname.startsWith(link.to)
									? 'bg-primary-main-blue text-primary-light-gray'
									: ''
							]}
						>
							<link.Icon height="1.5em" class="shrink-0" />
						</a>
					{/each}
				</ul>
			</div>

			<!-- for the profile here -->
			<div>
				<h1>profile</h1>
			</div>
		</nav>
	{/if}

	<!-- the options modal here  -->
	{#if openOptionsModal}
		<div
			in:fade={{ duration: 300 }}
			out:fade={{ duration: 300 }}
			class="fixed inset-0 z-50 bg-black/30 backdrop-blur-xs"
		>
			<div
				in:fly={{ y: 50, duration: 300 }}
				out:fly={{ y: 50, duration: 300 }}
				class="absolute bottom-20 left-5 flex h-96 w-sm flex-col justify-between rounded-4xl bg-white px-5 py-3"
			>
				<!-- for the header -->
				<div class="flex items-center justify-end">
					<button
						aria-label="close button"
						title="Close Modal"
						onclick={handleCloseOptionsModal}
						class="flex cursor-pointer items-center justify-center rounded-full bg-primary-main-blue/20 p-2 text-blue-950"
					>
						<IconClose height="1.3em" class="shrink-0" />
					</button>
				</div>

				<div class="space-y-1">
					<div
						class="rounded-lr-lg space-y-3 rounded-tl-4xl rounded-tr-4xl rounded-br-xl rounded-bl-xl bg-gray-200 px-2 py-3"
					>
						<div class="flex items-center gap-2">
							<div class="h-14 w-14 rounded-full bg-primary-main-blue"></div>

							<div>
								<h1 class="font-primary-main-medium">{data.user.firstName} {data.user.lastName}</h1>
								<p class="text-sm">{data.user.email}</p>
							</div>
						</div>

						<div>
							<button
								aria-label="account button"
								title="Manage account"
								onclick={handleGoToProfile}
								class="flex w-full cursor-pointer items-center justify-center rounded-full bg-primary-main-blue py-2 text-white"
							>
								<span class="font-primary-main-medium">Manage your account</span>
							</button>
						</div>
					</div>

					<button
						aria-label="manage organisation"
						title="Maranage business"
						class="flex w-full cursor-pointer items-center gap-2 rounded-xl bg-gray-200 px-3 py-5 font-primary-main-medium transition duration-150 hover:bg-gray-300"
					>
						<IconBuilding height="1.5em" class="shrink-0" />
						<span>Manage your business</span>
					</button>

					<button
						aria-label="manage organisation"
						title="Log out"
						class="flex w-full cursor-pointer items-center gap-2 rounded-xl rounded-b-4xl bg-gray-200 px-3 py-5 font-primary-main-medium transition duration-150 hover:bg-gray-300"
					>
						<IconLogout height="1.5em" class="shrink-0" />
						<span>Sign out from your account</span>
					</button>
				</div>
			</div>
		</div>
	{/if}

	<!-- for the main content -->
	<main class="">
		<section class={[!toggleNavigation.toggleNav ? 'ms-28 px-3' : 'ms-96 px-3']}>
			{@render children()}
		</section>
	</main>
</div>
