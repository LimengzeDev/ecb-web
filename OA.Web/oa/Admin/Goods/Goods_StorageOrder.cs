using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000067 RID: 103
	public class Goods_StorageOrder : AdminCommonJC
	{
		// Token: 0x06000260 RID: 608 RVA: 0x0003078F File Offset: 0x0002E98F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && base.Request.QueryString["type"] == "shenhe")
			{
				this.pMy.Visible = false;
			}
		}

		// Token: 0x04000511 RID: 1297
		protected HtmlForm form1;

		// Token: 0x04000512 RID: 1298
		protected Panel Panel1;

		// Token: 0x04000513 RID: 1299
		protected HtmlSelect dropState;

		// Token: 0x04000514 RID: 1300
		protected HtmlSelect dropType;

		// Token: 0x04000515 RID: 1301
		protected HtmlInputText inputName;

		// Token: 0x04000516 RID: 1302
		protected Panel pMy;
	}
}
