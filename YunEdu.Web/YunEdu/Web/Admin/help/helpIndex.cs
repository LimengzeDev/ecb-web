using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x0200004D RID: 77
	public class helpIndex : AdminCommonJC
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x0001C13C File Offset: 0x0001A33C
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

		// Token: 0x060001BA RID: 442 RVA: 0x0001C198 File Offset: 0x0001A398
		private void InitData()
		{
			string strWhere = string.Format("AppId='{0}' and ModuleType=1 and IsButton=0 and IsShow=1 and ModuleDepth=2 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{1}')>0 ", DESEncrypt.Decrypt(base.Request.QueryString["AppId"]), base.AuthorityStr);
			DataSet list = this.bll_modules.GetList(0, strWhere, "SortId asc");
			this.rpt_list.DataSource = list;
			this.rpt_list.DataBind();
		}

		// Token: 0x0400031A RID: 794
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x0400031B RID: 795
		private YunEdu.Model.aspnet_Modules model_modules = new YunEdu.Model.aspnet_Modules();

		// Token: 0x0400031C RID: 796
		private string _ModuleId = string.Empty;

		// Token: 0x0400031D RID: 797
		protected HtmlForm form1;

		// Token: 0x0400031E RID: 798
		protected Repeater rpt_list;
	}
}
