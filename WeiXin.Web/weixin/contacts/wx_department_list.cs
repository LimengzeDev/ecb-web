using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace WeiXin.Web.weixin.contacts
{
	// Token: 0x02000016 RID: 22
	public class wx_department_list : AdminCommonJC
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00006C0E File Offset: 0x00004E0E
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
		}

		// Token: 0x040000AA RID: 170
		public string _purl = string.Empty;

		// Token: 0x040000AB RID: 171
		protected HtmlForm form1;
	}
}
