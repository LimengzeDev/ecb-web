using System;
using System.Net.Sockets;
using System.Text;

namespace ECB.API.Service
{
	// Token: 0x0200000D RID: 13
	public class SocketConnection
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000061FB File Offset: 0x000043FB
		public SocketConnection(Socket socket, SocketServer server)
		{
			this._socket = socket;
			this._server = server;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006224 File Offset: 0x00004424
		private bool IsSocketConnected()
		{
			bool part = this._socket.Poll(1000, SelectMode.SelectRead);
			bool part2 = this._socket.Available == 0;
			bool flag = part && part2;
			return !flag;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006264 File Offset: 0x00004464
		public void StartRecMsg()
		{
			try
			{
				byte[] container = new byte[6291456];
				this._socket.BeginReceive(container, 0, container.Length, SocketFlags.None, delegate(IAsyncResult asyncResult)
				{
					try
					{
						int length = this._socket.EndReceive(asyncResult);
						bool flag = length > 0 && this._isRec && this.IsSocketConnected();
						if (flag)
						{
							this.StartRecMsg();
						}
						bool flag2 = length > 0;
						if (flag2)
						{
							byte[] recBytes = new byte[length];
							Array.Copy(container, 0, recBytes, 0, length);
							string strMsg = this.byteToHexStr(recBytes);
							bool flag3 = strMsg != "";
							if (flag3)
							{
								this.HandleRecMsg(strMsg, this, this._server);
							}
						}
						else
						{
							this.Close();
						}
					}
					catch (Exception ex2)
					{
						this.HandleException(ex2);
						this.Close();
					}
				}, null);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
				this.Close();
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000062E8 File Offset: 0x000044E8
		public string byteToHexStr(byte[] bytes)
		{
			string returnStr = "";
			bool flag = bytes != null;
			if (flag)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					returnStr += bytes[i].ToString("X2");
				}
			}
			return returnStr;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000633C File Offset: 0x0000453C
		public byte[] strToToHexByte(string hexString)
		{
			hexString = hexString.Replace(" ", "");
			bool flag = hexString.Length % 2 != 0;
			if (flag)
			{
				hexString += " ";
			}
			byte[] returnBytes = new byte[hexString.Length / 2];
			for (int i = 0; i < returnBytes.Length; i++)
			{
				returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
			}
			return returnBytes;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000063B4 File Offset: 0x000045B4
		public static string HexXorByte(byte[] bytes)
		{
			int a = 0;
			for (int i = 0; i < bytes.Length; i++)
			{
				a ^= (int)bytes[i];
			}
			return Convert.ToString(a, 16);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000063EC File Offset: 0x000045EC
		public byte[] GetSendByte(string tag, string data)
		{
			string length = Convert.ToString(data.Length / 2, 16).PadLeft(4, '0');
			string xor = SocketConnection.HexXorByte(this.strToToHexByte(tag + length + data));
			string TotalData = string.Concat(new string[]
			{
				"5A",
				tag,
				length,
				data,
				xor,
				"CA"
			});
			return this.strToToHexByte(TotalData);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006460 File Offset: 0x00004660
		public void Send(byte[] bytes)
		{
			try
			{
				this._socket.BeginSend(bytes, 0, bytes.Length, SocketFlags.None, delegate(IAsyncResult asyncResult)
				{
					try
					{
						int length = this._socket.EndSend(asyncResult);
						this.HandleSendMsg(bytes, this, this._server);
					}
					catch (Exception ex2)
					{
						this.HandleSendException(ex2);
					}
				}, null);
			}
			catch (Exception ex)
			{
				this.HandleSendException(ex);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000064D4 File Offset: 0x000046D4
		public void Send(string msgStr)
		{
			this.Send(Encoding.UTF8.GetBytes(msgStr));
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000064E9 File Offset: 0x000046E9
		public void Send(string msgStr, Encoding encoding)
		{
			this.Send(encoding.GetBytes(msgStr));
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000064FA File Offset: 0x000046FA
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00006502 File Offset: 0x00004702
		public object Property { get; set; }

		// Token: 0x0600006C RID: 108 RVA: 0x0000650C File Offset: 0x0000470C
		public void Close()
		{
			try
			{
				this._isRec = false;
				this._socket.Disconnect(false);
				this._server.ClientList.Remove(this);
				this.HandleClientClose(this, this._server);
				this._socket.Close();
				this._socket.Dispose();
				GC.Collect();
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00006598 File Offset: 0x00004798
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000065A0 File Offset: 0x000047A0
		public Action<string, SocketConnection, SocketServer> HandleRecMsg { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000065A9 File Offset: 0x000047A9
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000065B1 File Offset: 0x000047B1
		public Action<byte[], SocketConnection, SocketServer> HandleSendMsg { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000065BA File Offset: 0x000047BA
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000065C2 File Offset: 0x000047C2
		public Action<SocketConnection, SocketServer> HandleClientClose { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000065CB File Offset: 0x000047CB
		// (set) Token: 0x06000074 RID: 116 RVA: 0x000065D3 File Offset: 0x000047D3
		public Action<Exception> HandleException { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000065DC File Offset: 0x000047DC
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000065E4 File Offset: 0x000047E4
		public Action<Exception> HandleSendException { get; set; }

		// Token: 0x04000038 RID: 56
		public readonly Socket _socket;

		// Token: 0x04000039 RID: 57
		private bool _isRec = true;

		// Token: 0x0400003A RID: 58
		private SocketServer _server = null;
	}
}
