using System;

namespace XSDA.Model
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class ecb_Active_Class
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000225 RID: 549 RVA: 0x000032BD File Offset: 0x000014BD
		// (set) Token: 0x06000224 RID: 548 RVA: 0x000032B4 File Offset: 0x000014B4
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000227 RID: 551 RVA: 0x000032CE File Offset: 0x000014CE
		// (set) Token: 0x06000226 RID: 550 RVA: 0x000032C5 File Offset: 0x000014C5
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000032DF File Offset: 0x000014DF
		// (set) Token: 0x06000228 RID: 552 RVA: 0x000032D6 File Offset: 0x000014D6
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600022B RID: 555 RVA: 0x000032F0 File Offset: 0x000014F0
		// (set) Token: 0x0600022A RID: 554 RVA: 0x000032E7 File Offset: 0x000014E7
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00003301 File Offset: 0x00001501
		// (set) Token: 0x0600022C RID: 556 RVA: 0x000032F8 File Offset: 0x000014F8
		public int? ScoreType
		{
			get
			{
				return this._scoretype;
			}
			set
			{
				this._scoretype = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00003312 File Offset: 0x00001512
		// (set) Token: 0x0600022E RID: 558 RVA: 0x00003309 File Offset: 0x00001509
		public decimal? Score
		{
			get
			{
				return this._score;
			}
			set
			{
				this._score = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00003323 File Offset: 0x00001523
		// (set) Token: 0x06000230 RID: 560 RVA: 0x0000331A File Offset: 0x0000151A
		public int? ContinueDays
		{
			get
			{
				return this._continuedays;
			}
			set
			{
				this._continuedays = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00003334 File Offset: 0x00001534
		// (set) Token: 0x06000232 RID: 562 RVA: 0x0000332B File Offset: 0x0000152B
		public DateTime? RecordDate
		{
			get
			{
				return this._recorddate;
			}
			set
			{
				this._recorddate = value;
			}
		}

		// Token: 0x04000105 RID: 261
		private Guid _id;

		// Token: 0x04000106 RID: 262
		private Guid _classid;

		// Token: 0x04000107 RID: 263
		private int _columnid;

		// Token: 0x04000108 RID: 264
		private string _columnpath;

		// Token: 0x04000109 RID: 265
		private int? _scoretype;

		// Token: 0x0400010A RID: 266
		private decimal? _score;

		// Token: 0x0400010B RID: 267
		private int? _continuedays;

		// Token: 0x0400010C RID: 268
		private DateTime? _recorddate;
	}
}
