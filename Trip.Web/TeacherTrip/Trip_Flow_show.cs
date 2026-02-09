using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000C RID: 12
	public class Trip_Flow_show : Page
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00007358 File Offset: 0x00005558
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["flowId"], out this.FlowId);
			this.FlowlistId = base.Request.QueryString["flowcode"];
			Trip.Model.Trip_Flow model = this.bllFlow.GetModel(this.FlowId);
			if (model != null)
			{
				this.lblName.Text = model.Name;
				if (this.FlowlistId == "0")
				{
					this.trFlowGorup.Visible = (this.trRange.Visible = true);
					this.chklistRange.DataSource = new YunEdu.BLL.JC_Department().GetList(0, "ColumnId=" + model.ColumnId + " AND ParentId=0", "ISNULL(OrderId,9999),OrderId");
					this.chklistRange.DataTextField = "DeptName";
					this.chklistRange.DataValueField = "ID";
					this.chklistRange.DataBind();
					foreach (object obj in new Trip.BLL.Trip_check_range().GetList("FlowGroupId='" + this.FlowId + "'").Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ListItem listItem = this.chklistRange.Items.FindByValue(dataRow["DeptId"].ToString());
						if (listItem != null)
						{
							listItem.Selected = true;
						}
					}
				}
				else if (this.FlowlistId != "")
				{
					this.trFlow.Visible = (this.trApproved.Visible = true);
					Guid empty = Guid.Empty;
					Guid.TryParse(this.FlowlistId, out empty);
					Trip.Model.Trip_Flow_list model2 = new Trip.BLL.Trip_Flow_list().GetModel(empty);
					if (model2 != null)
					{
						if (model2.FlowCode.IndexOf("2") == 0)
						{
							this.lblType.Text = "出差审批";
						}
						else if (model2.FlowCode.IndexOf("6") == 0)
						{
							this.lblType.Text = "销假审批";
						}
						this.lblFlowName.Text = model2.FlowName;
						DataTable dataTable = new Trip.BLL.Trip_check_user().GetList(string.Concat(new object[]
						{
							"FlowGroupId='",
							model2.FlowGroupId,
							"'AND FlowCode='",
							model2.FlowCode,
							"'"
						})).Tables[0];
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(dataRow["CheckUserId"].ToString()));
							if (modelByUserId != null)
							{
								HtmlGenericControl htmlGenericControl = this.divUser;
								string innerHtml = htmlGenericControl.InnerHtml;
								htmlGenericControl.InnerHtml = string.Concat(new string[]
								{
									innerHtml,
									"<div class=\"fl\"><div class=\"fl-name\" title=\"",
									modelByUserId.UserNo,
									"\">",
									modelByUserId.TName,
									"</div></div>"
								});
							}
						}
					}
				}
			}
		}

		// Token: 0x04000063 RID: 99
		private string FlowlistId = "";

		// Token: 0x04000064 RID: 100
		private Guid FlowId = Guid.Empty;

		// Token: 0x04000065 RID: 101
		private Trip.BLL.Trip_Flow bllFlow = new Trip.BLL.Trip_Flow();

		// Token: 0x04000066 RID: 102
		protected HtmlForm form1;

		// Token: 0x04000067 RID: 103
		protected HtmlTableRow trFlowGorup;

		// Token: 0x04000068 RID: 104
		protected Label lblName;

		// Token: 0x04000069 RID: 105
		protected HtmlTableRow trRange;

		// Token: 0x0400006A RID: 106
		protected CheckBoxList chklistRange;

		// Token: 0x0400006B RID: 107
		protected HtmlTableRow trFlowType;

		// Token: 0x0400006C RID: 108
		protected Label lblType;

		// Token: 0x0400006D RID: 109
		protected HtmlTableRow trFlow;

		// Token: 0x0400006E RID: 110
		protected Label lblFlowName;

		// Token: 0x0400006F RID: 111
		protected HtmlTableRow trApproved;

		// Token: 0x04000070 RID: 112
		protected HtmlGenericControl divUser;
	}
}
