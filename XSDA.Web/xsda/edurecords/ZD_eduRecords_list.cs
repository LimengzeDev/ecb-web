using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x02000022 RID: 34
	public class ZD_eduRecords_list : AdminCommonJC
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00010474 File Offset: 0x0000E674
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack && base.modelAreaUser.ColumnDepth > 3)
			{
				this.Bind();
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000104A8 File Offset: 0x0000E6A8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = (this.btnSort.Visible = false));
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0001054C File Offset: 0x0000E74C
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllEduRecords.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_ZD_EduRecords", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "SchoolColumnId,OrderId,ModifyTime desc,CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000105BC File Offset: 0x0000E7BC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" SchoolColumnId={0} ", this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and Name like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00010629 File Offset: 0x0000E829
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00010631 File Offset: 0x0000E831
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0001063C File Offset: 0x0000E83C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelEduRecords = this.bllEduRecords.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelEduRecords != null)
					{
						this.bllEduRecords.Delete(this.modelEduRecords.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00010710 File Offset: 0x0000E910
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(strSchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00010748 File Offset: 0x0000E948
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelEduRecords = this.bllEduRecords.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelEduRecords != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelEduRecords.OrderId = new int?(value);
						this.bllEduRecords.Update(this.modelEduRecords);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x040001AA RID: 426
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040001AB RID: 427
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001AC RID: 428
		private XSDA.BLL.DA_ZD_EduRecords bllEduRecords = new XSDA.BLL.DA_ZD_EduRecords();

		// Token: 0x040001AD RID: 429
		private XSDA.Model.DA_ZD_EduRecords modelEduRecords = new XSDA.Model.DA_ZD_EduRecords();

		// Token: 0x040001AE RID: 430
		protected HtmlForm form1;

		// Token: 0x040001AF RID: 431
		protected Panel PnlAdminTop;

		// Token: 0x040001B0 RID: 432
		protected Area_Basic Area_Basic1;

		// Token: 0x040001B1 RID: 433
		protected TextBox txtKeywords;

		// Token: 0x040001B2 RID: 434
		protected Button btnSearch;

		// Token: 0x040001B3 RID: 435
		protected CustomValidator CustomValidator1;

		// Token: 0x040001B4 RID: 436
		protected GridView gvInfo;

		// Token: 0x040001B5 RID: 437
		protected Panel pnlPage;

		// Token: 0x040001B6 RID: 438
		protected AspNetPager AspNetPager1;

		// Token: 0x040001B7 RID: 439
		protected Panel pnlButtons;

		// Token: 0x040001B8 RID: 440
		protected CheckBox chkAll1;

		// Token: 0x040001B9 RID: 441
		protected Button btnDel;

		// Token: 0x040001BA RID: 442
		protected HtmlInputButton btnAdd;

		// Token: 0x040001BB RID: 443
		protected Button btnSort;
	}
}
