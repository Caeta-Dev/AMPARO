import { Component, input } from '@angular/core';
import { Institution } from './catalog.models';

@Component({
  selector: 'app-institution-card',
  template: `
    <article class="institution-card">
      @if (institution().isSynthetic) {
        <span class="demo-tag">Dado fictício — demonstração</span>
      }
      <h4>{{ institution().name }}</h4>
      <ul class="tags" aria-label="Tipos de apoio e modalidade">
        @for (offering of institution().offerings; track $index) {
          <li>
            {{ labels()[offering.categoryId] || offering.categoryId }} ·
            {{ modalityLabel(offering.modality) }}
          </li>
        }
      </ul>
      <p class="muted">{{ institution().availabilityNotice }}</p>
      @if (!institution().isSynthetic && institution().publicAddress) {
        <p class="small">Endereço institucional publicado: {{ institution().publicAddress }}</p>
        <p>
          <a
            class="map-search-link"
            [href]="mapSearchUrl(institution().publicAddress!)"
            target="_blank"
            rel="noopener noreferrer"
            >Pesquisar endereço no OpenStreetMap (abre em nova aba)</a
          >
        </p>
      }
      <details>
        <summary>
          {{ institution().isSynthetic ? 'Origem deste exemplo' : 'Fonte e data de consulta' }}
        </summary>
        <p>{{ institution().source.title }}</p>
        <p>
          Referência {{ formatDate(institution().source.consultedOn) }} ·
          {{
            institution().isSynthetic
              ? 'Cenário fictício'
              : 'Informação a confirmar com a instituição'
          }}
        </p>
        @if (!institution().isSynthetic) {
          <p class="source-reference">
            <a [href]="institution().source.reference" target="_blank" rel="noopener noreferrer"
              >Consultar fonte oficial (abre em nova aba)</a
            >
          </p>
        }
      </details>
    </article>
  `,
})
export class InstitutionCard {
  readonly institution = input.required<Institution>();
  readonly labels = input.required<Record<string, string>>();
  mapSearchUrl(address: string) {
    return `https://www.openstreetmap.org/search?query=${encodeURIComponent(address)}`;
  }
  modalityLabel(value: string) {
    return (
      ({ InPerson: 'Presencial', Remote: 'Remota', Hybrid: 'Híbrida' } as Record<string, string>)[
        value
      ] ?? 'Confirme a modalidade'
    );
  }
  formatDate(value: string) {
    return /^\d{4}-\d{2}-\d{2}$/.test(value)
      ? value.split('-').reverse().join('/')
      : 'Data não informada';
  }
}
