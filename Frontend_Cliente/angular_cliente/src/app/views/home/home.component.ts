import { Component, inject, ViewChild } from '@angular/core';
import { MatTable, MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ElementDialogComponent } from '../../shared/element-dialog/element-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import { ClienteVM } from '../../viewModel/cliente/clienteVM';
import { ClientesService } from '../../services/clientes/clientes.service';
import { firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [MatTableModule, MatButtonModule, MatIconModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
  providers: [ClientesService]
})
export class HomeComponent {
  @ViewChild(MatTable) table!: MatTable<ClienteVM>;

  dataSource = new MatTableDataSource<ClienteVM>([]);
  displayedColumns: string[] = ['id', 'nome', 'cpf', 'email', 'endereco', 'acoes'];

  constructor(
    public dialog: MatDialog,
    public clientesService: ClientesService
  ) {}

  ngOnInit(): void {
    this.carregarClientes();
  }

  carregarClientes(): void {
    this.clientesService.GetAll().subscribe({
      next: (data: ClienteVM[]) => {
        console.log('Clientes carregados:', data);
        this.dataSource.data = data;
      },
      error: (err) => {
        console.error('Erro ao carregar clientes:', err);
      }
    });
  }

  async openDialog(): Promise<void> {
    const dialogRef = this.dialog.open(ElementDialogComponent, {
      data: { nome: '', cpf: '', email: '', endereco: '' }
    });

    try {

      const result = await firstValueFrom(dialogRef.afterClosed());
      if (!result) return;
      await firstValueFrom(this.clientesService.Registrar(result));
      this.carregarClientes();

    } catch (error) {
      this.carregarClientes();
    }
  }


  onClickEdit(cliente: ClienteVM) {
    const dialogRef = this.dialog.open(ElementDialogComponent, {
      data: {
        nome: cliente.nome,
        cpf: cliente.cpf,
        email: cliente.email,
        endereco: cliente.endereco
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) return;

      const index = this.dataSource.data.findIndex(c => c.id === cliente.id);
      if (index !== -1) {
        const clientesAtualizados = [...this.dataSource.data];
        clientesAtualizados[index] = { ...clientesAtualizados[index], ...result };
        this.dataSource.data = clientesAtualizados;
        this.table.renderRows();
      }

      const payload = { ...result, Id: cliente.id };
      this.clientesService.Atualizar(payload).subscribe(updated => {
      });
    });
  }

  onClickDelete(id: string): void {
    if (!confirm('Tem certeza que deseja deletar este cliente?')) return;

    this.clientesService.Delete(id).subscribe({
      next: () => {
        this.dataSource.data = this.dataSource.data.filter(c => c.id !== id);
        this.table.renderRows();
      },
      error: () => {
        alert('Não foi possível deletar o cliente. Tente novamente.');
      }
    });
  }
}
