using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x02000005 RID: 5
	public class jspj_model_level_edit : AdminCommonJC
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00004328 File Offset: 0x00002528
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlModel, new JSSurvey.BLL.jspj_model().GetList("").Tables[0], "", "name", "id", "请选择模型", "");
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
				else
				{
					this.ddlModel.SelectedValue = base.Request.QueryString["modelId"];
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004408 File Offset: 0x00002608
		private void Show()
		{
			base.CheckIsHistory(false);
			this.modelModel_Level = this.bllModel_Level.GetModel(this.id);
			this.ddlModel.SelectedValue = this.modelModel_Level.ModelId.ToString();
			this.txtName.Text = this.modelModel_Level.Name;
			this.txtScore.Text = this.modelModel_Level.Score.ToString();
			this.txtSortId.Text = this.modelModel_Level.SortId.ToString();
			base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('[{\"Path\":\"" + this.modelModel_Level.Icon + "\"}]');</script>");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000044E0 File Offset: 0x000026E0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			int num = 0;
			if (string.IsNullOrEmpty(this.ddlModel.SelectedValue))
			{
				this.ddlModel.Focus();
				MessageBox.Show(this, "请选择模型！");
			}
			else if (!int.TryParse(this.txtScore.Text, out num))
			{
				this.txtScore.Focus();
				MessageBox.Show(this, "分值：请输入整数！");
			}
			else if (!int.TryParse(this.txtSortId.Text, out num))
			{
				this.txtSortId.Focus();
				MessageBox.Show(this, "排序：请输入整数！");
			}
			else
			{
				if (this.id != Guid.Empty)
				{
					this.modelModel_Level = this.bllModel_Level.GetModel(this.id);
					if (this.bllModel_Level.GetRecordCount(string.Concat(new object[]
					{
						"ModelId='",
						this.modelModel_Level.ModelId,
						"' and Name='",
						this.txtName.Text.Trim(),
						"' and Name != '",
						this.modelModel_Level.Name,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "保存失败：该值已存在！");
						return;
					}
					this.modelModel_Level.ModelId = new Guid(this.ddlModel.SelectedValue);
					this.modelModel_Level.Name = this.txtName.Text.Trim();
					this.modelModel_Level.Name = this.txtName.Text.Trim();
					this.modelModel_Level.Score = int.Parse(this.txtScore.Text.Trim());
					this.modelModel_Level.SortId = int.Parse(this.txtSortId.Text.Trim());
					if (!string.IsNullOrEmpty(this.hidUploadFile.Value.ToString()))
					{
						ArrayList arrayList = new JavaScriptSerializer().Deserialize<ArrayList>(this.hidUploadFile.Value);
						foreach (object obj in arrayList)
						{
							Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
							if (dictionary.Keys.Contains("Path"))
							{
								this.modelModel_Level.Icon = dictionary["Path"].ToString();
								break;
							}
						}
					}
					this.bllModel_Level.Update(this.modelModel_Level);
				}
				else
				{
					if (this.bllModel_Level.GetRecordCount(string.Concat(new object[]
					{
						"ModelId='",
						this.modelModel_Level.ModelId,
						"' and Name='",
						this.txtName.Text.Trim(),
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "保存失败：该值已存在！");
						return;
					}
					this.modelModel_Level.Id = Guid.NewGuid();
					this.modelModel_Level.ModelId = new Guid(this.ddlModel.SelectedValue);
					this.modelModel_Level.Name = this.txtName.Text.Trim();
					this.modelModel_Level.Score = int.Parse(this.txtScore.Text.Trim());
					this.modelModel_Level.SortId = int.Parse(this.txtSortId.Text.Trim());
					if (!string.IsNullOrEmpty(this.hidUploadFile.Value.ToString()))
					{
						ArrayList arrayList = new JavaScriptSerializer().Deserialize<ArrayList>(this.hidUploadFile.Value);
						foreach (object obj2 in arrayList)
						{
							Dictionary<string, object> dictionary = (Dictionary<string, object>)obj2;
							if (dictionary.Keys.Contains("Path"))
							{
								this.modelModel_Level.Icon = dictionary["Path"].ToString();
								break;
							}
						}
					}
					this.bllModel_Level.Add(this.modelModel_Level);
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
			}
		}

		// Token: 0x04000012 RID: 18
		private JSSurvey.BLL.jspj_model_level bllModel_Level = new JSSurvey.BLL.jspj_model_level();

		// Token: 0x04000013 RID: 19
		private JSSurvey.Model.jspj_model_level modelModel_Level = new JSSurvey.Model.jspj_model_level();

		// Token: 0x04000014 RID: 20
		private Guid id = Guid.Empty;

		// Token: 0x04000015 RID: 21
		protected HtmlForm form1;

		// Token: 0x04000016 RID: 22
		protected DropDownList ddlModel;

		// Token: 0x04000017 RID: 23
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000018 RID: 24
		protected TextBox txtName;

		// Token: 0x04000019 RID: 25
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400001A RID: 26
		protected TextBox txtScore;

		// Token: 0x0400001B RID: 27
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400001C RID: 28
		protected HiddenField hidUploadFile;

		// Token: 0x0400001D RID: 29
		protected TextBox txtSortId;

		// Token: 0x0400001E RID: 30
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x0400001F RID: 31
		protected Button btnSubmit;
	}
}
