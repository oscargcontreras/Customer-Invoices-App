import { Invoice } from '../models/invoice.model';

export interface IInvoice {
    id: string;
}

export const setDataInvoice = (data: IInvoice): Invoice => ({
    id: data.id
});