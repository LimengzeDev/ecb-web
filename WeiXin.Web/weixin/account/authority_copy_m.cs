using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000003 RID: 3
	public class authority_copy_m : AdminCommonJC
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000022BC File Offset: 0x000004BC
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

		// Token: 0x06000004 RID: 4 RVA: 0x000024CC File Offset: 0x000006CC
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

		// Token: 0x06000005 RID: 5 RVA: 0x00002564 File Offset: 0x00000764
		private void GetRoles()
		{
			string text = "";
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

		// Token: 0x04000012 RID: 18
		protected int _UserColumnId;

		// Token: 0x04000013 RID: 19
		protected int _UserColumnDepth;

		// Token: 0x04000014 RID: 20
		protected string _UserColumnPath = "";

		// Token: 0x04000015 RID: 21
		private string _type = "";

		// Token: 0x04000016 RID: 22
		private string _columnId = "";

		// Token: 0x04000017 RID: 23
		private string _columnPath;

		// Token: 0x04000018 RID: 24
		private Guid _roleId;

		// Token: 0x04000019 RID: 25
		private Guid _userId;

		// Token: 0x0400001A RID: 26
		private aspnet_Roles bll_roles = new aspnet_Roles();

		// Token: 0x0400001B RID: 27
		private aspnet_Users bll_user = new aspnet_Users();

		// Token: 0x0400001C RID: 28
		private aspnet_Applications bll_apps = new aspnet_Applications();

		// Token: 0x0400001D RID: 29
		protected HtmlForm form1;

		// Token: 0x0400001E RID: 30
		protected Literal ltlInfo;

		// Token: 0x0400001F RID: 31
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x04000020 RID: 32
		protected DropDownList ddlS2;

		// Token: 0x04000021 RID: 33
		protected DropDownList ddlS3;

		// Token: 0x04000022 RID: 34
		protected DropDownList ddlS4;

		// Token: 0x04000023 RID: 35
		protected DropDownList ddlS5;

		// Token: 0x04000024 RID: 36
		protected HiddenField hid_type;

		// Token: 0x04000025 RID: 37
		protected HiddenField hid_roleId;

		// Token: 0x04000026 RID: 38
		protected HiddenField hid_columnId;

		// Token: 0x04000027 RID: 39
		protected HiddenField hid_columnPath;

		// Token: 0x04000028 RID: 40
		protected HiddenField hid_UserColumnId;

		// Token: 0x04000029 RID: 41
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x0400002A RID: 42
		protected HiddenField hid_UserColumnPath;

		// Token: 0x0400002B RID: 43
		protected HiddenField hid_search_columnId;

		// Token: 0x0400002C RID: 44
		protected HiddenField hid_search_columnPath;
	}
}
