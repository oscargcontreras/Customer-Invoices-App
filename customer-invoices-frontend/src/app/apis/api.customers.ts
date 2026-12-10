import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Api } from './api.base';
import { ICustomer } from '../adapters/customer.adapter';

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
    post(payload: ICustomer): Observable<string> {
        const header = this.createOptions();
        return this.http.post<string>(`${this.urlBase}/customers`, payload, header);
    }
}
