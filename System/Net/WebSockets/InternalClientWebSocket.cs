using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Net.WebSockets
{
	// Token: 0x0200022C RID: 556
	internal sealed class InternalClientWebSocket : WebSocketBase
	{
		// Token: 0x0600148D RID: 5261 RVA: 0x0006C2E8 File Offset: 0x0006A4E8
		public InternalClientWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, int sendBufferSize, TimeSpan keepAliveInterval, bool useZeroMaskingKey, ArraySegment<byte> internalBuffer) : base(innerStream, subProtocol, keepAliveInterval, WebSocketBuffer.CreateClientBuffer(internalBuffer, receiveBufferSize, sendBufferSize))
		{
			this.m_Properties = base.InternalBuffer.CreateProperties(useZeroMaskingKey);
			this.m_SessionHandle = this.CreateWebSocketHandle();
			if (this.m_SessionHandle == null || this.m_SessionHandle.IsInvalid)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			base.StartKeepAliveTimer();
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0006C348 File Offset: 0x0006A548
		internal override SafeHandle SessionHandle
		{
			get
			{
				return this.m_SessionHandle;
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0006C350 File Offset: 0x0006A550
		private SafeHandle CreateWebSocketHandle()
		{
			SafeWebSocketHandle result;
			WebSocketProtocolComponent.WebSocketCreateClientHandle(this.m_Properties, out result);
			return result;
		}

		// Token: 0x04001629 RID: 5673
		private readonly SafeHandle m_SessionHandle;

		// Token: 0x0400162A RID: 5674
		private readonly WebSocketProtocolComponent.Property[] m_Properties;
	}
}
