import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Comment, NewComment } from './models/comment.model';
import { forkJoin, map, of } from 'rxjs';
import { CommentListComponent } from './comment-list/comment-list.component';
import { CommentFormComponent } from './comment-form/comment-form.component';
import { CommentCaptchaComponent } from './comment-captcha/comment-captcha.component';

declare const lightbox: any;

@Component({
  selector: 'app-comments',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CommentListComponent,
    CommentFormComponent,
    CommentCaptchaComponent
  ],
  templateUrl: './comments.component.html',
  styleUrl: './comments.component.scss'
})
export class CommentsComponent {
  constructor(private http: HttpClient) {
  }
  comments = signal<Comment[]>([]);
  sortField: 'UserName' | 'Email' | 'CreatedDate' = 'CreatedDate';
  sortDirection: 'asc' | 'desc' = 'desc';
  fileError: string = '';

  newComment = signal<NewComment>({
    parentCommentId: null,
    author: '',
    email: '',
    text: '',
    attachments: []
  });;

  selectedFiles = signal<File[]>([]);

  captchaId = signal<string>('');
  captchaCode = '';
  public captchaImage = signal<string>('');

  ngOnInit() {
    this.loadComments();
    this.refreshCaptcha();
     lightbox.option({
      resizeDuration: 200,
      wrapAround: true,
      albumLabel: 'Изображение %1 из %2'
    });
  }

  sortComments(): void {

    const sorted = [...this.comments()];

    sorted.sort((a, b) => {

      let valueA: string | number;
      let valueB: string | number;

      switch (this.sortField) {

        case 'UserName':
          valueA = a.userName.toLowerCase();
          valueB = b.userName.toLowerCase();
          break;

        case 'Email':
          valueA = a.email.toLowerCase();
          valueB = b.email.toLowerCase();
          break;

        case 'CreatedDate':
          valueA = new Date(a.createdDate).getTime();
          valueB = new Date(b.createdDate).getTime();
          break;
      }

      const result = valueA < valueB ? -1 : valueA > valueB ? 1 : 0;

      return this.sortDirection === 'asc' ? result : -result;
    });

    this.comments.set(sorted);
  }

  replyTo(comment: Comment): void {
    this.newComment.set({ ...this.newComment(), parentCommentId: comment.id });
    this.comments.set(this.comments());
  }

  cancelReply(): void {
    this.newComment.set({ ...this.newComment(), parentCommentId: null });
  }

  addComment(): void {
    const author = this.newComment().author.trim();
    const text = this.newComment().text.trim();

    if (!author || !text) {
        return;
    }

    const comment: Comment = {
      id: crypto.randomUUID(),
      userName: author,
      email: this.newComment().email,
      commentText: text,
      createdDate: new Date().toISOString(),
      attachments: this.newComment().attachments,
      parentId: this.newComment().parentCommentId || null,
      homePage: this.newComment().homePage
    };

    this.http.post('/captcha', {
      id: this.captchaId,
      code: this.captchaCode
    }).subscribe(result => {
        this.http.post<any>('/comment', comment).subscribe(
          (res) => {
            

          const attachments$ = comment.attachments?.length
            ? forkJoin(
                comment.attachments.map(file =>
                  this.http.get(`/file/${file.id}`, { responseType: 'blob' }).pipe(
                    map(blob => ({
                      ...file,
                      url: URL.createObjectURL(blob),
                    }))
                  )
                )
              )
            : of([]);

            attachments$
            .pipe(
              map(attachments => ({
                ...comment,
                attachments,
              }))
            )
            .subscribe(updatedComment => {
              if (updatedComment.parentId) {
                this.comments.update(list =>
                  list.map(c =>
                    c.id === updatedComment.parentId
                      ? {
                          ...c,
                          replies: [...(c.replies ?? []), updatedComment],
                        }
                      : c
                  )
                );
              } else {
                this.comments.update(list => [...list, updatedComment]);
              }
            });
            this.selectedFiles.set([]);
            this.refreshCaptcha();
            console.log(res);
          },
          (error) => {
            console.error(error);
          }
        );

        this.newComment.set({
          author: '',
          text: '',
          email: '',
          attachments: [],
          parentCommentId: null
        });
       
      });;

  }
  async onFileSelected(event: Event): Promise<void> {

  const input = event.target as HTMLInputElement;

  if (!input.files) return;

  const files = Array.from(input.files);

  const maxSize = 100 * 1024; // 100 КБ
  const maxWidth = 320;
  const maxHeight = 240;

  const processedFiles: File[] = [];

    for (const file of files) {

      const extension = file.name.split('.').pop()?.toLowerCase();

      // TXT
      if (extension === 'txt') {

        if (file.size > maxSize) {
          this.fileError = `Файл ${file.name} превышает допустимый размер 100 КБ`;
          input.value = '';
          return;
        }

        processedFiles.push(file);
        continue;
      }

      if (['jpg', 'jpeg', 'png', 'gif'].includes(extension ?? '')) {

        if (!['image/jpeg', 'image/png', 'image/gif'].includes(file.type)) {
          this.fileError = `Недопустимый формат файла ${file.name}`;
          input.value = '';
          return;
        }

        try {
          const bitmap = await createImageBitmap(file);

          const ratio = Math.min(
            maxWidth / bitmap.width,
            maxHeight / bitmap.height,
            1
          );

          const width = Math.round(bitmap.width * ratio);
          const height = Math.round(bitmap.height * ratio);

          if (ratio === 1) {
            bitmap.close();
            processedFiles.push(file);
            continue;
          }

          const canvas = document.createElement('canvas');
          canvas.width = width;
          canvas.height = height;

          const context = canvas.getContext('2d');

          if (!context) {
            bitmap.close();
            throw new Error('Canvas недоступен');
          }

          context.drawImage(bitmap, 0, 0, width, height);
          bitmap.close();

          const outputType = file.type === 'image/gif'
            ? 'image/png'
            : file.type;

          const blob = await new Promise<Blob>((resolve, reject) => {
            canvas.toBlob(
              blob => blob ? resolve(blob) : reject(
                new Error('Ошибка преобразования изображения')
              ),
              outputType
            );
          });

          const newName = file.name.replace(
            /\.[^.]+$/,
            outputType === 'image/png' ? '.png' : '.jpg'
          );

          processedFiles.push(new File([blob], newName, {
            type: outputType
          }));

        } catch {
          this.fileError = `Не удалось обработать изображение ${file.name}`;
          input.value = '';
          return;
        }

        continue;
      }

      this.fileError = `Формат файла ${file.name} не поддерживается`;
      input.value = '';
      return;
    }

    for (const file of processedFiles) {

      const buffer = await file.arrayBuffer();
      const bytes = new Uint8Array(buffer);

      let binary = '';

      bytes.forEach(b => binary += String.fromCharCode(b));

      this.newComment().attachments!.push({
        id: crypto.randomUUID(),
        fileName: file.name,
        fileContent: btoa(binary),
        type: file.type
      });
    }

    input.value = '';
  }

  removeFile(file: File): void {

    this.selectedFiles.update(files =>
      files.filter(f => f !== file)
    );

  }

  refreshCaptcha(): void {
     this.captchaCode = '';

     this.http.get<any>('/captcha')
      .subscribe(result => {
        this.captchaId = result.id;
        this.captchaImage.set(
          'data:image/png;base64,' + result.image
        );
      });
  }

  onCaptchaChange(value: string): void {
    this.captchaCode = value;
  }

  loadComments() {
  this.http.get<Comment[]>('/comment').subscribe({
    next: result => {
      result.forEach(comment => {
        comment.attachments ??= [];
        comment.replies = [];
      });

      const commentMap = new Map<string, Comment>();

      result.forEach(comment => {
        commentMap.set(comment.id, comment);
      });

      const tree: Comment[] = [];

      result.forEach(comment => {
        if (comment.parentId) {
          const parent = commentMap.get(comment.parentId);

          if (parent) {
            parent.replies!.push(comment);
          } else {
            tree.push(comment);
          }
        } else {
          tree.push(comment);
        }
      });

      const requests = result.flatMap(comment =>
        comment.attachments!.map(file =>
          this.http.get('/file/' + file.id, {
            responseType: 'blob'
          }).pipe(
            map(blob => {
              file.url = URL.createObjectURL(blob);
              return file;
            })
          )
        )
      );
      
      if (requests.length === 0) {  
        this.comments.set(tree);
        return;
      }

      forkJoin(requests).subscribe({
        next: () => this.comments.set(tree),
        error: err => console.error(err)
      });
    },
    error: err => console.error(err)
  });
}
}
