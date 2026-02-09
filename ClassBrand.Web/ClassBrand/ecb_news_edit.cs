using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000018 RID: 24
	public class ecb_news_edit : AdminCommonJC
	{
		// Token: 0x0600009B RID: 155 RVA: 0x0000A1BC File Offset: 0x000083BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.BindType();
				this.hidColumnId.Value = base.modelAreaUser.ColumnID.ToString();
				this.Show();
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A244 File Offset: 0x00008444
		public void Show()
		{
			this.model_News = this.bll_News.GetModel(this.Id);
			if (this.model_News != null)
			{
				this.ddlType.SelectedValue = this.model_News.CategoryId.ToString();
				this.txtTitle.Text = this.model_News.Title;
				this.txtImgPath.Text = this.model_News.ImgUrl;
				this.txtSort.Text = this.model_News.Sort.ToString();
				if (this.model_News.IsTop == 1)
				{
					this.chkTop.Checked = true;
				}
				if (this.model_News.IsSlide == 1)
				{
					this.chkSlide.Checked = true;
				}
				this.txtZhaiYao.Text = this.model_News.ZhaiYao;
				this.txtContents.Text = this.model_News.Content;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A360 File Offset: 0x00008560
		public void BindType()
		{
			DataTable dataTable = new ClassBrand.BLL.ecb_news_category().GetList(0, "ColumnId='" + base.modelAreaUser.ColumnID + "'", "SortId").Tables[0];
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", "-1"));
			int num = 1;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["Depth"].ToString()) >= 2)
				{
					string str = "";
					for (int i = 0; i < Convert.ToInt32(dataRow["Depth"].ToString()) - 1; i++)
					{
						str += "\u3000";
					}
					this.ddlType.Items.Insert(num, new ListItem(str + dataRow["Name"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlType.Items.Insert(num, new ListItem(dataRow["Name"].ToString(), dataRow["Id"].ToString()));
				}
				num++;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A51C File Offset: 0x0000871C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.ddlType.SelectedValue == "-1" || string.IsNullOrEmpty(this.txtTitle.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择新闻类别和填写新闻标题',0)");
			}
			else if (this.Id != Guid.Empty)
			{
				this.model_News = this.bll_News.GetModel(this.Id);
				if (this.model_News != null)
				{
					this.model_News.Title = this.txtTitle.Text.Trim();
					this.model_News.ColumnId = base.modelAreaUser.ColumnID;
					this.model_News.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue);
					if (!string.IsNullOrEmpty(this.hidImageUrl.Value.Trim()))
					{
						this.model_News.ImgUrl = this.hidImageUrl.Value.Trim();
					}
					if (!string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim()))
					{
						this.model_News.ZhaiYao = this.txtZhaiYao.Text.Trim();
					}
					else if (!string.IsNullOrEmpty(this.hidContent.Value))
					{
						if (this.hidContent.Value.Length > 255)
						{
							this.model_News.ZhaiYao = this.hidContent.Value.Substring(0, 255);
						}
						else
						{
							this.model_News.ZhaiYao = this.hidContent.Value;
						}
					}
					if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()))
					{
						this.model_News.Content = this.txtContents.Text.Trim();
					}
					this.model_News.UpdateTime = new DateTime?(DateTime.Now);
					this.model_News.UpdateUser = new Guid(base.UserId);
					if (!string.IsNullOrEmpty(this.txtSort.Text.Trim()))
					{
						this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
					}
					if (this.chkTop.Checked)
					{
						this.model_News.IsTop = 1;
					}
					else
					{
						this.model_News.IsTop = 0;
					}
					if (this.chkSlide.Checked)
					{
						this.model_News.IsSlide = 1;
					}
					else
					{
						this.model_News.IsSlide = 0;
					}
					if (this.bll_News.Update(this.model_News))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
			else
			{
				this.model_News = new ClassBrand.Model.ecb_news();
				this.model_News.Title = this.txtTitle.Text.Trim();
				this.model_News.ColumnId = base.modelAreaUser.ColumnID;
				this.model_News.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue);
				if (!string.IsNullOrEmpty(this.hidImageUrl.Value.Trim()))
				{
					this.model_News.ImgUrl = this.hidImageUrl.Value.Trim();
				}
				if (!string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim()))
				{
					this.model_News.ZhaiYao = this.txtZhaiYao.Text.Trim();
				}
				else if (!string.IsNullOrEmpty(this.hidContent.Value))
				{
					if (this.hidContent.Value.Length > 125)
					{
						this.model_News.ZhaiYao = this.hidContent.Value.Substring(0, 125);
					}
					else
					{
						this.model_News.ZhaiYao = this.hidContent.Value;
					}
				}
				if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()))
				{
					this.model_News.Content = this.txtContents.Text.Trim();
				}
				this.model_News.Author = new Guid(base.UserId);
				this.model_News.AddTime = DateTime.Now;
				this.model_News.UpdateUser = Guid.Empty;
				if (!string.IsNullOrEmpty(this.txtSort.Text.Trim()))
				{
					this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
				}
				if (this.chkTop.Checked)
				{
					this.model_News.IsTop = 1;
				}
				else
				{
					this.model_News.IsTop = 0;
				}
				if (this.chkSlide.Checked)
				{
					this.model_News.IsSlide = 1;
				}
				else
				{
					this.model_News.IsSlide = 0;
				}
				if (this.bll_News.Add(this.model_News))
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x04000108 RID: 264
		private ClassBrand.Model.ecb_news model_News = new ClassBrand.Model.ecb_news();

		// Token: 0x04000109 RID: 265
		private ClassBrand.BLL.ecb_news bll_News = new ClassBrand.BLL.ecb_news();

		// Token: 0x0400010A RID: 266
		public Guid Id = Guid.Empty;

		// Token: 0x0400010B RID: 267
		protected HtmlForm form1;

		// Token: 0x0400010C RID: 268
		protected DropDownList ddlType;

		// Token: 0x0400010D RID: 269
		protected TextBox txtTitle;

		// Token: 0x0400010E RID: 270
		protected TextBox txtImgPath;

		// Token: 0x0400010F RID: 271
		protected HtmlInputFile uploadify;

		// Token: 0x04000110 RID: 272
		protected HiddenField hidColumnId;

		// Token: 0x04000111 RID: 273
		protected HiddenField hidImageUrl;

		// Token: 0x04000112 RID: 274
		protected TextBox txtSort;

		// Token: 0x04000113 RID: 275
		protected CheckBox chkTop;

		// Token: 0x04000114 RID: 276
		protected CheckBox chkSlide;

		// Token: 0x04000115 RID: 277
		protected TextBox txtZhaiYao;

		// Token: 0x04000116 RID: 278
		protected TextBox txtContents;

		// Token: 0x04000117 RID: 279
		protected HiddenField hidContent;

		// Token: 0x04000118 RID: 280
		protected Button btnSave;
	}
}
