using System;

namespace YunEdu.Model
{
	// Token: 0x02000095 RID: 149
	[Serializable]
	public class UserInfos_Summarys
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0000B205 File Offset: 0x0000A205
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0000B1FC File Offset: 0x0000A1FC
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

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0000B216 File Offset: 0x0000A216
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x0000B20D File Offset: 0x0000A20D
		public string UserSummary
		{
			get
			{
				return this._usersummary;
			}
			set
			{
				this._usersummary = value;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0000B227 File Offset: 0x0000A227
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x0000B21E File Offset: 0x0000A21E
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x04000854 RID: 2132
		private Guid _userid;

		// Token: 0x04000855 RID: 2133
		private string _usersummary;

		// Token: 0x04000856 RID: 2134
		private DateTime? _createdate;
	}
}
