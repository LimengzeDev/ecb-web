using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000005 RID: 5
	public class application_manage : AdminCommonJC
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002A50 File Offset: 0x00000C50
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (!base.IsPostBack)
			{
				this.BindgvData();
				return;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002A8D File Offset: 0x00000C8D
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002A98 File Offset: 0x00000C98
		private void BindgvData()
		{
			string strWhere = "";
			this.gvData.DataSource = this.bll_applications.GetList(strWhere);
			this.gvData.DataBind();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002AD0 File Offset: 0x00000CD0
		private string GetHtmlChar(int depth)
		{
			string text = string.Empty;
			for (int i = 1; i < depth; i++)
			{
				text += "&nbsp;&nbsp;&nbsp;";
			}
			return text;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002AFC File Offset: 0x00000CFC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002B04 File Offset: 0x00000D04
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = e.Row.FindControl("lbtAddChild") as HyperLink;
				HyperLink hyperLink2 = e.Row.FindControl("hlMove") as HyperLink;
				Label label = e.Row.FindControl("lblDescription") as Label;
				LinkButton linkButton = e.Row.FindControl("lbtEnable") as LinkButton;
				if (label != null)
				{
					label.Text = this.GetHtmlChar(int.Parse(dataRowView["depth"].ToString())) + dataRowView["Description"].ToString();
				}
				if (linkButton != null)
				{
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					if (bool.Parse(dataRowView["IsEnable"].ToString()))
					{
						linkButton.Text = "停用";
						linkButton.Attributes.Add("onclick", "return confirm('是否停用?');");
					}
					else
					{
						linkButton.Text = "启用";
						linkButton.Attributes.Add("onclick", "return confirm('是否启用?');");
					}
				}
				if (hyperLink != null)
				{
					if (bool.Parse(dataRowView["IsSystem"].ToString()))
					{
						hyperLink.Visible = false;
						return;
					}
					hyperLink2.Visible = false;
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C6C File Offset: 0x00000E6C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid applicationId = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][1].ToString());
					this.bll_applications.Delete(applicationId);
				}
			}
			this.BindgvData();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002D20 File Offset: 0x00000F20
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002D39 File Offset: 0x00000F39
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002D50 File Offset: 0x00000F50
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string g = this.gvData.DataKeys[e.RowIndex].Values[1].ToString();
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("TextBox2")).Text;
			int sortId = int.Parse(((TextBox)this.gvData.Rows[e.RowIndex].FindControl("TextBox4")).Text.ToString());
			this.model_applications = this.bll_applications.GetModel(new Guid(g));
			this.model_applications.Description = text;
			this.model_applications.SortId = sortId;
			this.bll_applications.Update(this.model_applications);
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002E38 File Offset: 0x00001038
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = -1;
			if (int.TryParse(e.CommandArgument.ToString(), out index))
			{
				string g = this.gvData.DataKeys[index].Values[1].ToString();
				if (e.CommandName == "Enable")
				{
					this.model_applications = this.bll_applications.GetModel(new Guid(g));
					this.model_applications.IsEnable = !this.model_applications.IsEnable;
					this.bll_applications.Update(this.model_applications);
					this.BindgvData();
				}
			}
		}

		// Token: 0x04000026 RID: 38
		private YunEdu.BLL.aspnet_Applications bll_applications = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000027 RID: 39
		private YunEdu.Model.aspnet_Applications model_applications = new YunEdu.Model.aspnet_Applications();

		// Token: 0x04000028 RID: 40
		protected HtmlForm form1;

		// Token: 0x04000029 RID: 41
		protected Panel pnlAdminTop;

		// Token: 0x0400002A RID: 42
		protected Button btnSearch;

		// Token: 0x0400002B RID: 43
		protected HtmlInputButton btnAddSys;

		// Token: 0x0400002C RID: 44
		protected Button btnDel;

		// Token: 0x0400002D RID: 45
		protected Panel PnlList;

		// Token: 0x0400002E RID: 46
		protected GridView gvData;
	}
}
