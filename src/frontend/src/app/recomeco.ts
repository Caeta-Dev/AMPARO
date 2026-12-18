import { Component, computed, signal } from '@angular/core';

type Opportunity = {
  id: string;
  title: string;
  institution: string;
  municipality: string;
  modality: 'Presencial' | 'Remota' | 'Híbrida';
  requirement: string;
};

@Component({
  selector: 'app-recomeco',
  styles: [`
    .recomeco-panel { margin-top: 3rem; padding: 2rem; border: 1px solid var(--line); border-radius: 18px; background: #fffdfb; }
    h2, h3 { font-family: Georgia, serif; }
    h2 { font-size: 2rem; }
    label { display: block; margin: 1.5rem 0 0.4rem; font-weight: 700; }
    select { min-height: 44px; min-width: min(100%, 260px); padding: 0.5rem; }
    .opportunity-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 240px), 1fr)); gap: 1rem; }
    .opportunity-card { padding: 1.25rem; border: 1px solid var(--line); border-radius: 12px; }
  `],
  template: `
    <section class="recomeco-panel" id="recomeco" aria-labelledby="recomeco-title">
      <p class="eyebrow">Amparo Recomeço · demonstração</p>
      <h2 id="recomeco-title">Caminhos para recomeçar</h2>
      <p>
        As oportunidades abaixo são exemplos fictícios. Não são vagas abertas e o AMPARO não recebe
        candidaturas.
      </p>
      <label for="opportunity-modality">Filtrar exemplos por modalidade</label>
      <select
        id="opportunity-modality"
        [value]="modality()"
        (change)="setModality($any($event.target).value)"
      >
        <option value="Todas">Todas</option>
        <option value="Presencial">Presencial</option>
        <option value="Remota">Remota</option>
        <option value="Híbrida">Híbrida</option>
      </select>
      <p role="status" aria-live="polite">
        {{ filtered().length }} {{ filtered().length === 1 ? 'exemplo fictício' : 'exemplos fictícios' }}
      </p>
      <div class="opportunity-grid">
        @for (opportunity of filtered(); track opportunity.id) {
          <article class="opportunity-card">
            <p class="demo-tag">Dado fictício — demonstração</p>
            <h3>{{ opportunity.title }}</h3>
            <p>{{ opportunity.institution }} · {{ opportunity.municipality }}</p>
            <p>Modalidade: {{ opportunity.modality }}</p>
            <p>Requisito ilustrativo: {{ opportunity.requirement }}</p>
            <p class="muted">Cenário fictício, sem vaga, inscrição ou contato real.</p>
          </article>
        }
      </div>
    </section>
  `,
})
export class Recomeco {
  readonly modality = signal('Todas');
  readonly opportunities: readonly Opportunity[] = [
    {
      id: 'demo-formacao-a',
      title: 'Oficina introdutória de ferramentas digitais',
      institution: 'Organização fictícia A',
      municipality: 'Rio de Janeiro',
      modality: 'Presencial',
      requirement: 'Interesse em aprender ferramentas básicas',
    },
    {
      id: 'demo-formacao-b',
      title: 'Trilha inicial de escrita profissional',
      institution: 'Organização fictícia B',
      municipality: 'Rio de Janeiro',
      modality: 'Remota',
      requirement: 'Acesso a material de leitura',
    },
    {
      id: 'demo-formacao-c',
      title: 'Encontro de orientação para estudos',
      institution: 'Organização fictícia C',
      municipality: 'Rio de Janeiro',
      modality: 'Híbrida',
      requirement: 'Interesse em planejar estudos',
    },
  ];
  readonly filtered = computed(() =>
    this.opportunities.filter((item) => this.modality() === 'Todas' || item.modality === this.modality()),
  );

  setModality(value: string) {
    if (['Todas', 'Presencial', 'Remota', 'Híbrida'].includes(value)) this.modality.set(value);
  }
}
