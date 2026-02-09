using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000036 RID: 54
	public class ecb_mp_help_edit : AdminCommonJC
	{
		// Token: 0x06000134 RID: 308 RVA: 0x00017A4C File Offset: 0x00015C4C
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
				this.BindType();
				this.Show();
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00017AE4 File Offset: 0x00015CE4
		public void Show()
		{
			this.model_News = this.bll_News.GetModel(this.Id);
			bool flag = this.model_News != null;
			if (flag)
			{
				this.ddlType.SelectedValue = this.model_News.CategoryId.ToString();
				this.txtTitle.Text = this.model_News.Title;
				this.txtSort.Text = this.model_News.Sort.ToString();
				this.txtContents.Text = this.model_News.Content;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00017B84 File Offset: 0x00015D84
		public void BindType()
		{
			DataTable dataTable = new ECB.PC.BLL.ecb_news_category().GetList(0, "ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'", "SortId").Tables[0];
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
					this.ddlType.Items.Insert(num, new ListItem(str + dataRow["Name"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlType.Items.Insert(num, new ListItem(dataRow["Name"].ToString(), dataRow["Id"].ToString()));
				}
				num++;
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00017D40 File Offset: 0x00015F40
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = this.ddlType.SelectedValue == "-1" || string.IsNullOrEmpty(this.txtTitle.Text.Trim());
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择帮助中心类别和填写标题',0)");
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
						this.model_News.Title = this.txtTitle.Text.Trim();
						this.model_News.ColumnId = base.modelAreaUser.ColumnID;
						this.model_News.ColumnPath = base.modelAreaUser.ColumnPath;
						this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue);
						bool flag4 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
						if (flag4)
						{
							this.model_News.Content = this.txtContents.Text.Trim();
						}
						this.model_News.UpdateTime = new DateTime?(DateTime.Now);
						this.model_News.UpdateUser = new Guid(base.UserId);
						bool flag5 = !string.IsNullOrEmpty(this.txtSort.Text.Trim());
						if (flag5)
						{
							this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
						}
						bool flag6 = this.bll_News.Update(this.model_News);
						if (flag6)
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
					this.model_News.Title = this.txtTitle.Text.Trim();
					this.model_News.ColumnId = base.modelAreaUser.ColumnID;
					this.model_News.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_News.CategoryId = Convert.ToInt32(this.ddlType.SelectedValue);
					bool flag7 = !string.IsNullOrEmpty(this.txtContents.Text.Trim());
					if (flag7)
					{
						this.model_News.Content = this.txtContents.Text.Trim();
					}
					this.model_News.Author = new Guid(base.UserId);
					this.model_News.AddTime = DateTime.Now;
					this.model_News.UpdateUser = Guid.Empty;
					this.model_News.UpdateTime = new DateTime?(DateTime.Now);
					this.model_News.UpdateUser = new Guid(base.UserId);
					bool flag8 = !string.IsNullOrEmpty(this.txtSort.Text.Trim());
					if (flag8)
					{
						this.model_News.Sort = Convert.ToInt32(this.txtSort.Text.Trim());
					}
					bool flag9 = this.bll_News.Add(this.model_News);
					if (flag9)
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

		// Token: 0x040002E3 RID: 739
		private ECB.PC.Model.ecb_news model_News = new ECB.PC.Model.ecb_news();

		// Token: 0x040002E4 RID: 740
		private ECB.PC.BLL.ecb_news bll_News = new ECB.PC.BLL.ecb_news();

		// Token: 0x040002E5 RID: 741
		public Guid Id = Guid.Empty;

		// Token: 0x040002E6 RID: 742
		protected HtmlForm form1;

		// Token: 0x040002E7 RID: 743
		protected DropDownList ddlType;

		// Token: 0x040002E8 RID: 744
		protected TextBox txtTitle;

		// Token: 0x040002E9 RID: 745
		protected TextBox txtSort;

		// Token: 0x040002EA RID: 746
		protected TextBox txtContents;

		// Token: 0x040002EB RID: 747
		protected HiddenField hidContent;

		// Token: 0x040002EC RID: 748
		protected Button btnSave;
	}
}
