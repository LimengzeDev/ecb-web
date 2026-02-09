using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSBD.BLL;
using XSBD.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000D RID: 13
	public class BD_Config_Edit : AdminCommonJC
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00008BDC File Offset: 0x00006DDC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["Id"] != null)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00008C34 File Offset: 0x00006E34
		private void Add()
		{
			this.modelConfig.IsSmsEnable = this.cbkusing.Checked;
			this.modelConfig.ColumnId = this.Area_Basic1.CurrentColumnId.Value;
			this.modelConfig.ColumnPath = this.Area_Basic1.CurrentColumnPath;
			if (this.bllConfig.Add(this.modelConfig) > 0)
			{
				MessageBox.Show(this, "添加成功");
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00008CB8 File Offset: 0x00006EB8
		private void Bind()
		{
			base.CheckIsHistory(false);
			int id = Convert.ToInt32(base.Request.QueryString["Id"]);
			XSBD.Model.BD_Config model = this.bllConfig.GetModel(id);
			if (model != null)
			{
				this.cbkusing.Checked = model.IsSmsEnable;
				this.Area_Basic1.CurrentColumnPath = model.ColumnPath;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008D24 File Offset: 0x00006F24
		private void Edit()
		{
			int id = Convert.ToInt32(base.Request.QueryString["Id"]);
			this.modelConfig = this.bllConfig.GetModel(id);
			this.modelConfig.ColumnId = this.Area_Basic1.CurrentColumnId.Value;
			this.modelConfig.ColumnPath = this.Area_Basic1.CurrentColumnPath;
			this.modelConfig.IsSmsEnable = this.cbkusing.Checked;
			if (this.bllConfig.Update(this.modelConfig))
			{
				MessageBox.ResponseScript(this, "alert('修改成功');CloseBox(1);");
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00008DD4 File Offset: 0x00006FD4
		protected void btnSave_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!(this.Area_Basic1.CurrentLevel > 3))
			{
				MessageBox.Show(this, "请选择学校");
			}
			else if (base.Request.QueryString["Id"] != null)
			{
				this.Edit();
			}
			else
			{
				this.Add();
			}
		}

		// Token: 0x0400005E RID: 94
		private XSBD.BLL.BD_Config bllConfig = new XSBD.BLL.BD_Config();

		// Token: 0x0400005F RID: 95
		private XSBD.Model.BD_Config modelConfig = new XSBD.Model.BD_Config();

		// Token: 0x04000060 RID: 96
		protected HtmlForm form1;

		// Token: 0x04000061 RID: 97
		protected Area_Basic Area_Basic1;

		// Token: 0x04000062 RID: 98
		protected CustomValidator CustomValidator1;

		// Token: 0x04000063 RID: 99
		protected CheckBox cbkusing;

		// Token: 0x04000064 RID: 100
		protected Button btnSave;

		// Token: 0x04000065 RID: 101
		protected Button btnExit;
	}
}
