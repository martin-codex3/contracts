<script lang="ts">
	import type { LayoutProps } from './$types';

	const { children }: LayoutProps = $props();

	interface Props {
		Icon: any;
		title: string;
		to: string;
	}

	const workspaceLinks: Props[] = $state([
		{
			Icon: '',
			title: 'Overview',
			to: '/dashboard/overview'
		},
		{
			Icon: '',
			title: 'All contracts',
			to: '/dashboard/all-contracts'
		},

		{
			Icon: '',
			title: 'Create contract',
			to: '/dashboard/create-contract'
		},

		{
			Icon: '',
			title: 'My tasks',
			to: '/dashboard/my-tast'
		},

		{
			Icon: '',
			title: 'Reviews $ approvals',
			to: '/dashboard/reviews-approvals'
		},

		{
			Icon: '',
			title: 'Signatures',
			to: '/dashboard/signature'
		}
	]);
</script>

<svelte:head>
	<title>Overview</title>
</svelte:head>

<div class="main__page__wrapper">
	<!-- for the main navigation -->
	<nav
		class="fixed top-0 right-0 left-0 flex h-[calc(100vh)] max-w-96 flex-col items-stretch justify-between bg-white px-5 py-4"
	>
		<!-- for the top header -->
		<div class="">
			<h1>site logo</h1>
		</div>

		<!-- for the links -->
		<div class="min-h-0">
			<ul>
				<li>
					<a href="/"> <span>hey</span> </a>
				</li>
			</ul>
		</div>

		<!-- for the account profile -->
		<div>
			<h1></h1>
		</div>
	</nav>

	<!-- for the main content -->
	<main class="">
		<section>
			{@render children()}
		</section>
	</main>
</div>
