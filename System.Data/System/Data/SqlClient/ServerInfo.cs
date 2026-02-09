using System;
using System.Data.Common;
using System.Globalization;

namespace System.Data.SqlClient
{
	// Token: 0x020001D7 RID: 471
	internal sealed class ServerInfo
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x000D4434 File Offset: 0x000D3834
		// (set) Token: 0x06001DF0 RID: 7664 RVA: 0x000D4448 File Offset: 0x000D3848
		internal string ExtendedServerName { get; private set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x000D445C File Offset: 0x000D385C
		// (set) Token: 0x06001DF2 RID: 7666 RVA: 0x000D4470 File Offset: 0x000D3870
		internal string ResolvedServerName { get; private set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x000D4484 File Offset: 0x000D3884
		// (set) Token: 0x06001DF4 RID: 7668 RVA: 0x000D4498 File Offset: 0x000D3898
		internal string ResolvedDatabaseName { get; private set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x000D44AC File Offset: 0x000D38AC
		// (set) Token: 0x06001DF6 RID: 7670 RVA: 0x000D44C0 File Offset: 0x000D38C0
		internal string UserProtocol { get; private set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x000D44D4 File Offset: 0x000D38D4
		// (set) Token: 0x06001DF8 RID: 7672 RVA: 0x000D44E8 File Offset: 0x000D38E8
		internal string UserServerName
		{
			get
			{
				return this.m_userServerName;
			}
			private set
			{
				this.m_userServerName = value;
			}
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000D44FC File Offset: 0x000D38FC
		internal ServerInfo(SqlConnectionString userOptions) : this(userOptions, userOptions.DataSource)
		{
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000D4518 File Offset: 0x000D3918
		internal ServerInfo(SqlConnectionString userOptions, string serverName)
		{
			this.UserServerName = (serverName ?? string.Empty);
			this.UserProtocol = userOptions.NetworkLibrary;
			this.ResolvedDatabaseName = userOptions.InitialCatalog;
			this.PreRoutingServerName = null;
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x000D455C File Offset: 0x000D395C
		internal ServerInfo(SqlConnectionString userOptions, RoutingInfo routing, string preRoutingServerName)
		{
			if (routing == null || routing.ServerName == null)
			{
				this.UserServerName = string.Empty;
			}
			else
			{
				this.UserServerName = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[]
				{
					routing.ServerName,
					routing.Port
				});
			}
			this.PreRoutingServerName = preRoutingServerName;
			this.UserProtocol = "tcp";
			this.SetDerivedNames(this.UserProtocol, this.UserServerName);
			this.ResolvedDatabaseName = userOptions.InitialCatalog;
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000D45EC File Offset: 0x000D39EC
		internal void SetDerivedNames(string protocol, string serverName)
		{
			if (!ADP.IsEmpty(protocol))
			{
				this.ExtendedServerName = protocol + ":" + serverName;
			}
			else
			{
				this.ExtendedServerName = serverName;
			}
			this.ResolvedServerName = serverName;
		}

		// Token: 0x0400110F RID: 4367
		private string m_userServerName;

		// Token: 0x04001110 RID: 4368
		internal readonly string PreRoutingServerName;
	}
}
