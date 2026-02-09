using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020001C0 RID: 448
	public class KQ_Configs_list : AdminCommonJC
	{
		// Token: 0x06000D03 RID: 3331 RVA: 0x0011B28B File Offset: 0x0011948B
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
				this.GetDepts();
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0011B2A1 File Offset: 0x001194A1
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0011B2AC File Offset: 0x001194AC
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("kq_configs a inner join  Site_Dictionary b on a.TimeSection=b.DictValue and b.DictTypeId=70 inner join BM_Areas c on a.ColumnId=c.ColumnId", where, null);
			DataSet list = GetRecordByPageOrder.GetList("kq_configs a inner join  Site_Dictionary b on a.TimeSection=b.DictValue and b.DictTypeId=70 inner join BM_Areas c on a.ColumnId=c.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,'' as WeekName,b.DictText as TimeSectionName,c.AreaName", where, "timeSection,WeekId asc", null);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["WeekName"] = this.GetWeekName(dataRow["WeekId"].ToString());
				}
			}
			this.gvKQ_Configs.DataSource = list;
			this.gvKQ_Configs.DataBind();
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0011B3BC File Offset: 0x001195BC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("a.DeptId=" + this.ddlDepts.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("a.ConfigName like '" + DataSecurity.FilteSQLStr(this.txtName.Text.Trim()) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0011B494 File Offset: 0x00119694
		private void GetDepts()
		{
			string text = base.modelAreaUser.ColumnID.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
				DataSet list = jc_Department.GetList(0, "ColumnId=" + text, "OrderId");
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

		// Token: 0x06000D08 RID: 3336 RVA: 0x0011B60C File Offset: 0x0011980C
		private string GetWeekName(string weekId)
		{
			string result = string.Empty;
			switch (weekId)
			{
			case "1":
				result = "星期一";
				break;
			case "2":
				result = "星期二";
				break;
			case "3":
				result = "星期三";
				break;
			case "4":
				result = "星期四";
				break;
			case "5":
				result = "星期五";
				break;
			case "6":
				result = "星期六";
				break;
			case "7":
				result = "星期日";
				break;
			}
			return result;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0011B700 File Offset: 0x00119900
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.KQ_Configs kq_Configs = new YunEdu.BLL.KQ_Configs();
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvKQ_Configs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!kq_Configs.Delete(new Guid(this.gvKQ_Configs.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的项目！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0011B7F0 File Offset: 0x001199F0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0011B7F8 File Offset: 0x001199F8
		protected void gvKQ_Configs_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbEdit") as LinkButton;
				if (dataRowView != null && dataRowView["CreateUserId"] != null && !string.IsNullOrEmpty(dataRowView["CreateUserId"].ToString()))
				{
					if (dataRowView["CreateUserId"].ToString() != base.UserId)
					{
						linkButton.Enabled = false;
						linkButton.Attributes["onclick"] = "alert('不能修改其他人创建的记录！');";
						return;
					}
					linkButton.Attributes["onclick"] = "showEdit(this,\"" + dataRowView["ConfigID"] + "\")";
				}
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0011B8CB File Offset: 0x00119ACB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04001C1B RID: 7195
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001C1C RID: 7196
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001C1D RID: 7197
		protected HtmlForm form1;

		// Token: 0x04001C1E RID: 7198
		protected Panel PnlAdminTop;

		// Token: 0x04001C1F RID: 7199
		protected DropDownList ddlDepts;

		// Token: 0x04001C20 RID: 7200
		protected TextBox txtName;

		// Token: 0x04001C21 RID: 7201
		protected Button btnSearch;

		// Token: 0x04001C22 RID: 7202
		protected GridView gvKQ_Configs;

		// Token: 0x04001C23 RID: 7203
		protected Panel pnlPage;

		// Token: 0x04001C24 RID: 7204
		protected AspNetPager AspNetPager1;

		// Token: 0x04001C25 RID: 7205
		protected Panel pnlButtons;

		// Token: 0x04001C26 RID: 7206
		protected Button btnDel;

		// Token: 0x04001C27 RID: 7207
		protected Button btnAdd;

		// Token: 0x04001C28 RID: 7208
		protected HiddenField hidSchoolId;

		// Token: 0x04001C29 RID: 7209
		protected HiddenField hidChildSchool;

		// Token: 0x04001C2A RID: 7210
		protected HiddenField hidDepts;
	}
}
