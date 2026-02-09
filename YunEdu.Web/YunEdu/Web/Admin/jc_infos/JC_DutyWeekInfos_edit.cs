using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000144 RID: 324
	public class JC_DutyWeekInfos_edit : AdminCommonJC
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x000C4970 File Offset: 0x000C2B70
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				return;
			}
			this._id = base.Request.QueryString["ID"].ToString();
			if (base.IsPostBack)
			{
				return;
			}
			this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this._id));
			if (this.modelDutyWeek != null)
			{
				this.txtTeacher.Text = this.modelDutyWeek.TNames;
				this.hfldTeacher.Value = this.modelDutyWeek.TeacherNos;
				this.hidSchool.Value = this.modelDutyWeek.SchoolColumnID.Value.ToString();
				this.lblWeek.Text = ((this.modelDutyWeek.Week == null) ? "" : string.Format("第{0}周", this.modelDutyWeek.Week.Value.ToString()));
				this.txtBeginDate.Text = ((this.modelDutyWeek.WeekBeginDate == null) ? "" : this.modelDutyWeek.WeekBeginDate.Value.ToString("yyyy-MM-dd"));
				this.txtEndDate.Text = ((this.modelDutyWeek.WeekEndDate == null) ? "" : this.modelDutyWeek.WeekEndDate.Value.ToString("yyyy-MM-dd"));
				return;
			}
			throw new Exception("参数错误!");
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x000C4B2D File Offset: 0x000C2D2D
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000C4B38 File Offset: 0x000C2D38
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this._id));
			if (!this.txtBeginDate.Text.Equals(""))
			{
				this.modelDutyWeek.WeekBeginDate = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
			}
			if (!this.txtEndDate.Text.Equals(""))
			{
				this.modelDutyWeek.WeekEndDate = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
			}
			this.modelDutyWeek.TNames = base.Request.Form[this.txtTeacher.ClientID];
			this.modelDutyWeek.TeacherNos = this.hfldTeacher.Value;
			if (this.bllDutyWeek.Update(this.modelDutyWeek))
			{
				MessageBox.ShowAndRedirect(this, "保存成功!", "JC_DutyWeekInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "保存失败!");
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x000C4C54 File Offset: 0x000C2E54
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_DutyWeekInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001103 RID: 4355
		private string _id = string.Empty;

		// Token: 0x04001104 RID: 4356
		private YunEdu.BLL.JC_DutyWeekInfos bllDutyWeek = new YunEdu.BLL.JC_DutyWeekInfos();

		// Token: 0x04001105 RID: 4357
		private YunEdu.Model.JC_DutyWeekInfos modelDutyWeek = new YunEdu.Model.JC_DutyWeekInfos();

		// Token: 0x04001106 RID: 4358
		protected HtmlForm form1;

		// Token: 0x04001107 RID: 4359
		protected Label lblWeek;

		// Token: 0x04001108 RID: 4360
		protected TextBox txtBeginDate;

		// Token: 0x04001109 RID: 4361
		protected TextBox txtEndDate;

		// Token: 0x0400110A RID: 4362
		protected HiddenField hfldTeacher;

		// Token: 0x0400110B RID: 4363
		protected TextBox txtTeacher;

		// Token: 0x0400110C RID: 4364
		protected HtmlAnchor aBtn;

		// Token: 0x0400110D RID: 4365
		protected HiddenField hidSchool;

		// Token: 0x0400110E RID: 4366
		protected Button btnSave;

		// Token: 0x0400110F RID: 4367
		protected Button btnBack;
	}
}
