import { redirect, type Actions } from "@sveltejs/kit";
import type { PageServerLoad } from "./$types";

export const load: PageServerLoad = async ({ locals }) => {

    const application_user = locals.application_user;

    if (!application_user) { redirect(307, "/") }

    return { application_user }
}

export const actions: Actions = {
    updateProfile: async ({ locals, fetch, request }) => { }
}