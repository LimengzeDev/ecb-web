using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x02000050 RID: 80
	public class help_show_manage : AdminCommonJC
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0001C400 File Offset: 0x0001A600
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				this._appIdEncrypt = base.Request.QueryString["AppId"];
				this._appName = base.Request.QueryString["AppName"];
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		// Token: 0x04000329 RID: 809
		public string _appIdEncrypt;

		// Token: 0x0400032A RID: 810
		public string _appName = string.Empty;

		// Token: 0x0400032B RID: 811
		public string _purl = string.Empty;

		// Token: 0x0400032C RID: 812
		protected HtmlForm form1;
	}
}
