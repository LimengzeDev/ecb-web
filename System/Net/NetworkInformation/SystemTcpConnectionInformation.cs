using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000301 RID: 769
	internal class SystemTcpConnectionInformation : TcpConnectionInformation
	{
		// Token: 0x06001B35 RID: 6965 RVA: 0x000817A0 File Offset: 0x0007F9A0
		internal SystemTcpConnectionInformation(MibTcpRow row)
		{
			this.state = row.state;
			int port = (int)row.localPort1 << 8 | (int)row.localPort2;
			int port2 = (this.state == TcpState.Listen) ? 0 : ((int)row.remotePort1 << 8 | (int)row.remotePort2);
			this.localEndPoint = new IPEndPoint((long)((ulong)row.localAddr), port);
			this.remoteEndPoint = new IPEndPoint((long)((ulong)row.remoteAddr), port2);
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x00081814 File Offset: 0x0007FA14
		internal SystemTcpConnectionInformation(MibTcp6RowOwnerPid row)
		{
			this.state = row.state;
			int port = (int)row.localPort1 << 8 | (int)row.localPort2;
			int port2 = (this.state == TcpState.Listen) ? 0 : ((int)row.remotePort1 << 8 | (int)row.remotePort2);
			this.localEndPoint = new IPEndPoint(new IPAddress(row.localAddr, (long)((ulong)row.localScopeId)), port);
			this.remoteEndPoint = new IPEndPoint(new IPAddress(row.remoteAddr, (long)((ulong)row.remoteScopeId)), port2);
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0008189B File Offset: 0x0007FA9B
		public override TcpState State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x000818A3 File Offset: 0x0007FAA3
		public override IPEndPoint LocalEndPoint
		{
			get
			{
				return this.localEndPoint;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x000818AB File Offset: 0x0007FAAB
		public override IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.remoteEndPoint;
			}
		}

		// Token: 0x04001AC9 RID: 6857
		private IPEndPoint localEndPoint;

		// Token: 0x04001ACA RID: 6858
		private IPEndPoint remoteEndPoint;

		// Token: 0x04001ACB RID: 6859
		private TcpState state;
	}
}
