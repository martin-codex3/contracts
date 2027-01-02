<script lang="ts">
	interface Props {
		type: string;
		label: string;
		value: string | undefined;
		placeholder: string;
		fieldError: string | undefined;
		name: string;
	}

	const { type, label, value, placeholder, fieldError, name }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="font-primary-main-medium first-letter:capitalize">
			{label}
		</label>
	{/if}

	<input
		{type}
		{placeholder}
		{value}
		{name}
		id={label}
		class={[
			'mt-1 w-full rounded-lg border border-gray-300 px-3 py-3 transition duration-200 focus:border-primary-main-blue focus:ring-1 focus:ring-primary-main-blue focus:outline-none',
			fieldError ? 'border-red-600  ring-red-600' : ''
		]}
	/>
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
