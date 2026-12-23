export interface IdentityError {
    code: string;
    description: string;
}

export interface ValidationErrors {
    type: string;
    title: string;
    status: string;
    detail?: string;
    errors: Record<string, string[]>;
    traceId: string;
    value?: IdentityError[]
}
