using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000076 RID: 118
	public class ecb_version_list : AdminCommonJC
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x000368EC File Offset: 0x00034AEC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.modelAreaUser.ColumnDepth > 1;
			if (flag)
			{
				throw new Exception("此功能仅超级管理员使用!");
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00036948 File Offset: 0x00034B48
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " xy_app_version a left join BM_Areas b on a.columnpath=b.columnpath";
			string showField = " a.*,b.AreaName ";
			string orderField = " a.columnpath,version desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000369BC File Offset: 0x00034BBC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			bool flag = this.txtSearch.Text.Trim() != "";
			if (flag)
			{
				stringBuilder.AppendFormat(" AND note like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			bool flag2 = this.Area_Basic.CurrentIsSchool > 0;
			if (flag2)
			{
				stringBuilder.AppendFormat(" AND a.columnpath='{0}'", this.Area_Basic.CurrentColumnPath);
			}
			else
			{
				stringBuilder.AppendFormat(" AND (a.columnpath like '{0}|%' or a.columnpath='{0}') ", this.Area_Basic.CurrentColumnPath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00036A66 File Offset: 0x00034C66
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00036A66 File Offset: 0x00034C66
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00036A70 File Offset: 0x00034C70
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
					this.model_Update = this.bll_Update.GetModel(id);
					bool flag2 = this.model_Update != null;
					if (flag2)
					{
						bool flag3 = this.bll_Update.Delete(id);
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
			MessageBox.ResponseScript(this, "layer.msg('删除成功')");
			this.Bind();
		}

		// Token: 0x0400061D RID: 1565
		private ECB.PC.BLL.xy_app_version bll_Update = new ECB.PC.BLL.xy_app_version();

		// Token: 0x0400061E RID: 1566
		private ECB.PC.Model.xy_app_version model_Update = new ECB.PC.Model.xy_app_version();

		// Token: 0x0400061F RID: 1567
		protected HtmlForm form1;

		// Token: 0x04000620 RID: 1568
		protected Panel pnlMb;

		// Token: 0x04000621 RID: 1569
		protected Area_Basic Area_Basic;

		// Token: 0x04000622 RID: 1570
		protected TextBox txtSearch;

		// Token: 0x04000623 RID: 1571
		protected Button btnSearch;

		// Token: 0x04000624 RID: 1572
		protected HtmlInputButton btnAdd;

		// Token: 0x04000625 RID: 1573
		protected Button btnDelete;

		// Token: 0x04000626 RID: 1574
		protected GridView gvData;

		// Token: 0x04000627 RID: 1575
		protected Panel pnlPage;

		// Token: 0x04000628 RID: 1576
		protected AspNetPager AspNetPager1;
	}
}
