import type { Handle } from "@sveltejs/kit/hooks";
import { BACKEND_API_ENDPOINT } from "$app/env/private";

export const handle: Handle = async ({ event, resolve }) => {

    event.locals.access_token = event.cookies.get("access_token") ?? null;
    event.locals.application_user = null;

    if (event.locals.access_token) {
        console.log("We are hitting here")
    } else {
        console.log("user not logged in")
    }

    const response = await resolve(event);
    return response;
}