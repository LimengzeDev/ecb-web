using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x0200009F RID: 159
	public class AppUpdateRecord_manage : AdminCommonJC
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x00043620 File Offset: 0x00041820
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x040007B9 RID: 1977
		public string _purl = string.Empty;

		// Token: 0x040007BA RID: 1978
		protected HtmlForm form1;
	}
}
