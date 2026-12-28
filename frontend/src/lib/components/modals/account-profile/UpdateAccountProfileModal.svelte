<script lang="ts">
	import TextInputComponent from '#lib/components/inputs/TextInputComponent.svelte';
	import IconCancel from '@iconify-svelte/tabler/x';
	import { fade, fly } from 'svelte/transition';

	interface Props {
		closeModal: () => void;
		type: string;
		label: string;
		value: string | undefined;
		placeholder: string;
		fieldError: string | undefined;
		name: string;
	}

	const { closeModal, type, label, value, placeholder, name, fieldError }: Props = $props();
</script>

{#snippet formInput()}
	<TextInputComponent {type} {label} {value} {placeholder} {name} {fieldError} />
{/snippet}

<div
	in:fade={{ duration: 300 }}
	out:fade={{ duration: 300 }}
	class="fixed inset-0 flex items-center justify-center bg-black/30 px-5 lg:px-0"
>
	<div
		in:fly={{ y: 50, duration: 300 }}
		out:fly={{ y: 50, duration: 300 }}
		class="w-full max-w-sm space-y-5 rounded-4xl bg-primary-main-white px-10 py-5"
	>
		<!-- for the modal header -->
		<div class="flex items-center justify-between">
			<h1 class="font-primary-main-medium text-xl first-letter:capitalize">Update profile</h1>
			<button
				aria-label="close modal button"
				title="Close modal"
				onclick={closeModal}
				class="flex cursor-pointer items-center justify-center rounded-full p-2 transition duration-200 hover:bg-primary-main-blue/20"
			>
				<IconCancel height="1.3em" class="shrink-0" />
			</button>
		</div>

		<div>
			<p>
				Make changes to your profile. All the changes made will be synced to your data
				automatically.
			</p>
		</div>

		<div>
			<form action="?/updateProfile" method="POST">
				{@render formInput()}
			</form>
		</div>
	</div>
</div>
