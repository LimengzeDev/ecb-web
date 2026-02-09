using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000039 RID: 57
	public class ecb_news_category_list : AdminCommonJC
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00018C50 File Offset: 0x00016E50
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindShowCount();
				this.BindLevel();
				this.Bind();
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00018C84 File Offset: 0x00016E84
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

		// Token: 0x0600014A RID: 330 RVA: 0x00018D18 File Offset: 0x00016F18
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.ddlLevel.SelectedValue);
			if (flag)
			{
				stringBuilder.Append(" and CategoryPath+'|' like '" + DataSecurity.FilteSQLStrAll(this.ddlLevel.SelectedValue) + "|%'");
			}
			bool flag2 = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag2)
			{
				DataTable dataTable = this.bll_news_category.GetList("(charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0)").Tables[0];
				stringBuilder.Append(" and ((charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0)");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					StringBuilder stringBuilder2 = stringBuilder;
					string[] array = new string[5];
					array[0] = " or (charindex(CategoryPath,'";
					int num = 1;
					object obj2 = dataRow["CategoryPath"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = "')>0)  or CategoryPath like '";
					int num2 = 3;
					object obj3 = dataRow["CategoryPath"];
					array[num2] = ((obj3 != null) ? obj3.ToString() : null);
					array[4] = "|%'";
					stringBuilder2.Append(string.Concat(array));
				}
				stringBuilder.AppendFormat(" or Id in(select b.ParentId from ecb_news_category b where (charindex('{0}',Name)>0)))", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00018F00 File Offset: 0x00017100
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00018F90 File Offset: 0x00017190
		private void BindLevel()
		{
			DataTable dt = this.bll_news_category.GetTypesByDepth(base.modelAreaUser.ColumnID, 1).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlLevel, dt, "", "Name", "CategoryPath", "所有类型", "");
			foreach (object obj in this.ddlLevel.Items)
			{
				ListItem listItem = (ListItem)obj;
				string text = StringHelper.ToHtml(listItem.Text);
				bool flag = text.Length > 15;
				if (flag)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00019070 File Offset: 0x00017270
		public string NewsCategoryName(string Name, int CategoryDepth)
		{
			string text = null;
			bool flag = CategoryDepth == 1;
			if (flag)
			{
				text = Name;
			}
			else
			{
				bool flag2 = CategoryDepth >= 2;
				if (flag2)
				{
					string str = null;
					for (int i = 0; i < CategoryDepth - 1; i++)
					{
						str += "&nbsp;&nbsp;&nbsp;";
					}
					text = str + Name;
				}
			}
			bool flag3 = text.Length > 50;
			if (flag3)
			{
				text.Substring(0, 50);
			}
			return text;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000190F0 File Offset: 0x000172F0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int num = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
			bool flag = e.CommandName == "Up";
			if (flag)
			{
				this.bll_news_category.MoveUp(num);
				this.Bind();
			}
			else
			{
				bool flag2 = e.CommandName == "Down";
				if (flag2)
				{
					this.bll_news_category.MoveDown(num);
					this.Bind();
				}
			}
			bool flag3 = e.CommandName == "Del";
			if (flag3)
			{
				bool flag4 = this.bll_news_category.GetRecordCount(string.Format("ParentId={0}", num)) > 0;
				if (flag4)
				{
					MessageBox.ResponseScript(this, "showMessage('false','存在子节点，请先清空子节点！',0)");
				}
				else
				{
					bool flag5 = this.bll_news.GetList(string.Concat(new string[]
					{
						"CategoryId = '",
						num.ToString(),
						"' AND  ColumnId = '",
						base.modelAreaUser.ColumnID.ToString(),
						"'"
					})).Tables[0].Rows.Count > 0;
					if (flag5)
					{
						MessageBox.ResponseScript(this, "showMessage('false','该类别下存在新闻，请删除新闻列表中的数据后再删除栏目！',0)");
					}
					else
					{
						bool flag6 = this.bll_news_category.Delete(num);
						if (flag6)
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
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00019286 File Offset: 0x00017486
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00019286 File Offset: 0x00017486
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00019290 File Offset: 0x00017490
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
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
				ECB.PC.BLL.ecb_news_category ecb_news_category = this.bll_news_category;
				string str = " ParentId=";
				object obj = dataRowView["Id"];
				bool flag2 = ecb_news_category.GetRecordCount(str + ((obj != null) ? obj.ToString() : null)) > 0;
				if (flag2)
				{
					linkButton3.Visible = false;
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00019286 File Offset: 0x00017486
		protected void ddlLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00019286 File Offset: 0x00017486
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000305 RID: 773
		private ECB.PC.Model.ecb_news_category model_news_category = new ECB.PC.Model.ecb_news_category();

		// Token: 0x04000306 RID: 774
		private ECB.PC.BLL.ecb_news_category bll_news_category = new ECB.PC.BLL.ecb_news_category();

		// Token: 0x04000307 RID: 775
		private ECB.PC.BLL.ecb_news bll_news = new ECB.PC.BLL.ecb_news();

		// Token: 0x04000308 RID: 776
		protected HtmlForm form1;

		// Token: 0x04000309 RID: 777
		protected Panel pnlPage;

		// Token: 0x0400030A RID: 778
		protected Panel PnlJSearch;

		// Token: 0x0400030B RID: 779
		protected DropDownList ddlShowCount;

		// Token: 0x0400030C RID: 780
		protected DropDownList ddlLevel;

		// Token: 0x0400030D RID: 781
		protected TextBox txtKeywords;

		// Token: 0x0400030E RID: 782
		protected Button btnSearch;

		// Token: 0x0400030F RID: 783
		protected GridView gvInfo;

		// Token: 0x04000310 RID: 784
		protected AspNetPager AspNetPager1;
	}
}
