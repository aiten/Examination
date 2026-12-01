export interface Subtask {
  id: number;
  seqNo: number;
  name: string;
  description: string;
  points: number;
  bonus: boolean;
  expectedResult?: string | null;
}
