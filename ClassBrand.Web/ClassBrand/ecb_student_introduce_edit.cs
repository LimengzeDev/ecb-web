using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000022 RID: 34
	public class ecb_student_introduce_edit : AdminCommonJC
	{
		// Token: 0x060000DD RID: 221 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.show();
				}
				else
				{
					this.container1.Style.Add("display", "block");
					this.container.Style.Add("display", "none");
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000CD38 File Offset: 0x0000AF38
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model_jc_student = this.bll_jc_student.GetModel(Guid.Parse(base.UserId));
			this.model_jc_student.SelfIntroduction = this.txtIntroduction.InnerText;
			this.model_jc_student.Hobby = this.hidHobbyGroup.Value;
			this.model_jc_student.Motto = this.txtMotto.InnerText;
			if (this.bll_jc_student.Update(this.model_jc_student))
			{
				MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		private void show()
		{
			this.model_jc_student = this.bll_jc_student.GetModel(Guid.Parse(base.UserId));
			if (!string.IsNullOrEmpty(this.model_jc_student.Motto) || !string.IsNullOrEmpty(this.model_jc_student.SelfIntroduction) || !string.IsNullOrEmpty(this.model_jc_student.Hobby))
			{
				this.txtIntroduction.InnerText = this.model_jc_student.SelfIntroduction;
				this.hidHobbyGroup.Value = this.model_jc_student.Hobby;
				this.txtMotto.InnerText = this.model_jc_student.Motto;
			}
		}

		// Token: 0x04000181 RID: 385
		private YunEdu.Model.JC_StudentInfos model_jc_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000182 RID: 386
		private YunEdu.BLL.JC_StudentInfos bll_jc_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000183 RID: 387
		protected HtmlForm form1;

		// Token: 0x04000184 RID: 388
		protected HtmlGenericControl container;

		// Token: 0x04000185 RID: 389
		protected HtmlTextArea txtIntroduction;

		// Token: 0x04000186 RID: 390
		protected TextBox txtHobby;

		// Token: 0x04000187 RID: 391
		protected HiddenField hidHobbyGroup;

		// Token: 0x04000188 RID: 392
		protected HtmlTextArea txtMotto;

		// Token: 0x04000189 RID: 393
		protected Button btnSubmit;

		// Token: 0x0400018A RID: 394
		protected HtmlGenericControl container1;
	}
}
