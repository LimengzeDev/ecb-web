using System;

namespace WXZB.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class ZB_Funding_Sources
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003154 File Offset: 0x00001354
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00003147 File Offset: 0x00001347
		public int Id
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003178 File Offset: 0x00001378
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000316C File Offset: 0x0000136C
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000319C File Offset: 0x0000139C
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00003190 File Offset: 0x00001390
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000031C0 File Offset: 0x000013C0
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000031B4 File Offset: 0x000013B4
		public string DictText
		{
			get
			{
				return this._dicttext;
			}
			set
			{
				this._dicttext = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000031E4 File Offset: 0x000013E4
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000031D8 File Offset: 0x000013D8
		public string DictValue
		{
			get
			{
				return this._dictvalue;
			}
			set
			{
				this._dictvalue = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003208 File Offset: 0x00001408
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000031FC File Offset: 0x000013FC
		public bool IsSubmitCountry
		{
			get
			{
				return this._issubmitcountry;
			}
			set
			{
				this._issubmitcountry = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000322C File Offset: 0x0000142C
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00003220 File Offset: 0x00001420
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00003250 File Offset: 0x00001450
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00003244 File Offset: 0x00001444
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

		// Token: 0x04000077 RID: 119
		private int _id;

		// Token: 0x04000078 RID: 120
		private int _columnid;

		// Token: 0x04000079 RID: 121
		private string _columnpath;

		// Token: 0x0400007A RID: 122
		private string _dicttext;

		// Token: 0x0400007B RID: 123
		private string _dictvalue;

		// Token: 0x0400007C RID: 124
		private bool _issubmitcountry;

		// Token: 0x0400007D RID: 125
		private Guid _creator;

		// Token: 0x0400007E RID: 126
		private DateTime? _createtime;
	}
}
