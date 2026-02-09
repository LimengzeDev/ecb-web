using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000015 RID: 21
	public class role_list_m : AdminCommonJC
	{
		// Token: 0x06000066 RID: 102 RVA: 0x0000642C File Offset: 0x0000462C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				throw new Exception("当前角色没有权限!");
			}
			this._UserColumnId = base.modelAreaUser.ColumnID;
			this._UserColumnDepth = base.modelAreaUser.ColumnDepth;
			this._UserColumnPath = base.modelAreaUser.ColumnPath;
			this.hid_UserColumnDepth.Value = this._UserColumnDepth.ToString();
			this.hid_UserColumnId.Value = this._UserColumnId.ToString();
			this.hid_UserColumnPath.Value = this._UserColumnPath;
			if (!base.IsPostBack)
			{
				this.BindgvData();
				this.BindRoleLevel();
				return;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006524 File Offset: 0x00004724
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006530 File Offset: 0x00004730
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlAdminRoleLevel, typeof(CodeTable.AdminRoleLevel));
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			int i = 0;
			while (i < this.ddlAdminRoleLevel.Items.Count)
			{
				if (int.Parse(this.ddlAdminRoleLevel.Items[i].Value) < this._UserColumnDepth)
				{
					this.ddlAdminRoleLevel.Items.RemoveAt(i);
					i = 0;
				}
				else
				{
					i++;
				}
			}
			int j = 0;
			while (j < this.ddlSearchRoleLevel.Items.Count)
			{
				if (int.Parse(this.ddlSearchRoleLevel.Items[j].Value) < this._UserColumnDepth)
				{
					this.ddlSearchRoleLevel.Items.RemoveAt(j);
					j = 0;
				}
				else
				{
					j++;
				}
			}
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==所有级别==", ""));
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006630 File Offset: 0x00004830
		private void BindgvData()
		{
			string arg = Guid.Empty.ToString();
			if (!string.IsNullOrEmpty(this.hid_AppId.Value))
			{
				arg = this.hid_AppId.Value;
			}
			string text = string.Format("ApplicationId='{0}'", arg);
			if (base.RoleLevel.Contains(1.ToString()))
			{
				text += " ";
			}
			else if (base.RoleLevel.Contains(2.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 2);
			}
			else if (base.RoleLevel.Contains(3.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 3);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				text += string.Format("  and ((ColumnDepth>{0}) or (ColumnDepth={0} and IsSub=1)) ", 4);
			}
			else
			{
				text += string.Format("  and (ColumnDepth>={0}) ", 6);
			}
			if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and ColumnDepth={0} ", this.ddlSearchRoleLevel.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				text += string.Format(" and ColumnPath+'|' like '{0}|%' ", this.hid_search_columnPath.Value);
			}
			string text2 = DataSecurity.FilteSQLStr(this.txtKeys.Text.Trim());
			if (!string.IsNullOrEmpty(text2))
			{
				text += string.Format(" and (RoleName like '{0}%' or Description like '{0}%') ", text2);
			}
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				text += string.Format(" and ((IsSub=0 and ColumnDepth>{0} and ColumnPath+'|' like '{1}|%') or (IsSub=1 and ColumnDepth>={0} and ColumnPath like '{1}%'))", base.modelAreaUser.ColumnDepth, base.modelAreaUser.ColumnPath);
			}
			this.gvData.DataSource = this.bll_roles.GetList(0, text, " ColumnDepth,ColumnID,IsSub ");
			this.gvData.DataBind();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000684C File Offset: 0x00004A4C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblArea");
				string value = ((HiddenField)e.Row.FindControl("hid_ColumnId")).Value;
				this.modelArea = this.bllArea.GetModel(int.Parse(value));
				if (this.modelArea != null)
				{
					label.Text = this.modelArea.AreaName;
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000068C8 File Offset: 0x00004AC8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority2 = new YunEdu.Model.aspnet_RolesAuthority();
			new YunEdu.BLL.aspnet_UsersAuthority();
			new YunEdu.Model.aspnet_UsersAuthority();
			YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string text = this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString();
					Guid guid = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][1].ToString());
					int num = int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][2].ToString());
					Guid guid2 = new Guid(this.hid_AppId.Value);
					string text2 = "|admin|ProvinceAdmin|CityAdmin|CountyAdmin|SchoolAdmin|Teacher|Students|Parents|";
					if (text2.ToLower().Contains(string.Format("|{0}|", text.ToLower())))
					{
						MessageBox.Show(this, string.Format("系统内置角色‘{0}’不能被删除！", text));
					}
					else
					{
						aspnet_UsersInRoles.GetList(string.Format("RoleId='{0}' and ColumnId={2} and UserId in (select UserId from aspnet_UsersAuthority where AppId='{1}')", guid, guid2, num));
						aspnet_RolesAuthority2 = aspnet_RolesAuthority.GetModel(guid, num);
						if (aspnet_RolesAuthority2 != null)
						{
							string moduleStr = aspnet_RolesAuthority2.ModuleStr;
							aspnet_RolesAuthority.Delete(guid2, guid, num);
						}
						aspnet_UsersInRoles.Delete(guid, num);
						this.bll_roles.Delete(guid2, guid, num);
					}
				}
			}
			this.BindgvData();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006AA8 File Offset: 0x00004CA8
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006AC1 File Offset: 0x00004CC1
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00006AD8 File Offset: 0x00004CD8
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string g = this.gvData.DataKeys[e.RowIndex].Values[1].ToString();
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("TextBox2")).Text;
			string value = ((HiddenField)this.gvData.Rows[e.RowIndex].FindControl("HiddenField1")).Value;
			YunEdu.Model.aspnet_Roles model = this.bll_roles.GetModel(new Guid(g), int.Parse(value));
			model.Description = text;
			this.bll_roles.Update(model);
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006BA0 File Offset: 0x00004DA0
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006BA8 File Offset: 0x00004DA8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0400011C RID: 284
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x0400011D RID: 285
		private YunEdu.Model.aspnet_Roles model_roles = new YunEdu.Model.aspnet_Roles();

		// Token: 0x0400011E RID: 286
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400011F RID: 287
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000120 RID: 288
		protected int _UserColumnId;

		// Token: 0x04000121 RID: 289
		protected int _UserColumnDepth;

		// Token: 0x04000122 RID: 290
		protected string _UserColumnPath = "";

		// Token: 0x04000123 RID: 291
		protected HtmlForm form1;

		// Token: 0x04000124 RID: 292
		protected Panel pnlAdminTop;

		// Token: 0x04000125 RID: 293
		protected DropDownList ddlAdminRoleLevel;

		// Token: 0x04000126 RID: 294
		protected DropDownList ddlIsSub;

		// Token: 0x04000127 RID: 295
		protected DropDownList ddlS2;

		// Token: 0x04000128 RID: 296
		protected DropDownList ddlS3;

		// Token: 0x04000129 RID: 297
		protected DropDownList ddlS4;

		// Token: 0x0400012A RID: 298
		protected DropDownList ddlS5;

		// Token: 0x0400012B RID: 299
		protected TextBox txtRoleName;

		// Token: 0x0400012C RID: 300
		protected TextBox txtDescription;

		// Token: 0x0400012D RID: 301
		protected Panel pnSearch;

		// Token: 0x0400012E RID: 302
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x0400012F RID: 303
		protected DropDownList ddlA2;

		// Token: 0x04000130 RID: 304
		protected DropDownList ddlA3;

		// Token: 0x04000131 RID: 305
		protected DropDownList ddlA4;

		// Token: 0x04000132 RID: 306
		protected DropDownList ddlA5;

		// Token: 0x04000133 RID: 307
		protected TextBox txtKeys;

		// Token: 0x04000134 RID: 308
		protected Button btnSearch;

		// Token: 0x04000135 RID: 309
		protected ScriptManager ScriptManager1;

		// Token: 0x04000136 RID: 310
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000137 RID: 311
		protected Panel PnlList;

		// Token: 0x04000138 RID: 312
		protected GridView gvData;

		// Token: 0x04000139 RID: 313
		protected Button btnQuery;

		// Token: 0x0400013A RID: 314
		protected HiddenField hid_AppId;

		// Token: 0x0400013B RID: 315
		protected HiddenField hid_AppName;

		// Token: 0x0400013C RID: 316
		protected HiddenField hidSchoolId;

		// Token: 0x0400013D RID: 317
		protected HiddenField hidChildSchool;

		// Token: 0x0400013E RID: 318
		protected HiddenField hid_UserColumnId;

		// Token: 0x0400013F RID: 319
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x04000140 RID: 320
		protected HiddenField hid_UserColumnPath;

		// Token: 0x04000141 RID: 321
		protected HiddenField hid_columnId_ddlS2;

		// Token: 0x04000142 RID: 322
		protected HiddenField hid_columnId_ddlS3;

		// Token: 0x04000143 RID: 323
		protected HiddenField hid_columnId_ddlS4;

		// Token: 0x04000144 RID: 324
		protected HiddenField hid_columnId_ddlS5;

		// Token: 0x04000145 RID: 325
		protected HiddenField hid_columnPath_ddlS2;

		// Token: 0x04000146 RID: 326
		protected HiddenField hid_columnPath_ddlS3;

		// Token: 0x04000147 RID: 327
		protected HiddenField hid_columnPath_ddlS4;

		// Token: 0x04000148 RID: 328
		protected HiddenField hid_columnPath_ddlS5;

		// Token: 0x04000149 RID: 329
		protected HiddenField hid_search_columnId;

		// Token: 0x0400014A RID: 330
		protected HiddenField hid_search_columnPath;
	}
}
