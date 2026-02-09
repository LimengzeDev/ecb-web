using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200002F RID: 47
	public class ecb_kq_class_config : AdminCommonJC
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00015FB4 File Offset: 0x000141B4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.InitData();
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00015FD8 File Offset: 0x000141D8
		private void InitData()
		{
			ECB.PC.BLL.ecb_kq_class_config ecb_kq_class_config = new ECB.PC.BLL.ecb_kq_class_config();
			ECB.PC.Model.ecb_kq_class_config model = ecb_kq_class_config.GetModel(base.modelAreaUser.ColumnID);
			bool flag = model != null;
			if (flag)
			{
				this.txtStartPoint.Text = model.StartPoint.ToString();
				this.chkIsContinuousSignOnce.Checked = (model.IsContinuousSignOnce == 1);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00016037 File Offset: 0x00014237
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0001604C File Offset: 0x0001424C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			ECB.PC.BLL.ecb_kq_class_config ecb_kq_class_config = new ECB.PC.BLL.ecb_kq_class_config();
			ECB.PC.Model.ecb_kq_class_config model = ecb_kq_class_config.GetModel(base.modelAreaUser.ColumnID);
			bool flag = model != null;
			if (flag)
			{
				model.StartPoint = int.Parse(this.txtStartPoint.Text.Trim());
				model.IsContinuousSignOnce = (this.chkIsContinuousSignOnce.Checked ? 1 : 0);
				ecb_kq_class_config.Update(model);
			}
			else
			{
				ecb_kq_class_config.Add(new ECB.PC.Model.ecb_kq_class_config
				{
					ColumnId = base.modelAreaUser.ColumnID,
					ColumnPath = base.modelAreaUser.ColumnPath,
					StartPoint = int.Parse(this.txtStartPoint.Text.Trim()),
					IsContinuousSignOnce = (this.chkIsContinuousSignOnce.Checked ? 1 : 0)
				});
			}
			MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
		}

		// Token: 0x04000292 RID: 658
		protected HtmlForm form1;

		// Token: 0x04000293 RID: 659
		protected TextBox txtStartPoint;

		// Token: 0x04000294 RID: 660
		protected CheckBox chkIsContinuousSignOnce;

		// Token: 0x04000295 RID: 661
		protected Button btnSave;
	}
}
