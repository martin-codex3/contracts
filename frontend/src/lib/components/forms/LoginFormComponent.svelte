<script lang="ts">
	import TextInputComponent from '../inputs/TextInputComponent.svelte';
</script>

<div>
	<form action="">
		<div class="form__input__wrapper">
			<TextInputComponent
				type="text"
				placeholder="user@gmail.com"
				value=""
				fieldError=""
				label="Email"
			/>

			<TextInputComponent
				type="password"
				placeholder="user@gmail.com"
				value=""
				fieldError=""
				label="Password"
			/>
		</div>
	</form>
</div>
