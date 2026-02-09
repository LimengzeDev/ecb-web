using System;
using System.Data;
using System.Linq;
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
	// Token: 0x02000070 RID: 112
	public class ecb_teacher_works_list : AdminCommonJC
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x00033348 File Offset: 0x00031548
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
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

		// Token: 0x060002BA RID: 698 RVA: 0x000333C0 File Offset: 0x000315C0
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

		// Token: 0x060002BB RID: 699 RVA: 0x00033434 File Offset: 0x00031634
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
			bool flag = this.txtSearch.Text.Trim() != "";
			if (flag)
			{
				stringBuilder.AppendFormat(" AND Title like  '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			DateTime minValue = DateTime.MinValue;
			bool flag2 = DateTime.TryParse(this.txtStart.Text, out minValue);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and UploadTime>='{0}'", minValue);
			}
			bool flag3 = DateTime.TryParse(this.txtEnd.Text, out minValue);
			if (flag3)
			{
				stringBuilder.AppendFormat(" and UploadTime < '" + minValue.AddDays(1.0).ToString() + "' ", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00033558 File Offset: 0x00031758
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00033558 File Offset: 0x00031758
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00033564 File Offset: 0x00031764
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_teacher_works = this.bll_teacher_works.GetModel(id);
					bool flag2 = this.model_teacher_works != null;
					if (flag2)
					{
						bool flag3 = this.bll_teacher_works.Delete(id);
						if (flag3)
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

		// Token: 0x060002BF RID: 703 RVA: 0x00033670 File Offset: 0x00031870
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.model_teacher_works = this.bll_teacher_works.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				Label label = (Label)e.Row.FindControl("lblUploadTime");
				label.Text = this.model_teacher_works.UploadTime.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x040005B5 RID: 1461
		private ECB.PC.Model.ecb_teacher_works model_teacher_works = new ECB.PC.Model.ecb_teacher_works();

		// Token: 0x040005B6 RID: 1462
		private ECB.PC.BLL.ecb_teacher_works bll_teacher_works = new ECB.PC.BLL.ecb_teacher_works();

		// Token: 0x040005B7 RID: 1463
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040005B8 RID: 1464
		protected HtmlForm form1;

		// Token: 0x040005B9 RID: 1465
		protected HtmlGenericControl container;

		// Token: 0x040005BA RID: 1466
		protected Panel PnlList1;

		// Token: 0x040005BB RID: 1467
		protected Panel pnlAdminMB;

		// Token: 0x040005BC RID: 1468
		protected Panel pnlMb;

		// Token: 0x040005BD RID: 1469
		protected TextBox txtStart;

		// Token: 0x040005BE RID: 1470
		protected TextBox txtEnd;

		// Token: 0x040005BF RID: 1471
		protected TextBox txtSearch;

		// Token: 0x040005C0 RID: 1472
		protected Button btnSearch;

		// Token: 0x040005C1 RID: 1473
		protected HtmlInputButton btnAdd;

		// Token: 0x040005C2 RID: 1474
		protected Button btnDelete;

		// Token: 0x040005C3 RID: 1475
		protected GridView gvData;

		// Token: 0x040005C4 RID: 1476
		protected Panel pnlPage;

		// Token: 0x040005C5 RID: 1477
		protected AspNetPager AspNetPager1;

		// Token: 0x040005C6 RID: 1478
		protected HtmlGenericControl container1;
	}
}
