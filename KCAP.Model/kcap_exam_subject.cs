using System;

namespace KCAP.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class kcap_exam_subject
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021CF File Offset: 0x000003CF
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		public int? ColumnId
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		public string Columnpath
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public string ExamSubject
		{
			get
			{
				return this._examsubject;
			}
			set
			{
				this._examsubject = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002260 File Offset: 0x00000460
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002284 File Offset: 0x00000484
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A8 File Offset: 0x000004A8
		public Guid ExamId
		{
			get
			{
				return this._examid;
			}
			set
			{
				this._examid = value;
			}
		}

		// Token: 0x0400000B RID: 11
		private Guid _id;

		// Token: 0x0400000C RID: 12
		private int? _columnid;

		// Token: 0x0400000D RID: 13
		private string _columnpath;

		// Token: 0x0400000E RID: 14
		private string _examsubject;

		// Token: 0x0400000F RID: 15
		private DateTime? _begintime;

		// Token: 0x04000010 RID: 16
		private DateTime? _endtime;

		// Token: 0x04000011 RID: 17
		private Guid _examid;
	}
}
