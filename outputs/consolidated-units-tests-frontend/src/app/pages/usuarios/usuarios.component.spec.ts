import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { of, throwError } from 'rxjs';
import { UsuariosComponent } from './usuarios.component';
import { UsuarioService } from 'src/app/core/services/usuario.service';

// Criação de um serviço mock para simular as chamadas
const dummyUsuarios = [
  { id: 1, nome: 'João', idade: 30 },
  { id: 2, nome: 'Maria', idade: 25 }
];

describe('UsuariosComponent', () => {
  let component: UsuariosComponent;
  let fixture: ComponentFixture<UsuariosComponent>;
  let usuarioServiceMock: any;

  beforeEach(async () => {
    usuarioServiceMock = {
      obterUsuarios: jest.fn().mockReturnValue(of(dummyUsuarios)),
      criarUsuario: jest.fn().mockReturnValue(of({ success: true })),
      atualizarUsuario: jest.fn().mockReturnValue(of({ success: true })),
      deletarUsuario: jest.fn().mockReturnValue(of({ success: true }))
    };

    await TestBed.configureTestingModule({
      declarations: [UsuariosComponent],
      imports: [ReactiveFormsModule],
      providers: [
        { provide: UsuarioService, useValue: usuarioServiceMock }
      ]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(UsuariosComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('deve criar o componente', () => {
    expect(component).toBeTruthy();
  });

  it('deve obter usuários ao iniciar', () => {
    expect(usuarioServiceMock.obterUsuarios).toHaveBeenCalled();
    expect(component.usuarios).toEqual(dummyUsuarios);
  });

  it('deve exibir mensagem de erro ao falhar ao carregar usuários', () => {
    usuarioServiceMock.obterUsuarios.mockReturnValueOnce(throwError('error'));
    component.obterUsuarios();
    fixture.detectChanges();
    expect(component.mensagem).toBe('Falha ao carregar usuários.');
  });

  it('não deve submeter o formulário se inválido', () => {
    component.formulario.controls['nome'].setValue('');
    component.formulario.controls['idade'].setValue(null);
    fixture.detectChanges();

    component.onSubmit();
    expect(component.mensagem).toBe('Por favor, preencha os campos obrigatórios corretamente.');
  });

  it('deve criar um usuário se o formulário for válido e não estiver em modo de edição', fakeAsync(() => {
    component.formulario.controls['nome'].setValue('Ana');
    component.formulario.controls['idade'].setValue(22);
    fixture.detectChanges();
    component.editarModo = false;

    component.onSubmit();
    tick();
    expect(usuarioServiceMock.criarUsuario).toHaveBeenCalledWith({ nome: 'Ana', idade: 22 });
    expect(component.mensagem).toBe('Usuário cadastrado com sucesso.');
  }));

  it('deve atualizar um usuário se o formulário for válido e estiver em modo de edição', fakeAsync(() => {
    component.formulario.controls['nome'].setValue('Bruno');
    component.formulario.controls['idade'].setValue(35);
    component.editarModo = true;
    component.usuarioIdEditando = 1;
    fixture.detectChanges();

    component.onSubmit();
    tick();
    expect(usuarioServiceMock.atualizarUsuario).toHaveBeenCalledWith(1, { nome: 'Bruno', idade: 35 });
    expect(component.mensagem).toBe('Usuário atualizado com sucesso.');
  }));

  it('deve exibir mensagem de erro ao falhar ao criar usuário', fakeAsync(() => {
    usuarioServiceMock.criarUsuario.mockReturnValueOnce(throwError('error'));
    component.formulario.controls['nome'].setValue('Ana');
    component.formulario.controls['idade'].setValue(22);
    fixture.detectChanges();
    component.editarModo = false;

    component.onSubmit();
    tick();
    expect(component.mensagem).toBe('Erro ao cadastrar usuário.');
  }));

  it('deve exibir mensagem de erro ao falhar ao atualizar usuário', fakeAsync(() => {
    usuarioServiceMock.atualizarUsuario.mockReturnValueOnce(throwError('error'));
    component.formulario.controls['nome'].setValue('Bruno');
    component.formulario.controls['idade'].setValue(35);
    component.editarModo = true;
    component.usuarioIdEditando = 1;
    fixture.detectChanges();

    component.onSubmit();
    tick();
    expect(component.mensagem).toBe('Erro ao atualizar usuário.');
  }));

  it('deve chamar o serviço de deletar e atualizar a lista ao confirmar exclusão', fakeAsync(() => {
    spyOn(window, 'confirm').and.returnValue(true);
    component.onDeletar(1);
    tick();
    expect(usuarioServiceMock.deletarUsuario).toHaveBeenCalledWith(1);
    expect(component.mensagem).toBe('Usuário excluído com sucesso.');
  }));

  it('não deve chamar deletar se exclusão não for confirmada', () => {
    spyOn(window, 'confirm').and.returnValue(false);
    component.onDeletar(1);
    expect(usuarioServiceMock.deletarUsuario).not.toHaveBeenCalled();
  });

  it('deve limpar o formulário e resetar o modo de edição', () => {
    component.formulario.controls['nome'].setValue('Teste');
    component.formulario.controls['idade'].setValue(100);
    component.editarModo = true;
    component.usuarioIdEditando = 1;

    component.limparFormulario();

    expect(component.formulario.value).toEqual({ nome: null, idade: null });
    expect(component.editarModo).toBe(false);
    expect(component.usuarioIdEditando).toBeNull();
  });
});
