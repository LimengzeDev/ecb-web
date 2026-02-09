using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Admin.UserGroup
{
	// Token: 0x020000AC RID: 172
	public class UserGroup_edit : AdminCommonJC
	{
		// Token: 0x06000387 RID: 903 RVA: 0x000430B8 File Offset: 0x000412B8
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

		// Token: 0x06000388 RID: 904 RVA: 0x0004315F File Offset: 0x0004135F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00043170 File Offset: 0x00041370
		private void ShowInfo(Guid id)
		{
			this.model_group = this.bll_group.GetModel(id);
			if (this.model_group != null)
			{
				this.modelArea = this.bllArea.GetModel(this.model_group.ColumnID.Value);
				this.txtGroupName.Text = this.model_group.GroupName;
				this.ddlSearchRoleLevel.SelectedValue = this.model_group.RoleLevel.ToString();
				this.ddlSearchRoleLevel.Enabled = false;
				int? roleLevel = this.model_group.RoleLevel;
				decimal d = decimal.Parse(4.ToString());
				if (roleLevel.GetValueOrDefault() == d && roleLevel != null)
				{
					this.tr_EduTypeCode.Visible = true;
				}
				else
				{
					this.tr_EduTypeCode.Visible = false;
				}
				this.ddlEduTypeCode.SelectedValue = this.model_group.EduTypeCode;
				this.ddlEduTypeCode.Enabled = false;
				if (this.model_group.IsDefault)
				{
					this.cheIsDefault.Checked = true;
				}
				else
				{
					this.cheIsDefault.Checked = false;
				}
				this.cheIsDefault.Disabled = true;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000432B0 File Offset: 0x000414B0
		private void BindRoleLevel()
		{
			CodeTable.BindDropDownList(this.ddlSearchRoleLevel, typeof(CodeTable.AdminRoleLevel));
			decimal d = decimal.Parse(base.RoleLevel.Min<string>());
			int i = 0;
			while (i < this.ddlSearchRoleLevel.Items.Count)
			{
				if (decimal.Parse(this.ddlSearchRoleLevel.Items[i].Value) < d)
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
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=32 and DictValue in ('211','311','3','341','342','321','111')").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlEduTypeCode, dt, "", "DictText", "DictValue", "", "-1");
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00043398 File Offset: 0x00041598
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string s = base.modelAreaUser.ColumnID.ToString();
			string str = string.Empty;
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			this.model_group.RoleLevel = new int?(int.Parse(this.ddlSearchRoleLevel.SelectedValue));
			if (this.model_group.RoleLevel == 4)
			{
				this.model_group.EduTypeCode = this.ddlEduTypeCode.SelectedValue;
			}
			else
			{
				this.model_group.EduTypeCode = "";
			}
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				OA.Model.UserGroup model = this.bll_group.GetModel(this._id);
				if (model.OrderId >= 1 && model.OrderId <= 12)
				{
					str = "12个固定默认分组不可修改！";
				}
				else if (model.GroupName != this.txtGroupName.Text.Trim())
				{
					string strWhere = string.Format(" ColumnID={0} and GroupName='{1}' and (Creator='{2}' or Creator='{3}')", new object[]
					{
						model.ColumnID,
						model.GroupName,
						Guid.Empty,
						base.UserId
					});
					DataTable dataTable = this.bll_group.GetList(-1, strWhere, "Id").Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						this.bll_group.Update(model);
						str = "编辑成功！";
					}
					else
					{
						str = "名称重复！";
					}
				}
				else
				{
					str = "编辑成功！";
				}
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.model_group.ColumnID = new int?(this.modelArea.ColumnID);
				this.model_group.ColumnPath = this.modelArea.ColumnPath;
				this.model_group.GroupName = this.txtGroupName.Text.Trim();
				this.model_group.Creator = new Guid(base.UserId);
				this.model_group.IsDefault = this.cheIsDefault.Checked;
				this.model_group.IsSystem = false;
				string strWhere2 = string.Format("Creator='{0}'", base.UserId);
				DataTable dataTable2 = this.bll_group.GetList(1, "", "OrderID desc").Tables[0];
				if (dataTable2.Rows.Count == 0)
				{
					this.model_group.OrderId = new int?(50);
				}
				else
				{
					this.model_group.OrderId = new int?(int.Parse(dataTable2.Rows[0]["OrderId"].ToString()) + 1);
				}
				strWhere2 = string.Format(" ColumnID={0} and GroupName='{1}' and (Creator='{2}' or Creator='{3}')", new object[]
				{
					this.model_group.ColumnID,
					this.model_group.GroupName,
					Guid.Empty,
					base.UserId
				});
				DataTable dataTable3 = this.bll_group.GetList(-1, strWhere2, "Id").Tables[0];
				if (dataTable3.Rows.Count == 0)
				{
					this.bll_group.Add(this.model_group);
					str = "添加成功！";
				}
				else
				{
					str = "名称重复！";
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('" + str + "');closeEdit('refresh');</script>");
		}

		// Token: 0x0400085B RID: 2139
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400085C RID: 2140
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400085D RID: 2141
		private OA.BLL.UserGroup bll_group = new OA.BLL.UserGroup();

		// Token: 0x0400085E RID: 2142
		private OA.Model.UserGroup model_group = new OA.Model.UserGroup();

		// Token: 0x0400085F RID: 2143
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000860 RID: 2144
		private Guid _id;

		// Token: 0x04000861 RID: 2145
		protected HtmlForm form1;

		// Token: 0x04000862 RID: 2146
		protected TextBox txtGroupName;

		// Token: 0x04000863 RID: 2147
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000864 RID: 2148
		protected DropDownList ddlSearchRoleLevel;

		// Token: 0x04000865 RID: 2149
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000866 RID: 2150
		protected HtmlTableRow tr_EduTypeCode;

		// Token: 0x04000867 RID: 2151
		protected DropDownList ddlEduTypeCode;

		// Token: 0x04000868 RID: 2152
		protected HtmlTableRow btnIsDefault;

		// Token: 0x04000869 RID: 2153
		protected HtmlInputCheckBox cheIsDefault;

		// Token: 0x0400086A RID: 2154
		protected Button btnSubmit;
	}
}
