using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace WeiXin.Web.weixin.contacts
{
	// Token: 0x02000015 RID: 21
	public class wx_address_list_manager : AdminCommonJC
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00006B70 File Offset: 0x00004D70
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
				return;
			}
			throw new Exception("当前角色没有权限!");
		}

		// Token: 0x040000A8 RID: 168
		public string _purl = string.Empty;

		// Token: 0x040000A9 RID: 169
		protected HtmlForm form1;
	}
}
