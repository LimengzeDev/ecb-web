using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000C RID: 12
	public class authority_copy : AdminCommonJC
	{
		// Token: 0x06000026 RID: 38 RVA: 0x000036E8 File Offset: 0x000018E8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._UserColumnId = base.modelAreaUser.ColumnID;
			this._UserColumnDepth = base.modelAreaUser.ColumnDepth;
			this._UserColumnPath = base.modelAreaUser.ColumnPath;
			this.hid_UserColumnDepth.Value = this._UserColumnDepth.ToString();
			this.hid_UserColumnId.Value = this._UserColumnId.ToString();
			this.hid_UserColumnPath.Value = this._UserColumnPath;
			this._type = base.Request.QueryString["type"];
			this.hid_type.Value = this._type;
			this._columnId = base.Request.QueryString["ColumnId"];
			this.hid_columnId.Value = this._columnId;
			this._columnPath = base.Request.QueryString["ColumnPath"];
			this.hid_columnPath.Value = this._columnPath;
			if (this._type == "role")
			{
				this._roleId = new Guid(base.Request.QueryString["RoleId"]);
				this.hid_roleId.Value = this._roleId.ToString();
				this.ltlInfo.Text = "复制角色权限：" + this.bll_roles.GetModel(this._roleId, int.Parse(this._columnId)).RoleName;
			}
			else if (this._type == "user")
			{
				this._userId = new Guid(base.Request.QueryString["UserId"]);
				this.hid_roleId.Value = this._userId.ToString();
				this.ltlInfo.Text = "复制用户权限：" + this.bll_user.GetModel(this._userId).UserName;
			}
			if (!base.IsPostBack)
			{
				this.BindRoleLevel();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000038F8 File Offset: 0x00001AF8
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

		// Token: 0x06000028 RID: 40 RVA: 0x00003990 File Offset: 0x00001B90
		private void GetRoles()
		{
			string text = " 1=1 ";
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
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				text += string.Format(" and ((IsSub=0 and ColumnDepth>{0} and ColumnPath+'|' like '{1}|%') or (IsSub=1 and ColumnDepth>={0} and ColumnPath like '{1}%'))", base.modelAreaUser.ColumnDepth, base.modelAreaUser.ColumnPath);
			}
			if (this.ddlSearchRoleLevel.SelectedValue != "")
			{
				text += string.Format(" and ColumnDepth={0} ", this.ddlSearchRoleLevel.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.hid_search_columnPath.Value))
			{
				text += string.Format(" and ColumnPath+'|' like '{0}|%' ", this.hid_search_columnPath.Value);
			}
			DataSet list = this.bll_roles.GetList(0, text, " ColumnDepth,ColumnID,IsSub ");
			if (list != null && list.Tables.Count > 0)
			{
				base.Response.Write(Json.DataTableToJSON(list.Tables[0], "dt"));
			}
			base.Response.End();
		}

		// Token: 0x04000071 RID: 113
		protected int _UserColumnId;

		// Token: 0x04000072 RID: 114
		protected int _UserColumnDepth;

		// Token: 0x04000073 RID: 115
		protected string _UserColumnPath = "";

		// Token: 0x04000074 RID: 116
		private string _type = "";

		// Token: 0x04000075 RID: 117
		private string _columnId = "";

		// Token: 0x04000076 RID: 118
		private string _columnPath;

		// Token: 0x04000077 RID: 119
		private Guid _roleId;

		// Token: 0x04000078 RID: 120
		private Guid _userId;

		// Token: 0x04000079 RID: 121
		private aspnet_Roles bll_roles = new aspnet_Roles();

		// Token: 0x0400007A RID: 122
		private aspnet_Users bll_user = new aspnet_Users();

		// Token: 0x0400007B RID: 123
		private aspnet_Applications bll_apps = new aspnet_Applications();

		// Token: 0x0400007C RID: 124
		protected HtmlForm form1;

		// Token: 0x0400007D RID: 125
		protected Literal ltlInfo;

		// Token: 0x0400007E RID: 126
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x0400007F RID: 127
		protected DropDownList ddlS2;

		// Token: 0x04000080 RID: 128
		protected DropDownList ddlS3;

		// Token: 0x04000081 RID: 129
		protected DropDownList ddlS4;

		// Token: 0x04000082 RID: 130
		protected DropDownList ddlS5;

		// Token: 0x04000083 RID: 131
		protected HiddenField hid_AppId;

		// Token: 0x04000084 RID: 132
		protected HiddenField hid_type;

		// Token: 0x04000085 RID: 133
		protected HiddenField hid_roleId;

		// Token: 0x04000086 RID: 134
		protected HiddenField hid_columnId;

		// Token: 0x04000087 RID: 135
		protected HiddenField hid_columnPath;

		// Token: 0x04000088 RID: 136
		protected HiddenField hid_UserColumnId;

		// Token: 0x04000089 RID: 137
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x0400008A RID: 138
		protected HiddenField hid_UserColumnPath;

		// Token: 0x0400008B RID: 139
		protected HiddenField hid_search_columnId;

		// Token: 0x0400008C RID: 140
		protected HiddenField hid_search_columnPath;
	}
}
