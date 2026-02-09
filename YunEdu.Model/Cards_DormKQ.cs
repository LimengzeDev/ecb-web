using System;

namespace YunEdu.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class Cards_DormKQ
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002C8A File Offset: 0x00001C8A
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00002C81 File Offset: 0x00001C81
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00002C9B File Offset: 0x00001C9B
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00002C92 File Offset: 0x00001C92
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00002CAC File Offset: 0x00001CAC
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00002CA3 File Offset: 0x00001CA3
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002CBD File Offset: 0x00001CBD
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00002CB4 File Offset: 0x00001CB4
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002CCE File Offset: 0x00001CCE
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00002CC5 File Offset: 0x00001CC5
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002CDF File Offset: 0x00001CDF
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00002CD6 File Offset: 0x00001CD6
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00002CF0 File Offset: 0x00001CF0
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00002CE7 File Offset: 0x00001CE7
		public string Students
		{
			get
			{
				return this._students;
			}
			set
			{
				this._students = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00002D01 File Offset: 0x00001D01
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00002CF8 File Offset: 0x00001CF8
		public int SendNum
		{
			get
			{
				return this._sendnum;
			}
			set
			{
				this._sendnum = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00002D12 File Offset: 0x00001D12
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00002D09 File Offset: 0x00001D09
		public DateTime SendTime
		{
			get
			{
				return this._sendtime;
			}
			set
			{
				this._sendtime = value;
			}
		}

		// Token: 0x040000B2 RID: 178
		private Guid _id;

		// Token: 0x040000B3 RID: 179
		private int _columnid;

		// Token: 0x040000B4 RID: 180
		private string _columnpath;

		// Token: 0x040000B5 RID: 181
		private Guid _gradeid;

		// Token: 0x040000B6 RID: 182
		private Guid _classid;

		// Token: 0x040000B7 RID: 183
		private string _teacherno;

		// Token: 0x040000B8 RID: 184
		private string _students;

		// Token: 0x040000B9 RID: 185
		private int _sendnum;

		// Token: 0x040000BA RID: 186
		private DateTime _sendtime;
	}
}
