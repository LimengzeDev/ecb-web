using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Web.Configuration;
using System.Web.Security;
using Microsoft.Web.Infrastructure.DynamicModuleHelper;

namespace System.Web.Http.WebHost
{
	// Token: 0x0200001D RID: 29
	internal class SuppressFormsAuthRedirectModule : IHttpModule
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00004EAC File Offset: 0x000030AC
		internal static void AllowAuthenticationRedirect(HttpContextBase httpContextBase)
		{
			bool value = false;
			SuppressFormsAuthRedirectModule.SetDisableAuthenticationRedirectState(httpContextBase.Items, value);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004EC8 File Offset: 0x000030C8
		internal static void DisableAuthenticationRedirect(HttpContextBase httpContextBase)
		{
			bool value = true;
			SuppressFormsAuthRedirectModule.SetDisableAuthenticationRedirectState(httpContextBase.Items, value);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004EE3 File Offset: 0x000030E3
		public void Init(HttpApplication context)
		{
			context.EndRequest += this.OnEndRequest;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004EF8 File Offset: 0x000030F8
		private void OnEndRequest(object source, EventArgs args)
		{
			HttpApplication httpApplication = source as HttpApplication;
			if (httpApplication == null)
			{
				return;
			}
			SuppressFormsAuthRedirectModule.EnsureRestoreUnauthorized(new SuppressFormsAuthRedirectModule.HttpApplicationDisableRedirect(httpApplication));
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004F1C File Offset: 0x0000311C
		internal static void EnsureRestoreUnauthorized(SuppressFormsAuthRedirectModule.IDisableRedirect disableRedirect)
		{
			HttpResponse response = disableRedirect.Response;
			if (response.StatusCode != 302)
			{
				return;
			}
			if (disableRedirect.ContextItems.Contains(SuppressFormsAuthRedirectModule.DisableAuthenticationRedirectKey) && Convert.ToBoolean(disableRedirect.ContextItems[SuppressFormsAuthRedirectModule.DisableAuthenticationRedirectKey], CultureInfo.InvariantCulture))
			{
				response.TrySkipIisCustomErrors = true;
				response.ClearContent();
				response.StatusCode = 401;
				response.RedirectLocation = null;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004F8B File Offset: 0x0000318B
		public void Dispose()
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004F90 File Offset: 0x00003190
		public static void Register()
		{
			if (!FormsAuthentication.IsEnabled)
			{
				return;
			}
			if (!SuppressFormsAuthRedirectModule.GetEnabled(WebConfigurationManager.AppSettings))
			{
				return;
			}
			PropertyInfo property = typeof(HttpResponseBase).GetProperty(SuppressFormsAuthRedirectModule.SuppressFormsAuthenticationRedirectPropertyName, BindingFlags.Instance | BindingFlags.Public);
			if (property != null)
			{
				return;
			}
			DynamicModuleUtility.RegisterModule(typeof(SuppressFormsAuthRedirectModule));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004FE4 File Offset: 0x000031E4
		internal static bool GetEnabled(NameValueCollection appSettings)
		{
			string value = appSettings.Get(SuppressFormsAuthRedirectModule.AppSettingsSuppressFormsAuthenticationRedirectKey);
			bool flag;
			return string.IsNullOrEmpty(value) || !bool.TryParse(value, out flag) || flag;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005015 File Offset: 0x00003215
		private static void SetDisableAuthenticationRedirectState(IDictionary items, bool value)
		{
			items[SuppressFormsAuthRedirectModule.DisableAuthenticationRedirectKey] = value;
		}

		// Token: 0x04000022 RID: 34
		internal static readonly string SuppressFormsAuthenticationRedirectPropertyName = "SuppressFormsAuthenticationRedirect";

		// Token: 0x04000023 RID: 35
		internal static readonly string AppSettingsSuppressFormsAuthenticationRedirectKey = "webapi:EnableSuppressRedirect";

		// Token: 0x04000024 RID: 36
		internal static readonly object DisableAuthenticationRedirectKey = new object();

		// Token: 0x0200001E RID: 30
		internal interface IDisableRedirect
		{
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000C8 RID: 200
			IDictionary ContextItems { get; }

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060000C9 RID: 201
			HttpResponse Response { get; }
		}

		// Token: 0x0200001F RID: 31
		internal class HttpApplicationDisableRedirect : SuppressFormsAuthRedirectModule.IDisableRedirect
		{
			// Token: 0x060000CA RID: 202 RVA: 0x00005050 File Offset: 0x00003250
			public HttpApplicationDisableRedirect(HttpApplication httpApplication)
			{
				this._httpApplication = httpApplication;
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060000CB RID: 203 RVA: 0x0000505F File Offset: 0x0000325F
			public IDictionary ContextItems
			{
				get
				{
					return this._httpApplication.Context.Items;
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000CC RID: 204 RVA: 0x00005071 File Offset: 0x00003271
			public HttpResponse Response
			{
				get
				{
					return this._httpApplication.Response;
				}
			}

			// Token: 0x04000025 RID: 37
			private HttpApplication _httpApplication;
		}
	}
}
