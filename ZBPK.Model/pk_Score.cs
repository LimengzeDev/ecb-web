using System;

namespace ZBPK.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class pk_Score
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000240C File Offset: 0x0000060C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000023FF File Offset: 0x000005FF
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002424 File Offset: 0x00000624
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002454 File Offset: 0x00000654
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002448 File Offset: 0x00000648
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000246C File Offset: 0x0000066C
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002490 File Offset: 0x00000690
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B4 File Offset: 0x000006B4
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E4 File Offset: 0x000006E4
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024D8 File Offset: 0x000006D8
		public decimal Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private Guid _id;

		// Token: 0x0400001B RID: 27
		private int _columnid;

		// Token: 0x0400001C RID: 28
		private string _columnpath;

		// Token: 0x0400001D RID: 29
		private Guid _termid;

		// Token: 0x0400001E RID: 30
		private Guid _studentid;

		// Token: 0x0400001F RID: 31
		private string _subjectcode;

		// Token: 0x04000020 RID: 32
		private decimal _score;
	}
}
