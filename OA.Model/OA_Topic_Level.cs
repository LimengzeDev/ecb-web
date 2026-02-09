using System;

namespace OA.Model
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class OA_Topic_Level
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00005C09 File Offset: 0x00003E09
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x00005C00 File Offset: 0x00003E00
		public int ID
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

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00005C1A File Offset: 0x00003E1A
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x00005C11 File Offset: 0x00003E11
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00005C2B File Offset: 0x00003E2B
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x00005C22 File Offset: 0x00003E22
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00005C3C File Offset: 0x00003E3C
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x00005C33 File Offset: 0x00003E33
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x04000356 RID: 854
		private int _id;

		// Token: 0x04000357 RID: 855
		private string _name;

		// Token: 0x04000358 RID: 856
		private string _areapath;

		// Token: 0x04000359 RID: 857
		private int? _areaid;
	}
}
