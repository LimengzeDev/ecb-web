using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006B RID: 107
	public class ecb_UpdateStudentAttend : AdminCommonJC
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x000324B4 File Offset: 0x000306B4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.txtUpdateDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000324F0 File Offset: 0x000306F0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = this.ddlAfter.SelectedValue == this.ddlBrfore.SelectedValue;
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('false','修改前后的状态不能一样！',0)");
			}
			try
			{
				bool flag2 = this.ddlType.SelectedValue == "1";
				if (flag2)
				{
					new api_kq_inout().UpdateStudentAttendClassRecord(base.modelAreaUser.ColumnID, Convert.ToDateTime(this.txtUpdateDate.Text), Convert.ToInt32(this.ddlBrfore.SelectedValue), Convert.ToInt32(this.ddlAfter.SelectedValue));
				}
				else
				{
					new api_kq_inout().UpdateTeacherAttendClassRecord(base.modelAreaUser.ColumnID, Convert.ToDateTime(this.txtUpdateDate.Text), Convert.ToInt32(this.ddlBrfore.SelectedValue), Convert.ToInt32(this.ddlAfter.SelectedValue));
				}
				MessageBox.ResponseScript(this, "showMessage('true','操作成功！',1)");
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "showMessage('false','发生未知错误，请重试！',0)");
			}
		}

		// Token: 0x0400058E RID: 1422
		protected HtmlForm form1;

		// Token: 0x0400058F RID: 1423
		protected TextBox txtUpdateDate;

		// Token: 0x04000590 RID: 1424
		protected DropDownList ddlType;

		// Token: 0x04000591 RID: 1425
		protected DropDownList ddlBrfore;

		// Token: 0x04000592 RID: 1426
		protected DropDownList ddlAfter;

		// Token: 0x04000593 RID: 1427
		protected Button btnSave;
	}
}
