import { AfterViewInit, Component, ElementRef, Input, OnDestroy, ViewChild, signal } from '@angular/core';
import * as L from 'leaflet';
import { Institution } from './catalog.models';

@Component({
  selector: 'app-institution-map',
  standalone: true,
  template: '<div #map class="institution-map" role="region" aria-label="Mapa de endereços públicos de instituições. A lista textual permanece disponível na página."></div>@if (tileError()) { <p class="map-error" role="status">Não foi possível carregar uma ou mais imagens do mapa. Consulte a lista de instituições abaixo.</p> }',
})
export class InstitutionMap implements AfterViewInit, OnDestroy {
  @Input({ required: true }) institutions: Institution[] = [];
  @ViewChild('map', { static: true }) private mapElement!: ElementRef<HTMLDivElement>;
  readonly tileError = signal(false);
  private map?: L.Map;

  ngAfterViewInit() {
    const located = this.institutions.filter((item) =>
      !item.isSynthetic && item.publicLocation &&
      Number.isFinite(item.publicLocation.latitude) &&
      Number.isFinite(item.publicLocation.longitude) &&
      item.publicLocation.latitude >= -90 && item.publicLocation.latitude <= 90 &&
      item.publicLocation.longitude >= -180 && item.publicLocation.longitude <= 180,
    );
    if (!located.length) return;

    this.map = L.map(this.mapElement.nativeElement, { scrollWheelZoom: false, zoomControl: true });
    const tiles = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noreferrer">OpenStreetMap contributors</a>',
      referrerPolicy: 'strict-origin-when-cross-origin',
    });
    tiles.on('tileerror', () => this.tileError.set(true));
    tiles.addTo(this.map);

    const markers = located.map((institution) => {
      const location = institution.publicLocation!;
      const marker = L.marker([location.latitude, location.longitude], {
        title: institution.name,
        alt: institution.name,
        keyboard: true,
      }).addTo(this.map!);
      const popup = document.createElement('div');
      const title = document.createElement('strong');
      title.textContent = institution.name;
      popup.append(title);
      if (institution.publicAddress) {
        const address = document.createElement('p');
        address.textContent = institution.publicAddress;
        popup.append(address);
      }
      marker.bindPopup(popup);
      return marker;
    });

    if (markers.length === 1) {
      this.map.setView(markers[0].getLatLng(), 16);
    } else {
      this.map.fitBounds(L.featureGroup(markers).getBounds().pad(0.15), { maxZoom: 16 });
    }
    window.setTimeout(() => this.map?.invalidateSize(), 0);
  }

  ngOnDestroy() {
    this.map?.remove();
    this.map = undefined;
  }
}
