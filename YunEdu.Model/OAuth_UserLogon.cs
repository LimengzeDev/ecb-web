using System;

namespace YunEdu.Model
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class OAuth_UserLogon
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0000728D File Offset: 0x0000628D
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x00007284 File Offset: 0x00006284
		public int LogonID
		{
			get
			{
				return this._logonid;
			}
			set
			{
				this._logonid = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0000729E File Offset: 0x0000629E
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x00007295 File Offset: 0x00006295
		public string Ticket
		{
			get
			{
				return this._ticket;
			}
			set
			{
				this._ticket = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x000072AF File Offset: 0x000062AF
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x000072A6 File Offset: 0x000062A6
		public string AppKey
		{
			get
			{
				return this._appkey;
			}
			set
			{
				this._appkey = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x000072C0 File Offset: 0x000062C0
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x000072B7 File Offset: 0x000062B7
		public DateTime? LogonTime
		{
			get
			{
				return this._logontime;
			}
			set
			{
				this._logontime = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x000072D1 File Offset: 0x000062D1
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x000072C8 File Offset: 0x000062C8
		public DateTime? LastUpdateTime
		{
			get
			{
				return this._lastupdatetime;
			}
			set
			{
				this._lastupdatetime = value;
			}
		}

		// Token: 0x040004C0 RID: 1216
		private int _logonid;

		// Token: 0x040004C1 RID: 1217
		private string _ticket;

		// Token: 0x040004C2 RID: 1218
		private string _appkey;

		// Token: 0x040004C3 RID: 1219
		private DateTime? _logontime = new DateTime?(DateTime.Now);

		// Token: 0x040004C4 RID: 1220
		private DateTime? _lastupdatetime;
	}
}
