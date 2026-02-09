using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000043 RID: 67
	public class TelnetAppender : AppenderSkeleton
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000A5F0 File Offset: 0x000095F0
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000A608 File Offset: 0x00009608
		public int Port
		{
			get
			{
				return this.m_listeningPort;
			}
			set
			{
				if (value < 0 || value > 65535)
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified for Port is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_listeningPort = value;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000A694 File Offset: 0x00009694
		protected override void OnClose()
		{
			base.OnClose();
			if (this.m_handler != null)
			{
				this.m_handler.Dispose();
				this.m_handler = null;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000A6CC File Offset: 0x000096CC
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000A6E0 File Offset: 0x000096E0
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			try
			{
				LogLog.Debug(TelnetAppender.declaringType, "Creating SocketHandler to listen on port [" + this.m_listeningPort + "]");
				this.m_handler = new TelnetAppender.SocketHandler(this.m_listeningPort);
			}
			catch (Exception exception)
			{
				LogLog.Error(TelnetAppender.declaringType, "Failed to create SocketHandler", exception);
				throw;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A758 File Offset: 0x00009758
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_handler != null && this.m_handler.HasConnections)
			{
				this.m_handler.Send(base.RenderLoggingEvent(loggingEvent));
			}
		}

		// Token: 0x04000138 RID: 312
		private TelnetAppender.SocketHandler m_handler;

		// Token: 0x04000139 RID: 313
		private int m_listeningPort = 23;

		// Token: 0x0400013A RID: 314
		private static readonly Type declaringType = typeof(TelnetAppender);

		// Token: 0x02000044 RID: 68
		protected class SocketHandler : IDisposable
		{
			// Token: 0x0600025A RID: 602 RVA: 0x0000A7AC File Offset: 0x000097AC
			public SocketHandler(int port)
			{
				this.m_serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				this.m_serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));
				this.m_serverSocket.Listen(5);
				this.m_serverSocket.BeginAccept(new AsyncCallback(this.OnConnect), null);
			}

			// Token: 0x0600025B RID: 603 RVA: 0x0000A818 File Offset: 0x00009818
			public void Send(string message)
			{
				ArrayList clients = this.m_clients;
				foreach (object obj in clients)
				{
					TelnetAppender.SocketHandler.SocketClient socketClient = (TelnetAppender.SocketHandler.SocketClient)obj;
					try
					{
						socketClient.Send(message);
					}
					catch (Exception)
					{
						socketClient.Dispose();
						this.RemoveClient(socketClient);
					}
				}
			}

			// Token: 0x0600025C RID: 604 RVA: 0x0000A8AC File Offset: 0x000098AC
			private void AddClient(TelnetAppender.SocketHandler.SocketClient client)
			{
				lock (this)
				{
					ArrayList arrayList = (ArrayList)this.m_clients.Clone();
					arrayList.Add(client);
					this.m_clients = arrayList;
				}
			}

			// Token: 0x0600025D RID: 605 RVA: 0x0000A90C File Offset: 0x0000990C
			private void RemoveClient(TelnetAppender.SocketHandler.SocketClient client)
			{
				lock (this)
				{
					ArrayList arrayList = (ArrayList)this.m_clients.Clone();
					arrayList.Remove(client);
					this.m_clients = arrayList;
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x0600025E RID: 606 RVA: 0x0000A96C File Offset: 0x0000996C
			public bool HasConnections
			{
				get
				{
					ArrayList clients = this.m_clients;
					return clients != null && clients.Count > 0;
				}
			}

			// Token: 0x0600025F RID: 607 RVA: 0x0000A998 File Offset: 0x00009998
			private void OnConnect(IAsyncResult asyncResult)
			{
				try
				{
					Socket socket = this.m_serverSocket.EndAccept(asyncResult);
					LogLog.Debug(TelnetAppender.declaringType, "Accepting connection from [" + socket.RemoteEndPoint.ToString() + "]");
					TelnetAppender.SocketHandler.SocketClient socketClient = new TelnetAppender.SocketHandler.SocketClient(socket);
					int count = this.m_clients.Count;
					if (count < 20)
					{
						try
						{
							socketClient.Send("TelnetAppender v1.0 (" + (count + 1) + " active connections)\r\n\r\n");
							this.AddClient(socketClient);
						}
						catch
						{
							socketClient.Dispose();
						}
					}
					else
					{
						socketClient.Send("Sorry - Too many connections.\r\n");
						socketClient.Dispose();
					}
				}
				catch
				{
				}
				finally
				{
					if (this.m_serverSocket != null)
					{
						this.m_serverSocket.BeginAccept(new AsyncCallback(this.OnConnect), null);
					}
				}
			}

			// Token: 0x06000260 RID: 608 RVA: 0x0000AAA8 File Offset: 0x00009AA8
			public void Dispose()
			{
				ArrayList clients = this.m_clients;
				foreach (object obj in clients)
				{
					TelnetAppender.SocketHandler.SocketClient socketClient = (TelnetAppender.SocketHandler.SocketClient)obj;
					socketClient.Dispose();
				}
				this.m_clients.Clear();
				Socket serverSocket = this.m_serverSocket;
				this.m_serverSocket = null;
				try
				{
					serverSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				try
				{
					serverSocket.Close();
				}
				catch
				{
				}
			}

			// Token: 0x0400013B RID: 315
			private const int MAX_CONNECTIONS = 20;

			// Token: 0x0400013C RID: 316
			private Socket m_serverSocket;

			// Token: 0x0400013D RID: 317
			private ArrayList m_clients = new ArrayList();

			// Token: 0x02000045 RID: 69
			protected class SocketClient : IDisposable
			{
				// Token: 0x06000261 RID: 609 RVA: 0x0000AB6C File Offset: 0x00009B6C
				public SocketClient(Socket socket)
				{
					this.m_socket = socket;
					try
					{
						this.m_writer = new StreamWriter(new NetworkStream(socket));
					}
					catch
					{
						this.Dispose();
						throw;
					}
				}

				// Token: 0x06000262 RID: 610 RVA: 0x0000ABBC File Offset: 0x00009BBC
				public void Send(string message)
				{
					this.m_writer.Write(message);
					this.m_writer.Flush();
				}

				// Token: 0x06000263 RID: 611 RVA: 0x0000ABD8 File Offset: 0x00009BD8
				public void Dispose()
				{
					try
					{
						if (this.m_writer != null)
						{
							this.m_writer.Close();
							this.m_writer = null;
						}
					}
					catch
					{
					}
					if (this.m_socket != null)
					{
						try
						{
							this.m_socket.Shutdown(SocketShutdown.Both);
						}
						catch
						{
						}
						try
						{
							this.m_socket.Close();
						}
						catch
						{
						}
						this.m_socket = null;
					}
				}

				// Token: 0x0400013E RID: 318
				private Socket m_socket;

				// Token: 0x0400013F RID: 319
				private StreamWriter m_writer;
			}
		}
	}
}
