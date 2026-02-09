using System;

namespace ECB.PC.Model
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class ecb_ProminentTeacher
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002FD RID: 765 RVA: 0x000052B4 File Offset: 0x000034B4
		// (set) Token: 0x060002FC RID: 764 RVA: 0x000052A8 File Offset: 0x000034A8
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

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002FF RID: 767 RVA: 0x000052D8 File Offset: 0x000034D8
		// (set) Token: 0x060002FE RID: 766 RVA: 0x000052CC File Offset: 0x000034CC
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

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000301 RID: 769 RVA: 0x000052FC File Offset: 0x000034FC
		// (set) Token: 0x06000300 RID: 768 RVA: 0x000052F0 File Offset: 0x000034F0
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

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00005320 File Offset: 0x00003520
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00005314 File Offset: 0x00003514
		public Guid TeacherID
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00005344 File Offset: 0x00003544
		// (set) Token: 0x06000304 RID: 772 RVA: 0x00005338 File Offset: 0x00003538
		public string TeacherName
		{
			get
			{
				return this._teachername;
			}
			set
			{
				this._teachername = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00005368 File Offset: 0x00003568
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000535C File Offset: 0x0000355C
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000538C File Offset: 0x0000358C
		// (set) Token: 0x06000308 RID: 776 RVA: 0x00005380 File Offset: 0x00003580
		public DateTime CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000172 RID: 370
		private Guid _id;

		// Token: 0x04000173 RID: 371
		private int _columnid;

		// Token: 0x04000174 RID: 372
		private string _columnpath;

		// Token: 0x04000175 RID: 373
		private Guid _teacherid;

		// Token: 0x04000176 RID: 374
		private string _teachername;

		// Token: 0x04000177 RID: 375
		private Guid _createuserid;

		// Token: 0x04000178 RID: 376
		private DateTime _createtime;
	}
}
