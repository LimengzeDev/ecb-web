using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200006A RID: 106
	public class JC_TeacherLeaves_list : AdminCommonJC
	{
		// Token: 0x0600028C RID: 652 RVA: 0x0002F422 File Offset: 0x0002D622
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0002F434 File Offset: 0x0002D634
		private void InitData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherLeaves ", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("JC_TeacherLeaves", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0002F4A4 File Offset: 0x0002D6A4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append("UserId='" + base.UserId + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0002F4DE File Offset: 0x0002D6DE
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0002F4E6 File Offset: 0x0002D6E6
		public string GetCName(string userId)
		{
			if (!string.IsNullOrEmpty(userId))
			{
				return this.bllUsers.GetCName(new Guid(userId));
			}
			return "";
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0002F508 File Offset: 0x0002D708
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				string g = this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString();
				Label label = (Label)e.Row.FindControl("lblTime");
				Label label2 = (Label)e.Row.FindControl("lblStatus");
				this.modelTeaLeave = this.bllTeaLeave.GetModel(new Guid(g));
				if (this.modelTeaLeave == null)
				{
					return;
				}
				if (this.modelTeaLeave.BeginTime != null && this.modelTeaLeave.EndTime != null)
				{
					label.Text = this.modelTeaLeave.BeginTime.Value.ToString("YY年MM月dd日") + "-" + this.modelTeaLeave.EndTime.Value.ToString("YY年MM月dd日");
				}
				label2.Text = EnumDescription.GetDescription((CodeTable.TeaLeaves)Enum.Parse(typeof(CodeTable.TeaLeaves), this.modelTeaLeave.Status));
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0002F648 File Offset: 0x0002D848
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				this.modelTeaLeave = this.bllTeaLeave.GetModel(new Guid(e.CommandArgument.ToString()));
				if (this.modelTeaLeave != null && Convert.ToInt32(this.modelTeaLeave.Status) < 7)
				{
					if (this.bllTeaLeave.Delete(this.modelTeaLeave.Id))
					{
						MessageBox.ResponseScript(this, "layer.msg('删除成功')");
						this.InitData();
						return;
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('不可删除已批准的假条')");
				}
			}
		}

		// Token: 0x0400052A RID: 1322
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400052B RID: 1323
		private YunEdu.BLL.JC_TeacherLeaves bllTeaLeave = new YunEdu.BLL.JC_TeacherLeaves();

		// Token: 0x0400052C RID: 1324
		private YunEdu.Model.JC_TeacherLeaves modelTeaLeave = new YunEdu.Model.JC_TeacherLeaves();

		// Token: 0x0400052D RID: 1325
		protected HtmlForm form1;

		// Token: 0x0400052E RID: 1326
		protected Panel pnlButtons;

		// Token: 0x0400052F RID: 1327
		protected DropDownList ddlStatus;

		// Token: 0x04000530 RID: 1328
		protected Button btnSearch;

		// Token: 0x04000531 RID: 1329
		protected GridView gvInfo;

		// Token: 0x04000532 RID: 1330
		protected Panel pnlPage;

		// Token: 0x04000533 RID: 1331
		protected AspNetPager AspNetPager1;
	}
}
