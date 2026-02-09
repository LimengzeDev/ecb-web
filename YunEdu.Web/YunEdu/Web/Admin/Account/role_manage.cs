using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000016 RID: 22
	public class role_manage : AdminCommonJC
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00006BF0 File Offset: 0x00004DF0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("当前角色没有权限!");
		}

		// Token: 0x0400014B RID: 331
		public string _purl = string.Empty;

		// Token: 0x0400014C RID: 332
		protected HtmlForm form1;
	}
}
