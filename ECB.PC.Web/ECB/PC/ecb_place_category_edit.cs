using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000041 RID: 65
	public class ecb_place_category_edit : AdminCommonJC
	{
		// Token: 0x0600018E RID: 398 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				this.Id = Guid.Parse(base.Request.QueryString["Id"]);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Show();
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		public void Show()
		{
			this.model = this.bll.GetModel(this.Id);
			bool flag = this.model != null;
			if (flag)
			{
				this.txtCategoryName.Text = this.model.CategoryName;
				this.txtCategoryCode.Text = this.model.CategoryCode;
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001DD38 File Offset: 0x0001BF38
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model = this.bll.GetModel(this.Id);
				this.model.CategoryName = StringHelper.FilterIllegalWords(this.txtCategoryName.Text.Trim());
				this.model.CategoryCode = StringHelper.FilterIllegalWords(this.txtCategoryCode.Text.Trim());
				ECB.PC.BLL.ecb_place_category ecb_place_category = this.bll;
				string[] array = new string[5];
				array[0] = "Id!='";
				int num = 1;
				Guid id = this.Id;
				array[num] = id.ToString();
				array[2] = "' and CategoryName='";
				array[3] = this.txtCategoryName.Text.Trim();
				array[4] = "'";
				bool flag2 = ecb_place_category.GetRecordCount(string.Concat(array)) > 0;
				if (flag2)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryName.Text.Trim() + "已存在！');</script>");
				}
				else
				{
					ECB.PC.BLL.ecb_place_category ecb_place_category2 = this.bll;
					string[] array2 = new string[5];
					array2[0] = "Id!='";
					int num2 = 1;
					id = this.Id;
					array2[num2] = id.ToString();
					array2[2] = "' and CategoryCode='";
					array2[3] = this.txtCategoryCode.Text.Trim();
					array2[4] = "'";
					bool flag3 = ecb_place_category2.GetRecordCount(string.Concat(array2)) > 0;
					if (flag3)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryCode.Text.Trim() + "已存在！');</script>");
					}
					else
					{
						bool flag4 = this.bll.Update(this.model);
						if (flag4)
						{
							MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
						}
					}
				}
			}
			else
			{
				this.model = new ECB.PC.Model.ecb_place_category();
				this.model.Id = Guid.NewGuid();
				this.model.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model.CategoryName = StringHelper.FilterIllegalWords(this.txtCategoryName.Text.Trim());
				this.model.CategoryCode = StringHelper.FilterIllegalWords(this.txtCategoryCode.Text.Trim());
				bool flag5 = this.bll.GetRecordCount("CategoryName='" + this.txtCategoryName.Text.Trim() + "'") == 0;
				if (flag5)
				{
					bool flag6 = this.bll.GetRecordCount("CategoryCode='" + this.txtCategoryCode.Text.Trim() + "'") == 0;
					if (flag6)
					{
						bool flag7 = this.bll.Add(this.model);
						if (flag7)
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryCode.Text.Trim() + "已存在！');</script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtCategoryName.Text.Trim() + "已存在！');</script>");
				}
			}
		}

		// Token: 0x04000377 RID: 887
		private ECB.PC.Model.ecb_place_category model = new ECB.PC.Model.ecb_place_category();

		// Token: 0x04000378 RID: 888
		private ECB.PC.BLL.ecb_place_category bll = new ECB.PC.BLL.ecb_place_category();

		// Token: 0x04000379 RID: 889
		private Guid Id = Guid.Empty;

		// Token: 0x0400037A RID: 890
		protected HtmlForm form1;

		// Token: 0x0400037B RID: 891
		protected TextBox txtCategoryName;

		// Token: 0x0400037C RID: 892
		protected TextBox txtCategoryCode;

		// Token: 0x0400037D RID: 893
		protected Button btnSubmit;

		// Token: 0x0400037E RID: 894
		protected Button btncancel;
	}
}
