import { Routes } from '@angular/router';
import { PricingListComponent } from './components/pricing-list/pricing-list.component';
import { PricingUploadComponent } from './components/pricing-upload/pricing-upload.component';
import { LoginComponent } from './components/login/login.component';
import { authGuard } from './auth.guard';

export const routes: Routes = [
    { path: 'login', component: LoginComponent },
    { path: '', component: PricingListComponent, canActivate: [authGuard] },
    { path: 'upload', component: PricingUploadComponent, canActivate: [authGuard] },
    { path: '**', redirectTo: '' }
];
