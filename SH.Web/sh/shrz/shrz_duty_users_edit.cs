using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SH.BLL;
using SH.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace SH.Web.sh.shrz
{
	// Token: 0x02000005 RID: 5
	public class shrz_duty_users_edit : AdminCommonJC
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00008250 File Offset: 0x00006450
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(this.Area_Basic1.CurrentColumnId.ToString(), this.Area_Basic1.SchoolYear).Tables[0], "", "GradeName", "GradeCode", "请选择", "");
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000082E0 File Offset: 0x000064E0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelDuty_users.ColumnId = this.Area_Basic1.CurrentColumnId;
			this.modelDuty_users.ColumnPath = this.Area_Basic1.CurrentColumnPath;
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidTeacherNo.Value);
			if (modelByUserNo != null)
			{
				this.modelDuty_users.UserId = modelByUserNo.UserID;
			}
			this.modelDuty_users.CreateTime = new DateTime?(DateTime.Now);
			this.modelDuty_users.CreateUserId = new Guid(base.UserId);
			this.modelDuty_users.GradeCode = this.ddlGrade.SelectedValue;
			DataTable dataTable = this.bllDuty_users.GetList(string.Concat(new object[]
			{
				"GradeCode='",
				this.ddlGrade.SelectedValue,
				"'AND ColumnId=",
				this.modelDuty_users.ColumnId
			})).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.modelDuty_users.Id = Guid.Parse(dataTable.Rows[0]["Id"].ToString());
				this.bllDuty_users.Update(this.modelDuty_users);
			}
			else
			{
				this.modelDuty_users.Id = Guid.NewGuid();
				this.bllDuty_users.Add(this.modelDuty_users);
			}
			MessageBox.ResponseScript(this, "CloseBox(1);");
		}

		// Token: 0x04000010 RID: 16
		private SH.Model.shrz_duty_users modelDuty_users = new SH.Model.shrz_duty_users();

		// Token: 0x04000011 RID: 17
		private SH.BLL.shrz_duty_users bllDuty_users = new SH.BLL.shrz_duty_users();

		// Token: 0x04000012 RID: 18
		protected HtmlForm form1;

		// Token: 0x04000013 RID: 19
		protected HtmlTableRow trColumn;

		// Token: 0x04000014 RID: 20
		protected Area_Basic Area_Basic1;

		// Token: 0x04000015 RID: 21
		protected CustomValidator CustomValidator1;

		// Token: 0x04000016 RID: 22
		protected DropDownList ddlGrade;

		// Token: 0x04000017 RID: 23
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000018 RID: 24
		protected TextBox txtName;

		// Token: 0x04000019 RID: 25
		protected HiddenField hidTeacherNo;

		// Token: 0x0400001A RID: 26
		protected CustomValidator CustomValidator2;

		// Token: 0x0400001B RID: 27
		protected Button btnSubmit;
	}
}
