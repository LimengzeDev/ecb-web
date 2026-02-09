using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Net.WebSockets
{
	// Token: 0x0200022E RID: 558
	internal sealed class ServerWebSocket : WebSocketBase
	{
		// Token: 0x0600149E RID: 5278 RVA: 0x0006C4C4 File Offset: 0x0006A6C4
		public ServerWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer) : base(innerStream, subProtocol, keepAliveInterval, WebSocketBuffer.CreateServerBuffer(internalBuffer, receiveBufferSize))
		{
			this.m_Properties = base.InternalBuffer.CreateProperties(false);
			this.m_SessionHandle = this.CreateWebSocketHandle();
			if (this.m_SessionHandle == null || this.m_SessionHandle.IsInvalid)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			base.StartKeepAliveTimer();
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x0006C521 File Offset: 0x0006A721
		internal override SafeHandle SessionHandle
		{
			get
			{
				return this.m_SessionHandle;
			}
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0006C52C File Offset: 0x0006A72C
		private SafeHandle CreateWebSocketHandle()
		{
			SafeWebSocketHandle result;
			WebSocketProtocolComponent.WebSocketCreateServerHandle(this.m_Properties, this.m_Properties.Length, out result);
			return result;
		}

		// Token: 0x04001637 RID: 5687
		private readonly SafeHandle m_SessionHandle;

		// Token: 0x04001638 RID: 5688
		private readonly WebSocketProtocolComponent.Property[] m_Properties;
	}
}
