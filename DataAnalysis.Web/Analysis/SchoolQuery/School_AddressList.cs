using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x0200000C RID: 12
	public class School_AddressList : AdminCommonJC
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00009084 File Offset: 0x00007284
		protected void Page_Load(object sender, EventArgs e)
		{
			int columnID = 0;
			int.TryParse(base.Request.QueryString["id"], out columnID);
			this.modelArea = this.bllArea.GetModel(columnID);
			if (this.modelArea != null)
			{
				this._schoolId = this.modelArea.ColumnID.ToString();
				this.GetDepts(this.modelArea.ColumnID.ToString());
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00009113 File Offset: 0x00007313
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00009120 File Offset: 0x00007320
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
					if (!string.IsNullOrEmpty(this.hidDepts.Value))
					{
						this.ddlDepts.SelectedValue = this.hidDepts.Value;
					}
				}
			}
		}

		// Token: 0x0400002D RID: 45
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400002E RID: 46
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400002F RID: 47
		public string _schoolId = string.Empty;

		// Token: 0x04000030 RID: 48
		protected HtmlForm form1;

		// Token: 0x04000031 RID: 49
		protected Panel pnlAdminTop;

		// Token: 0x04000032 RID: 50
		protected DropDownList ddlDepts;

		// Token: 0x04000033 RID: 51
		protected HiddenField hidSchoolId;

		// Token: 0x04000034 RID: 52
		protected HiddenField hidChildSchool;

		// Token: 0x04000035 RID: 53
		protected HiddenField hidColumnPath;

		// Token: 0x04000036 RID: 54
		protected HiddenField hidDepts;
	}
}
