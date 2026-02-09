using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000057 RID: 87
	public class Goods_GoodsInfo : AdminCommonJC
	{
		// Token: 0x06000222 RID: 546 RVA: 0x0002C082 File Offset: 0x0002A282
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			this._dMenuId = DESEncrypt.Decrypt(this._menuId);
		}

		// Token: 0x04000410 RID: 1040
		protected string _menuId = string.Empty;

		// Token: 0x04000411 RID: 1041
		protected string _dMenuId = string.Empty;

		// Token: 0x04000412 RID: 1042
		protected HtmlForm form1;

		// Token: 0x04000413 RID: 1043
		protected Literal Literal1;

		// Token: 0x04000414 RID: 1044
		protected Panel Panel1;

		// Token: 0x04000415 RID: 1045
		protected HtmlSelect dropType;

		// Token: 0x04000416 RID: 1046
		protected HtmlInputText inputName;

		// Token: 0x04000417 RID: 1047
		protected Literal ltOnline;
	}
}
