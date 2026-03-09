import { Component, OnInit, signal, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PricingService, UploadJob } from '../../services/pricing.service';
import { interval, Subscription } from 'rxjs';
import { switchMap, takeWhile } from 'rxjs/operators';

@Component({
  selector: 'app-pricing-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pricing-upload.component.html',
  styleUrl: './pricing-upload.component.css',
})
export class PricingUploadComponent implements OnInit, OnDestroy {
  selectedFile = signal<File | null>(null);
  uploading = signal(false);
  currentJob = signal<UploadJob | null>(null);
  recentJobs = signal<UploadJob[]>([]);
  private pollSubscription?: Subscription;

  constructor(private pricingService: PricingService) { }

  ngOnInit() {
    this.fetchRecentJobs();
  }

  ngOnDestroy() {
    this.pollSubscription?.unsubscribe();
  }

  fetchRecentJobs() {
    this.pricingService.getJobs().subscribe(jobs => this.recentJobs.set(jobs));
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile.set(file);
      this.currentJob.set(null);
    }
  }

  onUpload() {
    const file = this.selectedFile();
    if (!file) return;

    this.uploading.set(true);
    this.pricingService.uploadCsv(file).subscribe({
      next: (res) => {
        this.uploading.set(false);
        this.selectedFile.set(null);
        this.startPolling(res.jobId);
      },
      error: () => {
        this.uploading.set(false);
        alert('Upload failed.');
      }
    });
  }

  private startPolling(jobId: string) {
    this.pollSubscription?.unsubscribe();
    this.pollSubscription = interval(2000)
      .pipe(
        switchMap(() => this.pricingService.getJobStatus(jobId)),
        takeWhile(job => job.status === 'Pending' || job.status === 'Processing', true)
      )
      .subscribe(job => {
        this.currentJob.set(job);
        if (job.status === 'Completed' || job.status === 'Failed') {
          this.fetchRecentJobs();
        }
      });
  }
}
