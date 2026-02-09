using System;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000D RID: 13
	public class jspj_survey_items_edit : AdminCommonJC
	{
		// Token: 0x06000051 RID: 81 RVA: 0x000071E4 File Offset: 0x000053E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00007260 File Offset: 0x00005460
		private void Show()
		{
			base.CheckIsHistory(false);
			this.modelItems = this.bllItems.GetModel(this.id);
			this.txtContents.Text = jspj_survey_items_edit.ToHtml(this.modelItems.content);
			if (this.modelItems.IsEnable)
			{
				this.rbtn_yes.Checked = true;
			}
			else
			{
				this.rbtn_no.Checked = true;
			}
			this.txtOrder.Text = this.modelItems.OrderId.ToString();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007300 File Offset: 0x00005500
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			int num = 99;
			if (!int.TryParse(this.txtOrder.Text.Trim(), out num))
			{
				MessageBox.Show(this, "保存失败：排序必须为数字！");
			}
			else
			{
				if (this.id != Guid.Empty)
				{
					this.modelItems = this.bllItems.GetModel(this.id);
					if (this.bllItems.GetRecordCount(string.Concat(new object[]
					{
						"content='",
						jspj_survey_items_edit.ToText(this.txtContents.Text.Trim()),
						"' and content != '",
						this.modelItems.content,
						"' and ColumnId= '",
						base.modelAreaUser.ColumnID,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "保存失败：该值已存在！");
						return;
					}
					this.modelItems.content = jspj_survey_items_edit.ToText(this.txtContents.Text.Trim());
					if (this.rbtn_yes.Checked)
					{
						this.modelItems.IsEnable = true;
					}
					else
					{
						this.modelItems.IsEnable = false;
					}
					this.modelItems.OrderId = new int?(Convert.ToInt32(this.txtOrder.Text.Trim()));
					this.modelItems.ColumnId = base.modelAreaUser.ColumnID;
					this.modelItems.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelItems.CreateDate = DateTime.Now;
					this.modelItems.CreateUserId = new Guid(base.UserId);
					this.bllItems.Update(this.modelItems);
				}
				else
				{
					if (this.bllItems.GetRecordCount(string.Concat(new object[]
					{
						"content='",
						jspj_survey_items_edit.ToText(this.txtContents.Text.Trim()),
						"' and ColumnId= '",
						base.modelAreaUser.ColumnID,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "保存失败：该值已存在！");
						return;
					}
					this.modelItems = new JSSurvey.Model.jspj_survey_items();
					this.modelItems.Id = Guid.NewGuid();
					this.modelItems.content = jspj_survey_items_edit.ToText(this.txtContents.Text.Trim());
					if (this.rbtn_yes.Checked)
					{
						this.modelItems.IsEnable = true;
					}
					else
					{
						this.modelItems.IsEnable = false;
					}
					this.modelItems.OrderId = new int?(Convert.ToInt32(this.txtOrder.Text.Trim()));
					this.modelItems.ColumnId = base.modelAreaUser.ColumnID;
					this.modelItems.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelItems.CreateDate = DateTime.Now;
					this.modelItems.CreateUserId = new Guid(base.UserId);
					this.bllItems.Add(this.modelItems);
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00007680 File Offset: 0x00005880
		public static string ToText(string htmlString)
		{
			htmlString = Regex.Replace(htmlString, "<", "&lt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, ">", "&gt;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "\\\\", "&quot;", RegexOptions.IgnoreCase);
			htmlString = Regex.Replace(htmlString, "'", "&#39;", RegexOptions.IgnoreCase);
			return htmlString;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000076E0 File Offset: 0x000058E0
		public static string ToHtml(string str)
		{
			str = Regex.Replace(str, "&lt;", "<", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&gt;", ">", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&quot;", "\\\\", RegexOptions.IgnoreCase);
			str = Regex.Replace(str, "&#39;", "'", RegexOptions.IgnoreCase);
			return str;
		}

		// Token: 0x04000083 RID: 131
		private JSSurvey.BLL.jspj_survey_items bllItems = new JSSurvey.BLL.jspj_survey_items();

		// Token: 0x04000084 RID: 132
		private JSSurvey.Model.jspj_survey_items modelItems = new JSSurvey.Model.jspj_survey_items();

		// Token: 0x04000085 RID: 133
		private Guid id = Guid.Empty;

		// Token: 0x04000086 RID: 134
		protected HtmlForm form1;

		// Token: 0x04000087 RID: 135
		protected TextBox txtContents;

		// Token: 0x04000088 RID: 136
		protected Label lblContent;

		// Token: 0x04000089 RID: 137
		protected RadioButton rbtn_yes;

		// Token: 0x0400008A RID: 138
		protected RadioButton rbtn_no;

		// Token: 0x0400008B RID: 139
		protected TextBox txtOrder;

		// Token: 0x0400008C RID: 140
		protected Label lblOrder;

		// Token: 0x0400008D RID: 141
		protected Button btnSubmit;
	}
}
