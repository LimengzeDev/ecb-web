using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common.DEncrypt;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace OA.Web.oa.Admin.UserGroup
{
	// Token: 0x020000AE RID: 174
	public class user_select : Page
	{
		// Token: 0x06000397 RID: 919 RVA: 0x000442A8 File Offset: 0x000424A8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._UserColumnId = this._common.modelAreaUser.ColumnID;
			this._UserColumnDepth = decimal.Parse(this._common.RoleLevel.Min<string>());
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
					OA.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(base.Request.QueryString["ColumnId"]));
					if (model != null)
					{
						this._UserColumnId = model.ColumnID;
						this._UserColumnPath = model.ColumnPath;
						this._UserColumnDepth = decimal.Parse(this.bll_roles.GetRoleLevel(AdminCommonJC.ApplicationId, model.UserId).Split(new char[]
						{
							','
						}).Min<string>());
					}
				}
				this.pnlRoles.Visible = false;
				this.BindRoleLevel();
				this.BindApps();
				this.GetUsers();
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00044428 File Offset: 0x00042628
		private void GetUsers()
		{
			string empty = string.Empty;
			if (this._common.modelAreaUser != null)
			{
				string columnPath = this._common.modelAreaUser.ColumnPath;
			}
			string where = this.getWhere();
			string text = " aspnet_Membership a  inner join aspnet_Users b on a.UserId=b.UserId";
			string showField = " b.UserId,b.UserName,a.IsApproved,a.IsLockedOut,a.LastLockoutDate,a.CreateDate,a.LastLoginDate,a.Email,a.ColumnId, a.ColumnPath ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.CreateDate desc", DbHelperSQL.CommonConnection);
			this.gvOnlineUsers.DataBind();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000444C4 File Offset: 0x000426C4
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
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								text = text + " and MobilePhone='" + DESEncrypt.Encrypt(this.txtUserName.Text.Trim()) + "'";
							}
						}
						else
						{
							text = text + " and CName='" + this.txtUserName.Text.Trim() + "'";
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
					if (!(selectedValue2 == "2"))
					{
						if (selectedValue2 == "3")
						{
							text = text + " and MobilePhone='%" + DESEncrypt.Encrypt(this.txtUserName.Text.Trim()) + "%'";
						}
					}
					else
					{
						text = text + " and CName like '%" + this.txtUserName.Text.Trim() + "%'";
					}
				}
				else
				{
					text = text + " and UserName like '%" + this.txtUserName.Text.Trim() + "%'";
				}
			}
			return text;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00044788 File Offset: 0x00042988
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			int i = 0;
			while (i < this.ddlSearchRoleLevel.Items.Count)
			{
				if (decimal.Parse(this.ddlSearchRoleLevel.Items[i].Value) < this._UserColumnDepth)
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

		// Token: 0x0600039B RID: 923 RVA: 0x00044824 File Offset: 0x00042A24
		private void BindApps()
		{
			OA.BLL.aspnet_Applications aspnet_Applications = new OA.BLL.aspnet_Applications();
			DataSet list = aspnet_Applications.GetList("");
			this.ddlViewApps.DataSource = list;
			this.ddlViewApps.DataTextField = "Description";
			this.ddlViewApps.DataValueField = "ApplicationId";
			this.ddlViewApps.DataBind();
			this.bindDDLlViewByRoles();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00044880 File Offset: 0x00042A80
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

		// Token: 0x0600039D RID: 925 RVA: 0x00044934 File Offset: 0x00042B34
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

		// Token: 0x0600039E RID: 926 RVA: 0x00044A5C File Offset: 0x00042C5C
		protected void gvOnlineUsers_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
			OA.Model.BM_Areas bm_Areas2 = new OA.Model.BM_Areas();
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

		// Token: 0x0600039F RID: 927 RVA: 0x00044BA0 File Offset: 0x00042DA0
		protected void gvOnlineUsers_Sorting(object sender, GridViewSortEventArgs e)
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00044BA2 File Offset: 0x00042DA2
		protected void ddlViewApps_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.bindDDLlViewByRoles();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00044BAA File Offset: 0x00042DAA
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.GetUsers();
			MessageBox.ResponseScript(this, this.UpdatePanel1, "page_load();");
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00044BC3 File Offset: 0x00042DC3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.GetUsers();
			MessageBox.ResponseScript(this, this.UpdatePanel1, "page_load();");
		}

		// Token: 0x0400087F RID: 2175
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x04000880 RID: 2176
		private OA.BLL.aspnet_Roles bll_roles = new OA.BLL.aspnet_Roles();

		// Token: 0x04000881 RID: 2177
		private OA.BLL.BM_Areas bllArea = new OA.BLL.BM_Areas();

		// Token: 0x04000882 RID: 2178
		protected AdminCommonJC _common = new AdminCommonJC();

		// Token: 0x04000883 RID: 2179
		protected int _UserColumnId;

		// Token: 0x04000884 RID: 2180
		protected decimal _UserColumnDepth;

		// Token: 0x04000885 RID: 2181
		protected string _UserColumnPath = "";

		// Token: 0x04000886 RID: 2182
		protected HtmlForm form1;

		// Token: 0x04000887 RID: 2183
		protected ScriptManager ScriptManager1;

		// Token: 0x04000888 RID: 2184
		protected Panel pnSearch;

		// Token: 0x04000889 RID: 2185
		protected UpdatePanel UpdatePanel2;

		// Token: 0x0400088A RID: 2186
		protected Panel pnlRoles;

		// Token: 0x0400088B RID: 2187
		protected DropDownList ddlViewApps;

		// Token: 0x0400088C RID: 2188
		protected DropDownList ddlViewByRoles;

		// Token: 0x0400088D RID: 2189
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x0400088E RID: 2190
		protected DropDownList ddlA2;

		// Token: 0x0400088F RID: 2191
		protected DropDownList ddlA3;

		// Token: 0x04000890 RID: 2192
		protected DropDownList ddlA4;

		// Token: 0x04000891 RID: 2193
		protected DropDownList ddlA5;

		// Token: 0x04000892 RID: 2194
		protected DropDownList ddlSearchType;

		// Token: 0x04000893 RID: 2195
		protected TextBox txtUserName;

		// Token: 0x04000894 RID: 2196
		protected CheckBox chkSearh;

		// Token: 0x04000895 RID: 2197
		protected Button btnSearch;

		// Token: 0x04000896 RID: 2198
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000897 RID: 2199
		protected GridView gvOnlineUsers;

		// Token: 0x04000898 RID: 2200
		protected AspNetPager AspNetPager1;

		// Token: 0x04000899 RID: 2201
		protected HiddenField hid_UserColumnId;

		// Token: 0x0400089A RID: 2202
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x0400089B RID: 2203
		protected HiddenField hid_UserColumnPath;

		// Token: 0x0400089C RID: 2204
		protected HiddenField hid_search_columnId;

		// Token: 0x0400089D RID: 2205
		protected HiddenField hid_search_columnPath;

		// Token: 0x0400089E RID: 2206
		protected HiddenField hidNames;

		// Token: 0x0400089F RID: 2207
		protected HiddenField hidUsers;

		// Token: 0x040008A0 RID: 2208
		protected HiddenField hidUserNames;
	}
}
