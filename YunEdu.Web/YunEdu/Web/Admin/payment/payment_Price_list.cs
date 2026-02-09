using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007D RID: 125
	public class payment_Price_list : AdminCommonJC
	{
		// Token: 0x06000304 RID: 772 RVA: 0x000371AC File Offset: 0x000353AC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["moduleId"]))
			{
				Guid.TryParse(base.Request.QueryString["moduleId"], out this.moduleId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00037204 File Offset: 0x00035404
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.btnSort.Visible = (this.btnDel.Visible = (this.chkAll1.Visible = false));
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00037254 File Offset: 0x00035454
		private void Bind()
		{
			this.AspNetPager1.RecordCount = new YunEdu.BLL.Payment_Price().GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = new YunEdu.BLL.Payment_Price().GetListByPage(this.GetWhere(), "sortid,CreateTime desc", this.AspNetPager1.StartRecordIndex, this.AspNetPager1.EndRecordIndex);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000372C0 File Offset: 0x000354C0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 ");
			if (this.moduleId != Guid.Empty)
			{
				stringBuilder.Append(" AND moduleId='" + this.moduleId + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND CHARINDEX('{0}',Name)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00037349 File Offset: 0x00035549
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00037354 File Offset: 0x00035554
		protected void gvClassLogs_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				YunEdu.Model.Payment_GroupModule model = new YunEdu.BLL.Payment_GroupModule().GetModel(new Guid(DataBinder.Eval(e.Row.DataItem, "ModuleId").ToString()));
				if (model != null)
				{
					e.Row.Cells[2].Text = model.GroupName;
					return;
				}
				YunEdu.Model.Payment_Module model2 = new YunEdu.BLL.Payment_Module().GetModel(new Guid(DataBinder.Eval(e.Row.DataItem, "ModuleId").ToString()));
				if (model2 != null)
				{
					e.Row.Cells[2].Text = model2.ModuleName;
				}
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00037405 File Offset: 0x00035605
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00037410 File Offset: 0x00035610
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					new YunEdu.BLL.Payment_Price().Delete(int.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000374BC File Offset: 0x000356BC
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				string str = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
				int num;
				if (((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim() == string.Empty)
				{
					num = 0;
				}
				else if (!int.TryParse(((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim(), out num))
				{
					num = 99;
				}
				flag = new YunEdu.BLL.Payment_Price().Update("Sortid=" + num, "Id='" + str + "'");
			}
			if (flag)
			{
				MessageBox.Show(this, "保存排序成功！");
			}
			else
			{
				MessageBox.Show(this, "保存排序失败！");
			}
			this.Bind();
		}

		// Token: 0x040005FB RID: 1531
		private Guid moduleId = Guid.Empty;

		// Token: 0x040005FC RID: 1532
		protected HtmlForm form1;

		// Token: 0x040005FD RID: 1533
		protected Panel pnlAdmin;

		// Token: 0x040005FE RID: 1534
		protected TextBox txtKeywords;

		// Token: 0x040005FF RID: 1535
		protected Button btnSearch;

		// Token: 0x04000600 RID: 1536
		protected GridView gvInfo;

		// Token: 0x04000601 RID: 1537
		protected AspNetPager AspNetPager1;

		// Token: 0x04000602 RID: 1538
		protected Panel pnlBottom;

		// Token: 0x04000603 RID: 1539
		protected CheckBox chkAll1;

		// Token: 0x04000604 RID: 1540
		protected Button btnDel;

		// Token: 0x04000605 RID: 1541
		protected Button btnSort;
	}
}
