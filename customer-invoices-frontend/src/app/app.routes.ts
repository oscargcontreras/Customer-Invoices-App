import { Routes } from '@angular/router';
import { ListCustomers } from './views/customers/List/List.component';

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
];
