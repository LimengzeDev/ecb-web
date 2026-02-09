using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000010 RID: 16
	public class fb_class : AdminCommonJC
	{
		// Token: 0x0600006B RID: 107 RVA: 0x0000E6D8 File Offset: 0x0000C8D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("fb_class");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000E798 File Offset: 0x0000C998
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',ClassName)>0", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000E811 File Offset: 0x0000CA11
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000E81C File Offset: 0x0000CA1C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Class = this.bll_Class.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Class != null)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Class.GradeId);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblGrade");
						label.Text = model.GradeName;
					}
					YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(this.model_Class.TermId);
					if (model2 != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblTerm");
						label2.Text = model2.TermName;
					}
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
					bm_Areas = bm_Areas2.GetModel(this.model_Class.ColumnId);
					if (bm_Areas != null)
					{
						Label label3 = (Label)e.Row.FindControl("lblSchool");
						label3.Text = bm_Areas.AreaName;
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000E9BC File Offset: 0x0000CBBC
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_Class.Delete(new Guid(g)))
				{
					this.Bind();
					MessageBox.Show(this, "删除成功!");
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000EA49 File Offset: 0x0000CC49
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000EA54 File Offset: 0x0000CC54
		public static string GenerateRandomCode(int length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				Random random = new Random(Guid.NewGuid().GetHashCode());
				stringBuilder.Append(random.Next(1, 21));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000D3 RID: 211
		private ZBPK.BLL.fb_class bll_Class = new ZBPK.BLL.fb_class();

		// Token: 0x040000D4 RID: 212
		private ZBPK.Model.fb_class model_Class = new ZBPK.Model.fb_class();

		// Token: 0x040000D5 RID: 213
		protected HtmlForm form1;

		// Token: 0x040000D6 RID: 214
		protected Panel Panel1;

		// Token: 0x040000D7 RID: 215
		protected TextBox txtSearch;

		// Token: 0x040000D8 RID: 216
		protected Button btnSearch;

		// Token: 0x040000D9 RID: 217
		protected HtmlInputButton btnAdd;

		// Token: 0x040000DA RID: 218
		protected GridView gvInfo;

		// Token: 0x040000DB RID: 219
		protected AspNetPager AspNetPager1;

		// Token: 0x040000DC RID: 220
		protected Label lblmsg;
	}
}
