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
	// Token: 0x02000037 RID: 55
	public class ecb_mp_help_list : AdminCommonJC
	{
		// Token: 0x06000139 RID: 313 RVA: 0x000180D8 File Offset: 0x000162D8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindType();
				this.Bind();
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00018104 File Offset: 0x00016304
		public void BindType()
		{
			DataTable dataTable = new ECB.PC.BLL.ecb_news_category().GetList(0, "ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and ParentId in (select Id from ecb_news_category where Name='帮助中心')", "SortId").Tables[0];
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

		// Token: 0x0600013B RID: 315 RVA: 0x000182C0 File Offset: 0x000164C0
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_news a left join ecb_news_category b on a.CategoryId=b.Id ";
			string showField = "a.*";
			string orderField = " Sort,AddTime Desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00018334 File Offset: 0x00016534
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("  a.ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			stringBuilder.Append(" and b.CategoryPath like ( select convert(nvarchar(50), Id) from ecb_news_category where ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and Name='帮助中心')+'|%'");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			bool flag2 = this.ddlType.SelectedValue != "-1";
			if (flag2)
			{
				stringBuilder.AppendFormat(" and ( CategoryId={0} or CategoryId in (select Id from ecb_news_category where ParentId={0}) )", this.ddlType.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00018410 File Offset: 0x00016610
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0001841C File Offset: 0x0001661C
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

		// Token: 0x0600013F RID: 319 RVA: 0x000184DC File Offset: 0x000166DC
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
					ECB.PC.Model.ecb_news_category model = new ECB.PC.BLL.ecb_news_category().GetModel(this.model_News.CategoryId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblTypeName");
						label.Text = model.Name;
					}
					YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_News.Author);
					bool flag4 = model2 != null;
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblAuthor");
						label2.Text = model2.CName;
					}
					bool flag5 = !string.IsNullOrEmpty(this.model_News.AddTime.ToString());
					if (flag5)
					{
						Label label3 = (Label)e.Row.FindControl("lblAddTime");
						label3.Text = this.model_News.AddTime.ToString("yyyy-MM-dd HH:mm");
					}
				}
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00018410 File Offset: 0x00016610
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00018638 File Offset: 0x00016838
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				int sort;
				bool flag2 = !int.TryParse(((TextBox)this.gvData.Rows[i].FindControl("txtSort")).Text.Trim(), out sort);
				if (flag2)
				{
					sort = 99;
				}
				this.model_News = this.bll_News.GetModel(new Guid(value));
				this.model_News.Sort = sort;
				flag = this.bll_News.Update(this.model_News);
			}
			bool flag3 = flag;
			if (flag3)
			{
				this.Bind();
				MessageBox.Show(this, "保存排序成功！");
			}
			else
			{
				this.Bind();
				MessageBox.Show(this, "保存排序失败！");
			}
		}

		// Token: 0x040002ED RID: 749
		private ECB.PC.Model.ecb_news model_News = new ECB.PC.Model.ecb_news();

		// Token: 0x040002EE RID: 750
		private ECB.PC.BLL.ecb_news bll_News = new ECB.PC.BLL.ecb_news();

		// Token: 0x040002EF RID: 751
		protected HtmlForm form1;

		// Token: 0x040002F0 RID: 752
		protected Panel pnlAdminMB;

		// Token: 0x040002F1 RID: 753
		protected Panel pnlMb;

		// Token: 0x040002F2 RID: 754
		protected DropDownList ddlType;

		// Token: 0x040002F3 RID: 755
		protected TextBox txtSearch;

		// Token: 0x040002F4 RID: 756
		protected Button btnSearch;

		// Token: 0x040002F5 RID: 757
		protected HtmlInputButton btnAdd;

		// Token: 0x040002F6 RID: 758
		protected Button btnDelete;

		// Token: 0x040002F7 RID: 759
		protected Button btnSort;

		// Token: 0x040002F8 RID: 760
		protected GridView gvData;

		// Token: 0x040002F9 RID: 761
		protected Panel pnlPage;

		// Token: 0x040002FA RID: 762
		protected AspNetPager AspNetPager1;

		// Token: 0x040002FB RID: 763
		protected HtmlInputButton btnPublish;

		// Token: 0x040002FC RID: 764
		protected HiddenField hidNewsId;
	}
}
