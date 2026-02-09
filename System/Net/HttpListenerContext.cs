using System;
using System.ComponentModel;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x020000F8 RID: 248
	public sealed class HttpListenerContext
	{
		// Token: 0x060008DD RID: 2269 RVA: 0x000326B0 File Offset: 0x000308B0
		internal unsafe HttpListenerContext(HttpListener httpListener, RequestContextBase memoryBlob)
		{
			if (Logging.On)
			{
				Logging.PrintInfo(Logging.HttpListener, this, ".ctor", "httpListener#" + ValidationHelper.HashString(httpListener) + " requestBlob=" + ValidationHelper.HashString((IntPtr)((void*)memoryBlob.RequestBlob)));
			}
			this.m_Listener = httpListener;
			this.m_Request = new HttpListenerRequest(this, memoryBlob);
			this.m_AuthenticationSchemes = httpListener.AuthenticationSchemes;
			this.m_ExtendedProtectionPolicy = httpListener.ExtendedProtectionPolicy;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00032730 File Offset: 0x00030930
		internal void SetIdentity(IPrincipal principal, string mutualAuthentication)
		{
			this.m_MutualAuthentication = mutualAuthentication;
			this.m_User = principal;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00032740 File Offset: 0x00030940
		public HttpListenerRequest Request
		{
			get
			{
				return this.m_Request;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00032748 File Offset: 0x00030948
		public HttpListenerResponse Response
		{
			get
			{
				if (Logging.On)
				{
					Logging.Enter(Logging.HttpListener, this, "Response", "");
				}
				if (this.m_Response == null)
				{
					this.m_Response = new HttpListenerResponse(this);
				}
				if (Logging.On)
				{
					Logging.Exit(Logging.HttpListener, this, "Response", "");
				}
				return this.m_Response;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x000327A7 File Offset: 0x000309A7
		public IPrincipal User
		{
			get
			{
				if (!(this.m_User is WindowsPrincipal))
				{
					return this.m_User;
				}
				new SecurityPermission(SecurityPermissionFlag.ControlPrincipal).Demand();
				return this.m_User;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x000327D2 File Offset: 0x000309D2
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x000327DA File Offset: 0x000309DA
		internal AuthenticationSchemes AuthenticationSchemes
		{
			get
			{
				return this.m_AuthenticationSchemes;
			}
			set
			{
				this.m_AuthenticationSchemes = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x000327E3 File Offset: 0x000309E3
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x000327EB File Offset: 0x000309EB
		internal ExtendedProtectionPolicy ExtendedProtectionPolicy
		{
			get
			{
				return this.m_ExtendedProtectionPolicy;
			}
			set
			{
				this.m_ExtendedProtectionPolicy = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x000327F4 File Offset: 0x000309F4
		internal bool PromoteCookiesToRfc2965
		{
			get
			{
				return this.m_PromoteCookiesToRfc2965;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x000327FC File Offset: 0x000309FC
		internal string MutualAuthentication
		{
			get
			{
				return this.m_MutualAuthentication;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00032804 File Offset: 0x00030A04
		internal HttpListener Listener
		{
			get
			{
				return this.m_Listener;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0003280C File Offset: 0x00030A0C
		internal CriticalHandle RequestQueueHandle
		{
			get
			{
				return this.m_Listener.RequestQueueHandle;
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00032819 File Offset: 0x00030A19
		internal void EnsureBoundHandle()
		{
			this.m_Listener.EnsureBoundHandle();
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00032826 File Offset: 0x00030A26
		internal ulong RequestId
		{
			get
			{
				return this.Request.RequestId;
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00032833 File Offset: 0x00030A33
		public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol)
		{
			return this.AcceptWebSocketAsync(subProtocol, 16384, WebSocket.DefaultKeepAliveInterval);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00032846 File Offset: 0x00030A46
		public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, TimeSpan keepAliveInterval)
		{
			return this.AcceptWebSocketAsync(subProtocol, 16384, keepAliveInterval);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00032858 File Offset: 0x00030A58
		public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval)
		{
			WebSocketHelpers.ValidateOptions(subProtocol, receiveBufferSize, 16, keepAliveInterval);
			ArraySegment<byte> internalBuffer = WebSocketBuffer.CreateInternalBufferArraySegment(receiveBufferSize, 16, true);
			return this.AcceptWebSocketAsync(subProtocol, receiveBufferSize, keepAliveInterval, internalBuffer);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00032883 File Offset: 0x00030A83
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer)
		{
			return WebSocketHelpers.AcceptWebSocketAsync(this, subProtocol, receiveBufferSize, keepAliveInterval, internalBuffer);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00032890 File Offset: 0x00030A90
		internal void Close()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.HttpListener, this, "Close()", "");
			}
			try
			{
				if (this.m_Response != null)
				{
					this.m_Response.Close();
				}
			}
			finally
			{
				try
				{
					this.m_Request.Close();
				}
				finally
				{
					IDisposable disposable = (this.m_User == null) ? null : (this.m_User.Identity as IDisposable);
					if (disposable != null && this.m_User.Identity.AuthenticationType != "NTLM" && !this.m_Listener.UnsafeConnectionNtlmAuthentication)
					{
						disposable.Dispose();
					}
				}
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.HttpListener, this, "Close", "");
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00032968 File Offset: 0x00030B68
		internal void Abort()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.HttpListener, this, "Abort", "");
			}
			this.ForceCancelRequest(this.RequestQueueHandle, this.m_Request.RequestId);
			try
			{
				this.m_Request.Close();
			}
			finally
			{
				IDisposable disposable = (this.m_User == null) ? null : (this.m_User.Identity as IDisposable);
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.HttpListener, this, "Abort", "");
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00032A08 File Offset: 0x00030C08
		internal UnsafeNclNativeMethods.HttpApi.HTTP_VERB GetKnownMethod()
		{
			return UnsafeNclNativeMethods.HttpApi.GetKnownVerb(this.Request.RequestBuffer, this.Request.OriginalBlobAddress);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00032A28 File Offset: 0x00030C28
		internal static void CancelRequest(CriticalHandle requestQueueHandle, ulong requestId)
		{
			uint num = UnsafeNclNativeMethods.HttpApi.HttpCancelHttpRequest(requestQueueHandle, requestId, IntPtr.Zero);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00032A44 File Offset: 0x00030C44
		internal void ForceCancelRequest(CriticalHandle requestQueueHandle, ulong requestId)
		{
			uint num = UnsafeNclNativeMethods.HttpApi.HttpCancelHttpRequest(requestQueueHandle, requestId, IntPtr.Zero);
			if (num == 1229U)
			{
				this.m_Response.CancelLastWrite(requestQueueHandle);
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00032A72 File Offset: 0x00030C72
		internal void SetAuthenticationHeaders()
		{
			this.Listener.SetAuthenticationHeaders(this);
		}

		// Token: 0x04000DFB RID: 3579
		private HttpListener m_Listener;

		// Token: 0x04000DFC RID: 3580
		private HttpListenerRequest m_Request;

		// Token: 0x04000DFD RID: 3581
		private HttpListenerResponse m_Response;

		// Token: 0x04000DFE RID: 3582
		private IPrincipal m_User;

		// Token: 0x04000DFF RID: 3583
		private string m_MutualAuthentication;

		// Token: 0x04000E00 RID: 3584
		private AuthenticationSchemes m_AuthenticationSchemes;

		// Token: 0x04000E01 RID: 3585
		private ExtendedProtectionPolicy m_ExtendedProtectionPolicy;

		// Token: 0x04000E02 RID: 3586
		private bool m_PromoteCookiesToRfc2965;

		// Token: 0x04000E03 RID: 3587
		internal const string NTLM = "NTLM";
	}
}
