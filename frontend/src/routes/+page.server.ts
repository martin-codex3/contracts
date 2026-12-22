import type { Actions } from "@sveltejs/kit";
import { BACKEND_API_ENDPOINT } from "$app/env/private";
import type { CreateAccount } from "#lib/types/auth/create_acount.ts";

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
        const password = data.get("password")?.toString().trim() ?? "";

        // for the payload here 
        const payload: CreateAccount = {
            firstName: firstName,
            lastName: lastName,
            email: email,
            emailAddress: emailAddress,
            phoneNumber: phoneNumber,
            address: address,
            country: country,
            organisationName: organisationName,
            organisationPhoneNumber: organisationPhoneNumber,
            organisationType: organisationType,
            password: password,
            industry: industry
        }

        console.log(payload);

        return { success: true }
    }
}