export type CatalogMode = 'public' | 'demo';
export type Modality = 'InPerson' | 'Remote' | 'Hybrid';
export interface Municipality {
  id: string;
  name: string;
  state: string;
}
export interface Category {
  id: string;
  label: string;
}
export interface CatalogList<T> {
  isSynthetic: boolean;
  demonstrationLabel: string | null;
  items: T[];
}
export interface Institution {
  id: string;
  name: string;
  municipalityId: string;
  isSynthetic: boolean;
  demonstrationLabel: string | null;
  status: string;
  confirmation: string;
  source: { title: string; reference: string; consultedOn: string; license: string };
  offerings: { categoryId: string; municipalityIds: string[]; modality: Modality }[];
  availabilityNotice: string;
  publicAddress: string | null;
  publicLocation: {
    latitude: number;
    longitude: number;
    source: { title: string; reference: string; consultedOn: string; license: string };
  } | null;
}
export interface CoverageRequest {
  municipalityId: string;
  categoryIds: string[];
  modality: Modality | null;
}
export interface Alternative {
  isSynthetic: boolean;
  demonstrationLabel: string | null;
  institutions: Institution[];
  coveredCategoryIds: string[];
  missingCategoryIds: string[];
  coveredCount: number;
}
export interface CoveragePreview {
  isSynthetic: boolean;
  demonstrationLabel: string | null;
  municipalityId: string;
  referenceDate: string;
  modality: Modality | null;
  requestedCategoryIds: string[];
  requestedCount: number;
  coveredCategoryIds: string[];
  missingCategoryIds: string[];
  alternatives: Alternative[];
  criteria: string;
  notice: string;
}
