using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.WebSockets
{
	// Token: 0x02000236 RID: 566
	[Serializable]
	public sealed class WebSocketException : Win32Exception
	{
		// Token: 0x06001527 RID: 5415 RVA: 0x0006E5BD File Offset: 0x0006C7BD
		public WebSocketException() : this(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0006E5CA File Offset: 0x0006C7CA
		public WebSocketException(WebSocketError error) : this(error, WebSocketException.GetErrorMessage(error))
		{
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0006E5D9 File Offset: 0x0006C7D9
		public WebSocketException(WebSocketError error, string message) : base(message)
		{
			this.m_WebSocketErrorCode = error;
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0006E5E9 File Offset: 0x0006C7E9
		public WebSocketException(WebSocketError error, Exception innerException) : this(error, WebSocketException.GetErrorMessage(error), innerException)
		{
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0006E5F9 File Offset: 0x0006C7F9
		public WebSocketException(WebSocketError error, string message, Exception innerException) : base(message, innerException)
		{
			this.m_WebSocketErrorCode = error;
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0006E60A File Offset: 0x0006C80A
		public WebSocketException(int nativeError) : base(nativeError)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0006E62C File Offset: 0x0006C82C
		public WebSocketException(int nativeError, string message) : base(nativeError, message)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0006E64F File Offset: 0x0006C84F
		public WebSocketException(int nativeError, Exception innerException) : base(SR.GetString("net_WebSockets_Generic"), innerException)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0006E67B File Offset: 0x0006C87B
		public WebSocketException(WebSocketError error, int nativeError) : this(error, nativeError, WebSocketException.GetErrorMessage(error))
		{
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0006E68B File Offset: 0x0006C88B
		public WebSocketException(WebSocketError error, int nativeError, string message) : base(message)
		{
			this.m_WebSocketErrorCode = error;
			this.SetErrorCodeOnError(nativeError);
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0006E6A2 File Offset: 0x0006C8A2
		public WebSocketException(WebSocketError error, int nativeError, Exception innerException) : this(error, nativeError, WebSocketException.GetErrorMessage(error), innerException)
		{
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0006E6B3 File Offset: 0x0006C8B3
		public WebSocketException(WebSocketError error, int nativeError, string message, Exception innerException) : base(message, innerException)
		{
			this.m_WebSocketErrorCode = error;
			this.SetErrorCodeOnError(nativeError);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0006E6CC File Offset: 0x0006C8CC
		public WebSocketException(string message) : base(message)
		{
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0006E6D5 File Offset: 0x0006C8D5
		public WebSocketException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0006E6DF File Offset: 0x0006C8DF
		private WebSocketException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x0006E6E9 File Offset: 0x0006C8E9
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0006E6F1 File Offset: 0x0006C8F1
		public WebSocketError WebSocketErrorCode
		{
			get
			{
				return this.m_WebSocketErrorCode;
			}
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0006E6FC File Offset: 0x0006C8FC
		private static string GetErrorMessage(WebSocketError error)
		{
			switch (error)
			{
			case WebSocketError.InvalidMessageType:
				return SR.GetString("net_WebSockets_InvalidMessageType_Generic", new object[]
				{
					typeof(WebSocket).Name + "CloseAsync",
					typeof(WebSocket).Name + "CloseOutputAsync"
				});
			case WebSocketError.Faulted:
				return SR.GetString("net_Websockets_WebSocketBaseFaulted");
			case WebSocketError.NotAWebSocket:
				return SR.GetString("net_WebSockets_NotAWebSocket_Generic");
			case WebSocketError.UnsupportedVersion:
				return SR.GetString("net_WebSockets_UnsupportedWebSocketVersion_Generic");
			case WebSocketError.UnsupportedProtocol:
				return SR.GetString("net_WebSockets_UnsupportedProtocol_Generic");
			case WebSocketError.HeaderError:
				return SR.GetString("net_WebSockets_HeaderError_Generic");
			case WebSocketError.ConnectionClosedPrematurely:
				return SR.GetString("net_WebSockets_ConnectionClosedPrematurely_Generic");
			case WebSocketError.InvalidState:
				return SR.GetString("net_WebSockets_InvalidState_Generic");
			}
			return SR.GetString("net_WebSockets_Generic");
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0006E7DA File Offset: 0x0006C9DA
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("WebSocketErrorCode", this.m_WebSocketErrorCode);
			base.GetObjectData(info, context);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0006E808 File Offset: 0x0006CA08
		private void SetErrorCodeOnError(int nativeError)
		{
			if (!WebSocketProtocolComponent.Succeeded(nativeError))
			{
				base.HResult = nativeError;
			}
		}

		// Token: 0x0400168E RID: 5774
		private WebSocketError m_WebSocketErrorCode;
	}
}
