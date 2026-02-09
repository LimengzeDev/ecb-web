using System;

namespace YunEdu.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class Cards_SendConfig
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00002D2B File Offset: 0x00001D2B
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00002D22 File Offset: 0x00001D22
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00002D3C File Offset: 0x00001D3C
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00002D33 File Offset: 0x00001D33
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

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002D4D File Offset: 0x00001D4D
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00002D44 File Offset: 0x00001D44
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00002D5E File Offset: 0x00001D5E
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002D55 File Offset: 0x00001D55
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002D6F File Offset: 0x00001D6F
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002D66 File Offset: 0x00001D66
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00002D80 File Offset: 0x00001D80
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00002D77 File Offset: 0x00001D77
		public bool IsSendSS
		{
			get
			{
				return this._issendss;
			}
			set
			{
				this._issendss = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002D91 File Offset: 0x00001D91
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002D88 File Offset: 0x00001D88
		public bool IsSendDM
		{
			get
			{
				return this._issenddm;
			}
			set
			{
				this._issenddm = value;
			}
		}

		// Token: 0x040000BB RID: 187
		private Guid _id;

		// Token: 0x040000BC RID: 188
		private int _columnid;

		// Token: 0x040000BD RID: 189
		private string _columnpath;

		// Token: 0x040000BE RID: 190
		private Guid _gradeid;

		// Token: 0x040000BF RID: 191
		private string _teacherno;

		// Token: 0x040000C0 RID: 192
		private bool _issendss;

		// Token: 0x040000C1 RID: 193
		private bool _issenddm;
	}
}
