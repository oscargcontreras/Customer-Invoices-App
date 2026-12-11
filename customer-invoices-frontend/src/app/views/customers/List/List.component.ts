import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { Customer } from '../../../models/customer.model';
import { CustomerService } from '../../../services/customer.service';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-list-customers',
  imports: [NzTableModule, NzButtonModule, NzAlertModule, DatePipe, NzPopconfirmModule, NzIconModule],
  templateUrl: './List.component.html',
})
export class ListCustomers implements OnInit {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private readonly customerService = inject(CustomerService);
  readonly loadingCustomers = signal(false);
  readonly errorMessage = signal('');
  readonly loading = signal(false);
  readonly listOfData = signal<Customer[]>([]);
  readonly listOfCurrentPageData = signal<Customer[]>([]);

  onCurrentPageDataChange(listOfCurrentPageData: Customer[]): void {
    this.listOfCurrentPageData.set(listOfCurrentPageData);
  }

  processCustomer(customerId: string): void {
    this.loading.set(true);
  }

  searchCustomer(customerId: string): void {
    this.router.navigate([customerId], { relativeTo: this.route });
  }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.loadingCustomers.set(true);
    this.errorMessage.set('');

    this.customerService
      .getCustomers()
      .pipe(
        finalize(() => this.loadingCustomers.set(false))
      )
      .subscribe({
        next: (customers) => this.listOfData.set(customers),
        error: () => this.errorMessage.set('No se pudieron cargar los clientes.')
      });
  }

}