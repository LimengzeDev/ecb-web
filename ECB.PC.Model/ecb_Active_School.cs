using System;

namespace ECB.PC.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class ecb_Active_School
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000285C File Offset: 0x00000A5C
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002880 File Offset: 0x00000A80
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000028A4 File Offset: 0x00000AA4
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000028D4 File Offset: 0x00000AD4
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000028C8 File Offset: 0x00000AC8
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000028EC File Offset: 0x00000AEC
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000085 RID: 133 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00002910 File Offset: 0x00000B10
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00002934 File Offset: 0x00000B34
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

		// Token: 0x04000041 RID: 65
		private Guid _id;

		// Token: 0x04000042 RID: 66
		private int? _columnid;

		// Token: 0x04000043 RID: 67
		private string _columnpath;

		// Token: 0x04000044 RID: 68
		private int? _scoretype;

		// Token: 0x04000045 RID: 69
		private decimal? _score;

		// Token: 0x04000046 RID: 70
		private int? _continuedays;

		// Token: 0x04000047 RID: 71
		private DateTime? _recorddate;
	}
}
