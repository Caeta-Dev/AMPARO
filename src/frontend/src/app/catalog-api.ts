import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { forkJoin, map, timeout } from 'rxjs';
import {
  CatalogList,
  CatalogMode,
  Category,
  CoveragePreview,
  CoverageRequest,
  Municipality,
} from './catalog.models';
import { OpportunityCatalog } from './opportunity.models';

@Injectable({ providedIn: 'root' })
export class CatalogApi {
  private readonly http = inject(HttpClient);

  network() {
    return this.http.get<DemoNetworkState>('/api/demo/network', { withCredentials: true });
  }

  opportunities() {
    return this.http.get<OpportunityCatalog>('/api/opportunities').pipe(timeout(15000));
  }

  submitNetwork(templateId: string) {
    return this.http.post<DemoNetworkState>('/api/demo/network/submissions', { templateId }, { withCredentials: true });
  }

  decideNetwork(id: string, decision: 'Approved' | 'Rejected' | 'Suspended') {
    return this.http.post<{ isSynthetic: boolean; status: string }>(
      `/api/demo/network/submissions/${encodeURIComponent(id)}/decision`, { decision }, { withCredentials: true },
    );
  }

  options(mode: CatalogMode) {
    const path = this.path(mode);
    return forkJoin({
      municipalities: this.http.get<CatalogList<Municipality>>(`${path}/municipalities`),
      categories: this.http.get<CatalogList<Category>>(`${path}/categories`),
    }).pipe(
      timeout(15000),
      map((result) => {
        if (
          [result.municipalities, result.categories].some(
            (list) => list.isSynthetic !== (mode === 'demo') || !Array.isArray(list.items),
          )
        ) {
          throw new Error('Catálogo incompatível.');
        }
        return { municipalities: result.municipalities.items, categories: result.categories.items };
      }),
    );
  }

  preview(mode: CatalogMode, selection: CoverageRequest) {
    return this.http
      .post<CoveragePreview>(`${this.path(mode)}/coverage/preview`, {
        municipalityId: selection.municipalityId,
        categoryIds: [...selection.categoryIds],
        modality: selection.modality,
      })
      .pipe(
        timeout(15000),
        map((result) => {
          const synthetic = mode === 'demo';
          if (
            result.isSynthetic !== synthetic ||
            result.municipalityId !== selection.municipalityId ||
            !Array.isArray(result.alternatives) ||
            !Array.isArray(result.coveredCategoryIds) ||
            !Array.isArray(result.missingCategoryIds) ||
            result.alternatives.some(
              (alternative) =>
                alternative.isSynthetic !== synthetic ||
                !Array.isArray(alternative.institutions) ||
                alternative.institutions.some(
                  (institution) => institution.isSynthetic !== synthetic,
                ),
            )
          ) {
            throw new Error('Resultado incompatível com o catálogo selecionado.');
          }
          return result;
        }),
      );
  }

  private path(mode: CatalogMode) {
    return mode === 'demo' ? '/api/demo' : '/api';
  }
}

export interface DemoNetworkRecord {
  id: string;
  templateId: string;
  label: string;
  supportType: string;
  status: 'Pending' | 'Approved' | 'Rejected' | 'Suspended';
}

export interface DemoNetworkState {
  isSynthetic: true;
  demonstrationLabel: string;
  templates: DemoNetworkRecord[];
  records: DemoNetworkRecord[];
}
