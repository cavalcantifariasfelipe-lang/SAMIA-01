import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { UsuarioService, Usuario } from './usuario.service';

describe('UsuarioService', () => {
  let service: UsuarioService;
  let httpMock: HttpTestingController;
  const baseUrl = 'http://localhost:5000/api/user';

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [UsuarioService]
    });

    service = TestBed.inject(UsuarioService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('deve obter usuários', () => {
    const dummyUsuarios: Usuario[] = [
      { id: 1, nome: 'João', idade: 30 },
      { id: 2, nome: 'Maria', idade: 25 }
    ];

    service.obterUsuarios().subscribe(usuarios => {
      expect(usuarios.length).toBe(2);
      expect(usuarios).toEqual(dummyUsuarios);
    });

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('GET');
    req.flush(dummyUsuarios);
  });

  it('deve obter um usuário', () => {
    const dummyUsuario: Usuario = { id: 1, nome: 'João', idade: 30 };

    service.obterUsuario(1).subscribe(usuario => {
      expect(usuario).toEqual(dummyUsuario);
    });

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('GET');
    req.flush(dummyUsuario);
  });

  it('deve criar um usuário', () => {
    const novoUsuario: Usuario = { id: 0, nome: 'Carlos', idade: 40 };

    service.criarUsuario(novoUsuario).subscribe(response => {
      expect(response).toEqual({ success: true });
    });

    const req = httpMock.expectOne(baseUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(novoUsuario);
    req.flush({ success: true });
  });

  it('deve atualizar um usuário', () => {
    const usuarioAtualizado: Usuario = { id: 1, nome: 'Carlos', idade: 45 };

    service.atualizarUsuario(1, usuarioAtualizado).subscribe(response => {
      expect(response).toEqual({ success: true });
    });

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(usuarioAtualizado);
    req.flush({ success: true });
  });

  it('deve deletar um usuário', () => {
    service.deletarUsuario(1).subscribe(response => {
      expect(response).toEqual({ success: true });
    });

    const req = httpMock.expectOne(`${baseUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush({ success: true });
  });
});
