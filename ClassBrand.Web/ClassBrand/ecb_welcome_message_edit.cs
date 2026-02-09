using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000029 RID: 41
	public class ecb_welcome_message_edit : AdminCommonJC
	{
		// Token: 0x06000100 RID: 256 RVA: 0x0000E38C File Offset: 0x0000C58C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				this.rbYes.Checked = true;
				if (this.bll_message.Exists(base.modelAreaUser.ColumnPath))
				{
					this.show();
				}
				this.model_message = this.bll_message.GetModel(base.modelAreaUser.ColumnPath);
				if (this.model_message != null && this.model_message.EndTime == DateTime.Now)
				{
					this.bll_message.Delete(this.model_message.Id);
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000E478 File Offset: 0x0000C678
		private void show()
		{
			this.model_message = this.bll_message.GetModel(base.modelAreaUser.ColumnPath);
			this.txtStarDate.Text = (string.Format("{0:yyyy-MM-dd }", this.model_message.StarTime) ?? "");
			this.txtEndTime.Text = (string.Format("{0:yyyy-MM-dd }", this.model_message.EndTime) ?? "");
			this.hidColumnPath.Value = base.modelAreaUser.ColumnPath;
		}

		// Token: 0x040001C9 RID: 457
		private ClassBrand.Model.ecb_welcome_message model_message = new ClassBrand.Model.ecb_welcome_message();

		// Token: 0x040001CA RID: 458
		private ClassBrand.BLL.ecb_welcome_message bll_message = new ClassBrand.BLL.ecb_welcome_message();

		// Token: 0x040001CB RID: 459
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040001CC RID: 460
		protected HtmlForm form1;

		// Token: 0x040001CD RID: 461
		protected HtmlInputHidden hidcontent;

		// Token: 0x040001CE RID: 462
		protected HiddenField hidColumnPath;

		// Token: 0x040001CF RID: 463
		protected RadioButton rbYes;

		// Token: 0x040001D0 RID: 464
		protected RadioButton rbNo;

		// Token: 0x040001D1 RID: 465
		protected TextBox txtStarDate;

		// Token: 0x040001D2 RID: 466
		protected TextBox txtEndTime;

		// Token: 0x040001D3 RID: 467
		protected Button btnsubmit;
	}
}
