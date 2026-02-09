using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D5 RID: 469
	public class jc_sso_platform : AdminCommonJC
	{
		// Token: 0x06000D9D RID: 3485 RVA: 0x001262EC File Offset: 0x001244EC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			if (base.RoleLevel.Contains(1.ToString()))
			{
				return;
			}
			throw new Exception("只有省级以上管理员才有此权限!");
		}

		// Token: 0x04001D6A RID: 7530
		public string _purl = string.Empty;

		// Token: 0x04001D6B RID: 7531
		protected HtmlForm form1;
	}
}
