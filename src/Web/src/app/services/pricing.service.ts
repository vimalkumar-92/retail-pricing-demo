import { Injectable, signal, computed } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, tap } from 'rxjs/operators';
import { of, throwError } from 'rxjs';

export interface PricingRecord {
  id: number;
  storeId: string;
  sku: string;
  productName: string;
  price: number;
  date: string;
  updatedAt?: string;
  rowVersion?: string;
}


export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface UploadJob {
  id: string;
  fileName: string;
  status: string;
  totalRecords: number;
  processedRecords: number;
  errorMessage?: string;
  createdAt: string;
  completedAt?: string;
}

@Injectable({
  providedIn: 'root',
})
export class PricingService {
  private apiUrl = 'https://localhost:7097/api/pricing';

  private pricesSignal = signal<PricingRecord[]>([]);
  private totalCountSignal = signal<number>(0);
  private loadingSignal = signal<boolean>(false);
  private errorSignal = signal<string | null>(null);

  prices = computed(() => this.pricesSignal());
  totalCount = computed(() => this.totalCountSignal());
  isLoading = computed(() => this.loadingSignal());
  error = computed(() => this.errorSignal());

  constructor(private http: HttpClient) { }

  loadPrices(
    storeId: string = '',
    sku: string = '',
    productName: string = '',
    minPrice: number | null = null,
    maxPrice: number | null = null,
    page: number = 1,
    pageSize: number = 10
  ) {
    this.loadingSignal.set(true);
    let params = new HttpParams()
      .set('storeId', storeId)
      .set('sku', sku)
      .set('productName', productName)
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (minPrice !== null) params = params.set('minPrice', minPrice.toString());
    if (maxPrice !== null) params = params.set('maxPrice', maxPrice.toString());

    this.http.get<PagedResult<PricingRecord>>(this.apiUrl, { params }).pipe(
      tap(data => {
        this.pricesSignal.set(data.items);
        this.totalCountSignal.set(data.totalCount);
        this.loadingSignal.set(false);
      }),
      catchError(err => {
        this.errorSignal.set('Failed to load prices');
        this.loadingSignal.set(false);
        return throwError(() => err);
      })
    ).subscribe();
  }

  uploadCsv(file: File) {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<{ jobId: string, status: string }>(`${this.apiUrl}/upload`, formData).pipe(
      catchError(err => {
        this.errorSignal.set('Upload failed');
        return throwError(() => err);
      })
    );
  }

  getJobs() {
    return this.http.get<UploadJob[]>(`${this.apiUrl}/jobs`);
  }

  getJobStatus(jobId: string) {
    return this.http.get<UploadJob>(`${this.apiUrl}/jobs/${jobId}`);
  }



  updatePrice(id: number, record: PricingRecord) {
    return this.http.put(`${this.apiUrl}/${id}`, record).pipe(
      tap(() => {
        const currentPrices = this.pricesSignal();
        const index = currentPrices.findIndex(p => p.id === id);
        if (index !== -1) {
          currentPrices[index] = { ...currentPrices[index], ...record, updatedAt: new Date().toISOString() };
          this.pricesSignal.set([...currentPrices]);
        }
      })
    );
  }
}
