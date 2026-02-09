using System;

namespace WXZB.Model
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class ZB_ReportRule
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000047A4 File Offset: 0x000029A4
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00004799 File Offset: 0x00002999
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000047C8 File Offset: 0x000029C8
		// (set) Token: 0x0600023C RID: 572 RVA: 0x000047BC File Offset: 0x000029BC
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000047EC File Offset: 0x000029EC
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000047E0 File Offset: 0x000029E0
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00004810 File Offset: 0x00002A10
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00004804 File Offset: 0x00002A04
		public int? TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00004834 File Offset: 0x00002A34
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00004828 File Offset: 0x00002A28
		public string RuleDesc
		{
			get
			{
				return this._ruledesc;
			}
			set
			{
				this._ruledesc = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00004858 File Offset: 0x00002A58
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000484C File Offset: 0x00002A4C
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000487C File Offset: 0x00002A7C
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00004870 File Offset: 0x00002A70
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000048A0 File Offset: 0x00002AA0
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00004894 File Offset: 0x00002A94
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000048B8 File Offset: 0x00002AB8
		// (set) Token: 0x0600024B RID: 587 RVA: 0x000048D0 File Offset: 0x00002AD0
		public int UpperLimitNum
		{
			get
			{
				return this._upperLimitNum;
			}
			set
			{
				this._upperLimitNum = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600024C RID: 588 RVA: 0x000048DC File Offset: 0x00002ADC
		// (set) Token: 0x0600024D RID: 589 RVA: 0x000048F4 File Offset: 0x00002AF4
		public int LowerLimitNum
		{
			get
			{
				return this._lowerLimitNum;
			}
			set
			{
				this._lowerLimitNum = value;
			}
		}

		// Token: 0x04000115 RID: 277
		private Guid _id;

		// Token: 0x04000116 RID: 278
		private int? _columnid;

		// Token: 0x04000117 RID: 279
		private string _columnpath;

		// Token: 0x04000118 RID: 280
		private int? _typeid;

		// Token: 0x04000119 RID: 281
		private string _ruledesc;

		// Token: 0x0400011A RID: 282
		private int? _orderid;

		// Token: 0x0400011B RID: 283
		private Guid _userid;

		// Token: 0x0400011C RID: 284
		private DateTime? _createdate;

		// Token: 0x0400011D RID: 285
		private int _upperLimitNum;

		// Token: 0x0400011E RID: 286
		private int _lowerLimitNum;
	}
}
