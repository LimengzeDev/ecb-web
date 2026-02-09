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
	// Token: 0x02000035 RID: 53
	public class ecb_loupai_list : AdminCommonJC
	{
		// Token: 0x0600012C RID: 300 RVA: 0x000177A0 File Offset: 0x000159A0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000177C4 File Offset: 0x000159C4
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " ecb_loupai_info ";
			string showField = " * ";
			string orderField = " ID";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001783C File Offset: 0x00015A3C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',Name)>0 OR CHARINDEX('{0}',Address)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000178B6 File Offset: 0x00015AB6
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000178B6 File Offset: 0x00015AB6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000178C0 File Offset: 0x00015AC0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.bllLouPai.Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00017928 File Offset: 0x00015B28
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelLouPai = this.bllLouPai.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelLouPai != null;
				if (flag2)
				{
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
					bool flag3 = this.bllLouPai.GetRecordCount(" ID IN (SELECT ClassId FROM dbo.ecb_classbrands WHERE ClassId='" + this.modelLouPai.ID.ToString() + "')") <= 0;
					if (flag3)
					{
						linkButton.CommandArgument = e.Row.RowIndex.ToString();
						linkButton.Attributes.Add("onclick", "return _confirm()");
					}
					else
					{
						linkButton.Visible = false;
					}
				}
			}
		}

		// Token: 0x040002D8 RID: 728
		private ECB.PC.Model.ecb_loupai_info modelLouPai = new ECB.PC.Model.ecb_loupai_info();

		// Token: 0x040002D9 RID: 729
		private ECB.PC.BLL.ecb_loupai_info bllLouPai = new ECB.PC.BLL.ecb_loupai_info();

		// Token: 0x040002DA RID: 730
		protected HtmlForm form1;

		// Token: 0x040002DB RID: 731
		protected Panel pnlAdminMB;

		// Token: 0x040002DC RID: 732
		protected Panel pnlMb;

		// Token: 0x040002DD RID: 733
		protected TextBox txtSearch;

		// Token: 0x040002DE RID: 734
		protected Button btnSearch;

		// Token: 0x040002DF RID: 735
		protected HtmlInputButton btnAdd;

		// Token: 0x040002E0 RID: 736
		protected GridView gvInfo;

		// Token: 0x040002E1 RID: 737
		protected Panel pnlPage;

		// Token: 0x040002E2 RID: 738
		protected AspNetPager AspNetPager1;
	}
}
