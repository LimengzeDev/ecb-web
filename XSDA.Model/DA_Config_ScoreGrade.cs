using System;

namespace XSDA.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class DA_Config_ScoreGrade
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002255 File Offset: 0x00000455
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000224C File Offset: 0x0000044C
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002266 File Offset: 0x00000466
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000225D File Offset: 0x0000045D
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002277 File Offset: 0x00000477
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000226E File Offset: 0x0000046E
		public int? StartScore
		{
			get
			{
				return this._startscore;
			}
			set
			{
				this._startscore = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002288 File Offset: 0x00000488
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000227F File Offset: 0x0000047F
		public int? EndScore
		{
			get
			{
				return this._endscore;
			}
			set
			{
				this._endscore = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002299 File Offset: 0x00000499
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002290 File Offset: 0x00000490
		public string DisplayName
		{
			get
			{
				return this._displayname;
			}
			set
			{
				this._displayname = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000022AA File Offset: 0x000004AA
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000022A1 File Offset: 0x000004A1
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000022BB File Offset: 0x000004BB
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000022B2 File Offset: 0x000004B2
		public string ItemValue
		{
			get
			{
				return this._itemvalue;
			}
			set
			{
				this._itemvalue = value;
			}
		}

		// Token: 0x0400001D RID: 29
		private Guid _id;

		// Token: 0x0400001E RID: 30
		private int? _schoolcolumnid;

		// Token: 0x0400001F RID: 31
		private int? _startscore;

		// Token: 0x04000020 RID: 32
		private int? _endscore;

		// Token: 0x04000021 RID: 33
		private string _displayname;

		// Token: 0x04000022 RID: 34
		private string _schoolcolumnpath;

		// Token: 0x04000023 RID: 35
		private string _itemvalue;
	}
}
