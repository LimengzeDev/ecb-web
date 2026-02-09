using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000029 RID: 41
	public class My_admin_Finance_Advances : AdminCommonJC
	{
		// Token: 0x060000FB RID: 251 RVA: 0x00019B1A File Offset: 0x00017D1A
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			this._dMenuId = DESEncrypt.Decrypt(this._menuId);
		}

		// Token: 0x04000159 RID: 345
		protected string _menuId = string.Empty;

		// Token: 0x0400015A RID: 346
		protected string _dMenuId = string.Empty;

		// Token: 0x0400015B RID: 347
		protected HtmlForm form1;

		// Token: 0x0400015C RID: 348
		protected Literal Literal1;

		// Token: 0x0400015D RID: 349
		protected Panel Panel1;

		// Token: 0x0400015E RID: 350
		protected HtmlSelect dropState;

		// Token: 0x0400015F RID: 351
		protected Literal ltOnline;
	}
}
