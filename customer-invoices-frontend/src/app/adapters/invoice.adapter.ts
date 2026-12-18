import { Invoice } from '../models/invoice.model';

export interface IInvoice {
    id: string;
    status: string;
    totalAmount: number;
    customerId: string;
    createdAt: Date;
}

export interface IInvoiceRequest {
    customerId: string;
    totalAmount: number;
    status: string;
}

export const setDataInvoice = (data: IInvoice): Invoice => ({
    id: data.id,
    status: data.status,
    totalAmount: data.totalAmount,
    customerId: data.customerId,
    createdAt: data.createdAt
});