using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014D RID: 333
	public class JC_FamilyInfos_edit : AdminCommonJC
	{
		// Token: 0x06000945 RID: 2373 RVA: 0x000C7350 File Offset: 0x000C5550
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["studentId"];
			this._action = base.Request.QueryString["action"];
			this._purl = base.Request.QueryString["purl"];
			this.hidFamilyId.Value = base.Request["id"];
			if (base.RoleLevel.Contains(8.ToString()) && string.IsNullOrEmpty(base.Request["id"]))
			{
				this.btnCancel.Visible = false;
				this._studentId = base.StudentId.ToString();
				this._action = CodeTable.ActionType.Edit.ToString();
				DataSet list = this.bllFamily.GetList(string.Format("UserName='{0}'", base.UserName));
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					this.hidFamilyId.Value = list.Tables[0].Rows[0]["ID"].ToString();
				}
			}
			if (!base.IsPostBack)
			{
				DataTable dt = this.bllDictionary.GetAllList().Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlRelationCode, dt, 26, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlNationCode, dt, 29, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlCardTypeCode, dt, 31, "请选择", "");
				if (this._action == CodeTable.ActionType.Edit.ToString())
				{
					this.ShowInfo(this.hidFamilyId.Value);
				}
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x000C7540 File Offset: 0x000C5740
		private void ShowInfo(string id)
		{
			try
			{
				Guid stuId;
				Guid.TryParse(this._studentId, out stuId);
				this.modelFamily = this.bllFamily.GetModel(new Guid(id), stuId);
				if (this.modelFamily != null)
				{
					this.txtName.Text = this.modelFamily.Name;
					this.ddlRelationCode.SelectedValue = this.modelFamily.RelationCode;
					this.txtRelationInfo.Text = this.modelFamily.RelationInfo;
					this.ddlNationCode.SelectedValue = this.modelFamily.NationCode;
					this.txtWorkUnit.Text = this.modelFamily.WorkUnit;
					this.txtCurrentAddress.Text = this.modelFamily.CurrentAddress;
					this.txtRegisterPlace.Text = this.modelFamily.RegisterPlace;
					this.txtTelPhone.Text = this.modelFamily.TelPhone;
					this.rbtnIsGuardian.SelectedValue = this.modelFamily.IsGuardian.ToString().ToLower();
					this.ddlCardTypeCode.SelectedValue = this.modelFamily.CardTypeCode;
					this.txtIdCardNo.Text = this.modelFamily.IdCardNo;
					this.txtDuty.Text = this.modelFamily.Duty;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0400118A RID: 4490
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x0400118B RID: 4491
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400118C RID: 4492
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x0400118D RID: 4493
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400118E RID: 4494
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400118F RID: 4495
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001190 RID: 4496
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001191 RID: 4497
		private string _studentId = string.Empty;

		// Token: 0x04001192 RID: 4498
		private string _action = "Add";

		// Token: 0x04001193 RID: 4499
		public string _menuId = string.Empty;

		// Token: 0x04001194 RID: 4500
		public string _purl = string.Empty;

		// Token: 0x04001195 RID: 4501
		protected HtmlForm form1;

		// Token: 0x04001196 RID: 4502
		protected TextBox txtName;

		// Token: 0x04001197 RID: 4503
		protected DropDownList ddlRelationCode;

		// Token: 0x04001198 RID: 4504
		protected TextBox txtRelationInfo;

		// Token: 0x04001199 RID: 4505
		protected DropDownList ddlNationCode;

		// Token: 0x0400119A RID: 4506
		protected TextBox txtWorkUnit;

		// Token: 0x0400119B RID: 4507
		protected TextBox txtCurrentAddress;

		// Token: 0x0400119C RID: 4508
		protected TextBox txtRegisterPlace;

		// Token: 0x0400119D RID: 4509
		protected HtmlTableRow mobilePhone;

		// Token: 0x0400119E RID: 4510
		protected TextBox txtTelPhone;

		// Token: 0x0400119F RID: 4511
		protected RadioButtonList rbtnIsGuardian;

		// Token: 0x040011A0 RID: 4512
		protected DropDownList ddlCardTypeCode;

		// Token: 0x040011A1 RID: 4513
		protected TextBox txtIdCardNo;

		// Token: 0x040011A2 RID: 4514
		protected TextBox txtDuty;

		// Token: 0x040011A3 RID: 4515
		protected HiddenField hidFamilyId;

		// Token: 0x040011A4 RID: 4516
		protected Button btnCancel;
	}
}
