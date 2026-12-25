import { Pipe, PipeTransform } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

@Pipe({
  name: 'safeHtml',
  standalone: true
})
export class SafeHtmlPipe implements PipeTransform {

  constructor(private sanitizer: DomSanitizer) {}

  transform(value: string): SafeHtml {
    const allowedTags = ['a', 'code', 'i', 'strong'];

    const parser = new DOMParser();
    const doc = parser.parseFromString(value || '', 'text/html');

    const clean = (node: Node): void => {
      Array.from(node.childNodes).forEach(child => {
        if (child.nodeType === Node.ELEMENT_NODE) {
          const element = child as HTMLElement;

          if (!allowedTags.includes(element.tagName.toLowerCase())) {
            const fragment = doc.createDocumentFragment();

            while (element.firstChild) {
              fragment.appendChild(element.firstChild);
            }

            element.replaceWith(fragment);
          } else {
            if (element.tagName.toLowerCase() === 'a') {
              const href = element.getAttribute('href');
              const title = element.getAttribute('title');

              Array.from(element.attributes).forEach(attr => {
                element.removeAttribute(attr.name);
              });

              if (href && /^(https?:|mailto:)/i.test(href)) {
                element.setAttribute('href', href);
              }

              if (title) {
                element.setAttribute('title', title);
              }
            } else {
              Array.from(element.attributes).forEach(attr => {
                element.removeAttribute(attr.name);
              });
            }

            clean(element);
          }
        } else if (child.nodeType === Node.COMMENT_NODE) {
          child.remove();
        }
      });
    };

    clean(doc.body);

    return this.sanitizer.bypassSecurityTrustHtml(
      doc.body.innerHTML
    );
  }
}
