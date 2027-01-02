<script lang="ts">
	import TextAreaInputComponent from '#lib/components/inputs/TextAreaInputComponent.svelte';
	import TextInputComponent from '#lib/components/inputs/TextInputComponent.svelte';
	import IconCancel from '@iconify-svelte/tabler/x';
	import { fade, fly } from 'svelte/transition';
	import LoadingSVG from '@iconify-svelte/svg-spinners/180-ring';
	import { enhance } from '$app/forms';
	import { toast } from 'svelte-sonner';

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

	let isUpdatingDetail: boolean = $state(false);
</script>

{#snippet formInput()}
	{#if name === 'profile_description'}
		<TextAreaInputComponent {label} {value} {placeholder} {name} {fieldError} />
	{:else}
		<TextInputComponent {type} {label} {value} {placeholder} {name} {fieldError} />
	{/if}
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
			<h1 class="font-primary-main-medium text-2xl first-letter:capitalize">Update profile</h1>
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
				Update your profile details below. Any changes you make will sync to your account
				automatically.
			</p>
		</div>

		<div>
			<form
				action="?/updateProfile"
				method="POST"
				use:enhance={() => {
					isUpdatingDetail = true;
					return async ({ update, result }) => {
						await update({ reset: false });
						isUpdatingDetail = false;

						if (result.type === 'error') {
							toast.error('Some error mate');
						}

						if (result.type === 'failure') {
							toast.error('Some error mate');
						}

						if (result.type === 'success') {
							toast.success('All good mate');
						}
					};
				}}
			>
				<div class="form__wrapper space-y-7">
					{@render formInput()}
					<div>
						<button
							aria-label="Update detail button"
							title="Update Account"
							class="flex w-54 cursor-pointer items-center justify-center gap-3 rounded-full bg-primary-main-blue p-3 text-primary-main-white"
						>
							{#if isUpdatingDetail}
								<LoadingSVG height="1.3em" class="shrink-0" />
								<span>Processing...</span>
							{:else}
								<span>Update detail</span>
							{/if}
						</button>
					</div>
				</div>
			</form>
		</div>
	</div>
</div>
