using System;

namespace YunEdu.Model
{
	// Token: 0x02000084 RID: 132
	[Serializable]
	public class Site_DictType
	{
		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00009BA5 File Offset: 0x00008BA5
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x00009B9C File Offset: 0x00008B9C
		public int DictTypeId
		{
			get
			{
				return this._dicttypeid;
			}
			set
			{
				this._dicttypeid = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00009BB6 File Offset: 0x00008BB6
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00009BAD File Offset: 0x00008BAD
		public string DictTypeTitle
		{
			get
			{
				return this._dicttypetitle;
			}
			set
			{
				this._dicttypetitle = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00009BC7 File Offset: 0x00008BC7
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x00009BBE File Offset: 0x00008BBE
		public string DictTypeNo
		{
			get
			{
				return this._dicttypeno;
			}
			set
			{
				this._dicttypeno = value;
			}
		}

		// Token: 0x04000712 RID: 1810
		private int _dicttypeid;

		// Token: 0x04000713 RID: 1811
		private string _dicttypetitle;

		// Token: 0x04000714 RID: 1812
		private string _dicttypeno;
	}
}
