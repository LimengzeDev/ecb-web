using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;

namespace MySql.Data.Common
{
	// Token: 0x0200003B RID: 59
	internal class StreamCreator
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0001367A File Offset: 0x0001267A
		public StreamCreator(string hosts, uint port, string pipeName)
		{
			this.hostList = hosts;
			if (this.hostList == null || this.hostList.Length == 0)
			{
				this.hostList = "localhost";
			}
			this.port = port;
			this.pipeName = pipeName;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000136B8 File Offset: 0x000126B8
		public Stream GetStream(uint timeout)
		{
			this.timeOut = timeout;
			if (this.hostList.StartsWith("/"))
			{
				return this.CreateSocketStream(null, true);
			}
			string[] array = this.hostList.Split(new char[]
			{
				'&'
			});
			Random random = new Random((int)DateTime.Now.Ticks);
			int num = random.Next(array.Length);
			int i = 0;
			bool flag = this.pipeName != null && this.pipeName.Length != 0;
			Stream stream = null;
			while (i < array.Length)
			{
				if (flag)
				{
					stream = this.CreateNamedPipeStream(array[num]);
				}
				else
				{
					IPHostEntry hostEntry = this.GetHostEntry(array[num]);
					foreach (IPAddress ipaddress in hostEntry.AddressList)
					{
						if (ipaddress.AddressFamily != AddressFamily.InterNetworkV6)
						{
							stream = this.CreateSocketStream(ipaddress, false);
							if (stream != null)
							{
								break;
							}
						}
					}
				}
				if (stream != null)
				{
					break;
				}
				num++;
				if (num == array.Length)
				{
					num = 0;
				}
				i++;
			}
			return stream;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000137BC File Offset: 0x000127BC
		private IPHostEntry GetHostEntry(string hostname)
		{
			IPAddress ipaddress;
			IPHostEntry iphostEntry;
			if (IPAddress.TryParse(hostname, out ipaddress))
			{
				iphostEntry = new IPHostEntry();
				iphostEntry.AddressList = new IPAddress[1];
				iphostEntry.AddressList[0] = ipaddress;
			}
			else
			{
				iphostEntry = Dns.GetHostEntry(hostname);
			}
			return iphostEntry;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x000137F8 File Offset: 0x000127F8
		private Stream CreateNamedPipeStream(string hostname)
		{
			string host;
			if (string.Compare(hostname, "localhost", true) == 0)
			{
				host = "\\\\.\\pipe\\" + this.pipeName;
			}
			else
			{
				host = string.Format("\\\\{0}\\pipe\\{1}", hostname, this.pipeName);
			}
			return new NamedPipeStream(host, FileAccess.ReadWrite);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00013840 File Offset: 0x00012840
		private static EndPoint CreateUnixEndPoint(string host)
		{
			Assembly assembly = Assembly.Load("Mono.Posix");
			return (EndPoint)assembly.CreateInstance("Mono.Posix.UnixEndPoint", false, BindingFlags.CreateInstance, null, new object[]
			{
				host
			}, null, null);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00013880 File Offset: 0x00012880
		private Stream CreateSocketStream(IPAddress ip, bool unix)
		{
			EndPoint remoteEP;
			if (!Platform.IsWindows() && unix)
			{
				remoteEP = StreamCreator.CreateUnixEndPoint(this.hostList);
			}
			else
			{
				remoteEP = new IPEndPoint(ip, (int)this.port);
			}
			Socket socket = unix ? new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.IP) : new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			IAsyncResult asyncResult = socket.BeginConnect(remoteEP, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne((int)(this.timeOut * 1000U), false))
			{
				socket.Close();
				return null;
			}
			try
			{
				socket.EndConnect(asyncResult);
			}
			catch (Exception)
			{
				socket.Close();
				return null;
			}
			NetworkStream networkStream = new NetworkStream(socket, true);
			GC.SuppressFinalize(socket);
			GC.SuppressFinalize(networkStream);
			return networkStream;
		}

		// Token: 0x04000226 RID: 550
		private string hostList;

		// Token: 0x04000227 RID: 551
		private uint port;

		// Token: 0x04000228 RID: 552
		private string pipeName;

		// Token: 0x04000229 RID: 553
		private uint timeOut;
	}
}
