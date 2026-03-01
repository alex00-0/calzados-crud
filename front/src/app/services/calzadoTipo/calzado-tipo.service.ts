import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { CalzadoTipoDto } from '../../models/calzado/CalzadoTipoDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CalzadoTipoService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/calzadotipo';

  constructor() { }

  getAll(): Observable<CalzadoTipoDto[]> {
    return this.http.get<CalzadoTipoDto[]>(this.apiUrl);
  }
}