using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200000C RID: 12
	public class Duty_Months_Config : AdminCommonJC
	{
		// Token: 0x06000042 RID: 66 RVA: 0x0000A630 File Offset: 0x00008830
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack && base.modelAreaUser.ColumnDepth > 3)
				{
					this.InitPage();
					return;
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000A68C File Offset: 0x0000888C
		private void InitPage()
		{
		}

		// Token: 0x04000056 RID: 86
		private JC_TermInfos modelTerm = new JC_TermInfos();

		// Token: 0x04000057 RID: 87
		private nxwrz_dutys bllDutyWeek = new nxwrz_dutys();

		// Token: 0x04000058 RID: 88
		protected HtmlForm form1;

		// Token: 0x04000059 RID: 89
		protected Label lblmsg;
	}
}
