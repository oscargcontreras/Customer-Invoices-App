import { Routes } from '@angular/router';
import { ListCustomers } from './views/customers/List/List.component';
import { ListInvoices } from './views/invoices/List/List.component';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'customers',
        pathMatch: 'full'
    },
    {
        path: 'customers',
        component: ListCustomers,
        title: 'Customers'
    },
    {
        path: 'customers/:customerId',
        component: ListInvoices,
        title: 'Customer Invoices'
    },
];
