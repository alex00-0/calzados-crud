import { TestBed } from '@angular/core/testing';
import { CalzadoTipoService } from './calzado-tipo.service';

describe('CalzadoTipoService', () => {
  let service: CalzadoTipoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CalzadoTipoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});