<script lang="ts">
	interface Props {
		label?: string;
		placeholder?: string;
		fieldError?: string;
		children?: any;
		name: string;
	}

	const { label, placeholder, fieldError, name, children }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="first-letter:capitalize">{label}</label>
	{/if}

	<select
		{placeholder}
		id={label}
		{name}
		class={[
			'mt-1 w-full rounded-lg border border-gray-300 py-3 transition duration-200 focus:border-primary-main-blue focus:ring-1 focus:ring-primary-main-blue focus:outline-none',
			fieldError ? 'border-red-600  ring-red-600' : ''
		]}
	>
		{@render children()}
	</select>
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
