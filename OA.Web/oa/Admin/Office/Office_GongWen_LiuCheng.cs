using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000084 RID: 132
	public class Office_GongWen_LiuCheng : AdminCommonJC
	{
		// Token: 0x060002EC RID: 748 RVA: 0x0003A667 File Offset: 0x00038867
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._menuId = base.Request.QueryString["MenuId"];
			}
		}

		// Token: 0x04000673 RID: 1651
		public string _menuId = string.Empty;

		// Token: 0x04000674 RID: 1652
		protected HtmlForm form1;

		// Token: 0x04000675 RID: 1653
		protected Literal Literal1;

		// Token: 0x04000676 RID: 1654
		protected Panel Panel1;

		// Token: 0x04000677 RID: 1655
		protected HtmlSelect dropType;

		// Token: 0x04000678 RID: 1656
		protected HtmlInputText inputName;
	}
}
