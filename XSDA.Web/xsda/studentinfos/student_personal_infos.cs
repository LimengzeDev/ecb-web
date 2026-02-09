using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.studentinfos
{
	// Token: 0x02000032 RID: 50
	public class student_personal_infos : AdminCommonJC
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00014E58 File Offset: 0x00013058
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				if (!base.IsPostBack)
				{
					this.model_studentInfos = this.bll_studentInfos.GetModel(new Guid(base.UserId));
					if (this.model_studentInfos != null)
					{
						this.txtSelfIntroduction.Text = this.model_studentInfos.SelfIntroduction;
						this.txtPhoto.Text = this.model_studentInfos.MyPhoto;
						this.txtHonors.Text = this.model_studentInfos.Honors;
						return;
					}
				}
				return;
			}
			throw new Exception("只有学生具有该页面权限！");
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00014EF8 File Offset: 0x000130F8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.model_studentInfos = this.bll_studentInfos.GetModel(new Guid(base.UserId));
			if (this.model_studentInfos != null)
			{
				this.model_studentInfos.SelfIntroduction = this.txtSelfIntroduction.Text;
				this.model_studentInfos.MyPhoto = this.txtPhoto.Text;
				this.model_studentInfos.Honors = this.txtHonors.Text;
				this.bll_studentInfos.Update(this.model_studentInfos);
				MessageBox.Show(this, "保存成功！");
			}
		}

		// Token: 0x040002AB RID: 683
		private YunEdu.BLL.JC_StudentInfos bll_studentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040002AC RID: 684
		private YunEdu.Model.JC_StudentInfos model_studentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040002AD RID: 685
		protected HtmlForm form1;

		// Token: 0x040002AE RID: 686
		protected TextBox txtSelfIntroduction;

		// Token: 0x040002AF RID: 687
		protected TextBox txtPhoto;

		// Token: 0x040002B0 RID: 688
		protected TextBox txtHonors;

		// Token: 0x040002B1 RID: 689
		protected Button btnSave;
	}
}
