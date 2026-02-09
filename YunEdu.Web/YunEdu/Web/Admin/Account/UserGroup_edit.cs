using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000019 RID: 25
	public class UserGroup_edit : AdminCommonJC
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00007444 File Offset: 0x00005644
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack)
			{
				this.BindRoleLevel();
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000074EC File Offset: 0x000056EC
		private void ShowInfo(Guid id)
		{
			this.model_group = this.bll_group.GetModel(id);
			if (this.model_group != null)
			{
				this.modelArea = this.bllArea.GetModel(this.model_group.ColumnID.Value);
				this.txtGroupName.Text = this.model_group.GroupName;
				this.ddlSearchRoleLevel.SelectedValue = this.model_group.RoleLevel.ToString();
				this.ddlSearchRoleLevel.Enabled = false;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00007580 File Offset: 0x00005780
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			int i = 0;
			while (i < this.ddlSearchRoleLevel.Items.Count)
			{
				if (int.Parse(this.ddlSearchRoleLevel.Items[i].Value) < base.modelAreaUser.ColumnDepth)
				{
					this.ddlSearchRoleLevel.Items.RemoveAt(i);
					i = 0;
				}
				else
				{
					i++;
				}
			}
			this.ddlSearchRoleLevel.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000761C File Offset: 0x0000581C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string s = base.modelAreaUser.ColumnID.ToString();
			string str = string.Empty;
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.model_group = this.bll_group.GetModel(this._id);
				this.model_group.GroupName = this.txtGroupName.Text.Trim();
				this.bll_group.Update(this.model_group);
				str = "编辑成功！";
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.model_group.ColumnID = new int?(this.modelArea.ColumnID);
				this.model_group.ColumnPath = this.modelArea.ColumnPath;
				this.model_group.GroupName = this.txtGroupName.Text.Trim();
				this.model_group.RoleLevel = new int?(int.Parse(this.ddlSearchRoleLevel.SelectedValue));
				this.model_group.Creator = new Guid(base.UserId);
				this.bll_group.Add(this.model_group);
				str = "添加成功！";
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('" + str + "');closeEdit('refresh');</script>");
		}

		// Token: 0x04000166 RID: 358
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000167 RID: 359
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000168 RID: 360
		private YunEdu.BLL.UserGroup bll_group = new YunEdu.BLL.UserGroup();

		// Token: 0x04000169 RID: 361
		private YunEdu.Model.UserGroup model_group = new YunEdu.Model.UserGroup();

		// Token: 0x0400016A RID: 362
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400016B RID: 363
		private Guid _id;

		// Token: 0x0400016C RID: 364
		protected HtmlForm form1;

		// Token: 0x0400016D RID: 365
		protected TextBox txtGroupName;

		// Token: 0x0400016E RID: 366
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400016F RID: 367
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x04000170 RID: 368
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000171 RID: 369
		protected Button btnSubmit;
	}
}
