using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000017 RID: 23
	public class role_manage_m : AdminCommonJC
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00006C90 File Offset: 0x00004E90
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("当前角色没有权限!");
		}

		// Token: 0x0400014D RID: 333
		public string _purl = string.Empty;

		// Token: 0x0400014E RID: 334
		protected HtmlForm form1;
	}
}
