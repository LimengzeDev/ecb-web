using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000054 RID: 84
	public class Goods_Collect : AdminCommonJC
	{
		// Token: 0x06000217 RID: 535 RVA: 0x0002BB71 File Offset: 0x00029D71
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetDefaultDound();
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0002BB84 File Offset: 0x00029D84
		private void GetDefaultDound()
		{
			string text = base.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "my")
				{
					this.GetMyCollect();
					return;
				}
				if (a == "shenhe")
				{
					this.GetShenHeCollect();
					return;
				}
			}
			this.GetMyCollect();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0002BBDC File Offset: 0x00029DDC
		private void GetMyCollect()
		{
			this.pMy.Visible = true;
			this.pManager.Visible = false;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0002BBF6 File Offset: 0x00029DF6
		private void GetShenHeCollect()
		{
			this.pMy.Visible = false;
			this.pManager.Visible = true;
		}

		// Token: 0x040003E8 RID: 1000
		protected HtmlForm form1;

		// Token: 0x040003E9 RID: 1001
		protected Panel Panel1;

		// Token: 0x040003EA RID: 1002
		protected HtmlSelect dropState;

		// Token: 0x040003EB RID: 1003
		protected HtmlSelect dropType;

		// Token: 0x040003EC RID: 1004
		protected HtmlInputText inputName;

		// Token: 0x040003ED RID: 1005
		protected Literal ltOnline;

		// Token: 0x040003EE RID: 1006
		protected Panel pMy;

		// Token: 0x040003EF RID: 1007
		protected Panel pManager;
	}
}
