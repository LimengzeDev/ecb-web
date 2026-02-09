using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E3 RID: 483
	public class getColumns : Page
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x0012A7B0 File Offset: 0x001289B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["parentId"] != null)
			{
				this._parentId = base.Request.QueryString["parentId"].ToString();
			}
			new StringBuilder();
			this._strWhere = this._strWhere + " and parentId=" + this._parentId;
			YunEdu.BLL.Cms_Columns cms_Columns = new YunEdu.BLL.Cms_Columns();
			List<YunEdu.Model.Cms_Columns> modelList = cms_Columns.GetModelList(0, this._strWhere, this._fieldOrder);
			string s = JsonConvert.SerializeObject(modelList);
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E21 RID: 7713
		private string _strWhere = " 1=1 ";

		// Token: 0x04001E22 RID: 7714
		private string _parentId = "0";

		// Token: 0x04001E23 RID: 7715
		private string _fieldOrder = "columnOrder asc";

		// Token: 0x04001E24 RID: 7716
		protected HtmlForm form1;
	}
}
