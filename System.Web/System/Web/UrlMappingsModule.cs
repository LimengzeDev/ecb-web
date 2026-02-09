using System;
using System.Web.Configuration;

namespace System.Web
{
	// Token: 0x02000107 RID: 263
	internal sealed class UrlMappingsModule : IHttpModule
	{
		// Token: 0x0600104E RID: 4174 RVA: 0x000031C1 File Offset: 0x000013C1
		internal UrlMappingsModule()
		{
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0002D7EC File Offset: 0x0002B9EC
		public void Init(HttpApplication application)
		{
			UrlMappingsSection urlMappings = RuntimeConfig.GetConfig().UrlMappings;
			bool flag = urlMappings.IsEnabled && urlMappings.UrlMappings.Count > 0;
			if (flag)
			{
				application.BeginRequest += this.OnEnter;
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00003A85 File Offset: 0x00001C85
		public void Dispose()
		{
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0002D838 File Offset: 0x0002BA38
		internal void OnEnter(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			UrlMappingsModule.UrlMappingRewritePath(httpApplication.Context);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0002D858 File Offset: 0x0002BA58
		internal static void UrlMappingRewritePath(HttpContext context)
		{
			HttpRequest request = context.Request;
			UrlMappingsSection urlMappings = RuntimeConfig.GetAppConfig().UrlMappings;
			string path = request.Path;
			string text = null;
			string queryStringText = request.QueryStringText;
			if (!string.IsNullOrEmpty(queryStringText))
			{
				text = urlMappings.HttpResolveMapping(path + "?" + queryStringText);
			}
			if (text == null)
			{
				text = urlMappings.HttpResolveMapping(path);
			}
			if (!string.IsNullOrEmpty(text))
			{
				context.RewritePath(text, false);
			}
		}
	}
}
