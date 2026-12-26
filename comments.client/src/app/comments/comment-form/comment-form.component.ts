import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NgForm } from '@angular/forms';

import { NewComment } from '../models/comment.model';

@Component({
  selector: 'app-comment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './comment-form.component.html',
  styleUrl: './comment-form.component.scss'
})
export class CommentFormComponent {

  @Input() newComment!: NewComment;

  @Input() selectedFiles: File[] = [];

  @Input() fileError: string = '';

  @Output() submitComment = new EventEmitter<NewComment>();

  @Output() fileSelected = new EventEmitter<Event>();

  @Output() removeFile = new EventEmitter<File>();

  @Output() cancelReply = new EventEmitter<void>();

  submitForm(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    const data = {
      ...this.newComment,
      author: this.newComment.author.trim(),
      email: this.newComment.email.trim(),
      text: this.newComment.text.trim(),
      files: this.selectedFiles,
      homePage: this.newComment.homePage?.trim()
    };

    if (!data.author || !data.email || !data.text) {
      return;
    }

    this.submitComment.emit(data);
  }
}
