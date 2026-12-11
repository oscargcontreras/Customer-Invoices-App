import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, Input, OnInit, signal } from '@angular/core';
import { finalize, forkJoin } from 'rxjs';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { InvoiceService } from '../../../services/invoice.service';
import { Invoice } from '../../../models/invoice.model';
import { CustomerService } from '../../../services/customer.service';
import { Customer } from '../../../models/customer.model';

@Component({
  selector: 'app-list-invoices',
  imports: [NzTableModule, NzButtonModule, NzAlertModule, NzTagModule, DatePipe, DecimalPipe],
  templateUrl: './List.component.html',
})
export class ListInvoices implements OnInit {
  private readonly invoiceService = inject(InvoiceService);
  private readonly customerService = inject(CustomerService);
  @Input() customerId!: string;
  readonly loadingInvoices = signal(false);
  readonly errorMessage = signal('');
  readonly loading = signal(false);
  readonly customer = signal<Customer | null>(null);
  readonly listOfData = signal<Invoice[]>([]);
  readonly listOfCurrentPageData = signal<Invoice[]>([]);

  readonly statusLabels: Record<string, { label: string; color: string }> = {
    primerrecordatorio: { label: 'Primer recordatorio', color: 'blue' },
    segundorecordatorio: { label: 'Segundo recordatorio', color: 'orange' },
    desactivado: { label: 'Desactivado', color: 'red' }
  };

  ngOnInit(): void {
    this.loadInformation();
  }

  loadInformation(){
    forkJoin({
      customer: this.customerService.getCustomer(this.customerId),
      invoices: this.invoiceService.getListByCustomer(this.customerId),
    }).subscribe({
      next: (data) => {
        this.customer.set(data.customer)
        this.listOfData.set(data.invoices)
      },
      error: () => this.errorMessage.set('No se pudieron cargar las facturas.')
    });
  }
}