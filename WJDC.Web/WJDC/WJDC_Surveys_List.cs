using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000E RID: 14
	public class WJDC_Surveys_List : AdminCommonJC
	{
		// Token: 0x06000065 RID: 101 RVA: 0x0000A588 File Offset: 0x00008788
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000A5AC File Offset: 0x000087AC
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllSurveys.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("WJDC_Surveys", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "StartDate", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000A628 File Offset: 0x00008828
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'"
			}));
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Title)>0 or charindex('{0}',Memo)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000A6E9 File Offset: 0x000088E9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000A6F3 File Offset: 0x000088F3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000A700 File Offset: 0x00008900
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bllSurveys.Delete(guid);
					new WJDC.BLL.WJDC_ResponseOptions().DeleteBySuerveryId(guid);
					new WJDC.BLL.WJDC_ResponseUsers().DeleteBySuerveryId(guid);
					new WJDC.BLL.WJDC_Options().DeleteBySuerveryId(guid, base.Server.MapPath("~/"));
					new WJDC.BLL.WJDC_Items().DeleteBySuerveryId(guid);
					new WJDC.BLL.WJDC_RangeUnits().DeleteBySuerveryId(guid);
					new WJDC.BLL.WJDC_RangeUsers().DeleteBySuerveryId(guid);
				}
			}
			this.Bind();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000A83C File Offset: 0x00008A3C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			GridViewRow gridViewRow = (GridViewRow)((Control)e.CommandSource).Parent.Parent;
			Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
			this.model_Surveys = this.bllSurveys.GetModel(id);
			if (this.model_Surveys != null)
			{
				if (e.CommandName == "Status")
				{
					LinkButton linkButton = gridViewRow.FindControl("lbStatus") as LinkButton;
					if (linkButton.Text == "暂停")
					{
						linkButton.Text = "恢复";
						this.model_Surveys.Status = "2";
					}
					else if (linkButton.Text == "恢复")
					{
						linkButton.Text = "暂停";
						this.model_Surveys.Status = "3";
					}
					this.bllSurveys.Update(this.model_Surveys);
					this.Bind();
				}
				if (e.CommandName == "ConfirmRelease")
				{
					if (this.model_Surveys.StartDate >= DateTime.Now)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('问卷开始发布时间不能大于当前时间！');CloseBox(1);</script>");
					}
					else
					{
						this.model_Surveys.Status = "3";
						this.bllSurveys.Update(this.model_Surveys);
						this.Bind();
					}
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000A9E8 File Offset: 0x00008BE8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbStatus") as LinkButton;
				LinkButton linkButton2 = e.Row.FindControl("lbConfirmRelease") as LinkButton;
				this.model_Surveys = this.bllSurveys.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.model_Surveys != null)
				{
					if (this.IsAnonymity(this.model_Surveys.Id))
					{
						if (string.IsNullOrEmpty(this.model_Surveys.RoelObjects))
						{
							Panel panel = e.Row.FindControl("pnlRangeUser") as Panel;
							panel.Visible = false;
						}
					}
					if (this.model_Surveys.StartDate >= DateTime.Now)
					{
						this.model_Surveys.Status = "1";
						this.bllSurveys.Update(this.model_Surveys);
					}
					if (this.model_Surveys.EndDate < DateTime.Now)
					{
						this.model_Surveys.Status = "4";
						this.bllSurveys.Update(this.model_Surveys);
					}
					linkButton.Text = "未开始";
					if (this.model_Surveys.Status == "1")
					{
						linkButton.Text = "未开始";
					}
					if (this.model_Surveys.Status == "2")
					{
						linkButton.Text = "恢复";
						e.Row.FindControl("pnlSet").Visible = true;
						linkButton2.Visible = true;
					}
					if (this.model_Surveys.Status == "3")
					{
						linkButton.Text = "暂停";
						e.Row.FindControl("pnlSet").Visible = false;
						linkButton2.Visible = false;
						if (this.IsAnonymity(this.model_Surveys.Id))
						{
							e.Row.FindControl("btnCopy").Visible = true;
						}
					}
					if (this.model_Surveys.Status == "4")
					{
						linkButton.Text = "已结束";
						e.Row.FindControl("pnlSet").Visible = false;
						linkButton2.Visible = false;
					}
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000ACAE File Offset: 0x00008EAE
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000ACB4 File Offset: 0x00008EB4
		private bool IsAnonymity(Guid SuerveryId)
		{
			bool result = false;
			this.model_Surveys = this.bllSurveys.GetModel(SuerveryId);
			if (this.model_Surveys != null && this.model_Surveys.IsAnonymity)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0400009E RID: 158
		private WJDC.Model.WJDC_Surveys model_Surveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x0400009F RID: 159
		private WJDC.BLL.WJDC_Surveys bllSurveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x040000A0 RID: 160
		private WJDC.Model.WJDC_RangeUnits model_Wjdc_RangeUnits = new WJDC.Model.WJDC_RangeUnits();

		// Token: 0x040000A1 RID: 161
		private WJDC.BLL.WJDC_RangeUnits bll_Wjdc_RangeUnits = new WJDC.BLL.WJDC_RangeUnits();

		// Token: 0x040000A2 RID: 162
		protected HtmlForm form1;

		// Token: 0x040000A3 RID: 163
		protected Panel pnlSearch;

		// Token: 0x040000A4 RID: 164
		protected TextBox txtKeywords;

		// Token: 0x040000A5 RID: 165
		protected Button btnSearch;

		// Token: 0x040000A6 RID: 166
		protected HtmlInputButton btnAdd;

		// Token: 0x040000A7 RID: 167
		protected Button btnDel;

		// Token: 0x040000A8 RID: 168
		protected GridView gvInfo;

		// Token: 0x040000A9 RID: 169
		protected Panel pnlButtons;

		// Token: 0x040000AA RID: 170
		protected AspNetPager AspNetPager1;
	}
}
