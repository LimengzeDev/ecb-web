using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200009A RID: 154
	public class Office_WorkLeave_check : AdminCommonJC
	{
		// Token: 0x06000338 RID: 824 RVA: 0x0003FDB4 File Offset: 0x0003DFB4
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int leaveID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(leaveID);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0003FE14 File Offset: 0x0003E014
		private void ShowInfo(int LeaveID)
		{
			this.modelWorkLeave = this.bllWorkLeave.GetModel(LeaveID);
			this.txtLeaveName.Value = this.modelWorkLeave.LeaveName;
			this.stLeaveType.Value = this.modelWorkLeave.LeaveType.ToString();
			this.txtLeaveReason.Value = this.modelWorkLeave.LeaveReason.ToString();
			this.txtBeginTime.Value = this.modelWorkLeave.BeginTime.ToString();
			this.txtEndTime.Value = this.modelWorkLeave.EndTime.ToString();
			this.txtAdminName.Value = new YunEdu.BLL.aspnet_Users().GetCName(this.modelWorkLeave.CheckUser);
			this.txtMarks.Value = this.modelWorkLeave.Remark;
			if (this.modelWorkLeave.CheckUser.ToString().Equals(base.UserId))
			{
				this.panle1.Visible = !this.modelWorkLeave.IsChecked;
				return;
			}
			this.panle1.Visible = false;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0003FF54 File Offset: 0x0003E154
		protected void Button1_Click(object sender, EventArgs e)
		{
			string s = base.Request.QueryString["id"];
			this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(s));
			if (this.modelWorkLeave.CheckUser.ToString().Equals(base.UserId))
			{
				this.modelWorkLeave.IsChecked = true;
				this.modelWorkLeave.IsOver = true;
				this.modelWorkLeave.Remark = this.txtMarks.Value;
				this.bllWorkLeave.Update(this.modelWorkLeave);
				MessageBox.ShowAndRedirect(this, "操作成功", "Office_WorkLeave.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00040020 File Offset: 0x0003E220
		protected void Button2_Click(object sender, EventArgs e)
		{
			string s = base.Request.QueryString["id"];
			this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(s));
			if (this.modelWorkLeave.CheckUser.ToString().Equals(base.UserId))
			{
				this.modelWorkLeave.IsChecked = false;
				this.modelWorkLeave.IsOver = false;
				this.modelWorkLeave.Remark = this.txtMarks.Value;
				this.bllWorkLeave.Update(this.modelWorkLeave);
				MessageBox.ShowAndRedirect(this, "操作成功", "Office_WorkLeave.aspx" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x040007AE RID: 1966
		private OA.BLL.OA_WorkLeave bllWorkLeave = new OA.BLL.OA_WorkLeave();

		// Token: 0x040007AF RID: 1967
		private OA.Model.OA_WorkLeave modelWorkLeave = new OA.Model.OA_WorkLeave();

		// Token: 0x040007B0 RID: 1968
		protected HtmlForm form1;

		// Token: 0x040007B1 RID: 1969
		protected HtmlInputText txtLeaveName;

		// Token: 0x040007B2 RID: 1970
		protected HtmlInputText txtAdminName;

		// Token: 0x040007B3 RID: 1971
		protected HtmlSelect stLeaveType;

		// Token: 0x040007B4 RID: 1972
		protected HtmlInputText txtBeginTime;

		// Token: 0x040007B5 RID: 1973
		protected HtmlInputText txtEndTime;

		// Token: 0x040007B6 RID: 1974
		protected HtmlInputText txtLeaveReason;

		// Token: 0x040007B7 RID: 1975
		protected HtmlInputText txtMarks;

		// Token: 0x040007B8 RID: 1976
		protected HtmlGenericControl panle1;

		// Token: 0x040007B9 RID: 1977
		protected Button btnPass;

		// Token: 0x040007BA RID: 1978
		protected Button btnCanel;
	}
}
