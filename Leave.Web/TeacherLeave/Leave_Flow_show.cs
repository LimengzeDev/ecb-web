using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000B RID: 11
	public class Leave_Flow_show : Page
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00006F24 File Offset: 0x00005124
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["flowId"], out this.FlowId);
			this.FlowlistId = base.Request.QueryString["flowcode"];
			Leave.Model.Leave_Flow model = this.bllFlow.GetModel(this.FlowId);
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
					foreach (object obj in new Leave.BLL.Leave_check_range().GetList("FlowGroupId='" + this.FlowId + "'").Tables[0].Rows)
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
					Leave.Model.Leave_Flow_list model2 = new Leave.BLL.Leave_Flow_list().GetModel(empty);
					if (model2 != null)
					{
						if (model2.FlowCode.IndexOf("2") == 0)
						{
							this.lblType.Text = "请假审批";
						}
						else if (model2.FlowCode.IndexOf("6") == 0)
						{
							this.lblType.Text = "销假审批";
						}
						this.lblFlowName.Text = model2.FlowName;
						DataTable dataTable = new Leave.BLL.Leave_check_user().GetList(string.Concat(new object[]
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

		// Token: 0x0400004F RID: 79
		private string FlowlistId = "";

		// Token: 0x04000050 RID: 80
		private Guid FlowId = Guid.Empty;

		// Token: 0x04000051 RID: 81
		private Leave.BLL.Leave_Flow bllFlow = new Leave.BLL.Leave_Flow();

		// Token: 0x04000052 RID: 82
		protected HtmlForm form1;

		// Token: 0x04000053 RID: 83
		protected HtmlTableRow trFlowGorup;

		// Token: 0x04000054 RID: 84
		protected Label lblName;

		// Token: 0x04000055 RID: 85
		protected HtmlTableRow trRange;

		// Token: 0x04000056 RID: 86
		protected CheckBoxList chklistRange;

		// Token: 0x04000057 RID: 87
		protected HtmlTableRow trFlowType;

		// Token: 0x04000058 RID: 88
		protected Label lblType;

		// Token: 0x04000059 RID: 89
		protected HtmlTableRow trFlow;

		// Token: 0x0400005A RID: 90
		protected Label lblFlowName;

		// Token: 0x0400005B RID: 91
		protected HtmlTableRow trApproved;

		// Token: 0x0400005C RID: 92
		protected HtmlGenericControl divUser;
	}
}
