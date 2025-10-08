import { Routes } from '@angular/router';
import { Login } from './features/login/login';
import { Dashboard } from './features/dashboard/dashboard';
import { Products } from './features/products/products';
import { Branches } from './features/branches/branches';
import { Vendors } from './features/vendors/vendors';
import { Stock } from './features/stock/stock';
import { Reports } from './features/reports/reports';
import { Settings } from './features/settings/settings';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'dashboard', component: Dashboard },
  { path: 'products', component: Products },
  { path: 'branches', component: Branches },
  { path: 'vendors', component: Vendors },
  { path: 'stock', component: Stock },
  { path: 'reports', component: Reports },
  { path: 'settings', component: Settings },
  { path: '**', redirectTo: '/dashboard' }
];
