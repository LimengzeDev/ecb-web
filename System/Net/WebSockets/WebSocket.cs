using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.WebSockets
{
	// Token: 0x0200022F RID: 559
	public abstract class WebSocket : IDisposable
	{
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060014A1 RID: 5281
		public abstract WebSocketCloseStatus? CloseStatus { get; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060014A2 RID: 5282
		public abstract string CloseStatusDescription { get; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060014A3 RID: 5283
		public abstract string SubProtocol { get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060014A4 RID: 5284
		public abstract WebSocketState State { get; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0006C54F File Offset: 0x0006A74F
		public static TimeSpan DefaultKeepAliveInterval
		{
			get
			{
				if (WebSocket.defaultKeepAliveInterval == null)
				{
					if (WebSocketProtocolComponent.IsSupported)
					{
						WebSocket.defaultKeepAliveInterval = new TimeSpan?(WebSocketProtocolComponent.WebSocketGetDefaultKeepAliveInterval());
					}
					else
					{
						WebSocket.defaultKeepAliveInterval = new TimeSpan?(Timeout.InfiniteTimeSpan);
					}
				}
				return WebSocket.defaultKeepAliveInterval.Value;
			}
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0006C58E File Offset: 0x0006A78E
		public static ArraySegment<byte> CreateClientBuffer(int receiveBufferSize, int sendBufferSize)
		{
			WebSocketHelpers.ValidateBufferSizes(receiveBufferSize, sendBufferSize);
			return WebSocketBuffer.CreateInternalBufferArraySegment(receiveBufferSize, sendBufferSize, false);
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0006C59F File Offset: 0x0006A79F
		public static ArraySegment<byte> CreateServerBuffer(int receiveBufferSize)
		{
			WebSocketHelpers.ValidateBufferSizes(receiveBufferSize, 16);
			return WebSocketBuffer.CreateInternalBufferArraySegment(receiveBufferSize, 16, true);
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0006C5B4 File Offset: 0x0006A7B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static WebSocket CreateClientWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, int sendBufferSize, TimeSpan keepAliveInterval, bool useZeroMaskingKey, ArraySegment<byte> internalBuffer)
		{
			if (!WebSocketProtocolComponent.IsSupported)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			WebSocketHelpers.ValidateInnerStream(innerStream);
			WebSocketHelpers.ValidateOptions(subProtocol, receiveBufferSize, sendBufferSize, keepAliveInterval);
			WebSocketHelpers.ValidateArraySegment<byte>(internalBuffer, "internalBuffer");
			WebSocketBuffer.Validate(internalBuffer.Count, receiveBufferSize, sendBufferSize, false);
			return new InternalClientWebSocket(innerStream, subProtocol, receiveBufferSize, sendBufferSize, keepAliveInterval, useZeroMaskingKey, internalBuffer);
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0006C608 File Offset: 0x0006A808
		internal static WebSocket CreateServerWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer)
		{
			if (!WebSocketProtocolComponent.IsSupported)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			WebSocketHelpers.ValidateInnerStream(innerStream);
			WebSocketHelpers.ValidateOptions(subProtocol, receiveBufferSize, 16, keepAliveInterval);
			WebSocketHelpers.ValidateArraySegment<byte>(internalBuffer, "internalBuffer");
			WebSocketBuffer.Validate(internalBuffer.Count, receiveBufferSize, 16, true);
			return new ServerWebSocket(innerStream, subProtocol, receiveBufferSize, keepAliveInterval, internalBuffer);
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x0006C658 File Offset: 0x0006A858
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void RegisterPrefixes()
		{
			WebRequest.RegisterPrefix(Uri.UriSchemeWs + ":", new WebSocketHttpRequestCreator(false));
			WebRequest.RegisterPrefix(Uri.UriSchemeWss + ":", new WebSocketHttpRequestCreator(true));
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0006C690 File Offset: 0x0006A890
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.")]
		public static bool IsApplicationTargeting45()
		{
			return BinaryCompatibility.TargetsAtLeast_Desktop_V4_5;
		}

		// Token: 0x060014AC RID: 5292
		public abstract void Abort();

		// Token: 0x060014AD RID: 5293
		public abstract Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken);

		// Token: 0x060014AE RID: 5294
		public abstract Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken);

		// Token: 0x060014AF RID: 5295
		public abstract void Dispose();

		// Token: 0x060014B0 RID: 5296
		public abstract Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken);

		// Token: 0x060014B1 RID: 5297
		public abstract Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken);

		// Token: 0x060014B2 RID: 5298 RVA: 0x0006C698 File Offset: 0x0006A898
		protected static void ThrowOnInvalidState(WebSocketState state, params WebSocketState[] validStates)
		{
			string text = string.Empty;
			if (validStates != null && validStates.Length != 0)
			{
				foreach (WebSocketState webSocketState in validStates)
				{
					if (state == webSocketState)
					{
						return;
					}
				}
				text = string.Join<WebSocketState>(", ", validStates);
			}
			throw new WebSocketException(SR.GetString("net_WebSockets_InvalidState", new object[]
			{
				state,
				text
			}));
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x0006C6F9 File Offset: 0x0006A8F9
		protected static bool IsStateTerminal(WebSocketState state)
		{
			return state == WebSocketState.Closed || state == WebSocketState.Aborted;
		}

		// Token: 0x04001639 RID: 5689
		private static TimeSpan? defaultKeepAliveInterval;
	}
}
