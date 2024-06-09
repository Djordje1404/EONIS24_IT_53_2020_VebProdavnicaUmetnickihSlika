import { OrderDetail } from "./OrderDetail";

export class StripePaymentDto {
  amount: number;
  token: string;
  orderDetails: OrderDetail[];
  phoneNumber: string;
  streetAddress: string;
  city: string;
  state: string;
  postalCode: string;
  customerId: string;

  constructor(
    amount: number,
    token: string,
    orderDetails: OrderDetail[],
    phoneNumber: string,
    streetAddress: string,
    city: string,
    state: string,
    postalCode: string,
    customerId: string
  ) {
    this.amount = amount;
    this.token = token;
    this.orderDetails = orderDetails;
    this.phoneNumber = phoneNumber;
    this.streetAddress = streetAddress;
    this.city = city;
    this.state = state;
    this.postalCode = postalCode;
    this.customerId = customerId;
  }
}