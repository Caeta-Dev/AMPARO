import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController } from '@angular/common/http/testing';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { App } from './app';
import { CoveragePreview, Institution } from './catalog.models';

const categories = [
  { id: 'juridico', label: 'Apoio jurídico' },
  { id: 'psicossocial', label: 'Apoio psicossocial' },
  { id: 'qualificacao', label: 'Qualificação' },
  { id: 'protecao', label: 'Proteção' },
];
function institution(synthetic = true): Institution {
  return {
    id: 'demo-a',
    name: 'Instituição fictícia A',
    municipalityId: '3304557',
    isSynthetic: synthetic,
    demonstrationLabel: synthetic ? 'Dado fictício — demonstração' : null,
    status: 'Published',
    confirmation: 'Confirmed',
    source: {
      title: 'Modelo sintético A',
      reference: 'docs/catalogo-inicial.md',
      consultedOn: '2026-12-16',
      license: 'Exemplo de teste',
    },
    offerings: [{ categoryId: 'juridico', municipalityIds: ['3304557'], modality: 'Hybrid' }],
    availabilityNotice: 'Demonstração fictícia, sem atendimento ou contato real.',
    publicAddress: null,
    publicLocation: null,
  };
}
function preview(synthetic = true): CoveragePreview {
  return {
    isSynthetic: synthetic,
    demonstrationLabel: synthetic ? 'Dado fictício — demonstração' : null,
    municipalityId: '3304557',
    referenceDate: '2026-12-17',
    modality: null,
    requestedCategoryIds: ['juridico'],
    requestedCount: 1,
    coveredCategoryIds: ['juridico'],
    missingCategoryIds: [],
    alternatives: [
      {
        isSynthetic: synthetic,
        demonstrationLabel: synthetic ? 'Dado fictício — demonstração' : null,
        institutions: [institution(synthetic)],
        coveredCategoryIds: ['juridico'],
        missingCategoryIds: [],
        coveredCount: 1,
      },
    ],
    criteria: 'Cobertura temática',
    notice: 'Exemplo fictício de teste.',
  };
}

describe('Jornada de apoio', () => {
  let fixture: ComponentFixture<App>;
  let app: App;
  let http: HttpTestingController;

  function flushOptions(mode: 'public' | 'demo' = 'public') {
    const path = mode === 'demo' ? '/api/demo' : '/api';
    const envelope = {
      isSynthetic: mode === 'demo',
      demonstrationLabel: mode === 'demo' ? 'Dado fictício — demonstração' : null,
    };
    http
      .expectOne(`${path}/municipalities`)
      .flush({ ...envelope, items: [{ id: '3304557', name: 'Rio de Janeiro', state: 'RJ' }] });
    http.expectOne(`${path}/categories`).flush({ ...envelope, items: categories });
    fixture.detectChanges();
  }
  function chooseDemo() {
    app.changeMode('demo');
    flushOptions('demo');
    app.changeMunicipality('3304557');
    app.toggleCategory('juridico');
  }

  function flushOpportunities() {
    http.expectOne('/api/opportunities').flush({
      referenceDate: '2026-12-19',
      openEnrollments: [
        { id: 'open-rj', title: 'Especialização pública', provider: 'Universidade pública', description: 'Formação gratuita.', modality: 'Remota', audience: 'Público definido em edital.', requirements: 'Graduação conforme edital.', enrollmentStatus: 'Inscrições abertas', enrollmentDeadline: '2026-12-28', reviewedOn: '2026-12-19', officialUrl: 'https://example.org/edital', municipality: 'Rio de Janeiro (EaD)' },
      ],
      catalogsToConsult: [
        { id: 'course-1', title: 'Cursos FAETEC Realengo', provider: 'FAETEC', description: 'Consulte próximas turmas.', modality: 'Presencial', audience: 'Jovens e adultos.', requirements: 'Consulte o edital.', enrollmentStatus: 'Consulte próximas turmas', enrollmentDeadline: null, reviewedOn: '2026-12-19', officialUrl: 'https://example.org/faetec', municipality: 'Rio de Janeiro' },
      ],
    });
    fixture.detectChanges();
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(App);
    app = fixture.componentInstance;
    fixture.detectChanges();
    flushOptions();
    flushOpportunities();
  });
  afterEach(() => {
    fixture.destroy();
    http.verify();
  });

  it('começa no catálogo público sem seleção e apresenta os canais oficiais', () => {
    const element = fixture.nativeElement as HTMLElement;
    expect(app.mode()).toBe('public');
    expect(app.selectedCategories()).toEqual([]);
    expect(app.canSearch()).toBe(false);
    expect(element.querySelector('a[href="tel:190"]')?.textContent).toContain('Perigo imediato');
    expect(element.querySelector('a[href="tel:180"]')?.textContent).toContain(
      'Orientação e denúncias',
    );
    expect(element.querySelector('h1')?.textContent).toContain('Encontre apoio.');
    expect(element.querySelector('input[type="text"], textarea, input[type="file"]')).toBeNull();
  });

  it('mostra oportunidades públicas, separa editais abertos de próximas turmas e filtra sem candidatura', () => {
    const element = fixture.nativeElement as HTMLElement;
    const mural = element.querySelector('app-recomeco')!;
    expect(mural.querySelectorAll('.opportunity-card')).toHaveLength(2);
    expect(mural.textContent).toContain('Inscrições com prazo publicado');
    expect(mural.textContent).toContain('Programas e próximas turmas');
    expect(mural.textContent).toContain('não recebe inscrições');
    expect(mural.querySelector('form, input, textarea, a[href^="mailto:"]')).toBeNull();
    const select = mural.querySelector('select')!;
    select.value = 'Remota';
    select.dispatchEvent(new Event('change'));
    fixture.detectChanges();
    expect(mural.querySelectorAll('.opportunity-card')).toHaveLength(1);
    expect(mural.textContent).toContain('Especialização pública');
    expect(mural.textContent).not.toContain('Cursos FAETEC Realengo');
  });

  it('exige município e categoria antes de consultar', () => {
    app.search();
    http.expectNone('/api/coverage/preview');
    app.toggleCategory('juridico');
    expect(app.canSearch()).toBe(false);
    app.changeMunicipality('3304557');
    expect(app.canSearch()).toBe(true);
    app.toggleCategory('juridico');
    expect(app.canSearch()).toBe(false);
  });

  it('orienta somente sobre o que falta e usa singular e plural legíveis', () => {
    expect(app.selectionHelp()).toContain('Selecione um município e pelo menos um tipo de apoio');
    app.toggleCategory('juridico');
    expect(app.selectionHelp()).toBe('Selecione um município para consultar.');
    app.changeMunicipality('3304557');
    fixture.detectChanges();
    const help = (fixture.nativeElement as HTMLElement).querySelector('#selection-help')!;
    expect(help.textContent).toContain('1 tipo de apoio selecionado. Você já pode consultar.');
    expect(help.textContent).not.toContain('município');
    app.toggleCategory('psicossocial');
    expect(app.selectionHelp()).toBe('2 tipos de apoio selecionados. Você já pode consultar.');
    app.toggleCategory('juridico');
    app.toggleCategory('psicossocial');
    expect(app.selectionHelp()).toBe('Selecione pelo menos um tipo de apoio para consultar.');
  });

  it('associa instruções aos controles e identifica o município obrigatório', () => {
    const element = fixture.nativeElement as HTMLElement;
    const municipality = element.querySelector<HTMLSelectElement>('#municipality')!;
    expect(municipality.required).toBe(true);
    expect(municipality.getAttribute('aria-describedby')).toBe('selection-help');
    expect(element.querySelector('button[type="submit"]')?.getAttribute('aria-describedby')).toBe(
      'selection-help',
    );
    expect(element.querySelector('#modality')?.getAttribute('aria-describedby')).toBe(
      'modality-help',
    );
    expect(element.querySelector('#modality-help')?.textContent).toContain('Ofertas híbridas');
  });

  it('envia a seleção feita nos controles do formulário', () => {
    const element = fixture.nativeElement as HTMLElement;
    const municipality = element.querySelector<HTMLSelectElement>('#municipality')!;
    municipality.value = '3304557';
    municipality.dispatchEvent(new Event('change'));
    const category = element.querySelector<HTMLInputElement>('input[type="checkbox"]')!;
    category.checked = true;
    category.dispatchEvent(new Event('change'));
    fixture.detectChanges();
    expect(element.querySelector<HTMLButtonElement>('button[type="submit"]')?.disabled).toBe(false);
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    const request = http.expectOne('/api/coverage/preview');
    expect(request.request.body.categoryIds).toEqual(['juridico']);
    request.flush({
      ...preview(false),
      alternatives: [],
      coveredCategoryIds: [],
      missingCategoryIds: ['juridico'],
    });
  });

  it('consulta somente a rota demonstrativa com os campos permitidos', () => {
    chooseDemo();
    app.changeModality('Remote');
    app.search();
    const request = http.expectOne('/api/demo/coverage/preview');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      municipalityId: '3304557',
      categoryIds: ['juridico'],
      modality: 'Remote',
    });
    http.expectNone('/api/coverage/preview');
    request.flush(preview());
    fixture.detectChanges();
    expect(app.institutions()).toHaveLength(1);
    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelectorAll('.institution-card')).toHaveLength(2);
    expect(element.textContent).toContain('Dado fictício — demonstração');
    expect(element.querySelector('.alternative[open]')).not.toBeNull();
    expect(element.querySelector('.map-panel')).toBeNull();
  });

  it('distingue ausência no catálogo público de falha de consulta', () => {
    app.changeMunicipality('3304557');
    app.toggleCategory('juridico');
    app.search();
    http.expectOne('/api/coverage/preview').flush({
      ...preview(false),
      alternatives: [],
      coveredCategoryIds: [],
      missingCategoryIds: ['juridico'],
    });
    fixture.detectChanges();
    expect(app.searchError()).toBe('');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain(
      'Nenhuma combinação neste catálogo',
    );
    expect((fixture.nativeElement as HTMLElement).textContent).toContain(
      'Uma lacuna no catálogo não significa',
    );
  });

  it('mostra o recorte público e abre somente a fonte oficial registrada', () => {
    app.changeMunicipality('3304557');
    app.toggleCategory('juridico');
    app.search();
    const publicInstitution: Institution = {
      ...institution(false),
      id: 'nudem-rj',
      name: 'NUDEM — Defensoria Pública do Estado do Rio de Janeiro',
      source: {
        title: 'NUDEM — Defensoria Pública do Estado do Rio de Janeiro',
        reference: 'https://defensoria.rj.def.br/Cidadao/NUDEM',
        consultedOn: '2026-12-17',
        license: 'Licença de conteúdo não informada',
      },
      availabilityNotice: 'Confirme condições com a instituição.',
      publicAddress: 'Avenida Marechal Câmara, 271, Centro, Rio de Janeiro, RJ',
      publicLocation: {
        latitude: -22.907662638811,
        longitude: -43.170380270002,
        source: {
          title: 'Geocodificador oficial SIURB/CADLOG',
          reference: 'https://pgeo3.rio.rj.gov.br/arcgis/rest/services/Geocode/Geocode_Logradouros_WGS84/GeocodeServer',
          consultedOn: '2026-12-19',
          license: 'CC BY 4.0 — Prefeitura do Rio',
        },
      },
      offerings: [{ categoryId: 'juridico', municipalityIds: ['3304557'], modality: 'InPerson' }],
    };
    const publicPreview = preview(false);
    publicPreview.alternatives[0].institutions = [publicInstitution];
    publicPreview.notice = 'Compatibilidade temática, sem garantia de atendimento.';
    http.expectOne('/api/coverage/preview').flush(publicPreview);
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.textContent).toContain('NUDEM — Defensoria Pública');
    expect(element.querySelector('#resultados')?.textContent).not.toContain('Dado fictício — demonstração');
    const link = element.querySelector<HTMLAnchorElement>('.institution-card .source-reference a');
    expect(link?.href).toBe('https://defensoria.rj.def.br/Cidadao/NUDEM');
    expect(link?.rel).toContain('noreferrer');
    const mapLink = element.querySelector<HTMLAnchorElement>('.institution-card .map-search-link');
    expect(mapLink?.href).toContain('openstreetmap.org/search?query=');
    expect(mapLink?.href).toContain('Avenida%20Marechal%20C%C3%A2mara');
    expect(mapLink?.rel).toContain('noreferrer');
    expect(app.mappedInstitutions()).toEqual([publicInstitution]);
    expect(element.querySelector('.map-load-button')?.textContent).toContain('Carregar mapa');
    expect(element.querySelector('.map-panel')?.textContent).toContain('OpenStreetMap');
    expect(element.querySelector('.map-sources')?.textContent).toContain('2026-12-19');
  });

  it('limpa resultados quando muda a seleção', () => {
    chooseDemo();
    app.search();
    http.expectOne('/api/demo/coverage/preview').flush(preview());
    expect(app.result()).not.toBeNull();
    app.toggleCategory('psicossocial');
    expect(app.result()).toBeNull();
    expect(app.institutions()).toEqual([]);
    fixture.detectChanges();
    expect(
      (fixture.nativeElement as HTMLElement).querySelector('[role="status"]')?.textContent,
    ).toContain('Seleção alterada');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Sua seleção mudou');
    expect(
      (fixture.nativeElement as HTMLElement).querySelector('a[href="#resultados"]'),
    ).toBeNull();
  });

  it('oferece acesso ao resultado por link e remove o aviso ao consultar novamente', () => {
    chooseDemo();
    app.search();
    expect(app.statusMessage()).toBe('Consultando o catálogo.');
    http.expectOne('/api/demo/coverage/preview').flush(preview());
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('a[href="#resultados"]')?.textContent).toContain(
      'Ir para o resultado',
    );
    expect(element.querySelector('#resultados')?.getAttribute('tabindex')).toBe('-1');
    expect(app.statusMessage()).toContain('Consulta concluída');
    app.changeModality('Hybrid');
    expect(app.selectionChanged()).toBe(true);
    app.search();
    http.expectOne('/api/demo/coverage/preview').flush(preview());
    expect(app.selectionChanged()).toBe(false);
    app.clearSelection();
    expect(app.statusMessage()).toBe('');
    expect(app.selectionChanged()).toBe(false);
  });

  it('cancela a consulta ao mudar a modalidade', () => {
    chooseDemo();
    app.search();
    const pending = http.expectOne('/api/demo/coverage/preview');
    app.changeModality('Hybrid');
    expect(pending.cancelled).toBe(true);
    expect(app.searching()).toBe(false);
    expect(app.result()).toBeNull();
  });

  it('preserva o foco no botão durante a consulta e impede envio duplicado', () => {
    chooseDemo();
    fixture.detectChanges();
    const button = (fixture.nativeElement as HTMLElement).querySelector<HTMLButtonElement>(
      'button[type="submit"]',
    )!;
    button.focus();
    app.search();
    const request = http.expectOne('/api/demo/coverage/preview');
    fixture.detectChanges();
    expect(button.disabled).toBe(false);
    expect(button.getAttribute('aria-disabled')).toBe('true');
    expect(document.activeElement).toBe(button);
    expect(app.selectionHelp()).toContain('Consulta em andamento');
    app.search();
    http.expectNone('/api/demo/coverage/preview');
    request.flush(preview());
    fixture.detectChanges();
    expect(button.getAttribute('aria-disabled')).toBeNull();
    expect(document.activeElement).toBe(button);
  });

  it('trocar de modo limpa seleção e cancela respostas do modo anterior', () => {
    chooseDemo();
    app.search();
    const pending = http.expectOne('/api/demo/coverage/preview');
    app.changeMode('public');
    expect(pending.cancelled).toBe(true);
    expect(app.selectedCategories()).toEqual([]);
    expect(app.municipalityId()).toBe('');
    expect(app.result()).toBeNull();
    flushOptions();
    expect(app.institutions()).toEqual([]);
  });

  it('rejeita resultado com instituição pertencente ao outro catálogo', () => {
    chooseDemo();
    app.search();
    const mixed = preview();
    mixed.alternatives[0].institutions[0].isSynthetic = false;
    http.expectOne('/api/demo/coverage/preview').flush(mixed);
    expect(app.result()).toBeNull();
    expect(app.searchError()).toContain('Não foi possível consultar');
  });

  it('mostra erro de rede sem convertê-lo em resultado vazio', () => {
    chooseDemo();
    app.search();
    http.expectOne('/api/demo/coverage/preview').error(new ProgressEvent('error'));
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(app.result()).toBeNull();
    expect(element.querySelector('[role="alert"]')?.textContent).toContain(
      'Essa falha não indica ausência de serviços',
    );
    expect(element.textContent).not.toContain('Nenhuma combinação neste catálogo');
  });

  it('permite recuperar falha no carregamento das opções', () => {
    app.loadOptions();
    const municipalities = http.expectOne('/api/municipalities');
    const categoryRequest = http.expectOne('/api/categories');
    municipalities.flush({}, { status: 503, statusText: 'Unavailable' });
    expect(categoryRequest.cancelled).toBe(true);
    expect(app.optionsError()).toBe(true);
    app.loadOptions();
    flushOptions();
    expect(app.optionsError()).toBe(false);
    expect(app.categories()).toHaveLength(categories.length);
  });

  it('limpar seleção remove os dados e cancela a consulta pendente', () => {
    chooseDemo();
    app.search();
    const pending = http.expectOne('/api/demo/coverage/preview');
    app.clearSelection();
    expect(pending.cancelled).toBe(true);
    expect(app.municipalityId()).toBe('');
    expect(app.selectedCategories()).toEqual([]);
    expect(app.modality()).toBe('');
    expect(app.result()).toBeNull();
  });

  it('não envia seleção ao carregar a página e aceita apenas opções conhecidas', () => {
    app.changeMunicipality('unknown');
    app.toggleCategory('unknown');
    app.changeModality('unknown');
    expect(app.municipalityId()).toBe('');
    expect(app.selectedCategories()).toEqual([]);
    expect(app.modality()).toBe('');
    http.expectNone((request) => request.method === 'POST');
  });
});
