using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace System.Net.Sockets
{
	// Token: 0x02000384 RID: 900
	public static class SocketTaskExtensions
	{
		// Token: 0x0600217C RID: 8572 RVA: 0x000A09E3 File Offset: 0x0009EBE3
		public static Task<Socket> AcceptAsync(this Socket socket)
		{
			return socket.AcceptAsync(null);
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x000A09EC File Offset: 0x0009EBEC
		public static Task<Socket> AcceptAsync(this Socket socket, Socket acceptSocket)
		{
			return socket.AcceptAsync(acceptSocket);
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000A09F5 File Offset: 0x0009EBF5
		public static Task ConnectAsync(this Socket socket, EndPoint remoteEP)
		{
			return socket.ConnectAsync(remoteEP);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000A09FE File Offset: 0x0009EBFE
		public static Task ConnectAsync(this Socket socket, IPAddress address, int port)
		{
			return socket.ConnectAsync(address, port);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000A0A08 File Offset: 0x0009EC08
		public static Task ConnectAsync(this Socket socket, IPAddress[] addresses, int port)
		{
			return socket.ConnectAsync(addresses, port);
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000A0A12 File Offset: 0x0009EC12
		public static Task ConnectAsync(this Socket socket, string host, int port)
		{
			return socket.ConnectAsync(host, port);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000A0A1C File Offset: 0x0009EC1C
		public static Task<int> ReceiveAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags)
		{
			return socket.ReceiveAsync(buffer, socketFlags, false);
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000A0A27 File Offset: 0x0009EC27
		public static Task<int> ReceiveAsync(this Socket socket, IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return socket.ReceiveAsync(buffers, socketFlags);
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000A0A31 File Offset: 0x0009EC31
		public static Task<SocketReceiveFromResult> ReceiveFromAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEndPoint)
		{
			return socket.ReceiveFromAsync(buffer, socketFlags, remoteEndPoint);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000A0A3C File Offset: 0x0009EC3C
		public static Task<SocketReceiveMessageFromResult> ReceiveMessageFromAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEndPoint)
		{
			return socket.ReceiveMessageFromAsync(buffer, socketFlags, remoteEndPoint);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x000A0A47 File Offset: 0x0009EC47
		public static Task<int> SendAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags)
		{
			return socket.SendAsync(buffer, socketFlags, false);
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000A0A52 File Offset: 0x0009EC52
		public static Task<int> SendAsync(this Socket socket, IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return socket.SendAsync(buffers, socketFlags);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000A0A5C File Offset: 0x0009EC5C
		public static Task<int> SendToAsync(this Socket socket, ArraySegment<byte> buffer, SocketFlags socketFlags, EndPoint remoteEP)
		{
			return socket.SendToAsync(buffer, socketFlags, remoteEP);
		}
	}
}
