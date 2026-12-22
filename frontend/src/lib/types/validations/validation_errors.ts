interface Errors {
    key: string;
    value: string[]
}
export interface ValidationErrors {
    type: string;
    title: string;
    status: string;
    errors: Errors;
}