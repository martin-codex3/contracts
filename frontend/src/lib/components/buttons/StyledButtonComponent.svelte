<script lang="ts">
	interface Props {
		title: string;
	}

	const { title }: Props = $props();
</script>

<div>
	<button
		aria-label="save button"
		{title}
		class="flex h-12 w-52 cursor-pointer items-center justify-center rounded-full bg-primary-main-blue font-primary-main-medium text-primary-light-gray shadow-sm transition duration-150"
	>
		<span class="first-letter:capitalize">{title}</span>
	</button>
</div>
