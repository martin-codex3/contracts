<script lang="ts">
	import CreatAccountComponent from '#lib/components/forms/CreatAccountComponent.svelte';
	import LoginFormComponent from '#lib/components/forms/LoginFormComponent.svelte';
	import { TabState } from '#lib/shared/shared.svelte.ts';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head>
	<title>Authentication</title>
</svelte:head>

<div class="flex h-screen items-center justify-center overflow-hidden px-5 lg:px-0">
	<div
		class="mx-auto flex h-[calc(100vh-2rem)] w-full max-w-2xl flex-col justify-between space-y-5 rounded-[40px] border border-primary-main-gray bg-white px-5 py-5 md:px-10 lg:px-10"
	>
		<!-- for the header -->
		<div class="">
			<div>
				<h1 class="font-primary-main-medium text-3xl capitalize">contract's portal</h1>
			</div>
		</div>

		<div class="h-full flex-1 scrollbar-thin overflow-auto px-6">
			{#if !TabState.toggleTab}
				<LoginFormComponent {form} />
			{:else}
				<CreatAccountComponent {form} />
			{/if}
		</div>
	</div>
</div>
