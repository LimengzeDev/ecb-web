using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Model;
using YunEdu.Authority;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000C RID: 12
	public class WJDC_Show_Results : AdminCommonJC
	{
		// Token: 0x06000059 RID: 89 RVA: 0x000093F8 File Offset: 0x000075F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["SuerveryId"]))
			{
				Guid.TryParse(base.Request.QueryString["SuerveryId"], out this.SuerveryId);
			}
			if (!base.IsPostBack)
			{
				this.modelSurveys = this.bllSurveys.GetModel(this.SuerveryId);
				this.pnlItems.Visible = true;
				this.BindItem();
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000947C File Offset: 0x0000767C
		private void BindItem()
		{
			base.CheckIsHistory(false);
			this.lblTitle.Text = this.modelSurveys.Title;
			this.dtOptions = new WJDC.BLL.WJDC_Options().GetList("SuerveryId='" + this.modelSurveys.Id + "' order by SortId").Tables[0];
			this.dtResponseOptions = new WJDC.BLL.WJDC_ResponseOptions().GetList("SuerveryId='" + this.modelSurveys.Id + "'").Tables[0];
			this.rptList.DataSource = new WJDC.BLL.WJDC_Items().GetList("SuerveryId='" + this.modelSurveys.Id + "'order by SortId").Tables[0];
			this.rptList.DataBind();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00009569 File Offset: 0x00007769
		protected void ddlSurveys_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindItem();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00009574 File Offset: 0x00007774
		protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				Literal literal = e.Item.FindControl("liTable") as Literal;
				Literal literal2 = e.Item.FindControl("liCharts") as Literal;
				StringBuilder stringBuilder = new StringBuilder();
				if ((int)dataRowView["ItemType"] == 1)
				{
					stringBuilder.Append("<div align=\"left\">【<a id=\"aDaxx\" href=\"javascript:void(0);\" onclick=\"checkda('" + dataRowView["id"] + "')\" class=\"link-U00a6e6\">查看本题答案详细信息</a>】</div>");
				}
				else
				{
					stringBuilder.Append("<div>");
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder.Append(string.Concat(new object[]
					{
						"<table class=\"itemTable\" border=\"1\" id=\"",
						e.Item.ItemIndex,
						"_",
						e.Item.ItemIndex,
						"_table\""
					}));
					stringBuilder.Append("<tr><th>选项</th><th>小计</th><th>比例</th></tr>");
					this.dtOptions.DefaultView.RowFilter = "ItemId='" + dataRowView["id"] + "'";
					int responseUsersCount = this.bllResponseOptions.GetResponseUsersCount((Guid)dataRowView["id"], "");
					int num = 0;
					foreach (object obj in this.dtOptions.DefaultView.ToTable().Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num++;
						double num2 = double.Parse(dataRow["selectedNum"].ToString()) / double.Parse(responseUsersCount.ToString()) * 100.0;
						if (double.IsNaN(num2))
						{
							num2 = 0.0;
						}
						else
						{
							num2 = Math.Round(num2, 2);
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<tr align=\"center\"><td align=\"left\">",
							(!string.IsNullOrEmpty(dataRow["OptionTitle"].ToString())) ? dataRow["OptionTitle"].ToString() : ("选项" + num),
							"</td><td>",
							dataRow["selectedNum"],
							"</td><td>",
							num2,
							"%</td></tr>"
						}));
					}
					stringBuilder.Append("<tr><th align=\"left\">本题有效填写人次</th><th>" + responseUsersCount + "</th><th></th></tr>");
					stringBuilder.Append("</table>");
					stringBuilder.Append("</div>");
				}
				literal.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000098B4 File Offset: 0x00007AB4
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x0400007E RID: 126
		private WJDC.Model.WJDC_Surveys modelSurveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x0400007F RID: 127
		private WJDC.BLL.WJDC_Surveys bllSurveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x04000080 RID: 128
		private WJDC.BLL.WJDC_ResponseOptions bllResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();

		// Token: 0x04000081 RID: 129
		private Guid SuerveryId = Guid.Empty;

		// Token: 0x04000082 RID: 130
		private DataTable dtOptions = new DataTable();

		// Token: 0x04000083 RID: 131
		private DataTable dtResponseOptions = new DataTable();

		// Token: 0x04000084 RID: 132
		protected HtmlForm form1;

		// Token: 0x04000085 RID: 133
		protected Panel pnlItems;

		// Token: 0x04000086 RID: 134
		protected Label lblTitle;

		// Token: 0x04000087 RID: 135
		protected Repeater rptList;
	}
}
