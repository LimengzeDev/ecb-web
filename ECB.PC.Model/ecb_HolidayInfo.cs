using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class ecb_HolidayInfo
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600021B RID: 539 RVA: 0x000043A8 File Offset: 0x000025A8
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000439C File Offset: 0x0000259C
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600021D RID: 541 RVA: 0x000043CC File Offset: 0x000025CC
		// (set) Token: 0x0600021C RID: 540 RVA: 0x000043C0 File Offset: 0x000025C0
		public int Years
		{
			get
			{
				return this._years;
			}
			set
			{
				this._years = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000043F0 File Offset: 0x000025F0
		// (set) Token: 0x0600021E RID: 542 RVA: 0x000043E4 File Offset: 0x000025E4
		public DateTime Holiday
		{
			get
			{
				return this._holiday;
			}
			set
			{
				this._holiday = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00004414 File Offset: 0x00002614
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00004408 File Offset: 0x00002608
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00004438 File Offset: 0x00002638
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000442C File Offset: 0x0000262C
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

		// Token: 0x04000107 RID: 263
		private Guid _id;

		// Token: 0x04000108 RID: 264
		private int _years;

		// Token: 0x04000109 RID: 265
		private DateTime _holiday;

		// Token: 0x0400010A RID: 266
		private int _type;

		// Token: 0x0400010B RID: 267
		private string _remark;
	}
}
