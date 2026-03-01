import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { CalzadoService } from '../../../services/calzado/calzado.service';
import { CalzadoTipoService } from '../../../services/calzadoTipo/calzado-tipo.service';
import { CalzadoDto } from '../../../models/calzado/CalzadoDto.model';
import { CalzadoTipoDto } from '../../../models/calzado/CalzadoTipoDto.model';
import { MantenimientoCalzadoEditarComponent } from '../mantenimiento-calzado-editar/mantenimiento-calzado-editar.component';

@Component({
  selector: 'app-mantenimiento-calzado-list',
  imports: [MantenimientoCalzadoEditarComponent],
  templateUrl: './mantenimiento-calzado-list.component.html',
  styleUrls: ['./mantenimiento-calzado-list.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoCalzadoListComponent implements OnInit {

  _calzadoService = inject(CalzadoService);
  _calzadoTipoService = inject(CalzadoTipoService);

  calzados = signal<CalzadoDto[]>([]);
  tiposCalzado: CalzadoTipoDto[] = [];

  mostrarModal = false;
  modoEdicion: 'crear' | 'editar' = 'crear';
  calzadoSeleccionado: CalzadoDto | null = null;

  constructor() { }

  ngOnInit() {
    this.getAllCalzados();
    this.getTiposCalzado();
  }

  getAllCalzados() {
    this._calzadoService.getAll().subscribe({
      next: (data) => { this.calzados.set(data); },
      error: (err) => { console.log('Error al cargar calzados', err); },
      complete: () => { console.log('getAllCalzados completed'); }
    });
  }

  getTiposCalzado() {
    this._calzadoTipoService.getAll().subscribe({
      next: (data) => { this.tiposCalzado = data; },
      error: (err) => { console.log('Error al cargar tipos', err); }
    });
  }

  getDescripcionTipo(idTipo: number): string {
    const tipo = this.tiposCalzado.find(t => t.id === idTipo);
    return tipo ? tipo.descripcion : '-';
  }

  abrirAgregar(): void {
    this.modoEdicion = 'crear';
    this.calzadoSeleccionado = null;
    this.mostrarModal = true;
  }

  abrirEditar(calzado: CalzadoDto): void {
    this.modoEdicion = 'editar';
    this.calzadoSeleccionado = { ...calzado };
    this.mostrarModal = true;
  }

  cerrarModal(): void {
    this.mostrarModal = false;
    this.calzadoSeleccionado = null;
  }

  onGuardado(): void {
    this.cerrarModal();
    this.getAllCalzados();
  }

  eliminarCalzado(calzado: CalzadoDto): void {
    const confirmado = window.confirm(`¿Está seguro de eliminar "${calzado.nombre}"?`);
    if (!confirmado) return;

    this._calzadoService.delete(calzado.id).subscribe({
      next: () => { this.getAllCalzados(); },
      error: (err) => { console.log('Error al eliminar', err); }
    });
  }
}