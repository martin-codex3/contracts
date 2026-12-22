<script lang="ts">
	interface Props {
		type: string;
		label: string;
		value: string;
		placeholder: string;
		fieldError: string;
	}

	const { type, label, value, placeholder, fieldError }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="first-letter:capitalize">{label}</label>
	{/if}

	<input
		{type}
		{placeholder}
		{value}
		id={label}
		class="mt-1 w-full rounded-lg border border-gray-300 py-3 transition duration-200 focus:border-primary-main-green focus:ring-1 focus:ring-primary-main-green focus:outline-none"
	/>
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
