using System;

namespace XSDA.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class DA_Config_Score
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000021E7 File Offset: 0x000003E7
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000021DE File Offset: 0x000003DE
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000021F8 File Offset: 0x000003F8
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000021EF File Offset: 0x000003EF
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002209 File Offset: 0x00000409
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002200 File Offset: 0x00000400
		public int? UsualScorePercent
		{
			get
			{
				return this._usualscorepercent;
			}
			set
			{
				this._usualscorepercent = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000221A File Offset: 0x0000041A
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002211 File Offset: 0x00000411
		public int? MidtermScorePercent
		{
			get
			{
				return this._midtermscorepercent;
			}
			set
			{
				this._midtermscorepercent = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000222B File Offset: 0x0000042B
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002222 File Offset: 0x00000422
		public int? FinalScorePercent
		{
			get
			{
				return this._finalscorepercent;
			}
			set
			{
				this._finalscorepercent = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000223C File Offset: 0x0000043C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002233 File Offset: 0x00000433
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x04000017 RID: 23
		private Guid _id;

		// Token: 0x04000018 RID: 24
		private int? _schoolcolumnid;

		// Token: 0x04000019 RID: 25
		private int? _usualscorepercent;

		// Token: 0x0400001A RID: 26
		private int? _midtermscorepercent;

		// Token: 0x0400001B RID: 27
		private int? _finalscorepercent;

		// Token: 0x0400001C RID: 28
		private string _schoolcolumnpath;
	}
}
