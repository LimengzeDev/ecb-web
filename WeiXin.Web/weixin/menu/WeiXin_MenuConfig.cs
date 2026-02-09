using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace WeiXin.Web.weixin.menu
{
	// Token: 0x0200001C RID: 28
	public class WeiXin_MenuConfig : AdminCommonJC
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00008319 File Offset: 0x00006519
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
		}

		// Token: 0x040000FC RID: 252
		public string _purl = string.Empty;

		// Token: 0x040000FD RID: 253
		protected HtmlForm form1;
	}
}
