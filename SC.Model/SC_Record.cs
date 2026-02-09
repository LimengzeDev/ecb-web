using System;

namespace SC.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class SC_Record
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002268 File Offset: 0x00000468
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000225D File Offset: 0x0000045D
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000228C File Offset: 0x0000048C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002280 File Offset: 0x00000480
		public int ColumnID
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B0 File Offset: 0x000004B0
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A4 File Offset: 0x000004A4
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022C8 File Offset: 0x000004C8
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022EC File Offset: 0x000004EC
		public string SubTitle
		{
			get
			{
				return this._subtitle;
			}
			set
			{
				this._subtitle = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000231C File Offset: 0x0000051C
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002310 File Offset: 0x00000510
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002334 File Offset: 0x00000534
		public DateTime? BeginDate
		{
			get
			{
				return this._begindate;
			}
			set
			{
				this._begindate = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002358 File Offset: 0x00000558
		public DateTime? EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x0600002F RID: 47 RVA: 0x0000237C File Offset: 0x0000057C
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000023AC File Offset: 0x000005AC
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000023A0 File Offset: 0x000005A0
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000023C4 File Offset: 0x000005C4
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023F4 File Offset: 0x000005F4
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000023E8 File Offset: 0x000005E8
		public DateTime? CreateTime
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

		// Token: 0x0400000F RID: 15
		private Guid _id;

		// Token: 0x04000010 RID: 16
		private int _columnid;

		// Token: 0x04000011 RID: 17
		private string _columnpath;

		// Token: 0x04000012 RID: 18
		private string _title;

		// Token: 0x04000013 RID: 19
		private string _subtitle;

		// Token: 0x04000014 RID: 20
		private string _remark;

		// Token: 0x04000015 RID: 21
		private DateTime? _begindate;

		// Token: 0x04000016 RID: 22
		private DateTime? _enddate;

		// Token: 0x04000017 RID: 23
		private string _schoolyear;

		// Token: 0x04000018 RID: 24
		private Guid _termid;

		// Token: 0x04000019 RID: 25
		private Guid _creator;

		// Token: 0x0400001A RID: 26
		private DateTime? _createtime;
	}
}
