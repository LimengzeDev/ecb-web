using System;

namespace System.Data
{
	// Token: 0x0200010F RID: 271
	public class MergeFailedEventArgs : EventArgs
	{
		// Token: 0x060010DA RID: 4314 RVA: 0x000833F8 File Offset: 0x000827F8
		public MergeFailedEventArgs(DataTable table, string conflict)
		{
			this.table = table;
			this.conflict = conflict;
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0008341C File Offset: 0x0008281C
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x00083430 File Offset: 0x00082830
		public string Conflict
		{
			get
			{
				return this.conflict;
			}
		}

		// Token: 0x04000585 RID: 1413
		private DataTable table;

		// Token: 0x04000586 RID: 1414
		private string conflict;
	}
}
