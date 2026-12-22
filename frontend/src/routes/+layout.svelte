<script lang="ts">
	import './layout.css';
	import favicon from '#lib/assets/favicon.svg';
	import type { LayoutProps } from './$types';
	import { Toaster } from 'svelte-sonner';

	let { children }: LayoutProps = $props();
</script>

<svelte:head>
	<title>Contracts Portal</title>
</svelte:head>

<Toaster />
<main class="min-h-screen">
	{@render children()}
</main>
