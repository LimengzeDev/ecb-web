using System;

namespace OA.Model
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	public class OA_Topic_Type
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00005D8F File Offset: 0x00003F8F
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00005D86 File Offset: 0x00003F86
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

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00005DA0 File Offset: 0x00003FA0
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00005D97 File Offset: 0x00003F97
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

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00005DB1 File Offset: 0x00003FB1
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00005DA8 File Offset: 0x00003FA8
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

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00005DC2 File Offset: 0x00003FC2
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00005DB9 File Offset: 0x00003FB9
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

		// Token: 0x0400036C RID: 876
		private int _id;

		// Token: 0x0400036D RID: 877
		private string _name;

		// Token: 0x0400036E RID: 878
		private int? _areaid;

		// Token: 0x0400036F RID: 879
		private string _areapath;
	}
}
