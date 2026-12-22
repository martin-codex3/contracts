<script lang="ts">
	interface Props {
		type?: string;
		label?: string;
		value?: string;
		placeholder?: string;
		fieldError?: string;
	}

	const { type, label, value, placeholder, fieldError }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="first-letter:capitalize">{label}</label>
	{/if}

	<input {type} {placeholder} value="{value} id={label}" class={[fieldError ? '' : '']} />
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
