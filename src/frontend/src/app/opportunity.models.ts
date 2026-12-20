export interface Opportunity {
  id: string;
  title: string;
  provider: string;
  description: string;
  modality: 'Presencial' | 'Remota' | 'Híbrida';
  audience: string;
  requirements: string;
  enrollmentStatus: string;
  enrollmentDeadline: string | null;
  reviewedOn: string;
  officialUrl: string;
  municipality: string;
}

export interface OpportunityCatalog {
  openEnrollments: Opportunity[];
  catalogsToConsult: Opportunity[];
  referenceDate: string;
}
