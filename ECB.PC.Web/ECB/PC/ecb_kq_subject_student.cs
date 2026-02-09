using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using XYArea.Class;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000032 RID: 50
	public class ecb_kq_subject_student : AdminCommonJC
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00016FB4 File Offset: 0x000151B4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.txtBegin.Text = DateTime.Now.ToString("yyyy-MM-dd");
			this.txtEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");
			bool flag = base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				this.isSchoolAdmin = "1";
			}
			else
			{
				this.ddlType.Items.Remove(this.ddlType.Items.FindByText("教师"));
			}
		}

		// Token: 0x040002B9 RID: 697
		public string isSchoolAdmin = "0";

		// Token: 0x040002BA RID: 698
		private ecb_kq_class_student bll_kq_class_student = new ecb_kq_class_student();

		// Token: 0x040002BB RID: 699
		protected HtmlForm form1;

		// Token: 0x040002BC RID: 700
		protected Panel pnlButtons;

		// Token: 0x040002BD RID: 701
		protected DropDownList ddlType;

		// Token: 0x040002BE RID: 702
		protected HtmlGenericControl dvClass;

		// Token: 0x040002BF RID: 703
		protected Area_Class Area_Class;

		// Token: 0x040002C0 RID: 704
		protected HiddenField hidClassId;

		// Token: 0x040002C1 RID: 705
		protected Label lblmsg;

		// Token: 0x040002C2 RID: 706
		protected TextBox txtBegin;

		// Token: 0x040002C3 RID: 707
		protected TextBox txtEnd;

		// Token: 0x040002C4 RID: 708
		protected HiddenField hidNewsId;
	}
}
