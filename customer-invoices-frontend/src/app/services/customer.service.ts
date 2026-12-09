import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { setDataCustomer } from '../adapters/customer.adapter';
import { Customer } from '../models/customer.model';
import { ApiCustomers } from '../apis/api.customers';

@Injectable({
    providedIn: 'root'
})
export class CustomerService {
    constructor(private apiCustomer: ApiCustomers) {}

    getCustomer(id: string): Observable<Customer> {
        return this.apiCustomer.get(id).pipe(map((data) => setDataCustomer(data)));
    }
}