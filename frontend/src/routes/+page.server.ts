import { fail, redirect, type Actions } from "@sveltejs/kit";
import { BACKEND_API_ENDPOINT } from "$app/env/private";
import type { CreateAccount } from "#lib/types/auth/create_acount.ts";
import type { ValidationErrors } from "#lib/types/validations/validation_errors.ts";
import type { TokenResponse } from "#lib/types/token/token_response.ts";


export const actions: Actions = {
    createAccount: async ({ request, fetch }) => {

        const data = await request.formData();

        const firstName = data.get("firstName")?.toString().trim() ?? "";
        const lastName = data.get("lastName")?.toString().trim() ?? "";
        const email = data.get("email")?.toString().trim() ?? "";
        const phoneNumber = data.get("phoneNumber")?.toString().trim() ?? "";
        const organisationName = data.get("organisationName")?.toString().trim() ?? "";
        const organisationType = data.get("organisationType")?.toString().trim() ?? "";
        const industry = data.get("industry")?.toString().trim() ?? "";
        const emailAddress = data.get("emailAddress")?.toString().trim() ?? "";
        const organisationPhoneNumber = data.get("organisationPhoneNumber")?.toString().trim() ?? "";
        const country = data.get("country")?.toString().trim() ?? "";
        const address = data.get("address")?.toString().trim() ?? "";
        const password = data.get("password")?.toString() ?? "";

        // for the payload here 
        const payload: CreateAccount = {
            firstName,
            lastName,
            email,
            emailAddress,
            phoneNumber,
            address,
            country,
            organisationName,
            organisationPhoneNumber,
            organisationType,
            password,
            industry
        }


        const response = await fetch(`${BACKEND_API_ENDPOINT}/api/accounts/create-account`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        if (!response.ok) {
            const problem: ValidationErrors = await response.json();
            return fail(response.status, { problem });
        }

        if (response.ok) {
            const payload = await response.json();
            console.log(payload);
        }

        return { success: true }
    },

    loginUser: async ({ request, fetch, cookies }) => {
        const data = await request.formData();

        const email = data.get("email")?.toString().trim() ?? "";
        const password = data.get("password")?.toString().trim() ?? "";

        const payload = {
            "email": email,
            "password": password
        }

        const response = await fetch(`${BACKEND_API_ENDPOINT}/api/accounts/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        if (!response.ok) {
            const problem: ValidationErrors = await response.json();
            return fail(response.status, { problem })
        }

        if (response.ok) {
            const payload = await response.json();
            const token_response: TokenResponse = payload.value;

            if (token_response) {
                cookies.set("access_token", token_response.token,
                    { secure: true, httpOnly: true, sameSite: "lax" }
                )

                // we will redirect the page here
                redirect(303, "/dashboard");
            }

        }

        return { success: true }
    }
}