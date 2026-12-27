// See https://svelte.dev/docs/kit/types#app.d.ts

import type { ApplicationUserResponse } from "#lib/types/users/application_user_response.ts";

// for information about these interfaces
declare global {
	namespace App {
		// interface Error {}
		interface Locals {
			access_token: string | null,
			application_user: ApplicationUserResponse | null
		}
		// interface PageData {}
		// interface PageState {}
		// interface Platform {}
	}
}

export { };
