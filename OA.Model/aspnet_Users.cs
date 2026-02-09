using System;

namespace OA.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class aspnet_Users
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002638 File Offset: 0x00000838
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000262F File Offset: 0x0000082F
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002649 File Offset: 0x00000849
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002640 File Offset: 0x00000840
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x0000265A File Offset: 0x0000085A
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002651 File Offset: 0x00000851
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000266B File Offset: 0x0000086B
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00002662 File Offset: 0x00000862
		public string LoweredUserName
		{
			get
			{
				return this._loweredusername;
			}
			set
			{
				this._loweredusername = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000267C File Offset: 0x0000087C
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00002673 File Offset: 0x00000873
		public string MobileAlias
		{
			get
			{
				return this._mobilealias;
			}
			set
			{
				this._mobilealias = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000268D File Offset: 0x0000088D
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002684 File Offset: 0x00000884
		public bool IsAnonymous
		{
			get
			{
				return this._isanonymous;
			}
			set
			{
				this._isanonymous = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000269E File Offset: 0x0000089E
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00002695 File Offset: 0x00000895
		public DateTime LastActivityDate
		{
			get
			{
				return this._lastactivitydate;
			}
			set
			{
				this._lastactivitydate = value;
			}
		}

		// Token: 0x04000051 RID: 81
		private Guid _applicationid;

		// Token: 0x04000052 RID: 82
		private Guid _userid = Guid.NewGuid();

		// Token: 0x04000053 RID: 83
		private string _username;

		// Token: 0x04000054 RID: 84
		private string _loweredusername;

		// Token: 0x04000055 RID: 85
		private string _mobilealias;

		// Token: 0x04000056 RID: 86
		private bool _isanonymous;

		// Token: 0x04000057 RID: 87
		private DateTime _lastactivitydate;
	}
}
