using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.report
{
	// Token: 0x02000084 RID: 132
	public class report_manage : AdminCommonJC
	{
		// Token: 0x06000321 RID: 801 RVA: 0x0003880A File Offset: 0x00036A0A
		protected void Page_Load(object sender, EventArgs e)
		{
			if (int.Parse(base.RoleLevel.Max<string>()) < 5)
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("您没有此权限!");
		}

		// Token: 0x04000654 RID: 1620
		public string _purl = string.Empty;

		// Token: 0x04000655 RID: 1621
		protected HtmlForm form1;
	}
}
