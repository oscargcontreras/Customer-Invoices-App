import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Api } from './api.base';
import { IInvoice, IInvoiceRequest } from '../adapters/invoice.adapter';
import { IPageResult, setPageAdapter } from '../adapters/page.adapter';

@Injectable({
    providedIn: 'root'
})
export class ApiInvoices extends Api {
    getList(page: number, filters: string): Observable<IPageResult<IInvoice>> {
        const pageQuery: string = setPageAdapter(page, 8);
        const header = this.createOptions();
        return this.http.get<IPageResult<IInvoice>>(`${this.urlBase}/invoices?${pageQuery}${filters}`, header);
    }
    getListByCustomer(customer: string): Observable<IInvoice[]> {
        const header = this.createOptions();
        return this.http.get<IInvoice[]>(`${this.urlBase}/invoices?customerId=${customer}`, header);
    }
    get(id: string): Observable<IInvoice> {
        const header = this.createOptions();
        return this.http.get<IInvoice>(`${this.urlBase}/invoices/${id}`, header);
    }
    post(payload: IInvoiceRequest): Observable<IInvoice> {
        const header = this.createOptions();
        return this.http.post<IInvoice>(`${this.urlBase}/invoices`, payload, header);
    }
    processByCustomer(customer: string): Observable<void> {
        const header = this.createOptions();
        return this.http.post<void>(`${this.urlBase}/invoices/customers/${customer}/process`, null, header);
    }
}
