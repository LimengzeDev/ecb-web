using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000008 RID: 8
	public class role_manage_m : AdminCommonJC
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00003504 File Offset: 0x00001704
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("当前角色没有权限!");
		}

		// Token: 0x04000079 RID: 121
		public string _purl = string.Empty;

		// Token: 0x0400007A RID: 122
		protected HtmlForm form1;
	}
}
