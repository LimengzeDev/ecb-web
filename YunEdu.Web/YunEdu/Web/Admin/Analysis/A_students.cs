using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000111 RID: 273
	public class A_students : Page
	{
		// Token: 0x06000745 RID: 1861 RVA: 0x0009DDD0 File Offset: 0x0009BFD0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.hlkSex.NavigateUrl = "A_students_sex.aspx?MenuId=" + base.Request.QueryString["MenuId"];
			this.hlkNumb.NavigateUrl = "A_students_numbers.aspx?MenuId=" + base.Request.QueryString["MenuId"];
		}

		// Token: 0x04000DA2 RID: 3490
		protected HtmlForm form1;

		// Token: 0x04000DA3 RID: 3491
		protected HyperLink hlkNumb;

		// Token: 0x04000DA4 RID: 3492
		protected HyperLink hlkSex;
	}
}
