using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020000A3 RID: 163
	public class feedback_manage : AdminCommonJC
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00043B5C File Offset: 0x00041D5C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x040007D2 RID: 2002
		public string _purl = string.Empty;

		// Token: 0x040007D3 RID: 2003
		protected HtmlForm form1;
	}
}
