import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Usuario, UsuarioService } from 'src/app/core/services/usuario.service';

@Component({
  selector: 'app-usuarios',
  templateUrl: './usuarios.component.html',
  styleUrls: ['./usuarios.component.scss']
})
export class UsuariosComponent implements OnInit {
  formulario: FormGroup;
  usuarios: Usuario[] = [];
  mensagem: string = '';
  editarModo: boolean = false;
  usuarioIdEditando: number | null = null;

  constructor(private fb: FormBuilder, private usuarioService: UsuarioService) {
    this.formulario = this.fb.group({
      nome: ['', Validators.required],
      idade: [null, [Validators.required, Validators.min(1)]]
    });
  }

  ngOnInit(): void {
    this.obterUsuarios();
  }

  obterUsuarios(): void {
    this.usuarioService.obterUsuarios().subscribe(
      (usuarios) => {
        this.usuarios = usuarios;
      },
      (error) => {
        this.mensagem = 'Falha ao carregar usuários.';
      }
    );
  }

  onSubmit(): void {
    if (this.formulario.invalid) {
      this.mensagem = 'Por favor, preencha os campos obrigatórios corretamente.';
      return;
    }

    const usuario = this.formulario.value;

    if (this.editarModo && this.usuarioIdEditando !== null) {
      this.usuarioService.atualizarUsuario(this.usuarioIdEditando, usuario).subscribe(
        () => {
          this.mensagem = 'Usuário atualizado com sucesso.';
          this.limparFormulario();
          this.obterUsuarios();
        },
        (error) => {
          this.mensagem = 'Erro ao atualizar usuário.';
        }
      );
    } else {
      this.usuarioService.criarUsuario(usuario).subscribe(
        () => {
          this.mensagem = 'Usuário cadastrado com sucesso.';
          this.limparFormulario();
          this.obterUsuarios();
        },
        (error) => {
          this.mensagem = 'Erro ao cadastrar usuário.';
        }
      );
    }
  }

  onEditar(usuario: Usuario): void {
    this.editarModo = true;
    this.usuarioIdEditando = usuario.id;
    this.formulario.patchValue({
      nome: usuario.nome,
      idade: usuario.idade
    });
  }

  onDeletar(id: number): void {
    if (confirm('Deseja excluir este usuário?')) {
      this.usuarioService.deletarUsuario(id).subscribe(
        () => {
          this.mensagem = 'Usuário excluído com sucesso.';
          this.obterUsuarios();
        },
        (error) => {
          this.mensagem = 'Erro ao excluir usuário.';
        }
      );
    }
  }

  limparFormulario(): void {
    this.formulario.reset();
    this.editarModo = false;
    this.usuarioIdEditando = null;
  }
}
