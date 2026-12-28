<script lang="ts">
	import type { Component } from 'svelte';
	import IconPencil from '@iconify-svelte/tabler/pencil';

	interface Props {
		title: string;
		description: string;
		value: string | undefined;
		Icon: any;
		length: number;
		index: number;
		openModal: () => void;
	}

	let { title, description, value, Icon, length, index, openModal }: Props = $props();
</script>

<!-- for the profile header -->
{#snippet cardHeader(title: string, Icon: Component, description: string)}
	<div class="flex items-center gap-5">
		<div>
			<Icon height="1.3em" class="shrink-0" />
		</div>

		<div>
			<h1 class="font-primary-main-medium text-lg first-letter:capitalize">{title}</h1>
			<p class="text-lg text-gray-700">{description}</p>
		</div>
	</div>
{/snippet}

<!-- for the card body -->
{#snippet cardBody(value: string | undefined)}
	<div class="flex items-center gap-5">
		<div>
			<h2>{value}</h2>
		</div>

		<div>
			<button
				aria-label="open update modal"
				title="Open Modal"
				onclick={openModal}
				class="flex cursor-pointer items-center justify-center rounded-full p-2 transition duration-200 hover:bg-primary-main-blue/20"
			>
				<IconPencil height="1.5em" class="shrink-0" />
			</button>
		</div>
	</div>
{/snippet}

<div
	class={[
		'flex items-center justify-between bg-primary-light-gray px-3 py-5',
		index === 0 ? 'rounded-tl-4xl rounded-tr-4xl rounded-b-xl' : 'rounded-xl',
		index === length - 1 ? 'rounded-br-4xl rounded-bl-4xl' : ''
	]}
>
	{@render cardHeader(title, Icon, description)}
	{@render cardBody(value)}
</div>
