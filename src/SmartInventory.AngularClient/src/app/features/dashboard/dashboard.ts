import { Component, OnInit, AfterViewInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ApiService } from '../../core/api.service';
import { Chart, ArcElement, Tooltip, Legend, DoughnutController, BarElement, BarController, CategoryScale, LinearScale, PointElement, LineElement, LineController, Filler, TimeScale } from 'chart.js';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit, AfterViewInit {
  productsCount = 'Loading...';
  branchesCount = 'Loading...';
  vendorsCount = 'Loading...';
  lowStockCount = 'Loading...';
  isSidebarCollapsed = false;
  showUserMenu = false;
  welcomeName = 'Otain Ahmad';
  todayDisplay = '';

  private api = inject(ApiService);

  constructor(private auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.loadStats();
    this.todayDisplay = this.formatToday();
  }

  ngAfterViewInit(): void {
    this.initializeCharts();
  }

  toggleSidebar() {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
  }

  toggleUserMenu() {
    this.showUserMenu = !this.showUserMenu;
  }

  private formatToday(): string {
    const now = new Date();
    const weekday = now.toLocaleDateString(undefined, { weekday: 'long' });
    const day = now.getDate();
    const month = now.toLocaleDateString(undefined, { month: 'long' });
    const year = now.getFullYear();
    const ordinal = (n: number) => {
      const s = ["th", "st", "nd", "rd"]; const v = n % 100;
      return n + (s[(v - 20) % 10] || s[v] || s[0]);
    };
    return `Today is ${weekday}, ${ordinal(day)} ${month} ${year}`;
  }

  private loadStats() {
    // Products count
    this.api.get<{ items: any[]; totalCount: number }>(`/v1/products?page=1&pageSize=1`).subscribe({
      next: (res) => this.productsCount = String(res.totalCount ?? (res.items?.length ?? 0)),
      error: () => this.productsCount = '0'
    });

    // Branches
    this.api.get<any[]>(`/v1/branches`).subscribe({
      next: (res) => this.branchesCount = String(res?.length ?? 0),
      error: () => this.branchesCount = '0'
    });

    // Vendors count
    this.api.get<{ items: any[]; totalCount: number }>(`/v1/vendors?page=1&pageSize=1`).subscribe({
      next: (res) => this.vendorsCount = String(res.totalCount ?? (res.items?.length ?? 0)),
      error: () => this.vendorsCount = '0'
    });

    // Low stock (example: products with ReorderThreshold >= current qty). For now, placeholder 0.
    this.lowStockCount = '0';
  }

  private initializeCharts() {
    Chart.register(
      ArcElement,
      Tooltip,
      Legend,
      DoughnutController,
      BarElement,
      BarController,
      CategoryScale,
      LinearScale,
      PointElement,
      LineElement,
      LineController,
      Filler,
      TimeScale
    );

    // Donut
    const donutCtx = (document.getElementById('donutChart') as HTMLCanvasElement)?.getContext('2d');
    if (donutCtx) {
      new Chart(donutCtx, {
        type: 'doughnut',
        data: {
          labels: ['Pending', 'Approved', 'Rejected'],
          datasets: [{
            data: [100, 60, 40],
            backgroundColor: ['#f59e0b', '#10b981', '#ef4444'],
            borderWidth: 0,
            hoverOffset: 4
          }]
        },
        options: {
          responsive: true,
          cutout: '70%',
          plugins: { legend: { display: false }, tooltip: { enabled: true } }
        }
      });
    }

    // Bars
    const barsCtx = (document.getElementById('barsChart') as HTMLCanvasElement)?.getContext('2d');
    if (barsCtx) {
      new Chart(barsCtx, {
        type: 'bar',
        data: {
          labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct'],
          datasets: [
            { label: 'Net salary', data: [45, 42, 48, 44, 52, 50, 54, 53, 58, 60], backgroundColor: '#8b5cf6', borderRadius: 6, barThickness: 16 },
            { label: 'Tax', data: [10, 9, 11, 10, 12, 11, 13, 12, 14, 15], backgroundColor: '#10b981', borderRadius: 6, barThickness: 16 },
            { label: 'Loan', data: [5, 6, 4, 5, 6, 5, 6, 7, 6, 8], backgroundColor: '#f59e0b', borderRadius: 6, barThickness: 16 }
          ]
        },
        options: {
          responsive: true,
          plugins: { legend: { display: false } },
          scales: {
            x: { stacked: true, grid: { display: false } },
            y: { stacked: true, grid: { color: '#f0f0f4' }, ticks: { display: false } }
          }
        }
      });
    }

    // Area (line)
    const areaCtx = (document.getElementById('areaChart') as HTMLCanvasElement)?.getContext('2d');
    if (areaCtx) {
      new Chart(areaCtx, {
        type: 'line',
        data: {
          labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct'],
          datasets: [{
            label: 'Income',
            data: [6, 5.5, 6.5, 6.2, 7, 6.8, 7.4, 7.1, 7.6, 8.2],
            borderColor: '#6366f1',
            backgroundColor: 'rgba(99,102,241,0.25)',
            fill: true,
            tension: 0.35,
            pointRadius: 0
          }]
        },
        options: {
          responsive: true,
          plugins: { legend: { display: false } },
          scales: {
            x: { grid: { display: false } },
            y: { grid: { color: '#f0f0f4' }, ticks: { display: false } }
          }
        }
      });
    }
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
