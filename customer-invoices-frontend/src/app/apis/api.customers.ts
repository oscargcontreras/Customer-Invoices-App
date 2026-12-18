import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Api } from './api.base';
import { ICustomer, ICustomerRequest } from '../adapters/customer.adapter';

@Injectable({
    providedIn: 'root'
})
export class ApiCustomers extends Api {
    getList(): Observable<ICustomer[]> {
        const header = this.createOptions();
        return this.http.get<ICustomer[]>(`${this.urlBase}/customers`, header);
    }
    get(id: string): Observable<ICustomer> {
        const header = this.createOptions();
        return this.http.get<ICustomer>(`${this.urlBase}/customers/${id}`, header);
    }
    post(payload: ICustomerRequest): Observable<ICustomer> {
        const header = this.createOptions();
        return this.http.post<ICustomer>(`${this.urlBase}/customers`, payload, header);
    }
    put(id: string, payload: ICustomerRequest): Observable<ICustomer> {
        const header = this.createOptions();
        return this.http.put<ICustomer>(`${this.urlBase}/customers/${id}`, payload, header);
    }
}
