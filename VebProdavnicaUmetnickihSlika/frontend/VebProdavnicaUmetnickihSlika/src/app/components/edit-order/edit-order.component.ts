import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { OrderDetail } from '../../models/OrderDetail';
import { OrderHeader, orderStatusEnum, paymentMethodEnum, paymentStatusEnum } from '../../models/OrderHeader';
import { OrderDetailService } from '../../services/order-detail.service';
import { OrderHeaderService } from '../../services/order-header.service';
import { EnumToStringPipe } from '../../pipes/enum-to-string.pipe';
import { ProductService } from '../../services/product.service';
import { forkJoin } from 'rxjs';
import { FormsModule, ReactiveFormsModule, Validators, FormBuilder, FormGroup } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-edit-order',
  standalone: true,
  imports: [CommonModule, NavbarComponent, EnumToStringPipe, FormsModule, ReactiveFormsModule],
  templateUrl: './edit-order.component.html',
  styleUrls: ['./edit-order.component.css']
})
export class EditOrderComponent implements OnInit {
  orderId: string | null = null;
  orderHeader: OrderHeader | null = null;
  orderDetails: OrderDetail[] = [];
  productMap: { [key: string]: any } = {};
  userRole: string | null = null;
  updateSuccessMessage: string | null = null;
  admins: any[] = [];
  selectedCountryCode: string = '';
  orderHeaderForm: FormGroup;

  countryCodes: string[] = [
    '+1', '+1-242', '+1-246', '+1-264', '+1-268', '+1-284', '+1-340', '+1-345', '+1-441', '+1-473', '+1-649', 
    '+1-664', '+1-670', '+1-671', '+1-684', '+1-721', '+1-758', '+1-767', '+1-784', '+1-809', '+1-829', '+1-868', 
    '+1-869', '+1-876', '+20', '+211', '+212', '+213', '+216', '+218', '+220', '+221', '+222', '+223', '+224', '+225', 
    '+226', '+227', '+228', '+229', '+230', '+231', '+232', '+233', '+234', '+235', '+236', '+237', '+238', '+239', 
    '+240', '+241', '+242', '+243', '+244', '+245', '+246', '+248', '+249', '+250', '+251', '+252', '+253', '+254', 
    '+255', '+256', '+257', '+258', '+260', '+261', '+262', '+262-269', '+262-976', '+263', '+264', '+265', '+266', 
    '+267', '+268', '+269', '+27', '+290', '+291', '+297', '+298', '+299', '+30', '+31', '+32', '+33', '+34', '+350', 
    '+351', '+352', '+353', '+354', '+355', '+356', '+357', '+358', '+359', '+36', '+370', '+371', '+372', '+373', 
    '+374', '+375', '+376', '+377', '+378', '+379', '+380', '+381', '+382', '+383', '+385', '+386', '+387', '+389', 
    '+39', '+40', '+41', '+420', '+421', '+423', '+43', '+44', '+45', '+46', '+47', '+48', '+49', '+500', '+501', 
    '+502', '+503', '+504', '+505', '+506', '+507', '+508', '+509', '+51', '+52', '+53', '+54', '+55', '+56', '+57', 
    '+58', '+590', '+591', '+592', '+593', '+594', '+595', '+596', '+597', '+598', '+599', '+60', '+61', '+62', 
    '+63', '+64', '+65', '+66', '+670', '+672', '+673', '+674', '+675', '+676', '+677', '+678', '+679', '+680', '+681', 
    '+682', '+683', '+685', '+686', '+687', '+688', '+689', '+690', '+691', '+692', '+7', '+81', '+82', '+84', '+850', 
    '+852', '+853', '+855', '+856', '+86', '+880', '+886', '+90', '+91', '+92', '+93', '+94', '+95', '+960', '+961', 
    '+962', '+963', '+964', '+965', '+966', '+967', '+968', '+970', '+971', '+972', '+973', '+974', '+975', '+976', 
    '+977', '+98', '+992', '+993', '+994', '+995', '+996', '+998'
  ];

  states: string[] = [
    'Afghanistan', 'Albania', 'Algeria', 'Andorra', 'Angola', 'Antigua and Barbuda', 'Argentina', 'Armenia', 'Australia', 
    'Austria', 'Azerbaijan', 'Bahamas', 'Bahrain', 'Bangladesh', 'Barbados', 'Belarus', 'Belgium', 'Belize', 'Benin', 
    'Bhutan', 'Bolivia', 'Bosnia and Herzegovina', 'Botswana', 'Brazil', 'Brunei', 'Bulgaria', 'Burkina Faso', 'Burundi', 
    'Cabo Verde', 'Cambodia', 'Cameroon', 'Canada', 'Central African Republic', 'Chad', 'Chile', 'China', 'Colombia', 
    'Comoros', 'Congo, Democratic Republic of the', 'Congo, Republic of the', 'Costa Rica', 'Croatia', 'Cuba', 'Cyprus', 
    'Czech Republic', 'Denmark', 'Djibouti', 'Dominica', 'Dominican Republic', 'East Timor (Timor-Leste)', 'Ecuador', 
    'Egypt', 'El Salvador', 'Equatorial Guinea', 'Eritrea', 'Estonia', 'Eswatini', 'Ethiopia', 'Fiji', 'Finland', 
    'France', 'Gabon', 'Gambia', 'Georgia', 'Germany', 'Ghana', 'Greece', 'Grenada', 'Guatemala', 'Guinea', 'Guinea-Bissau', 
    'Guyana', 'Haiti', 'Honduras', 'Hungary', 'Iceland', 'India', 'Indonesia', 'Iran', 'Iraq', 'Ireland', 'Israel', 
    'Italy', 'Jamaica', 'Japan', 'Jordan', 'Kazakhstan', 'Kenya', 'Kiribati', 'Korea, North', 'Korea, South', 
    'Kuwait', 'Kyrgyzstan', 'Laos', 'Latvia', 'Lebanon', 'Lesotho', 'Liberia', 'Libya', 'Liechtenstein', 'Lithuania', 
    'Luxembourg', 'Madagascar', 'Malawi', 'Malaysia', 'Maldives', 'Mali', 'Malta', 'Marshall Islands', 'Mauritania', 
    'Mauritius', 'Mexico', 'Micronesia', 'Moldova', 'Monaco', 'Mongolia', 'Montenegro', 'Morocco', 'Mozambique', 'Myanmar', 
    'Namibia', 'Nauru', 'Nepal', 'Netherlands', 'New Zealand', 'Nicaragua', 'Niger', 'Nigeria', 'North Macedonia', 'Norway', 
    'Oman', 'Pakistan', 'Palau', 'Palestine', 'Panama', 'Papua New Guinea', 'Paraguay', 'Peru', 'Philippines', 'Poland', 
    'Portugal', 'Qatar', 'Romania', 'Russia', 'Rwanda', 'Saint Kitts and Nevis', 'Saint Lucia', 'Saint Vincent and the Grenadines', 
    'Samoa', 'San Marino', 'Sao Tome and Principe', 'Saudi Arabia', 'Senegal', 'Serbia', 'Seychelles', 'Sierra Leone', 
    'Singapore', 'Slovakia', 'Slovenia', 'Solomon Islands', 'Somalia', 'South Africa', 'South Sudan', 'Spain', 'Sri Lanka', 
    'Sudan', 'Suriname', 'Sweden', 'Switzerland', 'Syria', 'Taiwan', 'Tajikistan', 'Tanzania', 'Thailand', 'Togo', 'Tonga', 
    'Trinidad and Tobago', 'Tunisia', 'Turkey', 'Turkmenistan', 'Tuvalu', 'Uganda', 'Ukraine', 'United Arab Emirates', 
    'United Kingdom', 'United States', 'Uruguay', 'Uzbekistan', 'Vanuatu', 'Vatican City', 'Venezuela', 'Vietnam', 'Yemen', 
    'Zambia', 'Zimbabwe'
  ];

  orderStatuses = [
    { value: orderStatusEnum.Pending, display: 'Pending' },
    { value: orderStatusEnum.Approved, display: 'Approved' },
    { value: orderStatusEnum.Processing, display: 'Processing' },
    { value: orderStatusEnum.Shipped, display: 'Shipped' },
    { value: orderStatusEnum.Cancelled, display: 'Cancelled' },
    { value: orderStatusEnum.Failed, display: 'Failed' }
  ];

  paymentMethods = [
    { value: paymentMethodEnum.Card, display: 'Card' },
    { value: paymentMethodEnum.Paypal, display: 'Paypal' }
  ];

  paymentStatuses = [
    { value: paymentStatusEnum.Pending, display: 'Pending' },
    { value: paymentStatusEnum.Approved, display: 'Approved' },
    { value: paymentStatusEnum.Rejected, display: 'Rejected' }
  ];

  constructor(
    private route: ActivatedRoute,
    private orderHeaderService: OrderHeaderService,
    private orderDetailService: OrderDetailService,
    private productService: ProductService,
    private authService: AuthService,
    private adminService: AdminService,
    private fb: FormBuilder
  ) {
    this.orderHeaderForm = this.fb.group({
      countryCode: [''],
      phoneNumber: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.userRole = this.authService.getUserRole();
    this.route.paramMap.subscribe(params => {
      this.orderId = params.get('id');
      if (this.orderId) {
        this.loadData(this.orderId);
      }
    });
    this.loadAdmins(); // Dodato za učitavanje admina
  }

  loadAdmins(): void {
    this.adminService.getAllAdmins().subscribe(
      (admins) => {
        this.admins = admins;
      },
      (error) => {
        console.error('Error fetching admins', error);
      }
    );
  }

  loadData(orderId: string): void {
    forkJoin([
      this.orderDetailService.getOrderDetailsByOrderHeaderId(orderId),
      this.productService.getAllProducts()
    ]).subscribe(
      ([orderResponse, products]) => {
        const phoneNumberParts = this.splitPhoneNumber(orderResponse.orderHeader.phoneNumber);
        this.orderHeader = {
          ...orderResponse.orderHeader,
          orderDate: this.formatDate(orderResponse.orderHeader.orderDate),
          shippingDate: this.formatDate(orderResponse.orderHeader.shippingDate),
          paymentDate: this.formatDate(orderResponse.orderHeader.paymentDate),
          phoneNumber: phoneNumberParts.phoneNumber
        };
        this.selectedCountryCode = phoneNumberParts.countryCode;
        this.orderDetails = orderResponse.orderDetail;
        this.productMap = products.reduce((map: { [key: string]: any }, product: any) => {
          map[product.productId] = product;
          return map;
        }, {});
      },
      error => console.error('Error fetching data', error)
    );
  }

  formatDate(date: string): string {
    if (!date) return '';
    return new Date(date).toISOString().split('T')[0];
  }

  calculatePrice(detail: OrderDetail): number {
    const product = this.productMap[detail.productId];
    if (!product) return 0;

    if (detail.quantity > 10) {
      return product.price10;
    } else if (detail.quantity >= 5) {
      return product.price5;
    } else {
      return product.price;
    }
  }

  getValidOrderStatuses(currentStatus: number): any[] {
    const validTransitions: { [key: number]: number[] } = {
      [orderStatusEnum.Pending]: [orderStatusEnum.Pending, orderStatusEnum.Approved, orderStatusEnum.Cancelled],
      [orderStatusEnum.Approved]: [orderStatusEnum.Approved, orderStatusEnum.Processing, orderStatusEnum.Cancelled],
      [orderStatusEnum.Processing]: [orderStatusEnum.Processing, orderStatusEnum.Shipped, orderStatusEnum.Cancelled],
      [orderStatusEnum.Shipped]: [orderStatusEnum.Shipped],
      [orderStatusEnum.Cancelled]: [orderStatusEnum.Cancelled],
      [orderStatusEnum.Failed]: [orderStatusEnum.Failed]
    };

    const validStatuses = validTransitions[currentStatus] || [];
    return this.orderStatuses.filter(status => validStatuses.includes(status.value));
  }

  validateStatusTransition(oldStatus: number, newStatus: number, type: 'order' | 'payment'): boolean {
    const validTransitions: { [key: string]: { [key: number]: number[] } } = {
      order: {
        [orderStatusEnum.Pending]: [orderStatusEnum.Pending, orderStatusEnum.Approved, orderStatusEnum.Cancelled],
        [orderStatusEnum.Approved]: [orderStatusEnum.Approved, orderStatusEnum.Processing, orderStatusEnum.Cancelled],
        [orderStatusEnum.Processing]: [orderStatusEnum.Processing, orderStatusEnum.Shipped, orderStatusEnum.Cancelled],
        [orderStatusEnum.Shipped]: [orderStatusEnum.Shipped],
        [orderStatusEnum.Cancelled]: [orderStatusEnum.Cancelled],
        [orderStatusEnum.Failed]: [orderStatusEnum.Failed]
      },
      payment: {
        [paymentStatusEnum.Pending]: [paymentStatusEnum.Pending, paymentStatusEnum.Approved, paymentStatusEnum.Rejected],
        [paymentStatusEnum.Approved]: [paymentStatusEnum.Approved],
        [paymentStatusEnum.Rejected]: [paymentStatusEnum.Rejected]
      }
    };

    if (validTransitions[type] && validTransitions[type][oldStatus]) {
      return validTransitions[type][oldStatus].includes(newStatus);
    }
    return false;
  }

  updateOrderHeader(): void {
    if (!this.orderHeader) return;

    const combinedPhoneNumber = this.combinePhoneNumber(this.selectedCountryCode, this.orderHeader.phoneNumber);
    const updatedOrderHeader: OrderHeader = {
      ...this.orderHeader,
      phoneNumber: combinedPhoneNumber,
      orderDate: new Date(this.orderHeader.orderDate),
      shippingDate: new Date(this.orderHeader.shippingDate),
      paymentDate: new Date(this.orderHeader.paymentDate),
      orderStatus: Number(this.orderHeader.orderStatus),  // Ensure the orderStatus is sent as a number
      paymentMethod: Number(this.orderHeader.paymentMethod),  // Ensure the paymentMethod is sent as a number
      paymentStatus: Number(this.orderHeader.paymentStatus),  // Ensure the paymentStatus is sent as a number
    };

    this.orderHeaderService.updateOrderHeader(updatedOrderHeader).subscribe(
      response => {
        this.updateSuccessMessage = 'Order updated successfully!';
        setTimeout(() => this.updateSuccessMessage = null, 3000);
      },
      error => {
        console.error('Error updating order header', error);
      }
    );
  }

  splitPhoneNumber(phoneNumber: string): { countryCode: string, phoneNumber: string } {
    const regex = /^(\+\d{1,3})(\d{6,})$/;
    const matches = phoneNumber.match(regex);
    if (matches) {
      return { countryCode: matches[1], phoneNumber: matches[2] };
    }
    return { countryCode: '', phoneNumber: phoneNumber };
  }

  combinePhoneNumber(countryCode: string, phoneNumber: string): string {
    return `${countryCode}${phoneNumber}`;
  }

  closeUpdateSuccessMessage(): void {
    this.updateSuccessMessage = null;
  }
}
