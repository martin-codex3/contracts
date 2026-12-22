import type { Actions } from "@sveltejs/kit";
import { BACKEND_API_ENDPOINT } from "$app/env/private";

export const actions: Actions = {
    createAccount: async ({ request, fetch }) => {

        const data = await request.formData();

        console.log(data)

        return { success: true }
    }
}