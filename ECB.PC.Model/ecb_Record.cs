using System;

namespace ECB.PC.Model
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class ecb_Record
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600035B RID: 859 RVA: 0x000058E4 File Offset: 0x00003AE4
		// (set) Token: 0x0600035A RID: 858 RVA: 0x000058D8 File Offset: 0x00003AD8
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

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00005908 File Offset: 0x00003B08
		// (set) Token: 0x0600035C RID: 860 RVA: 0x000058FC File Offset: 0x00003AFC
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000592C File Offset: 0x00003B2C
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00005920 File Offset: 0x00003B20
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00005950 File Offset: 0x00003B50
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00005944 File Offset: 0x00003B44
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00005974 File Offset: 0x00003B74
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00005968 File Offset: 0x00003B68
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00005998 File Offset: 0x00003B98
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000598C File Offset: 0x00003B8C
		public DateTime StaDate
		{
			get
			{
				return this._stadate;
			}
			set
			{
				this._stadate = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000059BC File Offset: 0x00003BBC
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000059B0 File Offset: 0x00003BB0
		public DateTime EndDate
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000059E0 File Offset: 0x00003BE0
		// (set) Token: 0x06000368 RID: 872 RVA: 0x000059D4 File Offset: 0x00003BD4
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

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00005A04 File Offset: 0x00003C04
		// (set) Token: 0x0600036A RID: 874 RVA: 0x000059F8 File Offset: 0x00003BF8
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00005A28 File Offset: 0x00003C28
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00005A1C File Offset: 0x00003C1C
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

		// Token: 0x040001A0 RID: 416
		private Guid _id;

		// Token: 0x040001A1 RID: 417
		private int _columnid;

		// Token: 0x040001A2 RID: 418
		private string _columnpath;

		// Token: 0x040001A3 RID: 419
		private string _title;

		// Token: 0x040001A4 RID: 420
		private string _remark;

		// Token: 0x040001A5 RID: 421
		private DateTime _stadate;

		// Token: 0x040001A6 RID: 422
		private DateTime _enddate;

		// Token: 0x040001A7 RID: 423
		private Guid _termid;

		// Token: 0x040001A8 RID: 424
		private Guid _creator;

		// Token: 0x040001A9 RID: 425
		private DateTime _createtime;
	}
}
