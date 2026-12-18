import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, Input, OnInit, signal } from '@angular/core';
import { finalize, forkJoin } from 'rxjs';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { InvoiceForm } from '../Form/Form.component';
import { InvoiceService } from '../../../services/invoice.service';
import { Invoice } from '../../../models/invoice.model';
import { CustomerService } from '../../../services/customer.service';
import { Customer } from '../../../models/customer.model';

@Component({
  selector: 'app-list-invoices',
  imports: [NzTableModule, NzButtonModule, NzAlertModule, NzIconModule, NzModalModule, InvoiceForm, DatePipe, DecimalPipe],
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

  readonly invoiceFormVisible = signal(false);

  ngOnInit(): void {
    this.loadInformation();
  }

  openInvoiceForm(): void {
    this.invoiceFormVisible.set(true);
  }

  closeInvoiceForm(): void {
    this.invoiceFormVisible.set(false);
  }

  onInvoiceSaved(): void {
    this.closeInvoiceForm();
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