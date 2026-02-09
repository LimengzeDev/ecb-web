using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000E RID: 14
	public class jspj_survey_items_list : AdminCommonJC
	{
		// Token: 0x06000057 RID: 87 RVA: 0x0000776C File Offset: 0x0000596C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000077A0 File Offset: 0x000059A0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000077E0 File Offset: 0x000059E0
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllItems.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("jspj_survey_items", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "ColumnId,OrderId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000785C File Offset: 0x00005A5C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId= '" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',[content])>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000078D5 File Offset: 0x00005AD5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000078DF File Offset: 0x00005ADF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000078EC File Offset: 0x00005AEC
		protected void imgbtnEnable_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				this.modelItems = this.bllItems.GetModel(new Guid(e.CommandArgument.ToString()));
				if (this.modelItems != null && !this.modelItems.IsEnable)
				{
					this.modelItems.IsEnable = true;
					this.bllItems.Update(this.modelItems);
					this.lblMsg.Text = "项目【" + this.modelItems.content + "】启用成功";
					this.Bind();
				}
				else if (this.modelItems != null && this.modelItems.IsEnable)
				{
					this.modelItems.IsEnable = false;
					this.bllItems.Update(this.modelItems);
					this.lblMsg.Text = "项目【" + this.modelItems.content + "】取消成功";
					this.Bind();
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007A0C File Offset: 0x00005C0C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelItems = this.bllItems.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelItems != null)
					{
						if (new JSSurvey.BLL.jspj_survey_detail().Exists("ItemId", this.modelItems.Id))
						{
							stringBuilder.Append("项目【" + this.modelItems.content + "】已经存在学生评价,不可删除<br/>");
						}
						else
						{
							stringBuilder.Append("项目【" + this.modelItems.content + "】删除成功<br/>");
							this.bllItems.Delete(this.modelItems.Id);
						}
					}
				}
			}
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007BAC File Offset: 0x00005DAC
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelItems = this.bllItems.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelItems != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelItems.OrderId = new int?(value);
						this.bllItems.Update(this.modelItems);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007CB8 File Offset: 0x00005EB8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				bool flag = (bool)DataBinder.Eval(e.Row.DataItem, "IsEnable");
				ImageButton imageButton = e.Row.FindControl("imgbtnEnable") as ImageButton;
				if (imageButton != null)
				{
					if (!flag)
					{
						imageButton.ToolTip = "点击启用该项目";
						imageButton.OnClientClick = "return confirm('启用该项目？');";
					}
					else
					{
						imageButton.ToolTip = "点击取消启用该项目";
						imageButton.OnClientClick = "return confirm('确认取消 该项目？');";
					}
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007D54 File Offset: 0x00005F54
		protected void btnAddEnable_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelItems = this.bllItems.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelItems != null)
					{
						if (!this.modelItems.IsEnable)
						{
							stringBuilder.Append("项目【" + this.modelItems.content + "】启用成功<br/>");
							this.modelItems.IsEnable = true;
							this.bllItems.Update(this.modelItems);
						}
					}
				}
			}
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007EB4 File Offset: 0x000060B4
		protected void btnCancelEnable_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelItems = this.bllItems.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelItems != null)
					{
						if (this.modelItems.IsEnable)
						{
							stringBuilder.Append("项目【" + this.modelItems.content + "】取消启用<br/>");
							this.modelItems.IsEnable = false;
							this.bllItems.Update(this.modelItems);
						}
					}
				}
			}
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x0400008E RID: 142
		private JSSurvey.BLL.jspj_survey_items bllItems = new JSSurvey.BLL.jspj_survey_items();

		// Token: 0x0400008F RID: 143
		private JSSurvey.Model.jspj_survey_items modelItems = new JSSurvey.Model.jspj_survey_items();

		// Token: 0x04000090 RID: 144
		protected HtmlForm form1;

		// Token: 0x04000091 RID: 145
		protected Panel pnlSearch;

		// Token: 0x04000092 RID: 146
		protected TextBox txtKeywords;

		// Token: 0x04000093 RID: 147
		protected Button btnSearch;

		// Token: 0x04000094 RID: 148
		protected HtmlInputButton btnAdd;

		// Token: 0x04000095 RID: 149
		protected Button btnDel;

		// Token: 0x04000096 RID: 150
		protected Button btnSort;

		// Token: 0x04000097 RID: 151
		protected Button btnAddEnable;

		// Token: 0x04000098 RID: 152
		protected Button btnCancelEnable;

		// Token: 0x04000099 RID: 153
		protected GridView gvInfo;

		// Token: 0x0400009A RID: 154
		protected Panel pnlButtons;

		// Token: 0x0400009B RID: 155
		protected AspNetPager AspNetPager1;

		// Token: 0x0400009C RID: 156
		protected Label lblMsg;
	}
}
