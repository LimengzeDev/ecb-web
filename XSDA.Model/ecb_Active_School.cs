using System;

namespace XSDA.Model
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class ecb_Active_School
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000334D File Offset: 0x0000154D
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00003344 File Offset: 0x00001544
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000335E File Offset: 0x0000155E
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00003355 File Offset: 0x00001555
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000336F File Offset: 0x0000156F
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00003366 File Offset: 0x00001566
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00003380 File Offset: 0x00001580
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00003377 File Offset: 0x00001577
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00003391 File Offset: 0x00001591
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00003388 File Offset: 0x00001588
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000033A2 File Offset: 0x000015A2
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00003399 File Offset: 0x00001599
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000033B3 File Offset: 0x000015B3
		// (set) Token: 0x06000241 RID: 577 RVA: 0x000033AA File Offset: 0x000015AA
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

		// Token: 0x0400010D RID: 269
		private Guid _id;

		// Token: 0x0400010E RID: 270
		private int? _columnid;

		// Token: 0x0400010F RID: 271
		private string _columnpath;

		// Token: 0x04000110 RID: 272
		private int? _scoretype;

		// Token: 0x04000111 RID: 273
		private decimal? _score;

		// Token: 0x04000112 RID: 274
		private int? _continuedays;

		// Token: 0x04000113 RID: 275
		private DateTime? _recorddate;
	}
}
