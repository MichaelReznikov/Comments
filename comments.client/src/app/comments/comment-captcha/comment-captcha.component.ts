import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-comment-captcha',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './comment-captcha.component.html',
  styleUrl: './comment-captcha.component.scss',
})
export class CommentCaptchaComponent {

  @Input() captchaImage = '';

  @Input() captchaCode = '';

  @Output() captchaCodeChange = new EventEmitter<string>();

  @Output() refresh = new EventEmitter<void>();

}
