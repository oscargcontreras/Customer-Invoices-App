import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzTableModule } from 'ng-zorro-antd/table';
import { Customer } from '../../../models/customer.model';
import { CustomerService } from '../../../services/customer.service';
import { InvoiceService } from '../../../services/invoice.service';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { CustomerForm } from '../Form/Form.component';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-list-customers',
  imports: [NzTableModule, NzButtonModule, NzAlertModule, DatePipe, NzPopconfirmModule, NzIconModule, NzModalModule, CustomerForm],
  templateUrl: './List.component.html',
})
export class ListCustomers implements OnInit {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private readonly customerService = inject(CustomerService);
  private readonly invoiceService = inject(InvoiceService);
  private readonly message = inject(NzMessageService);
  readonly loadingCustomers = signal(false);
  readonly errorMessage = signal('');
  readonly loading = signal(false);
  readonly listOfData = signal<Customer[]>([]);
  readonly listOfCurrentPageData = signal<Customer[]>([]);
  readonly customerFormVisible = signal(false);
  readonly selectedCustomer = signal<Customer | null>(null);

  onCurrentPageDataChange(listOfCurrentPageData: Customer[]): void {
    this.listOfCurrentPageData.set(listOfCurrentPageData);
  }

  processCustomer(customerId: string): void {
    this.loading.set(true);

    this.invoiceService
      .processByCustomer(customerId)
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: () => this.message.success('El procesamiento de las facturas se inició en segundo plano.'),
        error: (err: HttpErrorResponse) =>
          this.message.error(err.error?.detail ?? 'No se pudo iniciar el procesamiento de las facturas.')
      });
  }

  openCustomerForm(customer: Customer | null = null): void {
    this.selectedCustomer.set(customer);
    this.customerFormVisible.set(true);
  }

  closeCustomerForm(): void {
    this.customerFormVisible.set(false);
  }

  onCustomerSaved(): void {
    this.closeCustomerForm();
    this.loadCustomers();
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