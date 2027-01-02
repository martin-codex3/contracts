import type { Handle } from "@sveltejs/kit/hooks";
import { BACKEND_API_ENDPOINT } from "$app/env/private";
import { redirect } from "@sveltejs/kit";
import { error } from "node:console";
import type { ApplicationUserResponse } from "#lib/types/users/application_user_response.ts";
import { page } from "$app/state";

export const handle: Handle = async ({ event, resolve }) => {

    event.locals.access_token = event.cookies.get("access_token") ?? null;
    event.locals.application_user = null;

    const access_token = event.locals.access_token;
    const PUBLIC_PATH = "/dashboard"

    if (!access_token) {
        if (event.url.pathname.startsWith("/dashboard")) {
            redirect(307, "/")
        }
    }

    if (access_token) {

        const response = await fetch(`${BACKEND_API_ENDPOINT}/api/accounts/me`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${access_token}`
            }
        });

        if (!response.ok) {
            error(response.status, "Failed to fetch the data")
        }

        // we will check if the token is expired or revoked here 
        if (response.status === 401 || response.status === 403) {
            event.cookies.delete("access_token", { path: "/" });
            event.locals.application_user = null;
            event.locals.access_token = null;
        }

        // we will return the response here 
        const data: ApplicationUserResponse = await response.json();

        event.locals.application_user = data;
    }

    const response = await resolve(event);
    return response;
}