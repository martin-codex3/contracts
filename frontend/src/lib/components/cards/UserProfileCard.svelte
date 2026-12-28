<script lang="ts">
	import type { Component } from 'svelte';
	import IconPencil from '@iconify-svelte/tabler/pencil';

	interface Props {
		title: string;
		description: string;
		value: string | undefined;
		Icon: any;
		onClick: () => void;
	}

	let { title, description, value, Icon, onClick }: Props = $props();
</script>

<!-- for the profile header -->
{#snippet profileHeader(title: string, Icon: Component, description: string)}
	<div class="flex items-center gap-5">
		<div>
			{Icon}
		</div>

		<div>
			<h1>{title}</h1>
			<p>{description}</p>
		</div>
	</div>
{/snippet}

<!-- for the card body -->
{#snippet cardBody(value: string)}
	<div class="flex items-center gap-5">
		<div>
			<h2>{value}</h2>
		</div>

		<div>
			<button
				aria-label="open update modal"
				title="Open Modal"
				class="flex items-center justify-center rounded-full p-2 transition duration-200 hover:bg-primary-main-blue/20"
			>
				<IconPencil height="1.3em" class="shrink-0" />
			</button>
		</div>
	</div>
{/snippet}
