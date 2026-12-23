<script lang="ts">
	interface Props {
		type: string;
		label: string;
		value: string;
		placeholder: string;
		fieldError: string | undefined;
		name: string;
	}

	const { type, label, value, placeholder, fieldError, name }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="first-letter:capitalize">{label}</label>
	{/if}

	<input
		{type}
		{placeholder}
		{value}
		{name}
		id={label}
		class={[
			'mt-1 w-full rounded-lg border border-gray-300 py-3 transition duration-200 focus:border-primary-main-blue focus:ring-1 focus:ring-primary-main-blue focus:outline-none',
			fieldError ? 'border border-red-600 bg-red-50 ring-1 ring-red-600' : ''
		]}
	/>
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
