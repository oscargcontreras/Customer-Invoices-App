import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { ICustomerRequest, setDataCustomer } from '../adapters/customer.adapter';
import { Customer } from '../models/customer.model';
import { ApiCustomers } from '../apis/api.customers';

@Injectable({
    providedIn: 'root'
})
export class CustomerService {
    constructor(private apiCustomer: ApiCustomers) {}

    getCustomers(): Observable<Customer[]> {
        return this.apiCustomer.getList().pipe(map((data) => data.map(setDataCustomer)));
    }

    getCustomer(id: string): Observable<Customer> {
        return this.apiCustomer.get(id).pipe(map((data) => setDataCustomer(data)));
    }

    createCustomer(payload: ICustomerRequest): Observable<Customer> {
        return this.apiCustomer.post(payload).pipe(map((data) => setDataCustomer(data)));
    }

    updateCustomer(id: string, payload: ICustomerRequest): Observable<Customer> {
        return this.apiCustomer.put(id, payload).pipe(map((data) => setDataCustomer(data)));
    }
}