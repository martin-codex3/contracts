<script lang="ts">
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<div class="flex h-screen items-center justify-center px-5 lg:px-0">
	<div
		class="h-[calc(100vh-1rem)] w-full max-w-4xl overflow-auto rounded-2xl bg-primary-main-white px-10 py-3"
	>
		<!-- for the header -->
		<div class="flex items-center gap-3">
			<!-- for the image -->
			<div class="h-32 w-32 rounded-full bg-primary-main-blue"></div>
			<div>
				<h1></h1>
			</div>
		</div>
	</div>
</div>
