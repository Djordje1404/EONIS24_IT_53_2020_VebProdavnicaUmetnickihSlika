export enum orderStatusEnum{
    Pending = 0,
    Approved = 1,
    Processing = 2,
    Shipped = 3, 
    Cancelled = 4,
    Failed = 5
}

export enum paymentMethodEnum{
    Card = 0,
    Paypal = 1
}

export enum paymentStatusEnum{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}


export class OrderHeader {
    orderId: string;
    orderDate!: Date;
    shippingDate!: Date;
    orderTotal: number;
    orderStatus: orderStatusEnum;
    paymentMethod: paymentMethodEnum;
    paymentStatus: paymentStatusEnum;
    paymentDate: Date;
    trackingNumber: string;
    carrier: string;
    phoneNumber!: string;
    streetAddress!: string;
    city!: string;
    state!: string;
    postalCode!: string;
    customerId!: string;
    adminId!: string;
    paymentIntentId!: string;
}