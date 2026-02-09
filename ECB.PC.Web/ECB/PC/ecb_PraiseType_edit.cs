using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000047 RID: 71
	public class ecb_PraiseType_edit : AdminCommonJC
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0001FBA8 File Offset: 0x0001DDA8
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

		// Token: 0x060001B6 RID: 438 RVA: 0x0001FC10 File Offset: 0x0001DE10
		private void Show()
		{
			DataSet list = this.bllPraiseType.GetList(string.Concat(new string[]
			{
				" ColumnId='",
				base.modelAreaUser.ColumnID.ToString(),
				"' and ParentId='",
				Guid.Empty.ToString(),
				"'"
			}));
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "Name";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelPraiseType = this.bllPraiseType.GetModel(this.Id);
				bool flag2 = this.modelPraiseType != null;
				if (flag2)
				{
					bool flag3 = string.IsNullOrEmpty(base.Request.QueryString["type"]);
					if (flag3)
					{
						this.txtName.Text = StringHelper.ToHtml(this.modelPraiseType.Name);
						this.ddlParent.SelectedValue = this.modelPraiseType.ParentId.ToString();
						string str = string.Concat(new string[]
						{
							"[{\"Path\":\"",
							this.modelPraiseType.ImgPath,
							"\",\"Name\":\"",
							this.modelPraiseType.Name,
							"\"}]"
						});
						this.ImgName = this.modelPraiseType.Name.ToString();
						base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + str + "');</script>");
					}
					else
					{
						this.ddlParent.SelectedValue = this.Id.ToString();
					}
				}
			}
			this.ddlParent.Enabled = false;
			this.ddlParent.Items.Insert(0, new ListItem("==顶级==", "0"));
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001FE2C File Offset: 0x0001E02C
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string text = StringHelper.ToText(this.txtName.Text.Trim());
			text = StringHelper.FilterIllegalWords(text);
			List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["type"]);
			if (flag)
			{
				bool flag2 = this.Id != Guid.Empty;
				if (flag2)
				{
					this.modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = text;
					this.modelPraiseType.ParentId = this.Id;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag3 = list != null && list.Count > 0;
					if (flag3)
					{
						using (List<FileName>.Enumerator enumerator = list.GetEnumerator())
						{
							if (enumerator.MoveNext())
							{
								FileName fileName = enumerator.Current;
								this.modelPraiseType.ImgPath = fileName.Path;
							}
						}
					}
					bool flag4 = !this.bllPraiseType.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag4)
					{
						bool flag5 = this.bllPraiseType.UP_Add(this.modelPraiseType);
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
			else
			{
				bool flag6 = this.Id == Guid.Empty;
				if (flag6)
				{
					this.modelPraiseType.ID = Guid.NewGuid();
					this.modelPraiseType.Name = text;
					this.modelPraiseType.ParentId = Guid.Empty;
					this.modelPraiseType.ColumnId = base.modelAreaUser.ColumnID;
					this.modelPraiseType.ColumnPath = base.modelAreaUser.ColumnPath;
					foreach (FileName fileName2 in list)
					{
						this.modelPraiseType.ImgPath = fileName2.Path;
					}
					bool flag7 = !this.bllPraiseType.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag7)
					{
						bool flag8 = this.bllPraiseType.UP_Add(this.modelPraiseType);
						if (flag8)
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
				else
				{
					this.modelPraiseType = this.bllPraiseType.GetModel(this.Id);
					this.modelPraiseType.Name = text;
					foreach (FileName fileName3 in list)
					{
						this.modelPraiseType.ImgPath = fileName3.Path;
					}
					bool flag9 = !this.bllPraiseType.ExistsbyBname(base.modelAreaUser.ColumnID, text, this.Id);
					if (flag9)
					{
						bool flag10 = this.bllPraiseType.Update(this.modelPraiseType);
						if (flag10)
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
		}

		// Token: 0x040003D0 RID: 976
		private Guid Id = Guid.Empty;

		// Token: 0x040003D1 RID: 977
		public string ImgName = "";

		// Token: 0x040003D2 RID: 978
		private ECB.PC.Model.Ecb_PraiseType modelPraiseType = new ECB.PC.Model.Ecb_PraiseType();

		// Token: 0x040003D3 RID: 979
		private ECB.PC.BLL.Ecb_PraiseType bllPraiseType = new ECB.PC.BLL.Ecb_PraiseType();

		// Token: 0x040003D4 RID: 980
		protected HtmlForm form1;

		// Token: 0x040003D5 RID: 981
		protected DropDownList ddlParent;

		// Token: 0x040003D6 RID: 982
		protected TextBox txtName;

		// Token: 0x040003D7 RID: 983
		protected HiddenField hidUploadFile;

		// Token: 0x040003D8 RID: 984
		protected Button btnsubmit;

		// Token: 0x040003D9 RID: 985
		protected Button btncancel;

		// Token: 0x040003DA RID: 986
		protected HiddenField hidNum;
	}
}
