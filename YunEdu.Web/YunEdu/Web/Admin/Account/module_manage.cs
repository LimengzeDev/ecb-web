using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000011 RID: 17
	public class module_manage : AdminCommonJC
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00004BB8 File Offset: 0x00002DB8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x040000CA RID: 202
		public string _purl = string.Empty;

		// Token: 0x040000CB RID: 203
		protected HtmlForm form1;
	}
}
