using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000219 RID: 537
	internal class RoutingInfo
	{
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000EDACC File Offset: 0x000ECECC
		// (set) Token: 0x06002202 RID: 8706 RVA: 0x000EDAE0 File Offset: 0x000ECEE0
		internal byte Protocol { get; private set; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x000EDAF4 File Offset: 0x000ECEF4
		// (set) Token: 0x06002204 RID: 8708 RVA: 0x000EDB08 File Offset: 0x000ECF08
		internal ushort Port { get; private set; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000EDB1C File Offset: 0x000ECF1C
		// (set) Token: 0x06002206 RID: 8710 RVA: 0x000EDB30 File Offset: 0x000ECF30
		internal string ServerName { get; private set; }

		// Token: 0x06002207 RID: 8711 RVA: 0x000EDB44 File Offset: 0x000ECF44
		internal RoutingInfo(byte protocol, ushort port, string servername)
		{
			this.Protocol = protocol;
			this.Port = port;
			this.ServerName = servername;
		}
	}
}
