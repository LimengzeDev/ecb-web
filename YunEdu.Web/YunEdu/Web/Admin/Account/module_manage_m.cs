using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000012 RID: 18
	public class module_manage_m : AdminCommonJC
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00004C14 File Offset: 0x00002E14
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x040000CC RID: 204
		public string _purl = string.Empty;

		// Token: 0x040000CD RID: 205
		protected HtmlForm form1;
	}
}
