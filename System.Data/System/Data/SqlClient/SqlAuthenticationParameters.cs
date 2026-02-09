using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Data.SqlClient
{
	// Token: 0x020001D9 RID: 473
	public class SqlAuthenticationParameters
	{
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000D468C File Offset: 0x000D3A8C
		public SqlAuthenticationMethod AuthenticationMethod { get; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000D46A0 File Offset: 0x000D3AA0
		public string Resource { get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000D46B4 File Offset: 0x000D3AB4
		public string Authority { get; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x000D46C8 File Offset: 0x000D3AC8
		public string UserId { get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000D46DC File Offset: 0x000D3ADC
		public string Password { get; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x000D46F0 File Offset: 0x000D3AF0
		public Guid ConnectionId { get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000D4704 File Offset: 0x000D3B04
		public string ServerName { get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x000D4718 File Offset: 0x000D3B18
		public string DatabaseName { get; }

		// Token: 0x06001E0C RID: 7692 RVA: 0x000D472C File Offset: 0x000D3B2C
		protected SqlAuthenticationParameters(SqlAuthenticationMethod authenticationMethod, string serverName, string databaseName, string resource, string authority, string userId, string password, Guid connectionId)
		{
			this.AuthenticationMethod = authenticationMethod;
			this.ServerName = serverName;
			this.DatabaseName = databaseName;
			this.Resource = resource;
			this.Authority = authority;
			this.UserId = userId;
			this.Password = password;
			this.ConnectionId = connectionId;
		}

		// Token: 0x020003D1 RID: 977
		internal class Builder
		{
			// Token: 0x06003540 RID: 13632 RVA: 0x00145730 File Offset: 0x00144B30
			public static implicit operator SqlAuthenticationParameters(SqlAuthenticationParameters.Builder builder)
			{
				return new SqlAuthenticationParameters(builder._authenticationMethod, builder._serverName, builder._databaseName, builder._resource, builder._authority, builder._userId, builder._password, builder._connectionId);
			}

			// Token: 0x06003541 RID: 13633 RVA: 0x00145774 File Offset: 0x00144B74
			public SqlAuthenticationParameters.Builder WithUserId(string userId)
			{
				this._userId = userId;
				return this;
			}

			// Token: 0x06003542 RID: 13634 RVA: 0x0014578C File Offset: 0x00144B8C
			public SqlAuthenticationParameters.Builder WithPassword(string password)
			{
				this._password = password;
				return this;
			}

			// Token: 0x06003543 RID: 13635 RVA: 0x001457A4 File Offset: 0x00144BA4
			public SqlAuthenticationParameters.Builder WithPassword(SecureString password)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Marshal.SecureStringToGlobalAllocUnicode(password);
					this._password = Marshal.PtrToStringUni(intPtr);
				}
				finally
				{
					Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
				}
				return this;
			}

			// Token: 0x06003544 RID: 13636 RVA: 0x001457F0 File Offset: 0x00144BF0
			public SqlAuthenticationParameters.Builder WithConnectionId(Guid connectionId)
			{
				this._connectionId = connectionId;
				return this;
			}

			// Token: 0x06003545 RID: 13637 RVA: 0x00145808 File Offset: 0x00144C08
			internal Builder(SqlAuthenticationMethod authenticationMethod, string resource, string authority, string serverName, string databaseName)
			{
				this._authenticationMethod = authenticationMethod;
				this._serverName = serverName;
				this._databaseName = databaseName;
				this._resource = resource;
				this._authority = authority;
			}

			// Token: 0x040020DE RID: 8414
			private readonly SqlAuthenticationMethod _authenticationMethod;

			// Token: 0x040020DF RID: 8415
			private readonly string _serverName;

			// Token: 0x040020E0 RID: 8416
			private readonly string _databaseName;

			// Token: 0x040020E1 RID: 8417
			private readonly string _resource;

			// Token: 0x040020E2 RID: 8418
			private readonly string _authority;

			// Token: 0x040020E3 RID: 8419
			private string _userId;

			// Token: 0x040020E4 RID: 8420
			private string _password;

			// Token: 0x040020E5 RID: 8421
			private Guid _connectionId = Guid.NewGuid();
		}
	}
}
