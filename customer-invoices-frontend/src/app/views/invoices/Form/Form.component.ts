import { HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, Input, Output, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { Invoice } from '../../../models/invoice.model';
import { InvoiceService } from '../../../services/invoice.service';

@Component({
  selector: 'app-invoice-form',
  imports: [ReactiveFormsModule, NzFormModule, NzInputNumberModule, NzSelectModule, NzButtonModule],
  templateUrl: './Form.component.html',
})
export class InvoiceForm {
  private readonly fb = inject(FormBuilder);
  private readonly invoiceService = inject(InvoiceService);
  private readonly message = inject(NzMessageService);

  @Input({ required: true }) customerId!: string;
  @Output() saved = new EventEmitter<Invoice>();
  @Output() cancelled = new EventEmitter<void>();

  readonly saving = signal(false);

  readonly form = this.fb.group({
    totalAmount: this.fb.control<number | null>(null, [Validators.required, Validators.min(0), Validators.max(2147483647)]),
    status: this.fb.nonNullable.control('primerrecordatorio', Validators.required)
  });

  submit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach((control) => {
        control.markAsDirty();
        control.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    const { totalAmount, status } = this.form.getRawValue();

    this.saving.set(true);

    this.invoiceService
      .createInvoice({ customerId: this.customerId, totalAmount: totalAmount!, status })
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({
        next: (invoice) => {
          this.message.success('Factura creada.');
          this.form.reset();
          this.saved.emit(invoice);
        },
        error: (err: HttpErrorResponse) => this.message.error(err.error?.detail ?? 'No se pudo crear la factura.')
      });
  }
}
