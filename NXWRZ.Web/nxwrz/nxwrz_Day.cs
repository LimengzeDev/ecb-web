using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000011 RID: 17
	public class nxwrz_Day : AdminCommonJC
	{
		// Token: 0x06000067 RID: 103 RVA: 0x0000CA68 File Offset: 0x0000AC68
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid id;
			DateTime dateTime;
			if (Guid.TryParse(base.Request.QueryString["GradeId"], out id) && DateTime.TryParse(base.Request.QueryString["date"], out dateTime))
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(id);
				if (model != null)
				{
					this.lblTitle.Text = dateTime.ToString("M月dd日") + model.GradeName + "总表";
					return;
				}
			}
			else
			{
				this.lblTitle.Text = "参数错误";
			}
		}

		// Token: 0x040000A7 RID: 167
		protected HtmlForm form1;

		// Token: 0x040000A8 RID: 168
		protected Label lblTitle;
	}
}
