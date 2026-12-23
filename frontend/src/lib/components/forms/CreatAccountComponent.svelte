<script lang="ts">
	import { TabState } from '#lib/shared/shared.svelte.ts';
	import { enhance } from '$app/forms';
	import { toast } from 'svelte-sonner';
	import StyledButtonComponent from '../buttons/StyledButtonComponent.svelte';
	import SelectInputComponent from '../inputs/SelectInputComponent.svelte';
	import TextInputComponent from '../inputs/TextInputComponent.svelte';
	import IconArrowBack from '@iconify-svelte/tabler/chevron-left';
	import { getCountryDataList } from 'countries-list';
	import type { FormProp } from '#lib/types/forms/form_prop.ts';
	import { derived } from 'svelte/store';
	import type { ValidationErrors } from '#lib/types/validations/validation_errors.ts';

	interface Props {
		form: FormProp | null;
	}

	let { form }: Props = $props();

	const handleToggleIndex = () => {
		TabState.toggleTab = false;
	};

	let isCreatingAccount: boolean = $state(false);

	// we will handle the incomming errors here
	let errorTitle: string = $state('');

	$effect(() => {
		if (form?.problem) {
			errorTitle = form?.problem?.title;
		}

		if (form?.problem?.value) {
			errorTitle = 'Correct the errors first';
		}
	});

	const fieldError = (field: string): string => {
		return form?.problem?.errors?.[field]?.[0] ?? '';
	};
</script>

<div class="space-y-10">
	<div class="space-y-5">
		<div>
			<button
				aria-label="Back button"
				title="Go back"
				onclick={handleToggleIndex}
				class="flex cursor-pointer items-center justify-center rounded-full bg-primary-main-blue p-2 text-primary-light-gray"
			>
				<IconArrowBack height="1.5em" class="shrink-0" />
			</button>
		</div>
		<div>
			<h1 class="font-primary-main-medium text-2xl first-letter:uppercase">get started</h1>
			<p class="text-lg text-gray-500 first-letter:uppercase">
				Create your account and bring your organisation into a smarter way of managing contracts.
			</p>
		</div>
	</div>
	<div class="space-y-3">
		<div>
			<form
				action="?/createAccount"
				method="POST"
				use:enhance={() => {
					isCreatingAccount = true;
					return async ({ result, update }) => {
						await update();
						isCreatingAccount = false;

						if (result.type === 'error') {
							toast.error(errorTitle);
						}

						if (result.type === 'failure') {
							toast.error(errorTitle);
						}

						if (result.type === 'success') {
							toast.success('Mate we are good to go');
						}
					};
				}}
			>
				<div class="form__input__wrapper space-y-7">
					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder="John"
							value=""
							fieldError={fieldError('FirstName')}
							name="firstName"
							label="First name"
						/>

						<TextInputComponent
							type="text"
							placeholder="Doe"
							value=""
							fieldError={fieldError('LastName')}
							name="lastName"
							label="Last name"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="email"
							placeholder="user@example.com"
							value=""
							fieldError={fieldError('Email')}
							name="email"
							label="Email"
						/>

						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError={fieldError('PhoneNumber')}
							name="phoneNumber"
							label="Phone number"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError={fieldError('OrganisationName')}
							name="organisationName"
							label="Organisation name"
						/>

						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError={fieldError('OrganisationType')}
							name="organisationType"
							label="Organisation type"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError={fieldError('Industry')}
							name="industry"
							label="Industry"
						/>

						<TextInputComponent
							type="email"
							placeholder=""
							value=""
							fieldError={fieldError('EmailAddress')}
							name="emailAddress"
							label="Email address"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError={fieldError('OrganisationPhoneNumber')}
							name="organisationPhoneNumber"
							label="Organisation phone"
						/>

						<SelectInputComponent
							name="country"
							placeholder=""
							fieldError={fieldError('Country')}
							label="Country"
						>
							<option value="">Select option</option>
							{#each getCountryDataList() as country}
								<option value={country.name}>{country.name}</option>
							{/each}
						</SelectInputComponent>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							name="address"
							value=""
							fieldError={fieldError('Address')}
							label="Address"
						/>

						<TextInputComponent
							type="password"
							placeholder=""
							value=""
							fieldError={fieldError('Password')}
							name="password"
							label="Password"
						/>
					</div>

					<StyledButtonComponent title="create account" isLoading={isCreatingAccount} />
				</div>
			</form>
		</div>
	</div>
</div>
