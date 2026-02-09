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
	// Token: 0x0200001A RID: 26
	public class pk_Subject_list : AdminCommonJC
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x000163C8 File Offset: 0x000145C8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000163EC File Offset: 0x000145EC
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("pk_subjects");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00016488 File Offset: 0x00014688
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND (charindex('{0}',SubjectCode)>0 or charindex('{0}',SubjectName)>0)", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00016501 File Offset: 0x00014701
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0001650C File Offset: 0x0001470C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_Subject.Delete(new Guid(g)))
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

		// Token: 0x060000B7 RID: 183 RVA: 0x0001659C File Offset: 0x0001479C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Subject = this.bll_Subject.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Subject != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
					bm_Areas = bm_Areas2.GetModel(this.model_Subject.ColumnId);
					if (bm_Areas != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchool");
						label.Text = bm_Areas.AreaName;
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000166A5 File Offset: 0x000148A5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000166B0 File Offset: 0x000148B0
		protected void btnCogradient_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28").Tables[0];
			int num = 0;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.bll_Subject.ExistsBySubjectCode(dataRow["DictValue"].ToString(), base.modelAreaUser.ColumnID))
				{
					this.model_Subject = this.bll_Subject.GetModelBySubjectCode(dataRow["DictValue"].ToString(), base.modelAreaUser.ColumnID);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>SubjectCode(",
						dataRow["DictValue"].ToString(),
						")存在重复,当前显示为",
						this.model_Subject.SubjectName,
						"，系统显示为",
						dataRow["DictText"].ToString(),
						"</li>"
					}));
				}
				else
				{
					this.model_Subject = new ZBPK.Model.pk_subjects();
					this.model_Subject.SubjectCode = dataRow["DictValue"].ToString();
					this.model_Subject.SubjectName = dataRow["DictText"].ToString();
					this.model_Subject.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Subject.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject.OrderId = 99;
					if (this.bll_Subject.Add(this.model_Subject))
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>SubjectCode(",
							dataRow["DictValue"].ToString(),
							"),",
							dataRow["DictText"].ToString(),
							"保存成功</li>"
						}));
						num++;
					}
					else
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>SubjectCode(",
							dataRow["DictValue"].ToString(),
							"),",
							dataRow["DictText"].ToString(),
							"保存失败</li>"
						}));
					}
				}
			}
			stringBuilder.Append("<li>同步字典成功" + num + "条</li>");
			this.lblMsg.Text = stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x0400017C RID: 380
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x0400017D RID: 381
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400017E RID: 382
		protected HtmlForm form1;

		// Token: 0x0400017F RID: 383
		protected Panel Panel1;

		// Token: 0x04000180 RID: 384
		protected TextBox txtSearch;

		// Token: 0x04000181 RID: 385
		protected Button btnSearch;

		// Token: 0x04000182 RID: 386
		protected HtmlInputButton btnAdd;

		// Token: 0x04000183 RID: 387
		protected Button btnCogradient;

		// Token: 0x04000184 RID: 388
		protected GridView gvInfo;

		// Token: 0x04000185 RID: 389
		protected AspNetPager AspNetPager1;

		// Token: 0x04000186 RID: 390
		protected Label lblMsg;
	}
}
