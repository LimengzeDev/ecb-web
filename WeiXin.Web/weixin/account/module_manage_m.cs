using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000006 RID: 6
	public class module_manage_m : AdminCommonJC
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002E94 File Offset: 0x00001094
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x04000049 RID: 73
		public string _purl = string.Empty;

		// Token: 0x0400004A RID: 74
		protected HtmlForm form1;
	}
}
