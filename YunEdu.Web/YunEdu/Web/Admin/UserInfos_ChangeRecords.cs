using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000DB RID: 219
	public class UserInfos_ChangeRecords : AdminCommonShare
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x00083B88 File Offset: 0x00081D88
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			else
			{
				this.id = base.UserId;
			}
			if (!base.IsPostBack)
			{
				if (this.id == base.UserId)
				{
					this.btnAdd.Visible = true;
				}
				this.BindData();
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00083C08 File Offset: 0x00081E08
		private void BindData()
		{
			string where = this.GetWhere();
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("UserInfo_ChangeRecords a left join UserInfos b on a.UserID=b.UserID", 0, "a.*,b.TName", where, "BeginTime desc,EndTime desc", null);
			this.gvAreas.DataSource = listByVW;
			this.gvAreas.DataBind();
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00083C4C File Offset: 0x00081E4C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.UserID ='" + this.id + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00083C84 File Offset: 0x00081E84
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnDelete");
				if (button != null)
				{
					button.CommandArgument = this.gvAreas.DataKeys[e.Row.RowIndex][0].ToString();
					button.CommandName = "DeleteRow";
				}
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00083CF0 File Offset: 0x00081EF0
		protected void gvAreas_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "DeleteRow")
			{
				Guid guid = new Guid(e.CommandArgument.ToString());
				if (this.bllChangeRecords.Delete(guid))
				{
					MessageBox.Show(this, "删除成功!");
					this.BindData();
				}
			}
		}

		// Token: 0x04000C12 RID: 3090
		private string id;

		// Token: 0x04000C13 RID: 3091
		private YunEdu.BLL.UserInfo_ChangeRecords bllChangeRecords = new YunEdu.BLL.UserInfo_ChangeRecords();

		// Token: 0x04000C14 RID: 3092
		private YunEdu.Model.UserInfo_ChangeRecords modelChangeRecords = new YunEdu.Model.UserInfo_ChangeRecords();

		// Token: 0x04000C15 RID: 3093
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000C16 RID: 3094
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000C17 RID: 3095
		protected HtmlForm form1;

		// Token: 0x04000C18 RID: 3096
		protected GridView gvAreas;

		// Token: 0x04000C19 RID: 3097
		protected Panel pnlButtons;

		// Token: 0x04000C1A RID: 3098
		protected Button btnAdd;
	}
}
