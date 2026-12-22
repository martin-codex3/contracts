<script lang="ts">
	import { TabState } from '#lib/shared/shared.svelte.ts';
	import StyledButtonComponent from '../buttons/StyledButtonComponent.svelte';
	import TextInputComponent from '../inputs/TextInputComponent.svelte';

	const handleToggleIndex = () => {
		TabState.toggleTab = true;
	};
</script>

<div class="space-y-14">
	<div>
		<h1 class="font-primary-main-medium text-2xl first-letter:uppercase">get started</h1>
		<p class="text-lg text-gray-500 first-letter:uppercase">
			Create your account and bring your organisation into a smarter way of managing contracts.
		</p>
	</div>
	<div class="space-y-3">
		<div>
			<form action="">
				<div class="form__input__wrapper space-y-7">
					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder="John"
							value=""
							fieldError=""
							label="First name"
						/>

						<TextInputComponent
							type="text"
							placeholder="Doe"
							value=""
							fieldError=""
							label="Last name"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="email"
							placeholder="user@example.com"
							value=""
							fieldError=""
							label="Email"
						/>

						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError=""
							label="Phone number"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError=""
							label="Organisation name"
						/>

						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError=""
							label="Organisation type"
						/>
					</div>

					<div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
						<TextInputComponent
							type="text"
							placeholder=""
							value=""
							fieldError=""
							label="Industry"
						/>

						<TextInputComponent
							type="email"
							placeholder=""
							value=""
							fieldError=""
							label="Email address"
						/>
					</div>

					<StyledButtonComponent title="create account" />
				</div>
			</form>
		</div>
	</div>
</div>
