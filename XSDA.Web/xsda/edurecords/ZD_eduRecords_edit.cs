using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x02000021 RID: 33
	public class ZD_eduRecords_edit : AdminCommonJC
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x000101C8 File Offset: 0x0000E3C8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show();
					return;
				}
				if (base.modelAreaUser.ColumnDepth <= 3)
				{
					throw new Exception("您没有所属学校 , 只有校级用户可操作");
				}
				this.txtOrder.Text = this.bllEduRecords.GetRecordCount("SchoolColumnId=" + base.modelAreaUser.ColumnID).ToString();
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00010274 File Offset: 0x0000E474
		private void Show()
		{
			this.modelEduRecords = this.bllEduRecords.GetModel(new Guid(this.id));
			this.txtName.Text = this.modelEduRecords.Name;
			this.txtOrder.Text = this.modelEduRecords.OrderId.ToString();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000102D8 File Offset: 0x0000E4D8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			int value = 0;
			if (!int.TryParse(this.txtOrder.Text, out value))
			{
				this.txtOrder.Focus();
				MessageBox.Show(this, "排序：请输入整数！");
				return;
			}
			if (!string.IsNullOrEmpty(this.id))
			{
				this.modelEduRecords = this.bllEduRecords.GetModel(new Guid(this.id));
				this.modelEduRecords.Name = this.txtName.Text.Trim();
				this.modelEduRecords.OrderId = new int?(value);
				this.modelEduRecords.ModifyUserId = new Guid(base.UserId);
				this.modelEduRecords.ModifyTime = new DateTime?(DateTime.Now);
				this.bllEduRecords.Update(this.modelEduRecords);
			}
			else
			{
				this.modelEduRecords.Name = this.txtName.Text.Trim();
				this.modelEduRecords.OrderId = new int?(value);
				this.modelEduRecords.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelEduRecords.CreatorUserId = new Guid(base.UserId);
				this.modelEduRecords.CreateTime = new DateTime?(DateTime.Now);
				this.bllEduRecords.Add(this.modelEduRecords);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x040001A1 RID: 417
		private XSDA.Model.DA_ZD_EduRecords modelEduRecords = new XSDA.Model.DA_ZD_EduRecords();

		// Token: 0x040001A2 RID: 418
		private XSDA.BLL.DA_ZD_EduRecords bllEduRecords = new XSDA.BLL.DA_ZD_EduRecords();

		// Token: 0x040001A3 RID: 419
		private string id = string.Empty;

		// Token: 0x040001A4 RID: 420
		protected HtmlForm form1;

		// Token: 0x040001A5 RID: 421
		protected TextBox txtName;

		// Token: 0x040001A6 RID: 422
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001A7 RID: 423
		protected TextBox txtOrder;

		// Token: 0x040001A8 RID: 424
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040001A9 RID: 425
		protected Button btnSubmit;
	}
}
