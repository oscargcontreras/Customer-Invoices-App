import { DatePipe } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { Customer } from '../../../models/customer.model';

@Component({
  selector: 'app-list-customers',
  imports: [NzTableModule, NzButtonModule, DatePipe],
  templateUrl: './List.component.html',
})
export class ListCustomers implements OnInit {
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
    const checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId().has(id));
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
    this.listOfData.set(
      new Array(100).fill(0).map((_, index) => ({
        id: `customer-${index}`,
        name: `Edward King ${index}`,
        createdAt: new Date(),
        disabled: false
      }))
    );
  }

}