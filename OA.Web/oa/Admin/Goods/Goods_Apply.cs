using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x0200004F RID: 79
	public class Goods_Apply : AdminCommonJC
	{
		// Token: 0x06000207 RID: 519 RVA: 0x0002B5A1 File Offset: 0x000297A1
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetDefaultDound();
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0002B5B4 File Offset: 0x000297B4
		private void GetDefaultDound()
		{
			string text = base.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "my")
				{
					this.GetMyApply();
					return;
				}
				if (a == "shenhe")
				{
					this.GetShenHeApply();
					return;
				}
			}
			this.GetMyApply();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0002B60C File Offset: 0x0002980C
		private void GetMyApply()
		{
			this.pMy.Visible = true;
			this.pManager.Visible = false;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0002B626 File Offset: 0x00029826
		private void GetShenHeApply()
		{
			this.pMy.Visible = false;
			this.pManager.Visible = true;
		}

		// Token: 0x040003BA RID: 954
		protected HtmlForm form1;

		// Token: 0x040003BB RID: 955
		protected Literal Literal1;

		// Token: 0x040003BC RID: 956
		protected Panel Panel1;

		// Token: 0x040003BD RID: 957
		protected HtmlSelect dropState;

		// Token: 0x040003BE RID: 958
		protected HtmlSelect dropType;

		// Token: 0x040003BF RID: 959
		protected HtmlInputText inputName;

		// Token: 0x040003C0 RID: 960
		protected Literal ltOnline;

		// Token: 0x040003C1 RID: 961
		protected Panel pMy;

		// Token: 0x040003C2 RID: 962
		protected Panel pManager;
	}
}
