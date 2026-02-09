using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSBD.BLL;
using XSBD.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSBD.Web.xsbd
{
	// Token: 0x02000008 RID: 8
	public class BD_Registration_edit : AdminCommonJC
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000042D4 File Offset: 0x000024D4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			this.model = new XSBD.BLL.BD_Registration().GetModel(this.id);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000434C File Offset: 0x0000254C
		private void Show()
		{
			base.CheckIsHistory(false);
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			string str = "";
			if (jc_TermInfos != null)
			{
				this.ddlSchoolYear.SelectedValue = jc_TermInfos.SchoolYear;
				str = " AND DictValue >='" + jc_TermInfos.SchoolYear + "'";
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlSchoolYear, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=81 " + str).Tables[0], 81, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=40 AND DictValue IN('11','21','31')").Tables[0], 40, "请选择", "");
			if (new XSBD.BLL.BD_Config().GetRecordCount("IsSmsEnable=1 AND ColumnId=" + base.modelAreaUser.ColumnID) > 0)
			{
				this._divRegistration.Visible = (this._liRegistration.Visible = true);
				this._divRegistered.Visible = (this._liRegistered.Visible = true);
			}
			if (this.model != null)
			{
				this.txtName.Text = this.model.Name;
				this.ddlSchoolYear.SelectedValue = this.model.SchoolYear;
				this.txtRegistration.Text = this.model.RegistrationSms;
				this.txtRegistered.Text = this.model.RegisteredSms;
				this.txtAdmissionTips.Text = this.model.AdmissionTips;
				this.chkEnable.Checked = this.model.IsEnable;
				this.ddlGrade.SelectedValue = this.model.GradeCode;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004540 File Offset: 0x00002740
		protected void btnSave_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.model == null)
			{
				this.model = new XSBD.Model.BD_Registration();
			}
			this.model.Name = this.txtName.Text.ToString().Replace("\\", "").Replace("/", "").Replace(":", "").Replace("*", "").Replace("?", "").Replace("\"", "").Replace("<", "").Replace(">", "").Replace("|", "");
			this.model.SchoolYear = this.ddlSchoolYear.SelectedValue;
			this.model.RegistrationSms = this.txtRegistration.Text;
			this.model.RegisteredSms = this.txtRegistered.Text;
			this.model.AdmissionTips = this.txtAdmissionTips.Text;
			this.model.IsEnable = this.chkEnable.Checked;
			this.model.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.model.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model.GradeCode = this.ddlGrade.SelectedValue;
			if (this.model.IsEnable)
			{
				new XSBD.BLL.BD_Registration().UpdateEnableByColumnId(this.model.ColumnId.Value);
			}
			if (this.model.Id == Guid.Empty)
			{
				this.model.CreateTime = new DateTime?(DateTime.Now);
				this.model.Creator = new Guid(base.UserId);
				new XSBD.BLL.BD_Registration().Add(this.model);
			}
			else
			{
				new XSBD.BLL.BD_Registration().Update(this.model);
			}
			MessageBox.ResponseScript(this, "alert('保存成功!');CloseBox(1);");
		}

		// Token: 0x0400001C RID: 28
		private Guid id = Guid.Empty;

		// Token: 0x0400001D RID: 29
		private XSBD.Model.BD_Registration model = new XSBD.Model.BD_Registration();

		// Token: 0x0400001E RID: 30
		protected HtmlForm form1;

		// Token: 0x0400001F RID: 31
		protected HtmlGenericControl _liRegistration;

		// Token: 0x04000020 RID: 32
		protected HtmlGenericControl _liRegistered;

		// Token: 0x04000021 RID: 33
		protected TextBox txtName;

		// Token: 0x04000022 RID: 34
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000023 RID: 35
		protected DropDownList ddlSchoolYear;

		// Token: 0x04000024 RID: 36
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000025 RID: 37
		protected DropDownList ddlGrade;

		// Token: 0x04000026 RID: 38
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000027 RID: 39
		protected CheckBox chkEnable;

		// Token: 0x04000028 RID: 40
		protected TextBox txtAdmissionTips;

		// Token: 0x04000029 RID: 41
		protected HtmlGenericControl _divRegistration;

		// Token: 0x0400002A RID: 42
		protected TextBox txtRegistration;

		// Token: 0x0400002B RID: 43
		protected HtmlGenericControl _divRegistered;

		// Token: 0x0400002C RID: 44
		protected TextBox txtRegistered;

		// Token: 0x0400002D RID: 45
		protected Button btnSave;
	}
}
