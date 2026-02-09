using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001BB RID: 443
	public class JK_Manages_edit : AdminCommonJC
	{
		// Token: 0x06000CCD RID: 3277 RVA: 0x00119528 File Offset: 0x00117728
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"];
			}
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00119594 File Offset: 0x00117794
		protected void Page_Render(object sender, EventArgs e)
		{
			this.DropBind();
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0011959C File Offset: 0x0011779C
		private void Show()
		{
			YunEdu.Model.JK_Manages model = new YunEdu.BLL.JK_Manages().GetModel(new Guid(this.id));
			if (model != null)
			{
				this.UC_GetAreaList.SchoolValue = model.ColumnId.ToString();
				this.DropBind();
				this.ddlArea.SelectedValue = model.JK_AreaId.ToString();
				this.txtName.Text = model.JK_Name;
				this.txtNO.Text = model.JK_NO;
				this.txtURL.Text = model.JK_URL;
				this.txtUserName.Text = model.ManageName;
				this.txtPwd.Attributes["value"] = DESEncrypt.Decrypt(model.ManagePwd);
				this.rbtnListEnabled.SelectedValue = model.IsEnabled.ToString();
				this.txtSort.Text = model.SortId.ToString();
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x001196A0 File Offset: 0x001178A0
		private void DropBind()
		{
			if (!string.IsNullOrEmpty(this.UC_GetAreaList.SchoolValue))
			{
				this.ddlArea.DataSource = new YunEdu.BLL.JK_Areas().GetList("ColumnId=" + this.UC_GetAreaList.SchoolValue);
				this.ddlArea.DataTextField = "Area_Name";
				this.ddlArea.DataValueField = "Area_ID";
				this.ddlArea.DataBind();
				this.ddlArea.Items.Insert(0, new ListItem("==请选择==", ""));
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00119734 File Offset: 0x00117934
		protected void UC_GetAreaList_SchoolSelectIndexChanged(object sender, EventArgs e)
		{
			this.DropBind();
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0011973C File Offset: 0x0011793C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JK_Manages jk_Manages = new YunEdu.Model.JK_Manages();
			jk_Manages.JK_Name = this.txtName.Text.Trim();
			jk_Manages.JK_AreaId = new Guid(this.ddlArea.SelectedValue);
			jk_Manages.JK_NO = this.txtNO.Text.Trim();
			jk_Manages.JK_URL = this.txtURL.Text.Trim();
			jk_Manages.ManageName = this.txtUserName.Text.Trim();
			jk_Manages.ManagePwd = DESEncrypt.Encrypt(this.txtPwd.Text.Trim());
			jk_Manages.IsEnabled = bool.Parse(this.rbtnListEnabled.SelectedValue);
			jk_Manages.ColumnId = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jk_Manages.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jk_Manages.ColumnId.Value).ColumnPath;
			jk_Manages.SortId = ((this.txtSort.Text.Trim() == string.Empty) ? 0 : int.Parse(this.txtSort.Text.Trim()));
			jk_Manages.CreateTime = new DateTime?(DateTime.Now);
			jk_Manages.CreateUserId = new Guid(base.UserId);
			if (!string.IsNullOrEmpty(this.id))
			{
				jk_Manages.JK_ID = new Guid(this.id);
				new YunEdu.BLL.JK_Manages().Update(jk_Manages);
			}
			else
			{
				new YunEdu.BLL.JK_Manages().Add(jk_Manages);
			}
			this.btnSubmit.Enabled = false;
			this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>alert('保存成功！');CloseBox();</script>");
		}

		// Token: 0x04001BC1 RID: 7105
		private string id = string.Empty;

		// Token: 0x04001BC2 RID: 7106
		protected HtmlForm form1;

		// Token: 0x04001BC3 RID: 7107
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001BC4 RID: 7108
		protected CustomValidator CustomValidator1;

		// Token: 0x04001BC5 RID: 7109
		protected DropDownList ddlArea;

		// Token: 0x04001BC6 RID: 7110
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001BC7 RID: 7111
		protected TextBox txtName;

		// Token: 0x04001BC8 RID: 7112
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04001BC9 RID: 7113
		protected TextBox txtNO;

		// Token: 0x04001BCA RID: 7114
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001BCB RID: 7115
		protected TextBox txtURL;

		// Token: 0x04001BCC RID: 7116
		protected CustomValidator CustomValidator2;

		// Token: 0x04001BCD RID: 7117
		protected TextBox txtUserName;

		// Token: 0x04001BCE RID: 7118
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001BCF RID: 7119
		protected TextBox txtPwd;

		// Token: 0x04001BD0 RID: 7120
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x04001BD1 RID: 7121
		protected RadioButtonList rbtnListEnabled;

		// Token: 0x04001BD2 RID: 7122
		protected TextBox txtSort;

		// Token: 0x04001BD3 RID: 7123
		protected Button btnSubmit;
	}
}
