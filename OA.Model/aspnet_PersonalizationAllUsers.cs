using System;

namespace OA.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class aspnet_PersonalizationAllUsers
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000023E9 File Offset: 0x000005E9
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023E0 File Offset: 0x000005E0
		public Guid PathId
		{
			get
			{
				return this._pathid;
			}
			set
			{
				this._pathid = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000023FA File Offset: 0x000005FA
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000023F1 File Offset: 0x000005F1
		public byte[] PageSettings
		{
			get
			{
				return this._pagesettings;
			}
			set
			{
				this._pagesettings = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006F RID: 111 RVA: 0x0000240B File Offset: 0x0000060B
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00002402 File Offset: 0x00000602
		public DateTime LastUpdatedDate
		{
			get
			{
				return this._lastupdateddate;
			}
			set
			{
				this._lastupdateddate = value;
			}
		}

		// Token: 0x04000033 RID: 51
		private Guid _pathid;

		// Token: 0x04000034 RID: 52
		private byte[] _pagesettings;

		// Token: 0x04000035 RID: 53
		private DateTime _lastupdateddate;
	}
}
