import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { CalzadoDto } from '../../models/calzado/CalzadoDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CalzadoService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/calzado';

  constructor() { }

  getAll(): Observable<CalzadoDto[]> {
    return this.http.get<CalzadoDto[]>(this.apiUrl);
  }

  create(data: CalzadoDto): Observable<CalzadoDto> {
    return this.http.post<CalzadoDto>(this.apiUrl, data);
  }

  update(id: number, data: CalzadoDto): Observable<CalzadoDto> {
    return this.http.put<CalzadoDto>(this.apiUrl, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}