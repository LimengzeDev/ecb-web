using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000083 RID: 131
	public class Office_GongWen_GuiDang : AdminCommonJC
	{
		// Token: 0x060002EA RID: 746 RVA: 0x0003A600 File Offset: 0x00038800
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._menuId = base.Request.QueryString["MenuId"];
				this._columnId = base.modelAreaUser.ColumnID.ToString();
			}
		}

		// Token: 0x0400066C RID: 1644
		public string _columnId = string.Empty;

		// Token: 0x0400066D RID: 1645
		public string _menuId = string.Empty;

		// Token: 0x0400066E RID: 1646
		protected HtmlForm form1;

		// Token: 0x0400066F RID: 1647
		protected Panel Panel1;

		// Token: 0x04000670 RID: 1648
		protected HtmlSelect dropState;

		// Token: 0x04000671 RID: 1649
		protected HtmlSelect dropType;

		// Token: 0x04000672 RID: 1650
		protected HtmlInputText inputName;
	}
}
