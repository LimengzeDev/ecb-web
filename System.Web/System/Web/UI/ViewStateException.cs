using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x0200032A RID: 810
	[Serializable]
	public sealed class ViewStateException : Exception, ISerializable
	{
		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060025C7 RID: 9671 RVA: 0x0007C830 File Offset: 0x0007AA30
		public override string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0007C838 File Offset: 0x0007AA38
		public string RemoteAddress
		{
			get
			{
				return this._remoteAddr;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x0007C840 File Offset: 0x0007AA40
		public string RemotePort
		{
			get
			{
				return this._remotePort;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x0007C848 File Offset: 0x0007AA48
		public string UserAgent
		{
			get
			{
				return this._userAgent;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x0007C850 File Offset: 0x0007AA50
		public string PersistedState
		{
			get
			{
				return this._persistedState;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x0007C858 File Offset: 0x0007AA58
		public string Referer
		{
			get
			{
				return this._referer;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x0007C860 File Offset: 0x0007AA60
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x0007C868 File Offset: 0x0007AA68
		public bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0007C870 File Offset: 0x0007AA70
		private ViewStateException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x0007C881 File Offset: 0x0007AA81
		public ViewStateException()
		{
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x0007C881 File Offset: 0x0007AA81
		private ViewStateException(string message)
		{
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x0007C881 File Offset: 0x0007AA81
		private ViewStateException(string message, Exception e)
		{
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x0007C890 File Offset: 0x0007AA90
		private ViewStateException(Exception innerException, string persistedState) : base(null, innerException)
		{
			this.Initialize(persistedState);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0007C8A8 File Offset: 0x0007AAA8
		private void Initialize(string persistedState)
		{
			this._persistedState = persistedState;
			HttpContext httpContext = HttpContext.Current;
			HttpRequest httpRequest = (httpContext != null) ? httpContext.Request : null;
			HttpResponse httpResponse = (httpContext != null) ? httpContext.Response : null;
			if (httpRequest == null || httpResponse == null || !HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low))
			{
				this._message = this.ShortMessage;
				return;
			}
			this._isConnected = httpResponse.IsClientConnected;
			this._remoteAddr = httpRequest.ServerVariables["REMOTE_ADDR"];
			this._remotePort = httpRequest.ServerVariables["REMOTE_PORT"];
			this._userAgent = httpRequest.ServerVariables["HTTP_USER_AGENT"];
			this._referer = httpRequest.ServerVariables["HTTP_REFERER"];
			this._path = httpRequest.ServerVariables["PATH_INFO"];
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n\tClient IP: {0}\r\n\tPort: {1}\r\n\tReferer: {2}\r\n\tPath: {3}\r\n\tUser-Agent: {4}\r\n\tViewState: {5}", new object[]
			{
				this._remoteAddr,
				this._remotePort,
				this._referer,
				this._path,
				this._userAgent,
				this._persistedState
			});
			this._message = SR.GetString("ViewState_InvalidViewStatePlus", new object[]
			{
				text
			});
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0007C9DB File Offset: 0x0007ABDB
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0007C9E5 File Offset: 0x0007ABE5
		internal string ShortMessage
		{
			get
			{
				return "ViewState_InvalidViewState";
			}
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x0007C9EC File Offset: 0x0007ABEC
		private static string GetCorrectErrorPageMessage(ViewStateException vse, string message)
		{
			if (!vse.IsConnected)
			{
				return SR.GetString("ViewState_ClientDisconnected");
			}
			return SR.GetString(message);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0007CA08 File Offset: 0x0007AC08
		private static void ThrowError(Exception inner, string persistedState, string errorPageMessage, bool macValidationError)
		{
			ViewStateException ex = new ViewStateException(inner, persistedState);
			ex._macValidationError = macValidationError;
			HttpException ex2 = new HttpException(ViewStateException.GetCorrectErrorPageMessage(ex, errorPageMessage), ex);
			ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
			throw ex2;
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0007CA3F File Offset: 0x0007AC3F
		internal static void ThrowMacValidationError(Exception inner, string persistedState)
		{
			ViewStateException.ThrowError(inner, persistedState, "ViewState_AuthenticationFailed", true);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0007CA4E File Offset: 0x0007AC4E
		internal static void ThrowViewStateError(Exception inner, string persistedState)
		{
			ViewStateException.ThrowError(inner, persistedState, "Invalid_ControlState", false);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0007CA60 File Offset: 0x0007AC60
		internal static bool IsMacValidationException(Exception e)
		{
			while (e != null)
			{
				ViewStateException ex = e as ViewStateException;
				if (ex != null && ex._macValidationError)
				{
					return true;
				}
				e = e.InnerException;
			}
			return false;
		}

		// Token: 0x04001D92 RID: 7570
		private const string _format = "\r\n\tClient IP: {0}\r\n\tPort: {1}\r\n\tReferer: {2}\r\n\tPath: {3}\r\n\tUser-Agent: {4}\r\n\tViewState: {5}";

		// Token: 0x04001D93 RID: 7571
		private bool _isConnected = true;

		// Token: 0x04001D94 RID: 7572
		private string _remoteAddr;

		// Token: 0x04001D95 RID: 7573
		private string _remotePort;

		// Token: 0x04001D96 RID: 7574
		private string _userAgent;

		// Token: 0x04001D97 RID: 7575
		private string _persistedState;

		// Token: 0x04001D98 RID: 7576
		private string _referer;

		// Token: 0x04001D99 RID: 7577
		private string _path;

		// Token: 0x04001D9A RID: 7578
		private string _message;

		// Token: 0x04001D9B RID: 7579
		internal bool _macValidationError;
	}
}
