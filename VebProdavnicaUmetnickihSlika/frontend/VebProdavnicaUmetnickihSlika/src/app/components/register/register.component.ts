import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { NavbarComponent } from '../navbar/navbar.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, MatInputModule, FormsModule, ReactiveFormsModule, RouterModule, NavbarComponent],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  registerForm: FormGroup;
  errorMessage: string = '';
  countryCodes: string[] = [
    '+1', '+1-242', '+1-246', '+1-264', '+1-268', 
    '+1-284', '+1-340', '+1-345', '+1-441', '+1-473', 
    '+1-649', '+1-664', '+1-670', '+1-671', '+1-684', 
    '+1-721', '+1-758', '+1-767', '+1-784', '+1-809', 
    '+1-829', '+1-868', '+1-869', '+1-876', '+20', '+211', 
    '+212', '+213', '+216', '+218', '+220', '+221', '+222', 
    '+223', '+224', '+225', '+226', '+227', '+228', '+229', 
    '+230', '+231', '+232', '+233', '+234', '+235', '+236', 
    '+237', '+238', '+239', '+240', '+241', '+242', '+243', 
    '+244', '+245', '+246', '+248', '+249', '+250', '+251', 
    '+252', '+253', '+254', '+255', '+256', '+257', '+258', 
    '+260', '+261', '+262', '+262-269', '+262-976', '+263', 
    '+264', '+265', '+266', '+267', '+268', '+269', '+27', 
    '+290', '+291', '+297', '+298', '+299', '+30', '+31', 
    '+32', '+33', '+34', '+350', '+351', '+352', '+353', '+354', 
    '+355', '+356', '+357', '+358', '+359', '+36', '+370', '+371', 
    '+372', '+373', '+374', '+375', '+376', '+377', '+378', '+379', 
    '+380', '+381', '+382', '+383', '+385', '+386', '+387', '+389', 
    '+39', '+40', '+41', '+420', '+421', '+423', '+43', '+44', '+45', 
    '+46', '+47', '+48', '+49', '+500', '+501', '+502', '+503', '+504', 
    '+505', '+506', '+507', '+508', '+509', '+51', '+52', '+53', '+54', '+55', 
    '+56', '+57', '+58', '+590', '+591', '+592', '+593', '+594', '+595', '+596', 
    '+597', '+598', '+599', '+60', '+61', '+62', '+63', '+64', '+65', '+66', '+670', 
    '+672', '+673', '+674', '+675', '+676', '+677', '+678', '+679', '+680', '+681', '+682', 
    '+683', '+685', '+686', '+687', '+688', '+689', '+690', '+691', '+692', '+7', '+81', '+82', 
    '+84', '+850', '+852', '+853', '+855', '+856', '+86', '+880', '+886', '+90', '+91', '+92', '+93', 
    '+94', '+95', '+960', '+961', '+962', '+963', '+964', '+965', '+966', '+967', '+968', '+970', '+971', 
    '+972', '+973', '+974', '+975', '+976', '+977', '+98', '+992', '+993', '+994', '+995', '+996', '+998'
  ];
  
  
  countries: string[] = [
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


  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group({
      userName: ['', Validators.required],
      password: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      state: ['', Validators.required],
      city: ['', Validators.required],
      streetAddress: ['', Validators.required],
      postalCode: ['', [Validators.required, Validators.pattern('^[0-9]{5}$')]],
      phoneNumber: ['', Validators.required],
      countryCode: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    // Dodajte dodatnu logiku ako je potrebno
  }

  register(): void {
    if (this.registerForm.invalid) {
      this.errorMessage = 'Please fill out the form correctly.';
      return;
    }

    const formData = this.registerForm.value;
    formData.phoneNumber = `${formData.countryCode}${formData.phoneNumber}`;

    this.authService.register(formData).subscribe(
      response => {
        console.log('Registration successful:', response);
        this.router.navigate(['/login']);
      },
      error => {
        console.error('Registration error: ', error);
        if (error.error && error.error.message === 'Username already exists. Please choose another one.') {
          this.errorMessage = 'Username already exists. Please choose another one.';
        } else if (error.error && error.error.message === 'Email already exists. Please choose another one.') {
          this.errorMessage = 'Email already exists. Please choose another one.';
        } else {
          this.errorMessage = 'Registration failed. Please try again.';
        }
      }
    );
  }
}
