<script lang="ts">
	import LoginFormComponent from '#lib/components/forms/LoginFormComponent.svelte';
	import IconNumbers1 from '@iconify-svelte/tabler/number-1';
	import IconNumbers2 from '@iconify-svelte/tabler/number-2';
</script>

<svelte:head>
	<title>Authentication</title>
</svelte:head>

<div class="flex h-screen items-center justify-center overflow-hidden">
	<div
		class="flex h-[calc(100vh-2rem)] w-2xl flex-col justify-between space-y-10 rounded-[40px] border border-primary-main-gray bg-white px-14 py-5"
	>
		<!-- for the header -->
		<div class="">
			<div>
				<h1 class="font-primary-main-medium text-3xl capitalize">contract's portal</h1>
			</div>
		</div>

		<div class="min-h-0 w-full scrollbar-thin overflow-auto px-6 py-5">
			<LoginFormComponent />
		</div>

		<div>
			<h1>footer</h1>
		</div>
	</div>
</div>
