using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ECB.API.Common;

namespace ECB.API.Service
{
	// Token: 0x0200000E RID: 14
	public class SocketServer
	{
		// Token: 0x06000077 RID: 119 RVA: 0x000065F0 File Offset: 0x000047F0
		private void StartListen()
		{
			try
			{
				this._socket.BeginAccept(delegate(IAsyncResult asyncResult)
				{
					try
					{
						Socket newSocket = this._socket.EndAccept(asyncResult);
						bool isListen = this._isListen;
						if (isListen)
						{
							this.StartListen();
						}
						SocketConnection newClient = new SocketConnection(newSocket, this)
						{
							HandleRecMsg = ((this.HandleRecMsg == null) ? null : new Action<string, SocketConnection, SocketServer>(this.HandleRecMsg.Invoke)),
							HandleClientClose = ((this.HandleClientClose == null) ? null : new Action<SocketConnection, SocketServer>(this.HandleClientClose.Invoke)),
							HandleSendMsg = ((this.HandleSendMsg == null) ? null : new Action<byte[], SocketConnection, SocketServer>(this.HandleSendMsg.Invoke)),
							HandleException = ((this.HandleException == null) ? null : new Action<Exception>(this.HandleException.Invoke)),
							HandleSendException = ((this.HandleSendException == null) ? null : new Action<Exception>(this.HandleSendException.Invoke))
						};
						newClient.StartRecMsg();
						this.ClientList.AddLast(newClient);
						this.HandleNewClientConnected(this, newClient);
					}
					catch (Exception ex2)
					{
						this.HandleException(ex2);
					}
				}, null);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006640 File Offset: 0x00004840
		public void StartServer()
		{
			try
			{
				string _webSorketIp = ConfigHelper.GetConfigString("SorketIp");
				int _webSorketPort = ConfigHelper.GetConfigInt("SorketPort");
				this._socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				IPAddress address = IPAddress.Parse(_webSorketIp);
				IPEndPoint endpoint = new IPEndPoint(address, _webSorketPort);
				this._socket.Bind(endpoint);
				this._socket.Listen(int.MaxValue);
				this.StartListen();
				this.HandleServerStarted(this);
			}
			catch (Exception ex)
			{
				this.StartException(ex);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000066DC File Offset: 0x000048DC
		public void CloseClient(SocketConnection theClient)
		{
			theClient.Close();
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000066E6 File Offset: 0x000048E6
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000066EE File Offset: 0x000048EE
		public Action<Exception> HandleException { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000066F7 File Offset: 0x000048F7
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000066FF File Offset: 0x000048FF
		public Action<Exception> HandleSendException { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00006708 File Offset: 0x00004908
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00006710 File Offset: 0x00004910
		public Action<Exception> StartException { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00006719 File Offset: 0x00004919
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00006721 File Offset: 0x00004921
		public Action<SocketServer> HandleServerStarted { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000672A File Offset: 0x0000492A
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00006732 File Offset: 0x00004932
		public Action<SocketServer, SocketConnection> HandleNewClientConnected { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000673B File Offset: 0x0000493B
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00006743 File Offset: 0x00004943
		public Action<SocketServer, SocketConnection> HandleCloseClient { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000674C File Offset: 0x0000494C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00006754 File Offset: 0x00004954
		public Action<string, SocketConnection, SocketServer> HandleRecMsg { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000675D File Offset: 0x0000495D
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00006765 File Offset: 0x00004965
		public Action<byte[], SocketConnection, SocketServer> HandleSendMsg { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000676E File Offset: 0x0000496E
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00006776 File Offset: 0x00004976
		public Action<SocketConnection, SocketServer> HandleClientClose { get; set; }

		// Token: 0x04000041 RID: 65
		private Socket _socket = null;

		// Token: 0x04000042 RID: 66
		private bool _isListen = true;

		// Token: 0x04000043 RID: 67
		public static ManualResetEvent allDone = new ManualResetEvent(false);

		// Token: 0x04000044 RID: 68
		public LinkedList<SocketConnection> ClientList = new LinkedList<SocketConnection>();
	}
}
