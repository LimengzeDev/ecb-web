using System;

namespace WJDC.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class WJDC_RangeUsers
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002493 File Offset: 0x00000693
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
		public Guid SuerveryId
		{
			get
			{
				return this._suerveryid;
			}
			set
			{
				this._suerveryid = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E8 File Offset: 0x000006E8
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024DC File Offset: 0x000006DC
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x0400001E RID: 30
		private Guid _id;

		// Token: 0x0400001F RID: 31
		private Guid _suerveryid;

		// Token: 0x04000020 RID: 32
		private Guid _userid;
	}
}
