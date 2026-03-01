import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CalzadoDto } from '../../../models/calzado/CalzadoDto.model';
import { CalzadoTipoDto } from '../../../models/calzado/CalzadoTipoDto.model';
import { CalzadoService } from '../../../services/calzado/calzado.service';

@Component({
  selector: 'app-mantenimiento-calzado-editar',
  imports: [ReactiveFormsModule],
  templateUrl: './mantenimiento-calzado-editar.component.html',
  styleUrls: ['./mantenimiento-calzado-editar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoCalzadoEditarComponent {

  calzado = input<CalzadoDto | null>(null);
  tiposCalzado = input<CalzadoTipoDto[] | null>(null);
  modo = input<'crear' | 'editar'>('crear');

  cancelado = output<void>();
  guardado = output<void>();

  private readonly calzadoService = inject(CalzadoService);
  private readonly formBuilder = inject(FormBuilder);

  readonly form = this.formBuilder.group({
    idTipo: [0, [Validators.required]],
    nombre: ['', [Validators.required]],
    marca: [''],
    talla: [''],
    color: [''],
    precio: [null as number | null],
  });

  cargando = false;

  constructor() {
    effect(() => {
      const c = this.calzado();
      this.form.reset({
        idTipo: c?.idTipo ?? 0,
        nombre: c?.nombre ?? '',
        marca: c?.marca ?? '',
        talla: c?.talla ?? '',
        color: c?.color ?? '',
        precio: c?.precio ?? null,
      });
    });
  }

  onCancelar(): void {
    this.cancelado.emit();
  }

  onGuardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.cargando) return;

    this.cargando = true;
    const valores = this.form.getRawValue();
    const actual = this.calzado();
    const nowIso = new Date().toISOString();

    const payload: CalzadoDto = {
      id: actual?.id ?? 0,
      idTipo: Number(valores.idTipo),
      nombre: valores.nombre ?? '',
      marca: valores.marca,
      talla: valores.talla,
      color: valores.color,
      precio: valores.precio,
      userCreate: actual?.userCreate ?? 0,
      userUpdate: actual?.userUpdate ?? 0,
      dateCreated: nowIso,
      dateUpdate: nowIso,
    };

    const request$ = this.modo() === 'editar' && payload.id > 0
      ? this.calzadoService.update(payload.id, payload)
      : this.calzadoService.create(payload);

    request$.subscribe({
      next: () => { this.guardado.emit(); },
      error: (error) => {
        console.error('Error al guardar calzado', error);
        this.cargando = false;
      },
      complete: () => { this.cargando = false; }
    });
  }
}