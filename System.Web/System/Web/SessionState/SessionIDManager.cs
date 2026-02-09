using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Security;
using System.Web.Util;

namespace System.Web.SessionState
{
	// Token: 0x02000128 RID: 296
	public class SessionIDManager : ISessionIDManager
	{
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00031C3E File Offset: 0x0002FE3E
		public static int SessionIDMaxLength
		{
			get
			{
				return 80;
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00031C44 File Offset: 0x0002FE44
		private void OneTimeInit()
		{
			SessionStateSection sessionState = RuntimeConfig.GetAppConfig().SessionState;
			SessionIDManager.s_appPath = HostingEnvironment.ApplicationVirtualPathObject.VirtualPathString;
			SessionIDManager.s_iSessionId = SessionIDManager.s_appPath.Length;
			SessionIDManager.s_config = sessionState;
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x00031C80 File Offset: 0x0002FE80
		private static SessionStateSection Config
		{
			get
			{
				if (SessionIDManager.s_config == null)
				{
					throw new HttpException(SR.GetString("SessionIDManager_uninit"));
				}
				return SessionIDManager.s_config;
			}
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00031CA0 File Offset: 0x0002FEA0
		public void Initialize()
		{
			if (SessionIDManager.s_config == null)
			{
				SessionIDManager.s_lock.AcquireWriterLock();
				try
				{
					if (SessionIDManager.s_config == null)
					{
						this.OneTimeInit();
					}
				}
				finally
				{
					SessionIDManager.s_lock.ReleaseWriterLock();
				}
			}
			this._isInherited = !(base.GetType() == typeof(SessionIDManager));
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00031D08 File Offset: 0x0002FF08
		internal void GetCookielessSessionID(HttpContext context, bool allowRedirect, out bool cookieless)
		{
			HttpRequest request = context.Request;
			cookieless = CookielessHelperClass.UseCookieless(context, allowRedirect, SessionIDManager.Config.Cookieless);
			context.Items["AspCookielessBoolSession"] = cookieless;
			if (cookieless)
			{
				string text = context.CookielessHelper.GetCookieValue('S');
				if (text == null)
				{
					text = string.Empty;
				}
				text = this.Decode(text);
				if (!this.ValidateInternal(text, false))
				{
					return;
				}
				context.Items.Add("AspCookielessSession", text);
			}
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00031D88 File Offset: 0x0002FF88
		private static HttpCookie CreateSessionCookie(string id)
		{
			return new HttpCookie(SessionIDManager.Config.CookieName, id)
			{
				Path = "/",
				SameSite = SessionIDManager.Config.CookieSameSite,
				HttpOnly = true
			};
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00031DCC File Offset: 0x0002FFCC
		internal static bool CheckIdLength(string id, bool throwOnFail)
		{
			bool result = true;
			if (id.Length > 80)
			{
				if (throwOnFail)
				{
					throw new HttpException(SR.GetString("Session_id_too_long", new object[]
					{
						80.ToString(CultureInfo.InvariantCulture),
						id
					}));
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00031E17 File Offset: 0x00030017
		private bool ValidateInternal(string id, bool throwOnIdCheck)
		{
			return SessionIDManager.CheckIdLength(id, throwOnIdCheck) && this.Validate(id);
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00031E2B File Offset: 0x0003002B
		public virtual bool Validate(string id)
		{
			return SessionId.IsLegit(id);
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00031E33 File Offset: 0x00030033
		public virtual string Encode(string id)
		{
			if (this._isInherited)
			{
				return HttpUtility.UrlEncode(id);
			}
			return id;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00031E45 File Offset: 0x00030045
		public virtual string Decode(string id)
		{
			if (this._isInherited)
			{
				return HttpUtility.UrlDecode(id);
			}
			return id.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00031E64 File Offset: 0x00030064
		internal bool UseCookieless(HttpContext context)
		{
			if (SessionIDManager.Config.Cookieless == HttpCookieMode.UseCookies)
			{
				return false;
			}
			object obj = context.Items["AspCookielessBoolSession"];
			return (bool)obj;
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00031E97 File Offset: 0x00030097
		private void CheckInitializeRequestCalled(HttpContext context)
		{
			if (context.Items["AspSessionIDManagerInitializeRequestCalled"] == null)
			{
				throw new HttpException(SR.GetString("SessionIDManager_InitializeRequest_not_called"));
			}
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00031EBC File Offset: 0x000300BC
		public bool InitializeRequest(HttpContext context, bool suppressAutoDetectRedirect, out bool supportSessionIDReissue)
		{
			if (context.Items["AspSessionIDManagerInitializeRequestCalled"] != null)
			{
				supportSessionIDReissue = this.UseCookieless(context);
				return false;
			}
			context.Items["AspSessionIDManagerInitializeRequestCalled"] = true;
			if (SessionIDManager.Config.Cookieless == HttpCookieMode.UseCookies)
			{
				supportSessionIDReissue = false;
				return false;
			}
			bool flag;
			this.GetCookielessSessionID(context, !suppressAutoDetectRedirect, out flag);
			supportSessionIDReissue = flag;
			return context.Response.IsRequestBeingRedirected;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00031F2C File Offset: 0x0003012C
		public string GetSessionID(HttpContext context)
		{
			string text = null;
			this.CheckInitializeRequestCalled(context);
			if (this.UseCookieless(context))
			{
				text = (string)context.Items["AspCookielessSession"];
			}
			else
			{
				HttpCookie httpCookie = context.Request.Cookies[SessionIDManager.Config.CookieName];
				if (httpCookie != null && httpCookie.Value != null)
				{
					text = this.Decode(httpCookie.Value);
					if (text != null && !this.ValidateInternal(text, false))
					{
						text = null;
					}
				}
			}
			return text;
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00031FA6 File Offset: 0x000301A6
		public virtual string CreateSessionID(HttpContext context)
		{
			return SessionId.Create(ref this._randgen);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00031FB4 File Offset: 0x000301B4
		public void SaveSessionID(HttpContext context, string id, out bool redirected, out bool cookieAdded)
		{
			redirected = false;
			cookieAdded = false;
			this.CheckInitializeRequestCalled(context);
			if (context.Response.HeadersWritten)
			{
				throw new HttpException(SR.GetString("Cant_save_session_id_because_response_was_flushed"));
			}
			if (!this.ValidateInternal(id, true))
			{
				throw new HttpException(SR.GetString("Cant_save_session_id_because_id_is_invalid", new object[]
				{
					id
				}));
			}
			string text = this.Encode(id);
			if (!this.UseCookieless(context))
			{
				HttpCookie cookie = SessionIDManager.CreateSessionCookie(text);
				context.Response.Cookies.Add(cookie);
				cookieAdded = true;
				return;
			}
			context.CookielessHelper.SetCookieValue('S', text);
			HttpRequest request = context.Request;
			string text2 = request.Path;
			string queryStringText = request.QueryStringText;
			if (!string.IsNullOrEmpty(queryStringText))
			{
				text2 = text2 + "?" + queryStringText;
			}
			context.Response.Redirect(text2, false);
			context.ApplicationInstance.CompleteRequest();
			redirected = true;
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00032094 File Offset: 0x00030294
		public void RemoveSessionID(HttpContext context)
		{
			context.Response.Cookies.RemoveCookie(SessionIDManager.Config.CookieName);
		}

		// Token: 0x04001402 RID: 5122
		private const int COOKIELESS_SESSION_LENGTH = 26;

		// Token: 0x04001403 RID: 5123
		internal const string COOKIELESS_SESSION_KEY = "AspCookielessSession";

		// Token: 0x04001404 RID: 5124
		internal const string COOKIELESS_BOOL_SESSION_KEY = "AspCookielessBoolSession";

		// Token: 0x04001405 RID: 5125
		internal const string ASP_SESSIONID_MANAGER_INITIALIZEREQUEST_CALLED_KEY = "AspSessionIDManagerInitializeRequestCalled";

		// Token: 0x04001406 RID: 5126
		private static string s_appPath;

		// Token: 0x04001407 RID: 5127
		private static int s_iSessionId;

		// Token: 0x04001408 RID: 5128
		internal const HttpCookieMode COOKIEMODE_DEFAULT = HttpCookieMode.UseCookies;

		// Token: 0x04001409 RID: 5129
		internal const string SESSION_COOKIE_DEFAULT = "ASP.NET_SessionId";

		// Token: 0x0400140A RID: 5130
		internal const int SESSION_ID_LENGTH_LIMIT = 80;

		// Token: 0x0400140B RID: 5131
		private static ReadWriteSpinLock s_lock;

		// Token: 0x0400140C RID: 5132
		private static SessionStateSection s_config;

		// Token: 0x0400140D RID: 5133
		private bool _isInherited;

		// Token: 0x0400140E RID: 5134
		private RandomNumberGenerator _randgen;
	}
}
