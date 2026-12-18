import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { IInvoiceRequest, setDataInvoice } from '../adapters/invoice.adapter';
import { Invoice } from '../models/invoice.model';
import { ApiInvoices } from '../apis/api.invoices';

@Injectable({
    providedIn: 'root'
})
export class InvoiceService {
    constructor(private apiInvoice: ApiInvoices) {}

    getInvoice(id: string): Observable<Invoice> {
        return this.apiInvoice.get(id).pipe(map((data) => setDataInvoice(data)));
    }

    getListByCustomer(customer: string): Observable<Invoice[]> {
        return this.apiInvoice.getListByCustomer(customer).pipe(map((data) => data.map(setDataInvoice)));
    }

    createInvoice(payload: IInvoiceRequest): Observable<Invoice> {
        return this.apiInvoice.post(payload).pipe(map((data) => setDataInvoice(data)));
    }

    processByCustomer(customer: string): Observable<void> {
        return this.apiInvoice.processByCustomer(customer);
    }
}