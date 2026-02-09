using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007E RID: 126
	public class JC_FamilyInfos_edit : AdminCommonJC
	{
		// Token: 0x06000332 RID: 818 RVA: 0x0003C778 File Offset: 0x0003A978
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["studentId"];
			this._action = base.Request.QueryString["action"];
			this._purl = base.Request.QueryString["purl"];
			this.hidFamilyId.Value = base.Request["id"];
			bool flag = base.RoleLevel.Contains(8.ToString()) && string.IsNullOrEmpty(base.Request["id"]);
			if (flag)
			{
				this.btnCancel.Visible = false;
				this._studentId = base.StudentId.ToString();
				this._action = CodeTable.ActionType.Edit.ToString();
				DataSet list = this.bllFamily.GetList(string.Format("UserName='{0}'", base.UserName));
				bool flag2 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
				if (flag2)
				{
					this.hidFamilyId.Value = list.Tables[0].Rows[0]["ID"].ToString();
				}
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				DataTable dt = this.bllDictionary.GetAllList().Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlRelationCode, dt, 26, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlNationCode, dt, 29, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlCardTypeCode, dt, 31, "请选择", "");
				bool flag4 = this._action == CodeTable.ActionType.Edit.ToString();
				if (flag4)
				{
					this.ShowInfo(this.hidFamilyId.Value);
				}
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0003C99C File Offset: 0x0003AB9C
		private void ShowInfo(string id)
		{
			try
			{
				Guid stuId;
				Guid.TryParse(this._studentId, out stuId);
				this.modelFamily = this.bllFamily.GetModel(new Guid(id), stuId);
				bool flag = this.modelFamily != null;
				if (flag)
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

		// Token: 0x040006B2 RID: 1714
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040006B3 RID: 1715
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040006B4 RID: 1716
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x040006B5 RID: 1717
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040006B6 RID: 1718
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040006B7 RID: 1719
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040006B8 RID: 1720
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040006B9 RID: 1721
		private string _studentId = string.Empty;

		// Token: 0x040006BA RID: 1722
		private string _action = "Add";

		// Token: 0x040006BB RID: 1723
		public string _menuId = string.Empty;

		// Token: 0x040006BC RID: 1724
		public string _purl = string.Empty;

		// Token: 0x040006BD RID: 1725
		protected HtmlForm form1;

		// Token: 0x040006BE RID: 1726
		protected TextBox txtName;

		// Token: 0x040006BF RID: 1727
		protected DropDownList ddlRelationCode;

		// Token: 0x040006C0 RID: 1728
		protected TextBox txtRelationInfo;

		// Token: 0x040006C1 RID: 1729
		protected DropDownList ddlNationCode;

		// Token: 0x040006C2 RID: 1730
		protected TextBox txtWorkUnit;

		// Token: 0x040006C3 RID: 1731
		protected TextBox txtCurrentAddress;

		// Token: 0x040006C4 RID: 1732
		protected TextBox txtRegisterPlace;

		// Token: 0x040006C5 RID: 1733
		protected HtmlTableRow mobilePhone;

		// Token: 0x040006C6 RID: 1734
		protected TextBox txtTelPhone;

		// Token: 0x040006C7 RID: 1735
		protected RadioButtonList rbtnIsGuardian;

		// Token: 0x040006C8 RID: 1736
		protected DropDownList ddlCardTypeCode;

		// Token: 0x040006C9 RID: 1737
		protected TextBox txtIdCardNo;

		// Token: 0x040006CA RID: 1738
		protected TextBox txtDuty;

		// Token: 0x040006CB RID: 1739
		protected HiddenField hidFamilyId;

		// Token: 0x040006CC RID: 1740
		protected Button btnCancel;
	}
}
