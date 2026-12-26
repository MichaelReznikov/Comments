interface Attachment{
  id: string;
  fileName: string;  
  url?: string;
  fileContent: string;
  type: string;
}

export interface Comment {
  id: string;
  parentId?: string | null;

  userName: string;
  email: string;
  commentText: string;
  createdDate: Date | string;
  homePage?: string;

  attachments?: Attachment[];
  replies?: Comment[];
}

export interface NewComment {
  parentCommentId: string | null;
  author: string;
  email: string;
  text: string; 
  attachments?: Attachment[];
  homePage?: string;
}
