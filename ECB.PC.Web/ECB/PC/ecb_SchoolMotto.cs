using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000058 RID: 88
	public class ecb_SchoolMotto : AdminCommonJC
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0002B4B4 File Offset: 0x000296B4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Show();
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002B4F0 File Offset: 0x000296F0
		private void Show()
		{
			bool flag = this.bllConfig.GetRecordCount("ColumnPath='" + base.modelAreaUser.ColumnPath + "'") > 0;
			if (flag)
			{
				this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
				this.txtSchoolMotto.Value = this.modelConfig.SchoolMotto;
				this.txtSchoolDesc.Value = this.modelConfig.SchoolDesc;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002B578 File Offset: 0x00029778
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.bllConfig.GetRecordCount("ColumnPath='" + base.modelAreaUser.ColumnPath + "'") > 0;
			if (flag)
			{
				this.modelConfig = this.bllConfig.GetModel(base.modelAreaUser.ColumnPath);
				this.modelConfig.SchoolMotto = StringHelper.FilterIllegalWords(this.txtSchoolMotto.Value);
				this.modelConfig.SchoolDesc = StringHelper.FilterIllegalWords(this.txtSchoolDesc.Value);
				bool flag2 = this.bllConfig.Update(this.modelConfig);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
			else
			{
				this.modelConfig = new ECB.PC.Model.ecb_config();
				this.modelConfig.ColumnId = base.modelAreaUser.ColumnID;
				this.modelConfig.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelConfig.SchoolMotto = StringHelper.FilterIllegalWords(this.txtSchoolMotto.Value);
				this.modelConfig.SchoolDesc = StringHelper.FilterIllegalWords(this.txtSchoolDesc.Value);
				bool flag3 = this.bllConfig.Add(this.modelConfig);
				if (flag3)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
		}

		// Token: 0x040004CF RID: 1231
		private ECB.PC.Model.ecb_config modelConfig = new ECB.PC.Model.ecb_config();

		// Token: 0x040004D0 RID: 1232
		private ECB.PC.BLL.ecb_config bllConfig = new ECB.PC.BLL.ecb_config();

		// Token: 0x040004D1 RID: 1233
		protected HtmlForm form1;

		// Token: 0x040004D2 RID: 1234
		protected Panel pnlSearch;

		// Token: 0x040004D3 RID: 1235
		protected Area_Basic Area_Basic;

		// Token: 0x040004D4 RID: 1236
		protected Panel Panel3;

		// Token: 0x040004D5 RID: 1237
		protected HtmlTextArea txtSchoolMotto;

		// Token: 0x040004D6 RID: 1238
		protected HtmlTextArea txtSchoolDesc;

		// Token: 0x040004D7 RID: 1239
		protected Button btnSubmit;
	}
}
