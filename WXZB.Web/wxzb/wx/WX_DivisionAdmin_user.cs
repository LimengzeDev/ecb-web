using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003D RID: 61
	public class WX_DivisionAdmin_user : AdminCommonJC
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00017BF4 File Offset: 0x00015DF4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request.QueryString["id"], out this.GroupId))
			{
				base.CheckIsHistory(false);
				if (!base.IsPostBack)
				{
					this.InitPage();
				}
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00017C48 File Offset: 0x00015E48
		private void InitPage()
		{
			string strWhere = string.Format("GroupId='{0}' AND ColumnId={1}", this.GroupId, base.modelAreaUser.ColumnID);
			DataTable dataSource = this.bllDicisionUser.GetList(strWhere).Tables[0];
			this.gvInfo.DataSource = dataSource;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00017CB0 File Offset: 0x00015EB0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			if (e.CommandName == "btnDelete")
			{
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllDicisionUser.Delete(new Guid(g)))
				{
					this.InitPage();
				}
				else
				{
					MessageBox.Show(this, "删除错误!");
				}
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00017D34 File Offset: 0x00015F34
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbtnDelete");
				linkButton.Attributes.Add("onclick", "return confirm('是否确定删除?');");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00017D9F File Offset: 0x00015F9F
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.InitPage();
		}

		// Token: 0x04000311 RID: 785
		private Guid GroupId;

		// Token: 0x04000312 RID: 786
		private ZB_DivisionUser bllDicisionUser = new ZB_DivisionUser();

		// Token: 0x04000313 RID: 787
		protected HtmlForm form1;

		// Token: 0x04000314 RID: 788
		protected Button btnSelect;

		// Token: 0x04000315 RID: 789
		protected Label btnAddUser;

		// Token: 0x04000316 RID: 790
		protected GridView gvInfo;
	}
}
