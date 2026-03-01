import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoCalzadoEditarComponent } from './mantenimiento-calzado-editar.component';

describe('MantenimientoCalzadoEditarComponent', () => {
  let component: MantenimientoCalzadoEditarComponent;
  let fixture: ComponentFixture<MantenimientoCalzadoEditarComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoCalzadoEditarComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(MantenimientoCalzadoEditarComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });
});