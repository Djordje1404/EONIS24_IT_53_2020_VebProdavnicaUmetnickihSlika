import { Pipe, PipeTransform } from '@angular/core';
import { orderStatusEnum, paymentMethodEnum, paymentStatusEnum } from '../models/OrderHeader';

@Pipe({
  name: 'enumToString',
  standalone: true
})
export class EnumToStringPipe implements PipeTransform {

  transform(value: number, enumType: string): string {
    switch (enumType) {
      case 'orderStatus':
        return this.getOrderStatus(value);
      case 'paymentMethod':
        return this.getPaymentMethod(value);
      case 'paymentStatus':
        return this.getPaymentStatus(value);
      default:
        return value.toString();
    }
  }

  private getOrderStatus(value: number): string {
    switch (value) {
      case orderStatusEnum.Pending:
        return 'Pending';
      case orderStatusEnum.Approved:
        return 'Approved';
      case orderStatusEnum.Processing:
        return 'Processing';
      case orderStatusEnum.Shipped:
        return 'Shipped';
      case orderStatusEnum.Cancelled:
        return 'Cancelled';
      case orderStatusEnum.Failed:
        return 'Failed';
      default:
        return 'Unknown';
    }
  }

  private getPaymentMethod(value: number): string {
    switch (value) {
      case paymentMethodEnum.Card:
        return 'Card';
      case paymentMethodEnum.Paypal:
        return 'Paypal';
      default:
        return 'Unknown';
    }
  }

  private getPaymentStatus(value: number): string {
    switch (value) {
      case paymentStatusEnum.Pending:
        return 'Pending';
      case paymentStatusEnum.Approved:
        return 'Approved';
      case paymentStatusEnum.Rejected:
        return 'Rejected';
      default:
        return 'Unknown';
    }
  }
}