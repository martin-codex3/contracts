import type { ValidationErrors } from "../validations/validation_errors"

export interface FormProp {
    success?: boolean
    problem?: ValidationErrors
}