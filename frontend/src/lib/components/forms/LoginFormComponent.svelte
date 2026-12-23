<script lang="ts">
	import { TabState } from '#lib/shared/shared.svelte.ts';
	import { fly } from 'svelte/transition';
	import StyledButtonComponent from '../buttons/StyledButtonComponent.svelte';
	import TextInputComponent from '../inputs/TextInputComponent.svelte';

	const handleToggleIndex = () => {
		TabState.toggleTab = true;
	};
</script>

<div class="space-y-14">
	<div>
		<h1 class="font-primary-main-medium text-2xl first-letter:uppercase">welcome back</h1>
		<p class="text-lg text-gray-500 first-letter:uppercase">
			Sign in to your account to manage your contracts, collaborate with your team, review
			agreements and keep every deal moving forward.
		</p>
	</div>
	<div class="space-y-3">
		<div>
			<form action="">
				<div class="form__input__wrapper space-y-7">
					<TextInputComponent
						type="email"
						placeholder="user@gmail.com"
						value=""
						fieldError=""
						name="email"
						label="Email"
					/>

					<TextInputComponent
						type="password"
						placeholder="user@gmail.com"
						value=""
						fieldError=""
						name="password"
						label="Password"
					/>

					<StyledButtonComponent title="Log in" />
				</div>
			</form>
		</div>

		<div class="flex flex-col items-start">
			<h1 class="first-letter:capitalize">don't have an account?</h1>
			<button
				aria-label="account link"
				title="Create Account"
				onclick={handleToggleIndex}
				class="decoration cursor-pointer text-primary-main-blue underline underline-offset-4"
			>
				<span>Create account</span>
			</button>
		</div>
	</div>
</div>
