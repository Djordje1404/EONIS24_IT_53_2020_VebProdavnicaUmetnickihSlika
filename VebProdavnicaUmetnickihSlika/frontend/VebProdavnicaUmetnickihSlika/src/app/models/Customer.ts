import { roleEnum } from "./Admin";

export class Customer{
    customerId!: string;
    firstName!: string;
    lastName!: string;
    userName!: string;
    state: string;
    city: string;
    streetAddress: string;
    postalCode: string;
    role: roleEnum;
    email: string;
    phoneNumber: string;
    password: string;
    salt: string;
    
}