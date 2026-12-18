import { Customer } from '../models/customer.model';

export interface ICustomer {
    id: string;
    name: string;
    email: string;
    createdAt: string;
}

export interface ICustomerRequest {
    name: string;
    email: string;
}

export const setDataCustomer = (data: ICustomer): Customer => ({
    id: data.id,
    name: data.name,
    email: data.email,
    createdAt: new Date(data.createdAt),
    disabled: false
});
