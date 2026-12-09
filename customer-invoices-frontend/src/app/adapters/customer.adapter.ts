import { Customer } from '../models/customer.model';

export interface ICustomer {
    id: string;
    name: string;
    createdAt: string;
}

export const setDataCustomer = (data: ICustomer): Customer => ({
    id: data.id,
    name: data.name,
    createdAt: new Date(data.createdAt),
    disabled: false
});
