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
	// Token: 0x0200005A RID: 90
	public class ecb_SchoolStarsType_list : AdminCommonJC
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0002BA04 File Offset: 0x00029C04
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindShowCount();
				this.Bind();
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002BA30 File Offset: 0x00029C30
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlShowCount.SelectedValue);
			string text = "ecb_SchoolStarsType ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.strWhere(), "OrderId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002BAC0 File Offset: 0x00029CC0
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
			bool flag = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag)
			{
				stringBuilder.Append(" and charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',Name)>0");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002BB58 File Offset: 0x00029D58
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0002BBE8 File Offset: 0x00029DE8
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			Guid guid = new Guid(this.gvInfo.DataKeys[index][0].ToString());
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				ECB.PC.BLL.ecb_SchoolStars ecb_SchoolStars = this.bllSchoolStars;
				string[] array = new string[5];
				array[0] = "TypeId = '";
				int num = 1;
				Guid guid2 = guid;
				array[num] = guid2.ToString();
				array[2] = "' AND  ColumnId = '";
				array[3] = base.modelAreaUser.ColumnID.ToString();
				array[4] = "'";
				bool flag2 = ecb_SchoolStars.GetList(string.Concat(array)).Tables[0].Rows.Count > 0;
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('false','该类别下存在校园之星，请删除校园之星列表中的数据后再删除栏目！',0)");
				}
				else
				{
					bool flag3 = this.bllSchoolStarsType.Delete(guid);
					if (flag3)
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

		// Token: 0x0600024D RID: 589 RVA: 0x0002BCF8 File Offset: 0x00029EF8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002BCF8 File Offset: 0x00029EF8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0002BD04 File Offset: 0x00029F04
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = e.Row.FindControl("lbDel") as LinkButton;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0002BCF8 File Offset: 0x00029EF8
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040004E0 RID: 1248
		private ECB.PC.Model.ecb_SchoolStarsType modelSchoolStarsType = new ECB.PC.Model.ecb_SchoolStarsType();

		// Token: 0x040004E1 RID: 1249
		private ECB.PC.BLL.ecb_SchoolStarsType bllSchoolStarsType = new ECB.PC.BLL.ecb_SchoolStarsType();

		// Token: 0x040004E2 RID: 1250
		private ECB.PC.BLL.ecb_SchoolStars bllSchoolStars = new ECB.PC.BLL.ecb_SchoolStars();

		// Token: 0x040004E3 RID: 1251
		protected HtmlForm form1;

		// Token: 0x040004E4 RID: 1252
		protected Panel pnlPage;

		// Token: 0x040004E5 RID: 1253
		protected Panel PnlJSearch;

		// Token: 0x040004E6 RID: 1254
		protected DropDownList ddlShowCount;

		// Token: 0x040004E7 RID: 1255
		protected TextBox txtKeywords;

		// Token: 0x040004E8 RID: 1256
		protected Button btnSearch;

		// Token: 0x040004E9 RID: 1257
		protected GridView gvInfo;

		// Token: 0x040004EA RID: 1258
		protected AspNetPager AspNetPager1;
	}
}
