<script lang="ts">
	import { fly } from 'svelte/transition';
	import type { PageProps } from './$types';
	import IconPicture from '@iconify-svelte/tabler/photo';

	let { data }: PageProps = $props();

	// for the profile details
</script>

<div class="flex h-screen items-center justify-center px-5 lg:px-0">
	<div
		in:fly={{ y: -50, duration: 200 }}
		class="h-[calc(100vh-1rem)] w-full max-w-4xl overflow-auto rounded-2xl bg-primary-main-white px-10 py-5"
	>
		<!-- for the header -->
		<div class="flex items-start gap-5">
			<!-- for the image -->
			<div class="h-32 w-32 rounded-full bg-primary-main-blue"></div>
			<div class="space-y-3">
				<div>
					<h1 class="font-primary-main-medium text-xl capitalize">
						{data.application_user.firstName}
						{data.application_user.lastName}
					</h1>

					<h2 class="text-lg">{data.application_user.email}</h2>

					<div class="flex items-center gap-2">
						<div class="h-3 w-3 rounded-full bg-green-600"></div>
						<div>
							<p class="text-lg text-gray-500 first-letter:capitalize">active account</p>
						</div>
					</div>
				</div>

				<button
					aria-label="upload photo button"
					title="Upload Profile"
					class="flex cursor-pointer items-center gap-3 rounded-full bg-primary-slight-green px-3 py-2 font-primary-main-medium text-primary-deep-green transition duration-200 first-letter:capitalize hover:bg-primary-light-green"
				>
					<IconPicture height="1.5em" class="shrink-0" />
					<span>Upload profile image</span>
				</button>
			</div>
		</div>
	</div>
</div>
