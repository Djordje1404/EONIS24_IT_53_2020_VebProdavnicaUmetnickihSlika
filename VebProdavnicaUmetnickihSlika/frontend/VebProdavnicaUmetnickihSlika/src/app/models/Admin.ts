export enum roleEnum {
    Admin = 0,
    Customer = 1
  }

export class Admin {
    adminId!: string;
    firstName!: string;
    lastName!: string;
    state: string;
    city: string;
    streetAddress: string;
    postalCode: string;
    role: roleEnum;
    email: string;
    phoneNumber: string;
    password: string;
    userName: string;
    salt: string;

}