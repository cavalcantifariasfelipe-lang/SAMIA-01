import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface Usuario {
  id: number;
  nome: string;
  idade: number;
}

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  // URL base da API - ajustar conforme necessário
  private baseUrl = 'http://localhost:5000/api/user';

  constructor(private http: HttpClient) {}

  /**
   * Consulta a lista de usuários
   */
  obterUsuarios(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(this.baseUrl);
  }

  /**
   * Consulta um usuário pelo id
   */
  obterUsuario(id: number): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.baseUrl}/${id}`);
  }

  /**
   * Cadastra um novo usuário
   */
  criarUsuario(usuario: Usuario): Observable<any> {
    return this.http.post<any>(this.baseUrl, usuario);
  }

  /**
   * Atualiza um usuário existente
   */
  atualizarUsuario(id: number, usuario: Usuario): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/${id}`, usuario);
  }

  /**
   * Exclui um usuário
   */
  deletarUsuario(id: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}/${id}`);
  }
}
