using System;

namespace ZBPK.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class pk_subjects
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002514 File Offset: 0x00000714
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002507 File Offset: 0x00000707
		public Guid Id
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000252C File Offset: 0x0000072C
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000255C File Offset: 0x0000075C
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002550 File Offset: 0x00000750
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002574 File Offset: 0x00000774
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000025A4 File Offset: 0x000007A4
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002598 File Offset: 0x00000798
		public string SubjectName
		{
			get
			{
				return this._subjectname;
			}
			set
			{
				this._subjectname = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025D4 File Offset: 0x000007D4
		public int OrderId
		{
			get
			{
				return this._orderId;
			}
			set
			{
				this._orderId = value;
			}
		}

		// Token: 0x04000021 RID: 33
		private Guid _id;

		// Token: 0x04000022 RID: 34
		private int _columnid;

		// Token: 0x04000023 RID: 35
		private string _columnpath;

		// Token: 0x04000024 RID: 36
		private string _subjectcode;

		// Token: 0x04000025 RID: 37
		private string _subjectname;

		// Token: 0x04000026 RID: 38
		private int _orderId;
	}
}
