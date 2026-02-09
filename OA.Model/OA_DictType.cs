using System;

namespace OA.Model
{
	// Token: 0x02000058 RID: 88
	[Serializable]
	public class OA_DictType
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00006328 File Offset: 0x00004528
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x0000631F File Offset: 0x0000451F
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00006339 File Offset: 0x00004539
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00006330 File Offset: 0x00004530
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0000634A File Offset: 0x0000454A
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00006341 File Offset: 0x00004541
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

		// Token: 0x040003BD RID: 957
		private int _dicttypeid;

		// Token: 0x040003BE RID: 958
		private string _dicttypetitle;

		// Token: 0x040003BF RID: 959
		private string _dicttypeno;
	}
}
