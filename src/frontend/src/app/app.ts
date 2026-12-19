import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { CatalogApi } from './catalog-api';
import { CatalogMode, Category, CoveragePreview, Institution, Modality, Municipality } from './catalog.models';
import { InstitutionCard } from './institution-card';
import { InstitutionMap } from './institution-map';
import { Recomeco } from './recomeco';
import { DemoNetworkRecord, DemoNetworkState } from './catalog-api';

@Component({
  selector: 'app-root',
  imports: [InstitutionCard, InstitutionMap, Recomeco],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly api = inject(CatalogApi);
  private optionsSubscription?: Subscription;
  private previewSubscription?: Subscription;
  readonly mode = signal<CatalogMode>('public');
  readonly networkState = signal<DemoNetworkState | null>(null);
  readonly networkMessage = signal('');
  readonly networkError = signal('');
  readonly municipalities = signal<Municipality[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly municipalityId = signal('');
  readonly selectedCategories = signal<string[]>([]);
  readonly modality = signal<Modality | ''>('');
  readonly optionsLoading = signal(true);
  readonly searching = signal(false);
  readonly optionsError = signal(false);
  readonly searchError = signal('');
  readonly result = signal<CoveragePreview | null>(null);
  readonly selectionChanged = signal(false);
  readonly selectionHelp = computed(() => {
    if (this.optionsLoading()) return 'Aguarde o carregamento das opções de apoio.';
    if (this.optionsError()) return 'Recarregue as opções para fazer uma consulta.';
    if (this.searching())
      return 'Consulta em andamento. Aguarde o resultado ou altere sua seleção.';
    const count = this.selectedCategories().length;
    if (!this.municipalityId() && count === 0)
      return 'Selecione um município e pelo menos um tipo de apoio para consultar.';
    if (!this.municipalityId()) return 'Selecione um município para consultar.';
    if (count === 0) return 'Selecione pelo menos um tipo de apoio para consultar.';
    return `${count === 1 ? '1 tipo de apoio selecionado' : `${count} tipos de apoio selecionados`}. Você já pode consultar.`;
  });
  readonly statusMessage = computed(() => {
    if (this.searching()) return 'Consultando o catálogo.';
    if (this.selectionChanged())
      return 'Seleção alterada. Consulte novamente para atualizar os resultados.';
    const preview = this.result();
    return preview
      ? `Consulta concluída. ${preview.coveredCategoryIds.length} de ${preview.requestedCount} categorias cobertas na primeira alternativa.`
      : '';
  });
  readonly categoryLabels = computed(() =>
    Object.fromEntries(this.categories().map((category) => [category.id, category.label])),
  );
  readonly canSearch = computed(
    () =>
      !this.optionsLoading() &&
      !this.optionsError() &&
      !!this.municipalityId() &&
      this.selectedCategories().length > 0 &&
      !this.searching(),
  );
  readonly institutions = computed(() => {
    const records =
      this.result()?.alternatives.flatMap((alternative) => alternative.institutions) ?? [];
    return [...new Map(records.map((record) => [record.id, record])).values()];
  });
  readonly mappedInstitutions = computed(() => this.institutions().filter(
    (institution) => !institution.isSynthetic && !!institution.publicLocation &&
      Number.isFinite(institution.publicLocation.latitude) &&
      Number.isFinite(institution.publicLocation.longitude) &&
      institution.publicLocation.latitude >= -90 && institution.publicLocation.latitude <= 90 &&
      institution.publicLocation.longitude >= -180 && institution.publicLocation.longitude <= 180,
  ));
  readonly categoryDescriptions: Record<string, string> = {
    juridico: 'Direitos e orientação jurídica',
    psicossocial: 'Escuta e acompanhamento',
    protecao: 'Serviços institucionais de proteção',
    'assistencia-social': 'Acesso a direitos e assistência',
    qualificacao: 'Formação e caminhos de autonomia',
  };

  constructor() {
    inject(DestroyRef).onDestroy(() => {
      this.optionsSubscription?.unsubscribe();
      this.previewSubscription?.unsubscribe();
    });
  }

  ngOnInit() {
    this.loadOptions();
  }

  changeMode(mode: CatalogMode) {
    if (mode === this.mode()) return;
    this.mode.set(mode);
    this.clearSelection();
    this.loadOptions();
  }

  loadOptions() {
    this.optionsSubscription?.unsubscribe();
    this.invalidateResult();
    this.municipalities.set([]);
    this.categories.set([]);
    this.municipalityId.set('');
    this.selectedCategories.set([]);
    this.optionsLoading.set(true);
    this.optionsError.set(false);
    this.optionsSubscription = this.api.options(this.mode()).subscribe({
      next: (options) => {
        this.municipalities.set(options.municipalities);
        this.categories.set(options.categories);
        this.optionsLoading.set(false);
      },
      error: () => {
        this.optionsLoading.set(false);
        this.optionsError.set(true);
      },
    });
  }

  changeMunicipality(value: string) {
    this.municipalityId.set(this.municipalities().some((item) => item.id === value) ? value : '');
    this.invalidateResult(true);
  }

  changeModality(value: string) {
    this.modality.set(
      value === 'InPerson' || value === 'Remote' || value === 'Hybrid' ? value : '',
    );
    this.invalidateResult(true);
  }

  toggleCategory(id: string) {
    if (!this.categories().some((category) => category.id === id)) return;
    this.selectedCategories.update((selected) =>
      selected.includes(id) ? selected.filter((value) => value !== id) : [...selected, id],
    );
    this.invalidateResult(true);
  }

  clearSelection() {
    this.municipalityId.set('');
    this.selectedCategories.set([]);
    this.modality.set('');
    this.invalidateResult();
  }

  loadNetwork() {
    this.api.network().subscribe({
      next: state => {
        this.networkState.set(state.isSynthetic ? state : null);
        this.networkError.set(state.isSynthetic ? '' : 'Resposta incompatível com a demonstração.');
      },
      error: () => this.networkError.set('Não foi possível carregar a demonstração da Rede.'),
    });
  }

  submitNetwork(templateId: string) {
    this.networkError.set('');
    this.api.submitNetwork(templateId).subscribe({
      next: () => { this.networkMessage.set('Modelo enviado à moderação simulada.'); this.loadNetwork(); },
      error: () => this.networkError.set('Não foi possível submeter este modelo nesta sessão.'),
    });
  }

  decideNetwork(id: string, decision: 'Approved' | 'Rejected' | 'Suspended') {
    this.api.decideNetwork(id, decision).subscribe({
      next: () => { this.networkMessage.set('Estado atualizado somente nesta demonstração.'); this.loadNetwork(); },
      error: () => this.networkError.set('Transição indisponível nesta sessão.'),
    });
  }

  networkStatusLabel(status: DemoNetworkRecord['status']) {
    return {
      Pending: 'Pendente',
      Approved: 'Aprovado',
      Rejected: 'Rejeitado',
      Suspended: 'Suspenso',
    }[status];
  }

  search(event?: Event) {
    event?.preventDefault();
    if (!this.canSearch()) return;
    this.invalidateResult();
    this.searching.set(true);
    this.previewSubscription = this.api
      .preview(this.mode(), {
        municipalityId: this.municipalityId(),
        categoryIds: this.selectedCategories(),
        modality: this.modality() || null,
      })
      .subscribe({
        next: (preview) => {
          this.result.set(preview);
          this.searching.set(false);
        },
        error: () => {
          this.searching.set(false);
          this.searchError.set(
            'Não foi possível consultar o catálogo. Tente novamente. Essa falha não indica ausência de serviços.',
          );
        },
      });
  }

  label(id: string) {
    return this.categoryLabels()[id] ?? id;
  }

  private invalidateResult(selectionEdited = false) {
    this.selectionChanged.set(
      selectionEdited && (this.result() !== null || this.searching() || this.selectionChanged()),
    );
    this.previewSubscription?.unsubscribe();
    this.result.set(null);
    this.searching.set(false);
    this.searchError.set('');
  }
}
