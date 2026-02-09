using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000059 RID: 89
	public class Goods_Repair : AdminCommonJC
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0002C759 File Offset: 0x0002A959
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetDefaultDound();
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0002C76C File Offset: 0x0002A96C
		private void GetDefaultDound()
		{
			string text = base.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "my")
				{
					this.GetMyRepair();
					return;
				}
				if (a == "shenhe")
				{
					this.GetShenHeRepair();
					return;
				}
				if (a == "fix")
				{
					this.GetFixRepair();
					return;
				}
			}
			this.GetMyRepair();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0002C7D8 File Offset: 0x0002A9D8
		private void GetMyRepair()
		{
			this.pMy.Visible = true;
			this.pManager.Visible = false;
			this.lblTitle.Text = "物品报修";
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0002C802 File Offset: 0x0002AA02
		private void GetShenHeRepair()
		{
			this.pMy.Visible = false;
			this.pManager.Visible = true;
			this.lblTitle.Text = "报修管理";
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0002C82C File Offset: 0x0002AA2C
		private void GetFixRepair()
		{
			this.pMy.Visible = false;
			this.pManager.Visible = false;
			this.lblTitle.Text = "维修管理";
		}

		// Token: 0x04000429 RID: 1065
		protected HtmlForm form1;

		// Token: 0x0400042A RID: 1066
		protected Label lblTitle;

		// Token: 0x0400042B RID: 1067
		protected Panel Panel1;

		// Token: 0x0400042C RID: 1068
		protected HtmlSelect dropState;

		// Token: 0x0400042D RID: 1069
		protected HtmlSelect dropType;

		// Token: 0x0400042E RID: 1070
		protected HtmlInputText inputName;

		// Token: 0x0400042F RID: 1071
		protected Literal ltOnline;

		// Token: 0x04000430 RID: 1072
		protected Panel pMy;

		// Token: 0x04000431 RID: 1073
		protected Panel pManager;
	}
}
