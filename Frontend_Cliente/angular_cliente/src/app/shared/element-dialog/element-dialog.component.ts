import {Component, Inject, OnInit} from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogRef,
} from '@angular/material/dialog';
import {MatButtonModule} from '@angular/material/button';
import {FormsModule} from '@angular/forms';
import {MatInputModule} from '@angular/material/input';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatDialogModule} from '@angular/material/dialog';
import { ClienteVM } from '../../viewModel/cliente/clienteVM';
import { NgIf } from '@angular/common';


@Component({
  selector: 'app-element-dialog',
  standalone: true,
  imports: [MatButtonModule, FormsModule, MatInputModule, MatFormFieldModule, MatDialogModule, NgIf],
  templateUrl: './element-dialog.component.html',
  styleUrl: './element-dialog.component.css'
})
export class ElementDialogComponent implements OnInit{
  isChange !: boolean;
  cliente !: ClienteVM;
  constructor(
    @Inject(MAT_DIALOG_DATA) 
    public data: ClienteVM,
    public dialogRef: MatDialogRef<ElementDialogComponent>,
  ) {}

  ngOnInit(): void {
    if (this.data.nome != '') {
      this.isChange = true;
    } else {
      this.isChange = false;
    }
  }

  onCancelarClick(): void {
    this.dialogRef.close();
  }
}


