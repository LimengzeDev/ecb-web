using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x0200014D RID: 333
	public sealed class SqlNotificationRequest
	{
		// Token: 0x06001367 RID: 4967 RVA: 0x0009B9E4 File Offset: 0x0009ADE4
		public SqlNotificationRequest() : this(null, null, 0)
		{
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0009B9FC File Offset: 0x0009ADFC
		public SqlNotificationRequest(string userData, string options, int timeout)
		{
			this.UserData = userData;
			this.Timeout = timeout;
			this.Options = options;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001369 RID: 4969 RVA: 0x0009BA24 File Offset: 0x0009AE24
		// (set) Token: 0x0600136A RID: 4970 RVA: 0x0009BA38 File Offset: 0x0009AE38
		public string Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Service");
				}
				this._options = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x0009BA6C File Offset: 0x0009AE6C
		// (set) Token: 0x0600136C RID: 4972 RVA: 0x0009BA80 File Offset: 0x0009AE80
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (0 > value)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Timeout");
				}
				this._timeout = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x0009BAA8 File Offset: 0x0009AEA8
		// (set) Token: 0x0600136E RID: 4974 RVA: 0x0009BABC File Offset: 0x0009AEBC
		public string UserData
		{
			get
			{
				return this._userData;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "UserData");
				}
				this._userData = value;
			}
		}

		// Token: 0x04000D3B RID: 3387
		private string _userData;

		// Token: 0x04000D3C RID: 3388
		private string _options;

		// Token: 0x04000D3D RID: 3389
		private int _timeout;
	}
}
