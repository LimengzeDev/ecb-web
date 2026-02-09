using System;

namespace YunEdu.Model
{
	// Token: 0x02000099 RID: 153
	[Serializable]
	public class UserMapping
	{
		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0000B50B File Offset: 0x0000A50B
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x0000B502 File Offset: 0x0000A502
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

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x0000B51C File Offset: 0x0000A51C
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x0000B513 File Offset: 0x0000A513
		public string MapUserId
		{
			get
			{
				return this._mapuserid;
			}
			set
			{
				this._mapuserid = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x0000B52D File Offset: 0x0000A52D
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x0000B524 File Offset: 0x0000A524
		public string MapUserName
		{
			get
			{
				return this._mapusername;
			}
			set
			{
				this._mapusername = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x0000B53E File Offset: 0x0000A53E
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x0000B535 File Offset: 0x0000A535
		public string MapPassword
		{
			get
			{
				return this._mappassword;
			}
			set
			{
				this._mappassword = value;
			}
		}

		// Token: 0x0400087F RID: 2175
		private Guid _userid;

		// Token: 0x04000880 RID: 2176
		private string _mapuserid;

		// Token: 0x04000881 RID: 2177
		private string _mapusername;

		// Token: 0x04000882 RID: 2178
		private string _mappassword;

		// Token: 0x04000883 RID: 2179
		public int WebSiteID;

		// Token: 0x04000884 RID: 2180
		public DateTime? CreateTime;
	}
}
