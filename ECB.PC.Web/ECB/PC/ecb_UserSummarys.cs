using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006C RID: 108
	public class ecb_UserSummarys : AdminCommonJC
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00032608 File Offset: 0x00030808
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.modelSummarys = this.bllSummarys.GetModel(new Guid(base.UserId));
				bool flag2 = this.modelSummarys != null;
				if (flag2)
				{
					this.txtUserSummarys.Value = this.modelSummarys.UserSummary;
				}
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(base.UserId));
				bool flag3 = model != null;
				if (flag3)
				{
					this.lblUserName.Text = model.CName;
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x000326B4 File Offset: 0x000308B4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.txtUserSummarys.Value);
			if (flag)
			{
				this.modelSummarys = this.bllSummarys.GetModel(new Guid(base.UserId));
				bool flag2 = this.modelSummarys != null;
				if (flag2)
				{
					this.modelSummarys.UserSummary = StringHelper.FilterIllegalWords(this.txtUserSummarys.Value);
					this.modelSummarys.CreateDate = new DateTime?(DateTime.Now);
					this.bllSummarys.Update(this.modelSummarys);
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
				}
				else
				{
					this.modelSummarys = new YunEdu.Model.UserInfos_Summarys();
					this.modelSummarys.UserId = new Guid(base.UserId);
					this.modelSummarys.UserSummary = StringHelper.FilterIllegalWords(this.txtUserSummarys.Value);
					this.modelSummarys.CreateDate = new DateTime?(DateTime.Now);
					this.bllSummarys.Add(this.modelSummarys);
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
				}
			}
		}

		// Token: 0x04000594 RID: 1428
		private YunEdu.Model.UserInfos_Summarys modelSummarys = new YunEdu.Model.UserInfos_Summarys();

		// Token: 0x04000595 RID: 1429
		private YunEdu.BLL.UserInfos_Summarys bllSummarys = new YunEdu.BLL.UserInfos_Summarys();

		// Token: 0x04000596 RID: 1430
		protected HtmlForm form1;

		// Token: 0x04000597 RID: 1431
		protected Panel pnlSearch;

		// Token: 0x04000598 RID: 1432
		protected Area_Basic Area_Basic;

		// Token: 0x04000599 RID: 1433
		protected Panel Panel3;

		// Token: 0x0400059A RID: 1434
		protected Label lblUserName;

		// Token: 0x0400059B RID: 1435
		protected HtmlTextArea txtUserSummarys;

		// Token: 0x0400059C RID: 1436
		protected Button btnSubmit;
	}
}
