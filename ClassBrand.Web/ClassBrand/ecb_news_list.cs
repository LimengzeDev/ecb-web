using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000019 RID: 25
	public class ecb_news_list : AdminCommonJC
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000AB08 File Offset: 0x00008D08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindType();
				this.Bind();
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000AB30 File Offset: 0x00008D30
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

		// Token: 0x060000A2 RID: 162 RVA: 0x0000ACEC File Offset: 0x00008EEC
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

		// Token: 0x060000A3 RID: 163 RVA: 0x0000AD60 File Offset: 0x00008F60
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			if (this.ddlType.SelectedValue != "-1")
			{
				stringBuilder.AppendFormat(" and CategoryId={0}", this.ddlType.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000AE10 File Offset: 0x00009010
		public string getImage(int Value)
		{
			string result = "false";
			if (Value == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000AE3C File Offset: 0x0000903C
		public string getImageUrl(string Value)
		{
			string result = "false";
			if (!string.IsNullOrEmpty(Value))
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000AE67 File Offset: 0x00009067
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000AE74 File Offset: 0x00009074
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_News.Delete(id);
				}
			}
			this.Bind();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000AF48 File Offset: 0x00009148
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_News = this.bll_News.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_News != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_News.Author);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblAuthor");
						label.Text = model.CName;
					}
					if (!string.IsNullOrEmpty(this.model_News.AddTime.ToString()))
					{
						Label label2 = (Label)e.Row.FindControl("lblAddTime");
						label2.Text = this.model_News.AddTime.ToString("yyyy-MM-dd HH:mm");
					}
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnShow");
					if (this.model_News.IsPublish == 1)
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

		// Token: 0x060000A9 RID: 169 RVA: 0x0000B0C1 File Offset: 0x000092C1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000B0CB File Offset: 0x000092CB
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04000119 RID: 281
		private ClassBrand.Model.ecb_news model_News = new ClassBrand.Model.ecb_news();

		// Token: 0x0400011A RID: 282
		private ClassBrand.BLL.ecb_news bll_News = new ClassBrand.BLL.ecb_news();

		// Token: 0x0400011B RID: 283
		protected HtmlForm form1;

		// Token: 0x0400011C RID: 284
		protected Panel pnlAdminMB;

		// Token: 0x0400011D RID: 285
		protected Panel pnlMb;

		// Token: 0x0400011E RID: 286
		protected DropDownList ddlType;

		// Token: 0x0400011F RID: 287
		protected TextBox txtSearch;

		// Token: 0x04000120 RID: 288
		protected Button btnSearch;

		// Token: 0x04000121 RID: 289
		protected HtmlInputButton btnAdd;

		// Token: 0x04000122 RID: 290
		protected Button btnDelete;

		// Token: 0x04000123 RID: 291
		protected GridView gvData;

		// Token: 0x04000124 RID: 292
		protected Panel pnlPage;

		// Token: 0x04000125 RID: 293
		protected AspNetPager AspNetPager1;

		// Token: 0x04000126 RID: 294
		protected HtmlInputButton btnPublish;

		// Token: 0x04000127 RID: 295
		protected HiddenField hidNewsId;
	}
}
