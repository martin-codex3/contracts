<script lang="ts">
	interface Props {
		label?: string;
		placeholder?: string;
		fieldError?: string;
		children?: any;
	}

	const { label, placeholder, fieldError, children }: Props = $props();
</script>

<div>
	{#if label}
		<label for={label} class="first-letter:capitalize">{label}</label>
	{/if}

	<select {placeholder} id={label} class={[fieldError ? '' : '']}>
		{@render children()}
	</select>
	{#if fieldError}
		<span class="text-sm text-red-600">{fieldError}</span>
	{/if}
</div>
