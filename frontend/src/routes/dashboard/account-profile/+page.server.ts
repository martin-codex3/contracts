import { redirect } from "@sveltejs/kit";
import type { PageServerLoad } from "./$types";

export const load: PageServerLoad = async ({ locals }) => {

    const application_user = locals.application_user;

    if (!application_user) { redirect(307, "/") }

    return { application_user }
}