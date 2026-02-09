using System;
using System.Data;
using System.Linq;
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
	// Token: 0x02000026 RID: 38
	public class ecb_teacher_works_list : AdminCommonJC
	{
		// Token: 0x060000ED RID: 237 RVA: 0x0000D974 File Offset: 0x0000BB74
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.RoleLevel.Contains(6.ToString()))
				{
					this.Bind();
				}
				else
				{
					this.container1.Style.Add("display", "block");
					this.container.Style.Add("display", "none");
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000D9EC File Offset: 0x0000BBEC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_teacher_works a LEFT JOIN dbo.aspnet_Membership b ON (a.UserId=b.UserId) ";
			string showField = "a.*,b.CName";
			string orderField = " UploadTime";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000DA60 File Offset: 0x0000BC60
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"a.ColumnPath='",
				this._ac.modelAreaUser.ColumnPath,
				"' and a.UserId='",
				this._ac.UserId,
				"'"
			}));
			if (this.txtSearch.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" AND Title like  '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			DateTime minValue = DateTime.MinValue;
			if (DateTime.TryParse(this.txtStart.Text, out minValue))
			{
				stringBuilder.AppendFormat(" and UploadTime>='{0}'", minValue);
			}
			if (DateTime.TryParse(this.txtEnd.Text, out minValue))
			{
				stringBuilder.AppendFormat(" and UploadTime < '" + minValue.AddDays(1.0) + "' ", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000DB8D File Offset: 0x0000BD8D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000DB97 File Offset: 0x0000BD97
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_teacher_works = this.bll_teacher_works.GetModel(id);
					if (this.model_teacher_works != null)
					{
						if (this.bll_teacher_works.Delete(id))
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.model_teacher_works = this.bll_teacher_works.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				Label label = (Label)e.Row.FindControl("lblUploadTime");
				label.Text = this.model_teacher_works.UploadTime.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x040001A3 RID: 419
		private ClassBrand.Model.ecb_teacher_works model_teacher_works = new ClassBrand.Model.ecb_teacher_works();

		// Token: 0x040001A4 RID: 420
		private ClassBrand.BLL.ecb_teacher_works bll_teacher_works = new ClassBrand.BLL.ecb_teacher_works();

		// Token: 0x040001A5 RID: 421
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040001A6 RID: 422
		protected HtmlForm form1;

		// Token: 0x040001A7 RID: 423
		protected HtmlGenericControl container;

		// Token: 0x040001A8 RID: 424
		protected Panel PnlList1;

		// Token: 0x040001A9 RID: 425
		protected Panel pnlAdminMB;

		// Token: 0x040001AA RID: 426
		protected Panel pnlMb;

		// Token: 0x040001AB RID: 427
		protected TextBox txtStart;

		// Token: 0x040001AC RID: 428
		protected TextBox txtEnd;

		// Token: 0x040001AD RID: 429
		protected TextBox txtSearch;

		// Token: 0x040001AE RID: 430
		protected Button btnSearch;

		// Token: 0x040001AF RID: 431
		protected HtmlInputButton btnAdd;

		// Token: 0x040001B0 RID: 432
		protected Button btnDelete;

		// Token: 0x040001B1 RID: 433
		protected GridView gvData;

		// Token: 0x040001B2 RID: 434
		protected Panel pnlPage;

		// Token: 0x040001B3 RID: 435
		protected AspNetPager AspNetPager1;

		// Token: 0x040001B4 RID: 436
		protected HtmlGenericControl container1;
	}
}
