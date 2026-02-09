using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000010 RID: 16
	public class ecb_kq_class_config : AdminCommonJC
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00007F80 File Offset: 0x00006180
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007FA4 File Offset: 0x000061A4
		private void InitData()
		{
			ClassBrand.BLL.ecb_kq_class_config ecb_kq_class_config = new ClassBrand.BLL.ecb_kq_class_config();
			ClassBrand.Model.ecb_kq_class_config model = ecb_kq_class_config.GetModel(base.modelAreaUser.ColumnID);
			if (model != null)
			{
				this.txtStartPoint.Text = model.StartPoint.ToString();
				this.chkIsContinuousSignOnce.Checked = (model.IsContinuousSignOnce == 1);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00008003 File Offset: 0x00006203
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00008018 File Offset: 0x00006218
		protected void btnSave_Click(object sender, EventArgs e)
		{
			ClassBrand.BLL.ecb_kq_class_config ecb_kq_class_config = new ClassBrand.BLL.ecb_kq_class_config();
			ClassBrand.Model.ecb_kq_class_config model = ecb_kq_class_config.GetModel(base.modelAreaUser.ColumnID);
			if (model != null)
			{
				model.StartPoint = int.Parse(this.txtStartPoint.Text.Trim());
				model.IsContinuousSignOnce = (this.chkIsContinuousSignOnce.Checked ? 1 : 0);
				ecb_kq_class_config.Update(model);
			}
			else
			{
				ecb_kq_class_config.Add(new ClassBrand.Model.ecb_kq_class_config
				{
					ColumnId = base.modelAreaUser.ColumnID,
					ColumnPath = base.modelAreaUser.ColumnPath,
					StartPoint = int.Parse(this.txtStartPoint.Text.Trim()),
					IsContinuousSignOnce = (this.chkIsContinuousSignOnce.Checked ? 1 : 0)
				});
			}
			MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
		}

		// Token: 0x040000AE RID: 174
		protected HtmlForm form1;

		// Token: 0x040000AF RID: 175
		protected TextBox txtStartPoint;

		// Token: 0x040000B0 RID: 176
		protected CheckBox chkIsContinuousSignOnce;

		// Token: 0x040000B1 RID: 177
		protected Button btnSave;
	}
}
