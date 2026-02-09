using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000059 RID: 89
	public class ecb_SchoolStarsType_edit : AdminCommonJC
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0002B718 File Offset: 0x00029918
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Show();
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002B780 File Offset: 0x00029980
		private void Show()
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolStarsType = this.bllSchoolStarsType.GetModel(this.Id);
				bool flag2 = this.modelSchoolStarsType != null;
				if (flag2)
				{
					this.txtName.Text = this.modelSchoolStarsType.Name;
					this.txtSort.Text = this.modelSchoolStarsType.OrderId.ToString();
				}
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002B800 File Offset: 0x00029A00
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string text = StringHelper.ToText(this.txtName.Text.Trim());
			text = StringHelper.FilterIllegalWords(text);
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolStarsType = this.bllSchoolStarsType.GetModel(this.Id);
				this.modelSchoolStarsType.Name = text;
				this.modelSchoolStarsType.OrderId = int.Parse(this.txtSort.Text);
				bool flag2 = !this.bllSchoolStarsType.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
				if (flag2)
				{
					bool flag3 = this.bllSchoolStarsType.Update(this.modelSchoolStarsType);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',2)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败," + text + "已存在！',0)");
				}
			}
			else
			{
				this.modelSchoolStarsType = new ECB.PC.Model.ecb_SchoolStarsType();
				this.modelSchoolStarsType.Name = text;
				this.modelSchoolStarsType.ColumnId = base.modelAreaUser.ColumnID;
				this.modelSchoolStarsType.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelSchoolStarsType.OrderId = int.Parse(this.txtSort.Text);
				bool flag4 = !this.bllSchoolStarsType.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
				if (flag4)
				{
					bool flag5 = this.bllSchoolStarsType.Add(this.modelSchoolStarsType);
					if (flag5)
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',2)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败," + text + "已存在！',0)");
				}
			}
		}

		// Token: 0x040004D8 RID: 1240
		private Guid Id = Guid.Empty;

		// Token: 0x040004D9 RID: 1241
		private ECB.PC.Model.ecb_SchoolStarsType modelSchoolStarsType = new ECB.PC.Model.ecb_SchoolStarsType();

		// Token: 0x040004DA RID: 1242
		private ECB.PC.BLL.ecb_SchoolStarsType bllSchoolStarsType = new ECB.PC.BLL.ecb_SchoolStarsType();

		// Token: 0x040004DB RID: 1243
		protected HtmlForm form1;

		// Token: 0x040004DC RID: 1244
		protected TextBox txtName;

		// Token: 0x040004DD RID: 1245
		protected TextBox txtSort;

		// Token: 0x040004DE RID: 1246
		protected Button btnsubmit;

		// Token: 0x040004DF RID: 1247
		protected Button btncancel;
	}
}
