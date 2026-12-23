<script lang="ts">
	import LoadingSVG from '@iconify-svelte/svg-spinners/180-ring';

	interface Props {
		title: string;
		isLoading: boolean;
	}

	const { title, isLoading }: Props = $props();
</script>

<div>
	<button
		aria-label="save button"
		{title}
		class={[
			'flex h-12 w-52 cursor-pointer items-center justify-center rounded-full bg-primary-main-blue font-primary-main-medium text-primary-light-gray shadow-sm transition duration-150'
		]}
	>
		{#if isLoading}
			<span class="flex items-center gap-2">
				<LoadingSVG height="1.2em" class="shrink-0" />
				Processing...
			</span>
		{:else}
			<span class="first-letter:capitalize">{title}</span>
		{/if}
	</button>
</div>
