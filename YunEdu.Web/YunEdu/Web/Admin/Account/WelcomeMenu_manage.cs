using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000027 RID: 39
	public class WelcomeMenu_manage : AdminCommonJC
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x0000C124 File Offset: 0x0000A324
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x0400024F RID: 591
		public string _purl = string.Empty;

		// Token: 0x04000250 RID: 592
		protected HtmlForm form1;
	}
}
