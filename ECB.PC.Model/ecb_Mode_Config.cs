using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class ecb_Mode_Config
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000046E4 File Offset: 0x000028E4
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000046D8 File Offset: 0x000028D8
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00004708 File Offset: 0x00002908
		// (set) Token: 0x0600024E RID: 590 RVA: 0x000046FC File Offset: 0x000028FC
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000472C File Offset: 0x0000292C
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00004720 File Offset: 0x00002920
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

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00004750 File Offset: 0x00002950
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00004744 File Offset: 0x00002944
		public Guid ModeId
		{
			get
			{
				return this._modeid;
			}
			set
			{
				this._modeid = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00004774 File Offset: 0x00002974
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00004768 File Offset: 0x00002968
		public int ShowType
		{
			get
			{
				return this._showtype;
			}
			set
			{
				this._showtype = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00004798 File Offset: 0x00002998
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000478C File Offset: 0x0000298C
		public string WeekDays
		{
			get
			{
				return this._weekdays;
			}
			set
			{
				this._weekdays = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000259 RID: 601 RVA: 0x000047BC File Offset: 0x000029BC
		// (set) Token: 0x06000258 RID: 600 RVA: 0x000047B0 File Offset: 0x000029B0
		public DateTime StaTime
		{
			get
			{
				return this._statime;
			}
			set
			{
				this._statime = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600025B RID: 603 RVA: 0x000047E0 File Offset: 0x000029E0
		// (set) Token: 0x0600025A RID: 602 RVA: 0x000047D4 File Offset: 0x000029D4
		public DateTime EndTime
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00004804 File Offset: 0x00002A04
		// (set) Token: 0x0600025C RID: 604 RVA: 0x000047F8 File Offset: 0x000029F8
		public string ClassIds
		{
			get
			{
				return this._classids;
			}
			set
			{
				this._classids = value;
			}
		}

		// Token: 0x0400011E RID: 286
		private Guid _id;

		// Token: 0x0400011F RID: 287
		private int _columnid;

		// Token: 0x04000120 RID: 288
		private string _columnpath;

		// Token: 0x04000121 RID: 289
		private Guid _modeid;

		// Token: 0x04000122 RID: 290
		private int _showtype;

		// Token: 0x04000123 RID: 291
		private string _weekdays;

		// Token: 0x04000124 RID: 292
		private DateTime _statime;

		// Token: 0x04000125 RID: 293
		private DateTime _endtime;

		// Token: 0x04000126 RID: 294
		private string _classids;
	}
}
