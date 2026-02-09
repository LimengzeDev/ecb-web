using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000066 RID: 102
	public class ecb_TeacherClassInfos_edit : Page
	{
		// Token: 0x06000289 RID: 649 RVA: 0x000301D8 File Offset: 0x0002E3D8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._act = base.Request.QueryString["action"].ToString();
			bool flag = base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = !string.IsNullOrWhiteSpace(this.id);
				if (flag3)
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0003026C File Offset: 0x0002E46C
		public void Show()
		{
			this.modelClassInfos = this.bllClassInfos.GetModel(new Guid(this.id));
			bool flag = this.modelClassInfos != null;
			if (flag)
			{
				this.txtClassName.Text = this.modelClassInfos.ClassName;
				this.txtAliasName.Text = this.modelClassInfos.AliasName;
				this.txtClassMotto.Text = this.modelClassInfos.ClassMotto;
				this.txtClassDesc.Text = this.modelClassInfos.ClassDesc;
			}
			bool flag2 = this._act == CodeTable.ActionType.View.ToString();
			if (flag2)
			{
				this.txtAliasName.Enabled = (this.txtClassMotto.Enabled = (this.txtClassDesc.Enabled = false));
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00030350 File Offset: 0x0002E550
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelClassInfos = this.bllClassInfos.GetModel(new Guid(this.id));
			bool flag = this.modelClassInfos != null;
			if (flag)
			{
				this.modelClassInfos.AliasName = StringHelper.FilterIllegalWords(this.txtAliasName.Text);
				this.modelClassInfos.ClassMotto = StringHelper.FilterIllegalWords(this.txtClassMotto.Text);
				this.modelClassInfos.ClassDesc = StringHelper.FilterIllegalWords(this.txtClassDesc.Text);
				bool flag2 = this.bllClassInfos.Update(this.modelClassInfos);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x04000550 RID: 1360
		private ECB.PC.Model.JC_ClassInfos modelClassInfos = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x04000551 RID: 1361
		private ECB.PC.BLL.JC_ClassInfos bllClassInfos = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000552 RID: 1362
		private string id = string.Empty;

		// Token: 0x04000553 RID: 1363
		private string _act = "";

		// Token: 0x04000554 RID: 1364
		protected HtmlForm form1;

		// Token: 0x04000555 RID: 1365
		protected TextBox txtClassName;

		// Token: 0x04000556 RID: 1366
		protected TextBox txtAliasName;

		// Token: 0x04000557 RID: 1367
		protected TextBox txtClassMotto;

		// Token: 0x04000558 RID: 1368
		protected TextBox txtClassDesc;

		// Token: 0x04000559 RID: 1369
		protected Button btnSubmit;

		// Token: 0x0400055A RID: 1370
		protected Button btncancel;
	}
}
