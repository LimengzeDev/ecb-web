using System;

namespace ECB.PC.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class ecb_Active_Class
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0000273C File Offset: 0x0000093C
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000276C File Offset: 0x0000096C
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002760 File Offset: 0x00000960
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002790 File Offset: 0x00000990
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027B4 File Offset: 0x000009B4
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027A8 File Offset: 0x000009A8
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000027CC File Offset: 0x000009CC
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000027FC File Offset: 0x000009FC
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000027F0 File Offset: 0x000009F0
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002814 File Offset: 0x00000A14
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002838 File Offset: 0x00000A38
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

		// Token: 0x04000039 RID: 57
		private Guid _id;

		// Token: 0x0400003A RID: 58
		private Guid _classid;

		// Token: 0x0400003B RID: 59
		private int _columnid;

		// Token: 0x0400003C RID: 60
		private string _columnpath;

		// Token: 0x0400003D RID: 61
		private int? _scoretype;

		// Token: 0x0400003E RID: 62
		private decimal? _score;

		// Token: 0x0400003F RID: 63
		private int? _continuedays;

		// Token: 0x04000040 RID: 64
		private DateTime? _recorddate;
	}
}
