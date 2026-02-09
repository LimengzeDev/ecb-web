using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.general
{
	// Token: 0x0200004C RID: 76
	public class user_select : Page
	{
		// Token: 0x060001AC RID: 428 RVA: 0x0001B890 File Offset: 0x00019A90
		protected void Page_Load(object sender, EventArgs e)
		{
			this._UserColumnId = this._common.modelAreaUser.ColumnID;
			this._UserColumnDepth = this._common.modelAreaUser.ColumnDepth;
			this._UserColumnPath = this._common.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["RoleLevel"]) && base.Request.QueryString["RoleLevel"] != 9.ToString())
				{
					this.ddlSearchRoleLevel.SelectedValue = base.Request.QueryString["RoleLevel"];
					this.ddlSearchRoleLevel.Enabled = false;
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["ColumnId"]))
				{
					YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(base.Request.QueryString["ColumnId"]));
					if (model != null)
					{
						this._UserColumnId = model.ColumnID;
						this._UserColumnPath = model.ColumnPath;
						this._UserColumnDepth = model.ColumnDepth;
					}
				}
				this.pnlRoles.Visible = false;
				this.BindRoleLevel();
				this.BindApps();
				this.GetUsers();
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001B9E0 File Offset: 0x00019BE0
		private void GetUsers()
		{
			string empty = string.Empty;
			if (this._common.modelAreaUser != null)
			{
				string columnPath = this._common.modelAreaUser.ColumnPath;
			}
			string where = this.getWhere();
			string text = " aspnet_Membership a ";
			string showField = " a.UserId,a.UserName,a.IsApproved,a.IsLockedOut,a.LastLockoutDate,a.CreateDate,a.LastLoginDate,a.Email,a.ColumnId, a.ColumnPath ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.CreateDate desc", DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataBind();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001BA7C File Offset: 0x00019C7C
		private string getWhere()
		{
			string text = string.Format(" ColumnPath+'|' like '{0}|%' ", this._common.modelAreaUser.ColumnPath);
			string[] array = this.ddlViewByRoles.SelectedValue.Split(new char[]
			{
				'$'
			});
			if (!this.ddlViewByRoles.SelectedValue.Equals(""))
			{
				if (this.ddlSearchRoleLevel.SelectedValue != "")
				{
					text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth={2} and roleid in (select roleid  from aspnet_Roles where rolename='{0}' and ColumnId={1} ))", array[0], array[1], this.ddlSearchRoleLevel.SelectedValue);
				}
				else
				{
					text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where roleid in (select roleid  from aspnet_Roles where rolename='{0}' and ColumnId={1} ))", array[0], array[1]);
				}
			}
			else if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth={0} )", this.ddlSearchRoleLevel.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				text += string.Format(" and a.ColumnPath+'|' like '{0}|%' ", this.hid_search_columnPath.Value);
			}
			string selectedValue2;
			if (this.chkSearh.Checked)
			{
				string selectedValue;
				if (!this.txtUserName.Text.Trim().Equals("") && (selectedValue = this.ddlSearchType.SelectedValue) != null)
				{
					if (!(selectedValue == "1"))
					{
						if (selectedValue == "2")
						{
							text = text + " and MobileAlias='" + this.txtUserName.Text.Trim() + "'";
						}
					}
					else
					{
						text = text + " and UserName='" + this.txtUserName.Text.Trim() + "'";
					}
				}
			}
			else if (!this.txtUserName.Text.Trim().Equals("") && (selectedValue2 = this.ddlSearchType.SelectedValue) != null)
			{
				if (!(selectedValue2 == "1"))
				{
					if (selectedValue2 == "2")
					{
						text = text + " and MobileAlias like '" + this.txtUserName.Text.Trim() + "%'";
					}
				}
				else
				{
					text = text + " and UserName like '" + this.txtUserName.Text.Trim() + "%'";
				}
			}
			return text;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001BCCC File Offset: 0x00019ECC
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			int i = 0;
			while (i < this.ddlSearchRoleLevel.Items.Count)
			{
				if (int.Parse(this.ddlSearchRoleLevel.Items[i].Value) < this._UserColumnDepth)
				{
					this.ddlSearchRoleLevel.Items.RemoveAt(i);
					i = 0;
				}
				else
				{
					i++;
				}
			}
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001BD64 File Offset: 0x00019F64
		private void BindApps()
		{
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			DataSet list = aspnet_Applications.GetList("");
			this.ddlViewApps.DataSource = list;
			this.ddlViewApps.DataTextField = "Description";
			this.ddlViewApps.DataValueField = "ApplicationId";
			this.ddlViewApps.DataBind();
			this.bindDDLlViewByRoles();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001BDC0 File Offset: 0x00019FC0
		private void bindDDLlViewByRoles()
		{
			string text = this.getRoleWhere();
			if (!this.ddlViewApps.SelectedValue.Equals(""))
			{
				text += string.Format(" and  ApplicationId='{0}'", this.ddlViewApps.SelectedValue);
			}
			DataSet list = this.bll_roles.GetList(0, text, "ColumnDepth,ColumnID,IsSub");
			this.ddlViewByRoles.DataSource = list;
			this.ddlViewByRoles.DataTextField = "Description";
			this.ddlViewByRoles.DataValueField = "RoleNameColumnIdPathDelpth";
			this.ddlViewByRoles.DataBind();
			ListItem item = new ListItem("所有角色", "");
			this.ddlViewByRoles.Items.Insert(0, item);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001BE74 File Offset: 0x0001A074
		private string getRoleWhere()
		{
			string text;
			if (this._common.RoleLevel.Contains(1.ToString()))
			{
				text = " 1 = 1 ";
			}
			else if (this._common.RoleLevel.Contains(2.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 2);
			}
			else if (this._common.RoleLevel.Contains(3.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 3);
			}
			else if (this._common.RoleLevel.Contains(4.ToString()))
			{
				text = string.Format("  ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 4);
			}
			else
			{
				text = string.Format("  (ColumnDepth>={0}) ", 6);
			}
			if (!this._common.RoleLevel.Contains(1.ToString()))
			{
				text += string.Format(" and ((IsSub=0 and ColumnDepth>{0} and ColumnPath+'|' like '{1}|%') or (IsSub=1 and ColumnDepth>={0} and ColumnPath like '{1}%'))", this._common.modelAreaUser.ColumnDepth, this._common.modelAreaUser.ColumnPath);
			}
			return text;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001BF9C File Offset: 0x0001A19C
		protected void gvOnlineUsers_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Literal literal = (Literal)e.Row.FindControl("ltlSites");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hlUserName");
				Label label = (Label)e.Row.FindControl("lblCnName");
				Guid userId = new Guid(this.gvOnlineUsers.DataKeys[e.Row.RowIndex][0].ToString());
				label.Text = this.bll_users.GetCName(userId);
				Label label2 = (Label)e.Row.FindControl("lblArea");
				string value = ((HiddenField)e.Row.FindControl("hid_ColumnId")).Value;
				bm_Areas2 = bm_Areas.GetModel(int.Parse(value));
				if (bm_Areas2 != null)
				{
					if (bm_Areas2.IsSub.ToString() == "1")
					{
						bm_Areas2 = bm_Areas.GetModel(bm_Areas2.ParentID.Value);
						if (bm_Areas2 != null)
						{
							label2.Text = bm_Areas2.AreaName;
							return;
						}
					}
					else
					{
						label2.Text = bm_Areas2.AreaName;
					}
				}
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001C0E0 File Offset: 0x0001A2E0
		protected void gvOnlineUsers_Sorting(object sender, GridViewSortEventArgs e)
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001C0E2 File Offset: 0x0001A2E2
		protected void ddlViewApps_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.bindDDLlViewByRoles();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001C0EA File Offset: 0x0001A2EA
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.GetUsers();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001C0F2 File Offset: 0x0001A2F2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.GetUsers();
		}

		// Token: 0x040002F8 RID: 760
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040002F9 RID: 761
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040002FA RID: 762
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002FB RID: 763
		private AdminCommonJC _common = new AdminCommonJC();

		// Token: 0x040002FC RID: 764
		protected int _UserColumnId;

		// Token: 0x040002FD RID: 765
		protected int _UserColumnDepth;

		// Token: 0x040002FE RID: 766
		protected string _UserColumnPath = "";

		// Token: 0x040002FF RID: 767
		protected HtmlForm form1;

		// Token: 0x04000300 RID: 768
		protected ScriptManager ScriptManager1;

		// Token: 0x04000301 RID: 769
		protected Panel pnSearch;

		// Token: 0x04000302 RID: 770
		protected UpdatePanel UpdatePanel2;

		// Token: 0x04000303 RID: 771
		protected Panel pnlRoles;

		// Token: 0x04000304 RID: 772
		protected DropDownList ddlViewApps;

		// Token: 0x04000305 RID: 773
		protected DropDownList ddlViewByRoles;

		// Token: 0x04000306 RID: 774
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x04000307 RID: 775
		protected DropDownList ddlA2;

		// Token: 0x04000308 RID: 776
		protected DropDownList ddlA3;

		// Token: 0x04000309 RID: 777
		protected DropDownList ddlA4;

		// Token: 0x0400030A RID: 778
		protected DropDownList ddlA5;

		// Token: 0x0400030B RID: 779
		protected DropDownList ddlSearchType;

		// Token: 0x0400030C RID: 780
		protected TextBox txtUserName;

		// Token: 0x0400030D RID: 781
		protected CheckBox chkSearh;

		// Token: 0x0400030E RID: 782
		protected Button btnSearch;

		// Token: 0x0400030F RID: 783
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000310 RID: 784
		protected GridView gvOnlineUsers;

		// Token: 0x04000311 RID: 785
		protected AspNetPager AspNetPager1;

		// Token: 0x04000312 RID: 786
		protected HiddenField hid_UserColumnId;

		// Token: 0x04000313 RID: 787
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x04000314 RID: 788
		protected HiddenField hid_UserColumnPath;

		// Token: 0x04000315 RID: 789
		protected HiddenField hid_search_columnId;

		// Token: 0x04000316 RID: 790
		protected HiddenField hid_search_columnPath;

		// Token: 0x04000317 RID: 791
		protected HiddenField hidNames;

		// Token: 0x04000318 RID: 792
		protected HiddenField hidUsers;

		// Token: 0x04000319 RID: 793
		protected HiddenField hidUserNames;
	}
}
