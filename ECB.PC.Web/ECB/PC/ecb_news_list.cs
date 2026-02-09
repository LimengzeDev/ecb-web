using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003B RID: 59
	public class ecb_news_list : AdminCommonJC
	{
		// Token: 0x0600015A RID: 346 RVA: 0x0001A040 File Offset: 0x00018240
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindType();
				this.Bind();
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001A06C File Offset: 0x0001826C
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

		// Token: 0x0600015C RID: 348 RVA: 0x0001A228 File Offset: 0x00018428
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_news ";
			string showField = "*";
			string orderField = " Sort,AddTime Desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001A29C File Offset: 0x0001849C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			bool flag2 = this.ddlType.SelectedValue != "-1";
			if (flag2)
			{
				stringBuilder.AppendFormat(" and CategoryId={0}", this.ddlType.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001A350 File Offset: 0x00018550
		public string getImage(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001A37C File Offset: 0x0001857C
		public string getImageUrl(string Value)
		{
			string result = "false";
			bool flag = !string.IsNullOrEmpty(Value);
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001A3AA File Offset: 0x000185AA
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001A3B4 File Offset: 0x000185B4
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					Guid id = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_News.Delete(id);
				}
			}
			this.Bind();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001A474 File Offset: 0x00018674
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_News = this.bll_News.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.model_News != null;
				if (flag2)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_News.Author);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblAuthor");
						label.Text = model.CName;
					}
					bool flag4 = !string.IsNullOrEmpty(this.model_News.AddTime.ToString());
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblAddTime");
						label2.Text = this.model_News.AddTime.ToString("yyyy-MM-dd HH:mm");
					}
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnShow");
					bool flag5 = this.model_News.IsPublish == 1;
					if (flag5)
					{
						hyperLink.Attributes.Add("isshow", "1");
					}
					else
					{
						hyperLink.Attributes.Add("isshow", "0");
					}
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001A3AA File Offset: 0x000185AA
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04000321 RID: 801
		private ECB.PC.Model.ecb_news model_News = new ECB.PC.Model.ecb_news();

		// Token: 0x04000322 RID: 802
		private ECB.PC.BLL.ecb_news bll_News = new ECB.PC.BLL.ecb_news();

		// Token: 0x04000323 RID: 803
		protected HtmlForm form1;

		// Token: 0x04000324 RID: 804
		protected Panel pnlAdminMB;

		// Token: 0x04000325 RID: 805
		protected Panel pnlMb;

		// Token: 0x04000326 RID: 806
		protected DropDownList ddlType;

		// Token: 0x04000327 RID: 807
		protected TextBox txtSearch;

		// Token: 0x04000328 RID: 808
		protected Button btnSearch;

		// Token: 0x04000329 RID: 809
		protected HtmlInputButton btnAdd;

		// Token: 0x0400032A RID: 810
		protected Button btnDelete;

		// Token: 0x0400032B RID: 811
		protected GridView gvData;

		// Token: 0x0400032C RID: 812
		protected Panel pnlPage;

		// Token: 0x0400032D RID: 813
		protected AspNetPager AspNetPager1;

		// Token: 0x0400032E RID: 814
		protected HtmlInputButton btnPublish;

		// Token: 0x0400032F RID: 815
		protected HiddenField hidNewsId;
	}
}
