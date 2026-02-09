using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014B RID: 331
	public class JC_Examineverify_infos : Page
	{
		// Token: 0x06000933 RID: 2355 RVA: 0x000C68CB File Offset: 0x000C4ACB
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x04001171 RID: 4465
		protected HtmlForm form1;

		// Token: 0x04001172 RID: 4466
		protected RadioButtonList rdlIsPass;

		// Token: 0x04001173 RID: 4467
		protected DropDownList ddlReason;

		// Token: 0x04001174 RID: 4468
		protected TextBox txtPassComments;

		// Token: 0x04001175 RID: 4469
		protected HiddenField hType;

		// Token: 0x04001176 RID: 4470
		protected HiddenField hWhere;
	}
}
