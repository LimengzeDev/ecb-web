using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000007 RID: 7
	public class role_list_m : AdminCommonJC
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002EF0 File Offset: 0x000010F0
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

		// Token: 0x06000015 RID: 21 RVA: 0x00002FE8 File Offset: 0x000011E8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002FF4 File Offset: 0x000011F4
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

		// Token: 0x06000017 RID: 23 RVA: 0x000030F4 File Offset: 0x000012F4
		private void BindgvData()
		{
			string text = string.Format("1=1", new object[0]);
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
			this.AspNetPager1.RecordCount = this.bll_roles.GetRecordCount(text);
			this.gvData.DataSource = this.bll_roles.GetListByPage(text, " ColumnDepth,ColumnID,IsSub ", (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvData.DataBind();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000332C File Offset: 0x0000152C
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

		// Token: 0x06000019 RID: 25 RVA: 0x000033A8 File Offset: 0x000015A8
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000033C1 File Offset: 0x000015C1
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000033D8 File Offset: 0x000015D8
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

		// Token: 0x0600001C RID: 28 RVA: 0x000034A0 File Offset: 0x000016A0
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000034A8 File Offset: 0x000016A8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.BindgvData();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000034BC File Offset: 0x000016BC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0400004B RID: 75
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x0400004C RID: 76
		private YunEdu.Model.aspnet_Roles model_roles = new YunEdu.Model.aspnet_Roles();

		// Token: 0x0400004D RID: 77
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400004E RID: 78
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400004F RID: 79
		protected int _UserColumnId;

		// Token: 0x04000050 RID: 80
		protected int _UserColumnDepth;

		// Token: 0x04000051 RID: 81
		protected string _UserColumnPath = "";

		// Token: 0x04000052 RID: 82
		protected HtmlForm form1;

		// Token: 0x04000053 RID: 83
		protected Panel pnlAdminTop;

		// Token: 0x04000054 RID: 84
		protected DropDownList ddlAdminRoleLevel;

		// Token: 0x04000055 RID: 85
		protected DropDownList ddlIsSub;

		// Token: 0x04000056 RID: 86
		protected DropDownList ddlS2;

		// Token: 0x04000057 RID: 87
		protected DropDownList ddlS3;

		// Token: 0x04000058 RID: 88
		protected DropDownList ddlS4;

		// Token: 0x04000059 RID: 89
		protected DropDownList ddlS5;

		// Token: 0x0400005A RID: 90
		protected TextBox txtRoleName;

		// Token: 0x0400005B RID: 91
		protected TextBox txtDescription;

		// Token: 0x0400005C RID: 92
		protected Panel pnSearch;

		// Token: 0x0400005D RID: 93
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x0400005E RID: 94
		protected DropDownList ddlA2;

		// Token: 0x0400005F RID: 95
		protected DropDownList ddlA3;

		// Token: 0x04000060 RID: 96
		protected DropDownList ddlA4;

		// Token: 0x04000061 RID: 97
		protected DropDownList ddlA5;

		// Token: 0x04000062 RID: 98
		protected TextBox txtKeys;

		// Token: 0x04000063 RID: 99
		protected Button btnSearch;

		// Token: 0x04000064 RID: 100
		protected ScriptManager ScriptManager1;

		// Token: 0x04000065 RID: 101
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000066 RID: 102
		protected Panel PnlList;

		// Token: 0x04000067 RID: 103
		protected GridView gvData;

		// Token: 0x04000068 RID: 104
		protected AspNetPager AspNetPager1;

		// Token: 0x04000069 RID: 105
		protected Button btnQuery;

		// Token: 0x0400006A RID: 106
		protected HiddenField hidSchoolId;

		// Token: 0x0400006B RID: 107
		protected HiddenField hidChildSchool;

		// Token: 0x0400006C RID: 108
		protected HiddenField hid_UserColumnId;

		// Token: 0x0400006D RID: 109
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x0400006E RID: 110
		protected HiddenField hid_UserColumnPath;

		// Token: 0x0400006F RID: 111
		protected HiddenField hid_columnId_ddlS2;

		// Token: 0x04000070 RID: 112
		protected HiddenField hid_columnId_ddlS3;

		// Token: 0x04000071 RID: 113
		protected HiddenField hid_columnId_ddlS4;

		// Token: 0x04000072 RID: 114
		protected HiddenField hid_columnId_ddlS5;

		// Token: 0x04000073 RID: 115
		protected HiddenField hid_columnPath_ddlS2;

		// Token: 0x04000074 RID: 116
		protected HiddenField hid_columnPath_ddlS3;

		// Token: 0x04000075 RID: 117
		protected HiddenField hid_columnPath_ddlS4;

		// Token: 0x04000076 RID: 118
		protected HiddenField hid_columnPath_ddlS5;

		// Token: 0x04000077 RID: 119
		protected HiddenField hid_search_columnId;

		// Token: 0x04000078 RID: 120
		protected HiddenField hid_search_columnPath;
	}
}
