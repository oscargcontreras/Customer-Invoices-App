import { HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, Input, Output, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Customer } from '../../../models/customer.model';
import { CustomerService } from '../../../services/customer.service';

@Component({
  selector: 'app-customer-form',
  imports: [ReactiveFormsModule, NzFormModule, NzInputModule, NzButtonModule],
  templateUrl: './Form.component.html',
})
export class CustomerForm {
  private readonly fb = inject(FormBuilder);
  private readonly customerService = inject(CustomerService);
  private readonly message = inject(NzMessageService);
  private customerId: string | null = null;

  @Output() saved = new EventEmitter<Customer>();
  @Output() cancelled = new EventEmitter<void>();

  readonly saving = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(254)]]
  });

  @Input() set customer(customer: Customer | null) {
    this.customerId = customer?.id ?? null;
    this.form.reset({ name: customer?.name ?? '', email: customer?.email ?? '' });
  }

  get isEdit(): boolean {
    return this.customerId !== null;
  }

  submit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach((control) => {
        control.markAsDirty();
        control.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    const payload = this.form.getRawValue();
    const request = this.customerId
      ? this.customerService.updateCustomer(this.customerId, payload)
      : this.customerService.createCustomer(payload);

    this.saving.set(true);

    request
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({
        next: (customer) => {
          this.message.success(this.isEdit ? 'Cliente actualizado.' : 'Cliente creado.');
          this.saved.emit(customer);
        },
        error: (err: HttpErrorResponse) =>
          this.message.error(err.error?.detail ?? (err.status === 404 ? 'El cliente ya no existe.' : 'No se pudo guardar el cliente.'))
      });
  }
}
