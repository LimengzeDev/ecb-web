using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x0200012B RID: 299
	public class help_manage : AdminCommonJC
	{
		// Token: 0x06000808 RID: 2056 RVA: 0x000B2D4C File Offset: 0x000B0F4C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x04000F3B RID: 3899
		public string _purl = string.Empty;

		// Token: 0x04000F3C RID: 3900
		protected HtmlForm form1;
	}
}
