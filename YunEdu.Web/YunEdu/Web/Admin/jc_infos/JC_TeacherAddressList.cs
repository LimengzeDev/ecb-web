using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000196 RID: 406
	public class JC_TeacherAddressList : AdminCommonJC
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x000FE4A4 File Offset: 0x000FC6A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
			this.GetDepts(base.modelAreaUser.ColumnID.ToString());
			this._areaName = base.modelAreaUser.AreaName;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x000FE4FC File Offset: 0x000FC6FC
		private void GetDepts(string columnId)
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlDepts, null, "", "DeptName", "ID", "请选择", "");
			if (!string.IsNullOrEmpty(columnId))
			{
				YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
				DataSet list = jc_Department.GetList(0, "ColumnId=" + columnId, "OrderId");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						for (int i = 1; i < int.Parse(dataRow["DeptDepth"].ToString()); i++)
						{
							dataRow["DeptName"] = "---" + dataRow["DeptName"].ToString();
						}
					}
					GetRecordByPageOrder.BindDropDownList(this.ddlDepts, list.Tables[0], "", "DeptName", "ID", "请选择", "");
				}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x000FE658 File Offset: 0x000FC858
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001893 RID: 6291
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001894 RID: 6292
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001895 RID: 6293
		public string _areaName = string.Empty;

		// Token: 0x04001896 RID: 6294
		protected HtmlForm form1;

		// Token: 0x04001897 RID: 6295
		protected Panel pnlAdminTop;

		// Token: 0x04001898 RID: 6296
		protected Panel pnlSchool;

		// Token: 0x04001899 RID: 6297
		protected Area_Basic Area_Basic;

		// Token: 0x0400189A RID: 6298
		protected TextBox txtAreaName;

		// Token: 0x0400189B RID: 6299
		protected DropDownList ddlDepts;

		// Token: 0x0400189C RID: 6300
		protected TextBox txtName;
	}
}
