export interface StudentSubtask {
  id: number;
  subtaskId: number;
  description: string;
  points: number;
  bonus: boolean;
  seqNo: number;
  name: string;
  result: number | null;
  comment: string | null;
  commentPrivate: string | null;
  date: string | null;
}

export interface StudentSubtaskImportResult {
  imported: number;
  notFound: string[];
}
