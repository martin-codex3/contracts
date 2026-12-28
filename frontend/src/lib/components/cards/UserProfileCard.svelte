<script lang="ts">
	import type { Component } from 'svelte';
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
