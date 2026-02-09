using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020000A5 RID: 165
	public class UserMapping : AdminCommonJC
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x00043CB4 File Offset: 0x00041EB4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				DataTable dt = new OAuth_WebSites().GetList("").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlWebsite, dt, "", "SiteName", "WebSiteID", "请选择", "");
				this.DataBind();
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00043D10 File Offset: 0x00041F10
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvUserMapping.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					int webSiteID = -1;
					if (!int.TryParse(this.gvUserMapping.DataKeys[gridViewRow.RowIndex][0].ToString(), out webSiteID))
					{
						webSiteID = -1;
					}
					Guid userId = new Guid(this.gvUserMapping.DataKeys[gridViewRow.RowIndex][1].ToString());
					new UserMapping().Delete(webSiteID, userId);
				}
			}
			this.DataBind();
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00043DFC File Offset: 0x00041FFC
		private new void DataBind()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1 ");
			if (!string.IsNullOrEmpty(this.ddlWebsite.SelectedValue))
			{
				stringBuilder.Append(" and  a.WebSiteID=" + this.ddlWebsite.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtUserName.Text))
			{
				stringBuilder.Append(string.Format(" and ( a.MapUserName='{0}' or c.UserName='{0}')", DataSecurity.FilterSqlKeyword(this.txtUserName.Text.Trim())));
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserMapping a LEFT JOIN OAuth_WebSites b ON a.WebSiteID=b.WebSiteID LEFT JOIN aspnet_Users c ON a.UserId=c.UserId", stringBuilder.ToString(), null);
			this.gvUserMapping.DataSource = GetRecordByPageOrder.GetList("UserMapping a LEFT JOIN OAuth_WebSites b ON a.WebSiteID=b.WebSiteID LEFT JOIN aspnet_Users c ON a.UserId=c.UserId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.SiteName,c.UserName", stringBuilder.ToString(), "a.WebSiteID", null);
			this.gvUserMapping.DataBind();
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00043EDD File Offset: 0x000420DD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.DataBind();
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00043EE5 File Offset: 0x000420E5
		protected void gvUserMapping_RowDataBound(object sender, GridViewRowEventArgs e)
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00043EE7 File Offset: 0x000420E7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.DataBind();
		}

		// Token: 0x040007DB RID: 2011
		protected HtmlForm form1;

		// Token: 0x040007DC RID: 2012
		protected Panel pnlButtons;

		// Token: 0x040007DD RID: 2013
		protected TextBox txtUserName;

		// Token: 0x040007DE RID: 2014
		protected DropDownList ddlWebsite;

		// Token: 0x040007DF RID: 2015
		protected Button btnSearch;

		// Token: 0x040007E0 RID: 2016
		protected Button btnDel;

		// Token: 0x040007E1 RID: 2017
		protected GridView gvUserMapping;

		// Token: 0x040007E2 RID: 2018
		protected Panel pnlPage;

		// Token: 0x040007E3 RID: 2019
		protected AspNetPager AspNetPager1;
	}
}
