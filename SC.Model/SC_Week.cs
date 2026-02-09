using System;

namespace SC.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class SC_Week
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002424 File Offset: 0x00000624
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002417 File Offset: 0x00000617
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000243C File Offset: 0x0000063C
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000246C File Offset: 0x0000066C
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002460 File Offset: 0x00000660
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002484 File Offset: 0x00000684
		public Guid RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000024A8 File Offset: 0x000006A8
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000024CC File Offset: 0x000006CC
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000024F0 File Offset: 0x000006F0
		public int WeekNo
		{
			get
			{
				return this._weekno;
			}
			set
			{
				this._weekno = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002514 File Offset: 0x00000714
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

		// Token: 0x0400001B RID: 27
		private Guid _id;

		// Token: 0x0400001C RID: 28
		private int _columnid;

		// Token: 0x0400001D RID: 29
		private string _columnpath;

		// Token: 0x0400001E RID: 30
		private Guid _recordid;

		// Token: 0x0400001F RID: 31
		private DateTime? _begindate;

		// Token: 0x04000020 RID: 32
		private DateTime? _enddate;

		// Token: 0x04000021 RID: 33
		private int _weekno;

		// Token: 0x04000022 RID: 34
		private string _remark;
	}
}
