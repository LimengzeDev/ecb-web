using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000B RID: 11
	public class WJDC_Show : AdminCommonJC
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00008ADC File Offset: 0x00006CDC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00008B08 File Offset: 0x00006D08
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bll_Surveys.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("WJDC_Surveys", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CreateDate", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00008B7C File Offset: 0x00006D7C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" Status IS NOT NULL ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"AND(ID IN(SELECT SuerveryId FROM WJDC_RangeUnits WHERE RangeColumnId=",
				base.modelAreaUser.ColumnID,
				")OR ID IN(SELECT SuerveryId FROM WJDC_RangeUsers WHERE UserId='",
				base.UserId,
				"'))"
			}));
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00008C23 File Offset: 0x00006E23
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00008C30 File Offset: 0x00006E30
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.AspNetPager1.Visible = false;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00008C6D File Offset: 0x00006E6D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00008C78 File Offset: 0x00006E78
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			WJDC.Model.WJDC_Surveys wjdc_Surveys = new WJDC.Model.WJDC_Surveys();
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblStatus") as Label;
				Label label2 = e.Row.FindControl("lblEdit") as Label;
				Label label3 = e.Row.FindControl("lblPostTime") as Label;
				wjdc_Surveys = this.bll_Surveys.GetModel(new Guid(dataRowView["ID"].ToString()));
				label3.Text = "暂无填写时间";
				if (wjdc_Surveys != null)
				{
					if (wjdc_Surveys.Status == "1")
					{
						label.Text = "问卷尚未开始";
						label.ForeColor = Color.Gray;
						e.Row.FindControl("pnlSet").Visible = false;
					}
					if (wjdc_Surveys.Status == "2")
					{
						label.Text = "问卷已暂停";
						label.ForeColor = Color.Blue;
						e.Row.FindControl("pnlSet").Visible = false;
					}
					if (wjdc_Surveys.Status == "3")
					{
						label.Text = "问卷正在进行";
						label.ForeColor = Color.Green;
						e.Row.FindControl("pnlSet").Visible = true;
					}
					if (wjdc_Surveys.Status == "4")
					{
						label.Text = "问卷已结束";
						label.ForeColor = Color.Red;
						e.Row.FindControl("pnlSet").Visible = false;
					}
					if (new WJDC.BLL.WJDC_ResponseUsers().GetRecordCount(string.Concat(new object[]
					{
						"SuerveryId='",
						wjdc_Surveys.Id,
						"'and UserId='",
						base.UserId,
						"'and PostTime is not null"
					})) >= wjdc_Surveys.AnswerNum)
					{
						label2.Text = "你已提交问卷";
						e.Row.FindControl("pnlSet").Visible = false;
						label3.Text = this.PostTime(new Guid(dataRowView["ID"].ToString()));
					}
				}
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00008F04 File Offset: 0x00007104
		public string PostTime(Guid ID)
		{
			string result = string.Empty;
			DataTable dataTable = GetRecordByPageOrder.GetModel(" WJDC_ResponseUsers", "*", string.Concat(new object[]
			{
				" SuerveryId = '",
				ID,
				"' and UserId='",
				base.UserId,
				"'"
			}), null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				if (!string.IsNullOrEmpty(dataTable.Rows[0]["PostTime"].ToString()))
				{
					result = string.Format("{0:F}", dataTable.Rows[0]["StartTime"]) + " - " + string.Format("{0:F}", dataTable.Rows[0]["PostTime"]);
				}
			}
			return result;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00008FFC File Offset: 0x000071FC
		public bool Exists(Guid SuerveryId, Guid UserId)
		{
			bool result = false;
			if (this.bll_Wjdc_RangeUsers.Exists(SuerveryId, UserId))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000902C File Offset: 0x0000722C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "answer")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent.Parent;
				Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				WJDC.Model.WJDC_Surveys model = new WJDC.BLL.WJDC_Surveys().GetModel(guid);
				if (model != null)
				{
					if (new WJDC.BLL.WJDC_ResponseUsers().GetRecordCount(string.Concat(new object[]
					{
						"SuerveryId='",
						model.Id,
						"'and UserId='",
						base.UserId,
						"'and PostTime is not null"
					})) >= model.AnswerNum)
					{
						this.Bind();
						MessageBox.Show(this, "你已答过问卷！");
					}
					else
					{
						MessageBox.ResponseScript(this, string.Concat(new object[]
						{
							"top.topManager.openPage({id: 'eduRecord_Shows',href: '/WJDC/WJDC_Items_show.aspx?t=",
							DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
							"&CtlId=btnCheck&SuerveryId=",
							e.CommandArgument,
							"&Status=answer',title: '问卷填写'});"
						}));
					}
				}
			}
			if (e.CommandName == "Show")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				WJDC.Model.WJDC_Surveys model = new WJDC.BLL.WJDC_Surveys().GetModel(guid);
				if (model.ViewType == 1)
				{
					if (this.Exists(guid, new Guid(base.UserId)))
					{
						MessageBox.Show(this, "你已答卷，不允许查看");
					}
					else
					{
						MessageBox.ResponseScript(this, string.Concat(new object[]
						{
							"top.topManager.openPage({ id: 'eduRecord_Shows',href: '/WJDC/WJDC_Show_Results.aspx?t=",
							DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
							"&CtlId=btnToView&SuerveryId=",
							e.CommandArgument,
							"&Status=Show&UserId=",
							base.UserId,
							"',title: '查看详情'});"
						}));
					}
				}
				else if (model.ViewType == 2)
				{
					if (this.Exists(guid, new Guid(base.UserId)))
					{
						MessageBox.ResponseScript(this, string.Concat(new object[]
						{
							"top.topManager.openPage({ id: 'eduRecord_Shows',href: '/WJDC/WJDC_Show_Results.aspx?t=",
							DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
							"&CtlId=btnToView&MenuId=",
							base.Request.QueryString["MenuId"],
							"&SuerveryId=",
							e.CommandArgument,
							"&Status=Show&UserId=",
							base.UserId,
							"',title: '查看详情'});"
						}));
					}
					else
					{
						MessageBox.Show(this, "你还未答卷，不允许查看！");
					}
				}
				else if (model.ViewType == 3)
				{
					MessageBox.Show(this, "该问卷不允许查看");
				}
			}
		}

		// Token: 0x04000074 RID: 116
		private WJDC.BLL.WJDC_RangeUsers bll_Wjdc_RangeUsers = new WJDC.BLL.WJDC_RangeUsers();

		// Token: 0x04000075 RID: 117
		private WJDC.BLL.WJDC_RangeUnits bll_Wjdc_RangeUnits = new WJDC.BLL.WJDC_RangeUnits();

		// Token: 0x04000076 RID: 118
		private WJDC.BLL.WJDC_Surveys bll_Surveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x04000077 RID: 119
		protected HtmlForm form1;

		// Token: 0x04000078 RID: 120
		protected Panel pnlSearch;

		// Token: 0x04000079 RID: 121
		protected TextBox txtKeywords;

		// Token: 0x0400007A RID: 122
		protected Button btnSearch;

		// Token: 0x0400007B RID: 123
		protected GridView gvInfo;

		// Token: 0x0400007C RID: 124
		protected Panel pnlButtons;

		// Token: 0x0400007D RID: 125
		protected AspNetPager AspNetPager1;
	}
}
