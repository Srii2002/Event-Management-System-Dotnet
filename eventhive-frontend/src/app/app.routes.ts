import { Routes } from '@angular/router';
 
// Auth
import { LoginComponent } from './auth/login';
import { RegisterComponent } from './auth/register';
 
// Events (user)
import { ListComponent } from './events/list';
import { DetailComponent } from './events/detail';
import { CreateComponent } from './events/create';
 
// Bookings (user)
import { BookComponent } from './bookings/book.component';
import { MyBookingsComponent } from './bookings/mybookings.component';
 
// Home
import { HomeComponent } from './home/home.component';
import { UserHomeComponent } from './user/user-home.component'; // ✅ new
 
// Admin
import { AdminBookingsComponent } from './admin/admin-bookings.component';
import { AdminHomeComponent } from './admin/admin-home.component';
import { AdminUpdateEventComponent } from './admin/admin-update-event.component';
import { CartComponent } from './cart/cart.component';
import { PaymentComponent } from './payment/payment.component';
 
export const routes: Routes = [
  // Home page
  { path: '', component: HomeComponent },
 
  // Auth
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
 
  // User Dashboard
  { path: 'user-home', component: UserHomeComponent }, // ✅ new
 
  // Events (user view)
  { path: 'events', component: ListComponent },
  { path: 'events/:id', component: DetailComponent },
 
  // Admin Dashboard
  { path: 'admin', component: AdminHomeComponent },
  { path: 'admin/events/create', component: CreateComponent },
  { path: 'admin/events/update/:id', component: AdminUpdateEventComponent }, // ✅ fixed with :id
  { path: 'admin/bookings', component: AdminBookingsComponent },
 
  // Bookings (user side)
  { path: 'book/:eventId', component: BookComponent },
  { path: 'mybookings', component: MyBookingsComponent },
{ path: 'cart/:id', component: CartComponent },
{ path: 'payment/:id', component: PaymentComponent },
 
  // Default redirect
  { path: '**', redirectTo: '' }
];
 