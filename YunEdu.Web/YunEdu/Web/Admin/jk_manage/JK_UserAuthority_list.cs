using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001BE RID: 446
	public class JK_UserAuthority_list : AdminCommonJC
	{
		// Token: 0x06000CEB RID: 3307 RVA: 0x0011A420 File Offset: 0x00118620
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0011A43C File Offset: 0x0011863C
		protected void Page_Render(object sender, EventArgs e)
		{
			this.areasBind();
			this.Bind();
			this.OnLoadComplete(e);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0011A451 File Offset: 0x00118651
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0011A47C File Offset: 0x0011867C
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',JK_UserAuthority.ColumnPath)>0 OR JK_UserAuthority.ColumnID={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and UserInfos.TName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlManages.SelectedValue))
			{
				stringBuilder.AppendFormat(" and JK_UserAuthority.JK_ID = '{0}'", this.ddlManages.SelectedValue);
			}
			else if (!string.IsNullOrEmpty(this.ddlAreas.SelectedValue))
			{
				stringBuilder.AppendFormat(" and JK_UserAuthority.JK_ID in (select JK_ID from JK_Manages where JK_AreaId='{0}')", this.ddlAreas.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0011A550 File Offset: 0x00118750
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JK_UserAuthority left join UserInfos on UserInfos.UserID = JK_UserAuthority.UserId left join JK_Manages on JK_Manages.JK_ID = JK_UserAuthority.JK_ID left join JK_Areas on JK_Areas.Area_ID = JK_Manages.JK_AreaId left join BM_Areas on BM_Areas.ColumnID = JK_UserAuthority.ColumnId", where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JK_UserAuthority left join UserInfos on UserInfos.UserID = JK_UserAuthority.UserId left join JK_Manages on JK_Manages.JK_ID = JK_UserAuthority.JK_ID left join JK_Areas on JK_Areas.Area_ID = JK_Manages.JK_AreaId left join BM_Areas on BM_Areas.ColumnID = JK_UserAuthority.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JK_UserAuthority.*,JK_Name,UserInfos.TName,AreaName,Area_Name", where, "JK_Areas.ColumnId,Area_Name,SortId,JK_UserAuthority.CreateTime", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0011A5BD File Offset: 0x001187BD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0011A5C5 File Offset: 0x001187C5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0011A5D0 File Offset: 0x001187D0
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new JK_UserAuthority().Delete((Guid)this.gvData.DataKeys[i]["UserID"], (Guid)this.gvData.DataKeys[i]["JK_ID"]);
				}
			}
			this.Bind();
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0011A678 File Offset: 0x00118878
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "JK_ID"),
					"','",
					DataBinder.Eval(e.Row.DataItem, "UserId"),
					"')"
				}));
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0011A724 File Offset: 0x00118924
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JK_UserAuthority_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnAdd&ID=",
				this.ddlManages.SelectedValue,
				"&aid=",
				this.ddlAreas.SelectedValue,
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0011A7BC File Offset: 0x001189BC
		private void areasBind()
		{
			this.ddlAreas.DataSource = new JK_Areas().GetList("ColumnId=" + this.Area_Basic1.CurrentColumnId);
			this.ddlAreas.DataTextField = "Area_Name";
			this.ddlAreas.DataValueField = "Area_ID";
			this.ddlAreas.DataBind();
			if (this.ddlAreas.Items.Count > 0)
			{
				this.ddlAreas.Items.Insert(0, new ListItem("==请选择监控区域==", ""));
				return;
			}
			this.ddlAreas.Items.Insert(0, new ListItem("==监控区域==", ""));
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0011A877 File Offset: 0x00118A77
		protected void ddlAreas_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.managesBind();
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0011A880 File Offset: 0x00118A80
		private void managesBind()
		{
			if (!string.IsNullOrEmpty(this.ddlAreas.SelectedValue))
			{
				this.ddlManages.DataSource = new JK_Manages().GetList("JK_AreaId='" + this.ddlAreas.SelectedValue + "'");
				this.ddlManages.DataTextField = "JK_Name";
				this.ddlManages.DataValueField = "JK_ID";
				this.ddlManages.DataBind();
				this.ddlManages.Items.Insert(0, new ListItem("==请选择监控==", ""));
				return;
			}
			this.ddlManages.Items.Clear();
			this.ddlManages.Items.Insert(0, new ListItem("==监控==", ""));
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0011A94A File Offset: 0x00118B4A
		protected void Area_Basic1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.areasBind();
		}

		// Token: 0x04001BF2 RID: 7154
		private string id = string.Empty;

		// Token: 0x04001BF3 RID: 7155
		protected HtmlForm form1;

		// Token: 0x04001BF4 RID: 7156
		protected Panel pnlSearch;

		// Token: 0x04001BF5 RID: 7157
		protected Area_Basic Area_Basic1;

		// Token: 0x04001BF6 RID: 7158
		protected DropDownList ddlAreas;

		// Token: 0x04001BF7 RID: 7159
		protected DropDownList ddlManages;

		// Token: 0x04001BF8 RID: 7160
		protected TextBox txtKeywords;

		// Token: 0x04001BF9 RID: 7161
		protected Button btnSearch;

		// Token: 0x04001BFA RID: 7162
		protected Panel pnlButtons;

		// Token: 0x04001BFB RID: 7163
		protected Button btnOpen;

		// Token: 0x04001BFC RID: 7164
		protected Button btnDel;

		// Token: 0x04001BFD RID: 7165
		protected Button btnAdd;

		// Token: 0x04001BFE RID: 7166
		protected GridView gvData;

		// Token: 0x04001BFF RID: 7167
		protected AspNetPager AspNetPager1;
	}
}
