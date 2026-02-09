using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003A RID: 58
	public class ecb_news_edit : AdminCommonJC
	{
		// Token: 0x06000155 RID: 341 RVA: 0x00019404 File Offset: 0x00017604
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				DataTable dataSource = new YunEdu.BLL.BM_Areas().GetList("ColumnPath like '" + base.modelAreaUser.ColumnPath + "%' and IsSchool>0").Tables[0];
				this.ddlSchool.DataSource = dataSource;
				this.ddlSchool.DataTextField = "AreaName";
				this.ddlSchool.DataValueField = "ColumnID";
				this.ddlSchool.DataBind();
				this.BindType();
				this.Show();
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00019504 File Offset: 0x00017704
		public void Show()
		{
			this.model_News = this.bll_News.GetModel(this.Id);
			bool flag = this.model_News != null;
			if (flag)
			{
				this.ddlType.SelectedValue = this.model_News.CategoryId.ToString() + "-" + this.model_News.ColumnId.ToString();
				this.txtTitle.Text = this.model_News.Title;
				StringBuilder stringBuilder = new StringBuilder();
				bool flag2 = !string.IsNullOrEmpty(this.model_News.ImgUrl);
				if (flag2)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"{\"path\":\"",
						this.model_News.ImgUrl,
						"\",\"thumb\":\"",
						this.model_News.ImgUrl,
						"\",\"ext\":\"",
						this.model_News.ImgUrl.ToString().Substring(this.model_News.ImgUrl.LastIndexOf('.') + 1),
						"\",\"name\":\"",
						Regex.Split(this.model_News.ImgUrl, "//", RegexOptions.IgnoreCase)[0],
						"\"}"
					}));
					this.hfldFileJSON.Value = stringBuilder.ToString();
				}
				this.txtSort.Text = this.model_News.Sort.ToString();
				bool flag3 = this.model_News.IsTop == 1;
				if (flag3)
				{
					this.chkTop.Checked = true;
				}
				bool flag4 = this.model_News.IsSlide == 1;
				if (flag4)
				{
					this.chkSlide.Checked = true;
				}
				bool flag5 = this.model_News.IsShowECB == 1;
				if (flag5)
				{
					this.chkShowECB.Checked = true;
				}
				this.txtZhaiYao.Text = this.model_News.ZhaiYao;
				this.txtContents.Text = this.model_News.Content;
				this.ddlSchool.SelectedValue = this.model_News.ColumnId.ToString();
				this.ddlSchool.Enabled = false;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00019744 File Offset: 0x00017944
		public void BindType()
		{
			DataTable dataTable = new ECB.PC.BLL.ecb_news_category().GetList(0, "ColumnPath like '" + base.modelAreaUser.ColumnPath + "%'", "ColumnId,SortId").Tables[0];
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", "-1"));
			int num = 1;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = Convert.ToInt32(dataRow["Depth"].ToString()) >= 2;
				if (flag)
				{
					string str = "";
					for (int i = 0; i < Convert.ToInt32(dataRow["Depth"].ToString()) - 1; i++)
					{
						str += "\u3000";
					}
					this.ddlType.Items.Insert(num, new ListItem(str + dataRow["Name"].ToString(), dataRow["Id"].ToString() + "-" + dataRow["ColumnId"].ToString()));
				}
				else
				{
					this.ddlType.Items.Insert(num, new ListItem(dataRow["Name"].ToString(), dataRow["Id"].ToString() + "-" + dataRow["ColumnId"].ToString()));
				}
				num++;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00019924 File Offset: 0x00017B24
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = this.ddlType.SelectedValue == "-1" || string.IsNullOrEmpty(this.txtTitle.Text.Trim());
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择新闻类别和填写新闻标题',0)");
			}
			else
			{
				bool flag2 = this.Id != Guid.Empty;
				if (flag2)
				{
					this.model_News = this.bll_News.GetModel(this.Id);
					bool flag3 = this.model_News != null;
					if (flag3)
					{
						this.model_News.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text.Trim());
						this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue.Split(new char[]
						{
							'-'
						})[0]);
						List<WorksFileName> list = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hfldFileJSON.Value);
						bool flag4 = list.Count > 0 && !string.IsNullOrEmpty(list[0].Path);
						if (flag4)
						{
							this.model_News.ImgUrl = list[0].Path.Trim();
						}
						else
						{
							this.model_News.ImgUrl = "";
						}
						bool flag5 = !string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim());
						if (flag5)
						{
							this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.txtZhaiYao.Text.Trim());
						}
						else
						{
							bool flag6 = !string.IsNullOrEmpty(this.hidContent.Value);
							if (flag6)
							{
								bool flag7 = this.hidContent.Value.Length > 255;
								if (flag7)
								{
									this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.hidContent.Value).Substring(0, 255);
								}
								else
								{
									this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.hidContent.Value);
								}
							}
						}
						bool flag8 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
						if (flag8)
						{
							this.model_News.Content = StringHelper.FilterIllegalWords(this.txtContents.Text.Trim());
						}
						this.model_News.UpdateTime = new DateTime?(DateTime.Now);
						this.model_News.UpdateUser = new Guid(base.UserId);
						bool flag9 = !string.IsNullOrEmpty(this.txtSort.Text.Trim());
						if (flag9)
						{
							this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
						}
						bool @checked = this.chkTop.Checked;
						if (@checked)
						{
							this.model_News.IsTop = 1;
						}
						else
						{
							this.model_News.IsTop = 0;
						}
						bool checked2 = this.chkSlide.Checked;
						if (checked2)
						{
							this.model_News.IsSlide = 1;
						}
						else
						{
							this.model_News.IsSlide = 0;
						}
						bool checked3 = this.chkShowECB.Checked;
						if (checked3)
						{
							this.model_News.IsShowECB = 1;
						}
						else
						{
							this.model_News.IsShowECB = 0;
						}
						bool flag10 = this.bll_News.Update(this.model_News);
						if (flag10)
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
					this.model_News = new ECB.PC.Model.ecb_news();
					this.model_News.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text.Trim());
					this.model_News.ColumnId = Convert.ToInt32(this.ddlSchool.SelectedValue);
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.ddlSchool.SelectedValue));
					bool flag11 = model != null;
					if (flag11)
					{
						this.model_News.ColumnPath = model.ColumnPath;
					}
					this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue.Split(new char[]
					{
						'-'
					})[0]);
					List<WorksFileName> list2 = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hfldFileJSON.Value);
					bool flag12 = list2.Count > 0 && !string.IsNullOrEmpty(list2[0].Path);
					if (flag12)
					{
						this.model_News.ImgUrl = list2[0].Path.Trim();
					}
					bool flag13 = !string.IsNullOrEmpty(this.txtZhaiYao.Text.Trim());
					if (flag13)
					{
						this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.txtZhaiYao.Text.Trim());
					}
					else
					{
						bool flag14 = !string.IsNullOrEmpty(this.hidContent.Value);
						if (flag14)
						{
							bool flag15 = this.hidContent.Value.Length > 125;
							if (flag15)
							{
								this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.hidContent.Value).Substring(0, 125);
							}
							else
							{
								this.model_News.ZhaiYao = StringHelper.FilterIllegalWords(this.hidContent.Value);
							}
						}
					}
					bool flag16 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
					if (flag16)
					{
						this.model_News.Content = StringHelper.FilterIllegalWords(this.txtContents.Text.Trim());
					}
					this.model_News.Author = new Guid(base.UserId);
					this.model_News.AddTime = DateTime.Now;
					this.model_News.UpdateUser = Guid.Empty;
					bool flag17 = !string.IsNullOrEmpty(this.txtSort.Text.Trim());
					if (flag17)
					{
						this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
					}
					bool checked4 = this.chkTop.Checked;
					if (checked4)
					{
						this.model_News.IsTop = 1;
					}
					else
					{
						this.model_News.IsTop = 0;
					}
					bool checked5 = this.chkSlide.Checked;
					if (checked5)
					{
						this.model_News.IsSlide = 1;
					}
					else
					{
						this.model_News.IsSlide = 0;
					}
					bool checked6 = this.chkShowECB.Checked;
					if (checked6)
					{
						this.model_News.IsShowECB = 1;
					}
					else
					{
						this.model_News.IsShowECB = 0;
					}
					bool flag18 = this.bll_News.Add(this.model_News);
					if (flag18)
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
		}

		// Token: 0x04000311 RID: 785
		private ECB.PC.Model.ecb_news model_News = new ECB.PC.Model.ecb_news();

		// Token: 0x04000312 RID: 786
		private ECB.PC.BLL.ecb_news bll_News = new ECB.PC.BLL.ecb_news();

		// Token: 0x04000313 RID: 787
		public Guid Id = Guid.Empty;

		// Token: 0x04000314 RID: 788
		protected HtmlForm form1;

		// Token: 0x04000315 RID: 789
		protected DropDownList ddlSchool;

		// Token: 0x04000316 RID: 790
		protected DropDownList ddlType;

		// Token: 0x04000317 RID: 791
		protected TextBox txtTitle;

		// Token: 0x04000318 RID: 792
		protected HtmlInputHidden hfldFileJSON;

		// Token: 0x04000319 RID: 793
		protected TextBox txtSort;

		// Token: 0x0400031A RID: 794
		protected CheckBox chkTop;

		// Token: 0x0400031B RID: 795
		protected CheckBox chkSlide;

		// Token: 0x0400031C RID: 796
		protected CheckBox chkShowECB;

		// Token: 0x0400031D RID: 797
		protected TextBox txtZhaiYao;

		// Token: 0x0400031E RID: 798
		protected TextBox txtContents;

		// Token: 0x0400031F RID: 799
		protected HiddenField hidContent;

		// Token: 0x04000320 RID: 800
		protected Button btnSave;
	}
}
