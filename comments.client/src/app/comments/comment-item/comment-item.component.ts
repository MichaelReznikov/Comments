import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Comment } from '../models/comment.model';
import { SafeHtmlPipe } from '../../pipes/safe-html.pipe';

@Component({
  selector: 'app-comment-item',
  standalone: true,
  imports: [CommonModule, SafeHtmlPipe],
  templateUrl: './comment-item.component.html',
  styleUrl: './comment-item.component.scss'
})

export class CommentItemComponent {

  @Input({ required: true }) comment!: Comment;

  @Output() reply = new EventEmitter<Comment>();

}
