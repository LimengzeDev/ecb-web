using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000066 RID: 102
	public class JC_StudentScoreCustom_edit : AdminCommonJC
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0002D39C File Offset: 0x0002B59C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0002D3F8 File Offset: 0x0002B5F8
		private void Show()
		{
			this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.id));
			this.UC_GetAreaList.GradeValue = this.modelStudentScoreCustom.GradeID.ToString();
			this.txtTestName.Text = this.modelStudentScoreCustom.TestName;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0002D45C File Offset: 0x0002B65C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.id))
			{
				this.modelStudentScoreCustom = this.bllStudentScoreCustom.GetModel(new Guid(this.id));
				this.modelStudentScoreCustom.SchoolColumnID = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
				this.modelStudentScoreCustom.SchoolColumnPath = new YunEdu.BLL.BM_Areas().GetModel(this.modelStudentScoreCustom.SchoolColumnID.Value).ColumnPath;
				this.modelStudentScoreCustom.GradeID = new Guid(this.UC_GetAreaList.GradeValue);
				this.modelStudentScoreCustom.TestName = this.txtTestName.Text.Trim();
				if (!this.bllStudentScoreCustom.Update(this.modelStudentScoreCustom))
				{
					MessageBox.Show(this, "保存失败！");
					return;
				}
				MessageBox.Show(this, "保存成功！");
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>Close('refresh');</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>Close();</script>");
				return;
			}
			else
			{
				this.modelStudentScoreCustom.SchoolColumnID = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
				this.modelStudentScoreCustom.SchoolColumnPath = new YunEdu.BLL.BM_Areas().GetModel(this.modelStudentScoreCustom.SchoolColumnID.Value).ColumnPath;
				this.modelStudentScoreCustom.GradeID = new Guid(this.UC_GetAreaList.GradeValue);
				this.modelStudentScoreCustom.TestName = this.txtTestName.Text.Trim();
				this.modelStudentScoreCustom.CreatDate = new DateTime?(DateTime.Now);
				this.modelStudentScoreCustom.CreatorUserId = new Guid(base.UserId);
				if (!this.bllStudentScoreCustom.Add(this.modelStudentScoreCustom))
				{
					MessageBox.Show(this, "保存失败！");
					return;
				}
				MessageBox.Show(this, "保存成功！");
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>Close('refresh');</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>Close();</script>");
				return;
			}
		}

		// Token: 0x040004FC RID: 1276
		private YunEdu.Model.JC_StudentScoreCustom modelStudentScoreCustom = new YunEdu.Model.JC_StudentScoreCustom();

		// Token: 0x040004FD RID: 1277
		private YunEdu.BLL.JC_StudentScoreCustom bllStudentScoreCustom = new YunEdu.BLL.JC_StudentScoreCustom();

		// Token: 0x040004FE RID: 1278
		private string id = string.Empty;

		// Token: 0x040004FF RID: 1279
		protected HtmlForm form1;

		// Token: 0x04000500 RID: 1280
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04000501 RID: 1281
		protected TextBox txtTestName;

		// Token: 0x04000502 RID: 1282
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000503 RID: 1283
		protected Button btnSave;
	}
}
