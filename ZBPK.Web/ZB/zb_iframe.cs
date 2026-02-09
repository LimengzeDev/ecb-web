using System;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x0200001E RID: 30
	public class zb_iframe : AdminCommonJC
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00018C88 File Offset: 0x00016E88
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			if (!base.IsPostBack)
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
				if (model != null)
				{
					YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
					if (model2 != null)
					{
						this.Name = string.Concat(new object[]
						{
							model2.EnterSchoolYear,
							"级",
							model2.GradeName,
							"选课分班(开班安排)"
						});
					}
				}
			}
		}

		// Token: 0x040001BB RID: 443
		public Guid select_config_id = Guid.Empty;

		// Token: 0x040001BC RID: 444
		public string Name = "";

		// Token: 0x040001BD RID: 445
		protected HtmlForm form1;
	}
}
