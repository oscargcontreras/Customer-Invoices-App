import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { Customer } from '../../../models/customer.model';
import { CustomerService } from '../../../services/customer.service';

@Component({
  selector: 'app-list-customers',
  imports: [NzTableModule, NzButtonModule, NzAlertModule, DatePipe],
  templateUrl: './List.component.html',
})
export class ListCustomers implements OnInit {
  private readonly customerService = inject(CustomerService);
  readonly loadingCustomers = signal(false);
  readonly errorMessage = signal('');
  readonly checked = signal(false);
  readonly loading = signal(false);
  readonly indeterminate = signal(false);
  readonly listOfData = signal<readonly Customer[]>([]);
  readonly listOfCurrentPageData = signal<readonly Customer[]>([]);
  readonly setOfCheckedId = signal(new Set<string>());

  updateCheckedSet(id: string, checked: boolean): void {
    this.setOfCheckedId.update(setOfCheckedId => {
      const next = new Set(setOfCheckedId);
      if (checked) {
        next.add(id);
      } else {
        next.delete(id);
      }
      return next;
    });
  }

  onCurrentPageDataChange(listOfCurrentPageData: readonly Customer[]): void {
    this.listOfCurrentPageData.set(listOfCurrentPageData);
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData().filter(({ disabled }) => !disabled);
    const checked = listOfEnabledData.length > 0 && listOfEnabledData.every(({ id }) => this.setOfCheckedId().has(id));
    this.checked.set(checked);
    this.indeterminate.set(listOfEnabledData.some(({ id }) => this.setOfCheckedId().has(id)) && !checked);
  }

  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData()
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }

  sendRequest(): void {
    this.loading.set(true);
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