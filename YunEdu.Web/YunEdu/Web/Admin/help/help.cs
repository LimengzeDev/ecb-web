using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x02000128 RID: 296
	public class help : AdminCommonJC
	{
		// Token: 0x060007FB RID: 2043 RVA: 0x000B2738 File Offset: 0x000B0938
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ModuleId"] != null)
			{
				this._ModuleId = base.Request.QueryString["ModuleId"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this._ModuleId))
			{
				this.InitData();
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000B2794 File Offset: 0x000B0994
		private void InitData()
		{
			string strWhere = string.Format(" ModuleType=1 and IsButton=0 and IsShow=1 and ModuleDepth=2 and charindex(convert(varchar(50),'|{0}|'),'|'+ModulePath+'|')>0 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{1}')>0 ", this._ModuleId, base.AuthorityStr);
			DataSet list = this.bll_modules.GetList(0, strWhere, "SortId asc");
			this.rpt_list.DataSource = list;
			this.rpt_list.DataBind();
		}

		// Token: 0x04000F1C RID: 3868
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x04000F1D RID: 3869
		private YunEdu.Model.aspnet_Modules model_modules = new YunEdu.Model.aspnet_Modules();

		// Token: 0x04000F1E RID: 3870
		private string _ModuleId = string.Empty;

		// Token: 0x04000F1F RID: 3871
		protected HtmlForm form1;

		// Token: 0x04000F20 RID: 3872
		protected Repeater rpt_list;
	}
}
