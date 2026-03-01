import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoCalzadoListComponent } from './mantenimiento-calzado-list.component';

describe('MantenimientoCalzadoListComponent', () => {
  let component: MantenimientoCalzadoListComponent;
  let fixture: ComponentFixture<MantenimientoCalzadoListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoCalzadoListComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(MantenimientoCalzadoListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});