using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000017 RID: 23
	public class ecb_news_category_list : AdminCommonJC
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000099E4 File Offset: 0x00007BE4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindShowCount();
				this.BindLevel();
				this.Bind();
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009A14 File Offset: 0x00007C14
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlShowCount.SelectedValue);
			string text = "ecb_news_category ";
			string showField = " *";
			string orderField = "SortId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, this.strWhere(), orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00009AA8 File Offset: 0x00007CA8
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.ddlLevel.SelectedValue))
			{
				stringBuilder.Append(" and CategoryPath+'|' like '" + DataSecurity.FilteSQLStrAll(this.ddlLevel.SelectedValue) + "|%'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				DataTable dataTable = this.bll_news_category.GetList("(charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0)").Tables[0];
				stringBuilder.Append(" and ((charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0)");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						" or (charindex(CategoryPath,'",
						dataRow["CategoryPath"],
						"')>0)  or CategoryPath like '",
						dataRow["CategoryPath"],
						"|%'"
					}));
				}
				stringBuilder.AppendFormat(" or Id in(select b.ParentId from ecb_news_category b where (charindex('{0}',Name)>0)))", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00009C84 File Offset: 0x00007E84
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00009D14 File Offset: 0x00007F14
		private void BindLevel()
		{
			DataTable dt = this.bll_news_category.GetTypesByDepth(base.modelAreaUser.ColumnID, 1).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlLevel, dt, "", "Name", "CategoryPath", "所有类型", "");
			foreach (object obj in this.ddlLevel.Items)
			{
				ListItem listItem = (ListItem)obj;
				string text = StringHelper.ToHtml(listItem.Text);
				if (text.Length > 15)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00009E04 File Offset: 0x00008004
		public string NewsCategoryName(string Name, int CategoryDepth)
		{
			string text = null;
			if (CategoryDepth == 1)
			{
				text = Name;
			}
			else if (CategoryDepth >= 2)
			{
				string str = null;
				for (int i = 0; i < CategoryDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				text = str + Name;
			}
			if (text.Length > 50)
			{
				text.Substring(0, 50);
			}
			return text;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00009E84 File Offset: 0x00008084
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int num = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
			if (e.CommandName == "Up")
			{
				this.bll_news_category.MoveUp(num);
				this.Bind();
			}
			else if (e.CommandName == "Down")
			{
				this.bll_news_category.MoveDown(num);
				this.Bind();
			}
			if (e.CommandName == "Del")
			{
				if (this.bll_news_category.GetRecordCount(string.Format("ParentId={0}", num)) > 0)
				{
					MessageBox.ResponseScript(this, "showMessage('false','存在子节点，请先清空子节点！',0)");
				}
				else if (this.bll_news.GetList(string.Concat(new object[]
				{
					"CategoryId = '",
					num,
					"' AND  ColumnId = '",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.ResponseScript(this, "showMessage('false','该栏目下存在新闻，请删除新闻列表中的数据后再删除栏目！',0)");
				}
				else if (this.bll_news_category.Delete(num))
				{
					MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',2)");
				}
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A025 File Offset: 0x00008225
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000A02F File Offset: 0x0000822F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000A03C File Offset: 0x0000823C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = e.Row.FindControl("lbDel") as LinkButton;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				this.model_news_category = this.bll_news_category.GetModel(int.Parse(dataRowView["Id"].ToString()));
				if (this.bll_news_category.GetRecordCount(" ParentId=" + dataRowView["Id"]) > 0)
				{
					linkButton3.Visible = false;
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A17C File Offset: 0x0000837C
		protected void ddlLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A186 File Offset: 0x00008386
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040000FC RID: 252
		private ClassBrand.Model.ecb_news_category model_news_category = new ClassBrand.Model.ecb_news_category();

		// Token: 0x040000FD RID: 253
		private ClassBrand.BLL.ecb_news_category bll_news_category = new ClassBrand.BLL.ecb_news_category();

		// Token: 0x040000FE RID: 254
		private ClassBrand.BLL.ecb_news bll_news = new ClassBrand.BLL.ecb_news();

		// Token: 0x040000FF RID: 255
		protected HtmlForm form1;

		// Token: 0x04000100 RID: 256
		protected Panel pnlPage;

		// Token: 0x04000101 RID: 257
		protected Panel PnlJSearch;

		// Token: 0x04000102 RID: 258
		protected DropDownList ddlShowCount;

		// Token: 0x04000103 RID: 259
		protected DropDownList ddlLevel;

		// Token: 0x04000104 RID: 260
		protected TextBox txtKeywords;

		// Token: 0x04000105 RID: 261
		protected Button btnSearch;

		// Token: 0x04000106 RID: 262
		protected GridView gvInfo;

		// Token: 0x04000107 RID: 263
		protected AspNetPager AspNetPager1;
	}
}
