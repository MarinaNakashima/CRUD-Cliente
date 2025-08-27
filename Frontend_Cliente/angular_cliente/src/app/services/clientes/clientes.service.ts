import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ClienteVM } from '../../viewModel/cliente/clienteVM';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ClientesService {

  private apiUrl = 'https://localhost:7192/api/Cliente';

  constructor(private http: HttpClient) {}

  //Listar Todos
  public GetAll(): Observable<ClienteVM[]> {
    return this.http.get<ClienteVM[]>(`${this.apiUrl}/Listar`);
  }

  //Buscar por ID
  public GetById(id: string): Observable<ClienteVM> {
    return this.http.get<ClienteVM>(`${this.apiUrl}/BuscarPorId/${id}`);
  }

  //Registrar
  public Registrar(model: ClienteVM): Observable<ClienteVM> {
    return this.http.post<ClienteVM>(`${this.apiUrl}/Registrar`, model);
  }

  //Atualizar
  public Atualizar(model: ClienteVM): Observable<ClienteVM> {
    return this.http.put<ClienteVM>(`${this.apiUrl}/Atualizar`, model);
  }

  //Deletar
  public Delete(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/Deletar/${id}`);
  }
}
