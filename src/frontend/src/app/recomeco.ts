import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { CatalogApi } from './catalog-api';
import { Opportunity, OpportunityCatalog } from './opportunity.models';

@Component({
  selector: 'app-recomeco',
  styles: [`
    .recomeco-panel { margin-top: 3rem; padding: 2rem; border: 1px solid var(--line); border-radius: 18px; background: #fffdfb; }
    h2, h3 { font-family: Georgia, serif; }
    h2 { font-size: 2rem; }
    label { display: block; margin: 1.5rem 0 0.4rem; font-weight: 700; }
    select { min-height: 44px; min-width: min(100%, 260px); padding: 0.5rem; }
    .opportunity-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 260px), 1fr)); gap: 1rem; }
    .opportunity-card { padding: 1.25rem; border: 1px solid var(--line); border-radius: 12px; }
    .opportunity-state { display: inline-block; padding: .3rem .55rem; border-radius: 999px; background: #eee8f0; font-size: .85rem; font-weight: 700; }
    .opportunity-card a { display: inline-block; margin-top: .4rem; }
  `],
  template: `
    <section class="recomeco-panel" id="recomeco" aria-labelledby="recomeco-title">
      <p class="eyebrow">Amparo Recomeço · oportunidades públicas</p>
      <h2 id="recomeco-title">Caminhos para recomeçar</h2>
      <p>
        Informações de programas públicos e formação. A inscrição acontece no site da instituição,
        fora do AMPARO. Confirme regras, prazos e disponibilidade diretamente na fonte oficial.
      </p>
      @if (loading()) {
        <p role="status">Carregando oportunidades…</p>
      } @else if (error()) {
        <p role="alert">Não foi possível carregar as oportunidades. Consulte novamente mais tarde.</p>
      } @else {
        <label for="opportunity-modality">Filtrar por modalidade</label>
        <select id="opportunity-modality" [value]="modality()" (change)="setModality($any($event.target).value)">
          <option value="Todas">Todas</option>
          <option value="Presencial">Presencial</option>
          <option value="Remota">Remota</option>
          <option value="Híbrida">Híbrida</option>
        </select>
        <p role="status" aria-live="polite">{{ filteredOpen().length + filteredCatalog().length }} oportunidades no recorte atual · revisado em {{ formatDate(catalog()?.referenceDate) }}</p>

        @if (filteredOpen().length) {
          <h3>Inscrições com prazo publicado</h3>
          <div class="opportunity-grid">
            @for (opportunity of filteredOpen(); track opportunity.id) {
              <article class="opportunity-card">
                <span class="opportunity-state">{{ opportunity.enrollmentStatus }} até {{ formatDate(opportunity.enrollmentDeadline) }}</span>
                <h3>{{ opportunity.title }}</h3>
                <p><strong>{{ opportunity.provider }}</strong> · {{ opportunity.municipality }}</p>
                <p>{{ opportunity.description }}</p>
                <p><strong>Modalidade:</strong> {{ opportunity.modality }}</p>
                <p><strong>Público:</strong> {{ opportunity.audience }}</p>
                <p><strong>Requisitos:</strong> {{ opportunity.requirements }}</p>
                <a [href]="opportunity.officialUrl" target="_blank" rel="noopener noreferrer">Consultar edital ou inscrição no site oficial ↗</a>
              </article>
            }
          </div>
        }

        @if (filteredCatalog().length) {
          <h3>Programas e próximas turmas</h3>
          <div class="opportunity-grid">
            @for (opportunity of filteredCatalog(); track opportunity.id) {
              <article class="opportunity-card">
                <span class="opportunity-state">{{ opportunity.enrollmentStatus }}</span>
                <h3>{{ opportunity.title }}</h3>
                <p><strong>{{ opportunity.provider }}</strong> · {{ opportunity.municipality }}</p>
                <p>{{ opportunity.description }}</p>
                <p><strong>Modalidade:</strong> {{ opportunity.modality }}</p>
                <p><strong>Público:</strong> {{ opportunity.audience }}</p>
                <p><strong>Requisitos:</strong> {{ opportunity.requirements }}</p>
                <a [href]="opportunity.officialUrl" target="_blank" rel="noopener noreferrer">Consultar próxima turma no site oficial ↗</a>
              </article>
            }
          </div>
        }
        @if (!filteredOpen().length && !filteredCatalog().length) {
          <p>Não há oportunidades revisadas nesta modalidade agora. Consulte novamente mais tarde.</p>
        }
        <p class="muted">O AMPARO não recebe inscrições nem garante vaga. A validade é revisada periodicamente; prazos vencidos e registros sem revisão recente não são exibidos.</p>
      }
    </section>
  `,
})
export class Recomeco implements OnInit {
  private readonly api = inject(CatalogApi);
  readonly modality = signal('Todas');
  readonly catalog = signal<OpportunityCatalog | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly filteredOpen = computed(() => this.filter(this.catalog()?.openEnrollments ?? []));
  readonly filteredCatalog = computed(() => this.filter(this.catalog()?.catalogsToConsult ?? []));

  ngOnInit() {
    this.api.opportunities().subscribe({
      next: (catalog) => {
        this.catalog.set(catalog);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  setModality(value: string) {
    if (['Todas', 'Presencial', 'Remota', 'Híbrida'].includes(value)) this.modality.set(value);
  }

  formatDate(value: string | null | undefined) {
    if (!value) return '';
    const [year, month, day] = value.slice(0, 10).split('-');
    return `${day}/${month}/${year}`;
  }

  private filter(items: Opportunity[]) {
    return items.filter((item) => this.modality() === 'Todas' || item.modality === this.modality());
  }
}
