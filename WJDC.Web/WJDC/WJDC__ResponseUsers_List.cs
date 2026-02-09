using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000007 RID: 7
	public class WJDC__ResponseUsers_List : AdminCommonJC
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00004ED4 File Offset: 0x000030D4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindSurveys();
				this.Bind();
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004F04 File Offset: 0x00003104
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("WJDC_ResponseUsers", this.GetWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(" WJDC_ResponseUsers", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "WJDC_ResponseUsers.*", this.GetWhere(), "StartTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004F78 File Offset: 0x00003178
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 and PostTime is not null");
			if (!string.IsNullOrEmpty(this.ddlSurveys.Text.Trim()))
			{
				stringBuilder.AppendLine(" and SuerveryId='" + this.ddlSurveys.SelectedValue + "' ");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendFormat(" and charindex('{0}',StudentName)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.AppendFormat(" and charindex('{0}',TName)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				DataTable dataTable = GetRecordByPageOrder.GetModel("WJDC_ResponseUsers inner join JC_StudentInfos on WJDC_ResponseUsers.UserId=JC_StudentInfos.ID", "WJDC_ResponseUsers.Id", "SuerveryId='" + this.ddlSurveys.SelectedValue + "'" + stringBuilder2.ToString(), null).Tables[0];
				DataTable dataTable2 = GetRecordByPageOrder.GetModel(" WJDC_ResponseUsers  inner join UserInfos on WJDC_ResponseUsers.UserId=UserInfos.UserID", "WJDC_ResponseUsers.Id", "SuerveryId='" + this.ddlSurveys.SelectedValue + "'" + stringBuilder3.ToString(), null).Tables[0];
				StringBuilder stringBuilder4 = new StringBuilder();
				if (dataTable2.Rows.Count > 0 || dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (string.IsNullOrEmpty(stringBuilder4.ToString()))
						{
							stringBuilder4.Append("'" + dataRow["Id"] + "'");
						}
						else
						{
							stringBuilder4.Append(",'" + dataRow["Id"] + "'");
						}
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						if (string.IsNullOrEmpty(stringBuilder4.ToString()))
						{
							stringBuilder4.Append("'" + dataRow["Id"] + "'");
						}
						else
						{
							stringBuilder4.Append(",'" + dataRow["Id"] + "'");
						}
					}
					stringBuilder.AppendLine(" and WJDC_ResponseUsers.Id in (" + stringBuilder4 + ") ");
				}
				else
				{
					stringBuilder.AppendLine(" and WJDC_ResponseUsers.Id = '" + Guid.Empty + "' ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000052B0 File Offset: 0x000034B0
		private void BindSurveys()
		{
			WJDC.BLL.WJDC_Surveys wjdc_Surveys = new WJDC.BLL.WJDC_Surveys();
			DataTable dataTable = wjdc_Surveys.GetList(string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'"
			})).Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.lblMsg.Text = "没有可选的问卷调查";
				this.AspNetPager1.Visible = false;
			}
			else
			{
				this.ddlSurveys.Items.Clear();
				this.ddlSurveys.DataSource = dataTable;
				this.ddlSurveys.DataTextField = "Title";
				this.ddlSurveys.DataValueField = "Id";
				this.ddlSurveys.DataBind();
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000053BB File Offset: 0x000035BB
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000053C5 File Offset: 0x000035C5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000053D0 File Offset: 0x000035D0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.ddlSurveys.SelectedValue))
				{
					DataRowView dataRowView = e.Row.DataItem as DataRowView;
					Label label = e.Row.FindControl("lblUserName") as Label;
					Panel panel = e.Row.FindControl("pnlEdit") as Panel;
					WJDC.Model.WJDC_Surveys model = new WJDC.BLL.WJDC_Surveys().GetModel(new Guid(this.ddlSurveys.SelectedValue));
					if (!model.IsAnonymity && dataRowView["UserId"] != null && dataRowView["UserId"].ToString() != "")
					{
						label.Text = new aspnet_Users().GetCName(new Guid(dataRowView["UserId"].ToString()));
					}
					else
					{
						label.Text = "";
					}
				}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000054E4 File Offset: 0x000036E4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			WJDC.BLL.WJDC_Options wjdc_Options = new WJDC.BLL.WJDC_Options();
			WJDC.BLL.WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					DataTable dataTable = wjdc_ResponseOptions.GetList("ResponseUsersId='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						WJDC.Model.WJDC_Options model = wjdc_Options.GetModel(new Guid(dataRow["OptionId"].ToString()));
						if (model != null)
						{
							model.SelectedNum--;
							wjdc_Options.Update(model);
						}
						wjdc_ResponseOptions.Delete(new Guid(dataRow["Id"].ToString()));
					}
					this.bll_Wjdc_ResponseUsers.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000570C File Offset: 0x0000390C
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x0400002C RID: 44
		private WJDC.BLL.WJDC_ResponseUsers bll_Wjdc_ResponseUsers = new WJDC.BLL.WJDC_ResponseUsers();

		// Token: 0x0400002D RID: 45
		private WJDC.Model.WJDC_ResponseUsers model_Wjdc_ReponseUsers = new WJDC.Model.WJDC_ResponseUsers();

		// Token: 0x0400002E RID: 46
		protected HtmlForm form1;

		// Token: 0x0400002F RID: 47
		protected Panel pnlSearch;

		// Token: 0x04000030 RID: 48
		protected Label lblMsg;

		// Token: 0x04000031 RID: 49
		protected DropDownList ddlSurveys;

		// Token: 0x04000032 RID: 50
		protected TextBox txtKeywords;

		// Token: 0x04000033 RID: 51
		protected Button btnSearch;

		// Token: 0x04000034 RID: 52
		protected Button btnDel;

		// Token: 0x04000035 RID: 53
		protected GridView gvInfo;

		// Token: 0x04000036 RID: 54
		protected Panel pnlButtons;

		// Token: 0x04000037 RID: 55
		protected AspNetPager AspNetPager1;
	}
}
