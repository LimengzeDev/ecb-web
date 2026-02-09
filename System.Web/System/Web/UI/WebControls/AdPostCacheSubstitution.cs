using System;
using System.Globalization;
using System.IO;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000372 RID: 882
	internal class AdPostCacheSubstitution
	{
		// Token: 0x0600289F RID: 10399 RVA: 0x000031C1 File Offset: 0x000013C1
		private AdPostCacheSubstitution()
		{
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x00083118 File Offset: 0x00081318
		internal AdPostCacheSubstitution(AdRotator adRotator)
		{
			this._adRotatorHelper = new AdRotator();
			this._adRotatorHelper.CopyFrom(adRotator);
			this._adRotatorHelper.IsPostCacheAdHelper = true;
			this._adRotatorHelper.Page = new Page();
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x00083154 File Offset: 0x00081354
		internal void RegisterPostCacheCallBack(HttpContext context, Page page, HtmlTextWriter writer)
		{
			HttpResponseSubstitutionCallback callback = new HttpResponseSubstitutionCallback(this.Render);
			context.Response.WriteSubstitution(callback);
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0008317C File Offset: 0x0008137C
		internal string Render(HttpContext context)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter writer = this._adRotatorHelper.Page.CreateHtmlTextWriter(stringWriter);
			this._adRotatorHelper.RenderControl(writer);
			return stringWriter.ToString();
		}

		// Token: 0x04001E0B RID: 7691
		private AdRotator _adRotatorHelper;
	}
}
