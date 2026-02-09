using System;

namespace NXWRZ.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class nxwrz_bracket_item
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021EF File Offset: 0x000003EF
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021E6 File Offset: 0x000003E6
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000021F7 File Offset: 0x000003F7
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002211 File Offset: 0x00000411
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002208 File Offset: 0x00000408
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002222 File Offset: 0x00000422
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002219 File Offset: 0x00000419
		public Guid BracketId
		{
			get
			{
				return this._bracketid;
			}
			set
			{
				this._bracketid = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002233 File Offset: 0x00000433
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000222A File Offset: 0x0000042A
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002244 File Offset: 0x00000444
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000223B File Offset: 0x0000043B
		public int? Rate
		{
			get
			{
				return this._rate;
			}
			set
			{
				this._rate = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002255 File Offset: 0x00000455
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000224C File Offset: 0x0000044C
		public int? Score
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002266 File Offset: 0x00000466
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000225D File Offset: 0x0000045D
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002277 File Offset: 0x00000477
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000226E File Offset: 0x0000046E
		public DateTime? CreateTime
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

		// Token: 0x04000017 RID: 23
		private Guid _id;

		// Token: 0x04000018 RID: 24
		private int? _columnid;

		// Token: 0x04000019 RID: 25
		private string _columnpath;

		// Token: 0x0400001A RID: 26
		private Guid _bracketid;

		// Token: 0x0400001B RID: 27
		private Guid _itemid;

		// Token: 0x0400001C RID: 28
		private int? _rate;

		// Token: 0x0400001D RID: 29
		private int? _score;

		// Token: 0x0400001E RID: 30
		private Guid _creator;

		// Token: 0x0400001F RID: 31
		private DateTime? _createtime;
	}
}
