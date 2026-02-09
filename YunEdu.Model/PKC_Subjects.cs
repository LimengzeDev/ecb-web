using System;

namespace YunEdu.Model
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class PKC_Subjects
	{
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x000079F8 File Offset: 0x000069F8
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x000079EF File Offset: 0x000069EF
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

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00007A09 File Offset: 0x00006A09
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00007A00 File Offset: 0x00006A00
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

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00007A1A File Offset: 0x00006A1A
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00007A11 File Offset: 0x00006A11
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00007A2B File Offset: 0x00006A2B
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x00007A22 File Offset: 0x00006A22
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

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00007A3C File Offset: 0x00006A3C
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00007A33 File Offset: 0x00006A33
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00007A4D File Offset: 0x00006A4D
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00007A44 File Offset: 0x00006A44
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

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00007A5E File Offset: 0x00006A5E
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x00007A55 File Offset: 0x00006A55
		public string PropertyCode
		{
			get
			{
				return this._propertycode;
			}
			set
			{
				this._propertycode = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00007A6F File Offset: 0x00006A6F
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00007A66 File Offset: 0x00006A66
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

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00007A80 File Offset: 0x00006A80
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00007A77 File Offset: 0x00006A77
		public int? OrderNum
		{
			get
			{
				return this._ordernum;
			}
			set
			{
				this._ordernum = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00007A91 File Offset: 0x00006A91
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00007A88 File Offset: 0x00006A88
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

		// Token: 0x0400052B RID: 1323
		private Guid _id;

		// Token: 0x0400052C RID: 1324
		private string _subjectname;

		// Token: 0x0400052D RID: 1325
		private Guid _testid;

		// Token: 0x0400052E RID: 1326
		private string _subjectcode;

		// Token: 0x0400052F RID: 1327
		private DateTime? _starttime;

		// Token: 0x04000530 RID: 1328
		private DateTime? _endtime;

		// Token: 0x04000531 RID: 1329
		private string _propertycode;

		// Token: 0x04000532 RID: 1330
		private DateTime? _createtime;

		// Token: 0x04000533 RID: 1331
		private int? _ordernum;

		// Token: 0x04000534 RID: 1332
		private string _schoolyear;
	}
}
