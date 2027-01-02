<script lang="ts">
	import { fly } from 'svelte/transition';
	import type { PageProps } from './$types';
	import IconPicture from '@iconify-svelte/tabler/photo';
	import IconBriefcase from '@iconify-svelte/tabler/briefcase';
	import IconFileDescription from '@iconify-svelte/tabler/file-description';
	import IconFolder from '@iconify-svelte/tabler/folder';
	import IconMail from '@iconify-svelte/tabler/mail';
	import IconPhone from '@iconify-svelte/tabler/phone';
	import IconPhoto from '@iconify-svelte/tabler/photo';
	import IconUser from '@iconify-svelte/tabler/user';
	import UserProfileCard from '#lib/components/cards/UserProfileCard.svelte';
	import UpdateAccountProfileModal from '#lib/components/modals/account-profile/UpdateAccountProfileModal.svelte';

	let { data }: PageProps = $props();

	// for the profile details
	interface Props {
		title: string;
		description: string;
		value: string | undefined;
		Icon: any;
		name: string;
	}

	const profileData: Props[] = $derived([
		{
			title: 'First name',
			description: 'The first name for the user',
			value: data.application_user.firstName ?? '',
			Icon: IconUser,
			name: 'first_name'
		},
		{
			title: 'Last name',
			description: 'The last name for the user',
			value: data.application_user.lastName ?? '',
			Icon: IconUser,
			name: 'last_name'
		},
		{
			title: 'Email',
			description: 'The email address for the user',
			value: data.application_user.email ?? '',
			Icon: IconMail,
			name: 'email'
		},
		{
			title: 'Phone number',
			description: 'The phone number for the user',
			value: data.application_user.phoneNumber ?? '',
			Icon: IconPhone,
			name: 'phone_number'
		},
		{
			title: 'Job title',
			description: 'The role or job title for the user',
			value: data.application_user.jobTitle ?? '',
			Icon: IconBriefcase,
			name: 'job_title'
		},
		{
			title: 'Profile image name',
			description: 'The stored file name of the profile image',
			value: data.application_user.profileImageName ?? '',
			Icon: IconPhoto,
			name: 'profile_image_name'
		},
		{
			title: 'Profile image path',
			description: 'The storage path for the profile image',
			value: data.application_user.profileImagePath ?? '',
			Icon: IconFolder,
			name: 'profile_image_path'
		},
		{
			title: 'Profile description',
			description: 'A short bio or description for the user',
			value: data.application_user.profileDescription ?? '',
			Icon: IconFileDescription,
			name: 'profile_description'
		}
	]);

	// for the fields
	let fieldType: string = $state('');
	let fieldLabel: string = $state('');
	let fieldValue: string | undefined = $state('');
	let fieldPlaceholder: string = $state('');
	let FieldError: string | undefined = $state('');
	let fieldName: string = $state('');

	let openModal: boolean = $state(false);

	const handleOpenModal = (field: Props) => {
		openModal = true;

		if (openModal) {
			// we will fill the fields with the values here
			fieldLabel = field.title;
			fieldValue = field.value;
			fieldName = field.name;
		}
	};

	const handleCloseModal = () => {
		openModal = false;
	};
</script>

<svelte:head>
	<title>Account Profile</title>
</svelte:head>

<div class="flex h-screen items-center justify-center overflow-hidden px-5 lg:px-0">
	<div
		in:fly={{ y: -50, duration: 200 }}
		class="flex h-[calc(100vh-1rem)] w-full flex-col rounded-xl bg-primary-main-white px-5 py-3"
	>
		<div class="min-h-0 scrollbar-thin space-y-10 overflow-auto px-5">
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

			<!-- for the main content -->
			<div class="space-y-1">
				{#each profileData as profile, index (profile)}
					<UserProfileCard
						title={profile.title}
						description={profile.description}
						value={profile.value}
						Icon={profile.Icon}
						length={profileData.length}
						{index}
						openModal={() => handleOpenModal(profile)}
					/>
				{/each}
			</div>
		</div>
	</div>
</div>

<!-- for the update modal here -->
{#if openModal}
	<UpdateAccountProfileModal
		closeModal={handleCloseModal}
		type={fieldType}
		value={fieldValue}
		label={fieldLabel}
		placeholder={fieldPlaceholder}
		fieldError={FieldError}
		name={fieldName}
	/>
{/if}
