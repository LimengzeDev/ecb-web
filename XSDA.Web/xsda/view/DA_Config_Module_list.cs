using System;
using System.Linq;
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

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000036 RID: 54
	public class DA_Config_Module_list : AdminCommonJC
	{
		// Token: 0x06000157 RID: 343 RVA: 0x0001527E File Offset: 0x0001347E
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000152A4 File Offset: 0x000134A4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = false);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00015344 File Offset: 0x00013544
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "DA_Config_Module a left join BM_Areas b on a.SchoolColumnId=b.ColumnID";
			string showField = "b.AreaName,a.*";
			string orderField = "a.OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000153B4 File Offset: 0x000135B4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				stringBuilder.Append(" and SchoolColumnId=" + this.Area_Basic1.CurrentColumnId);
			}
			else
			{
				stringBuilder.AppendFormat(" and(a.SchoolColumnPath='{0}' OR a.SchoolColumnPath like '{0}|%')", this.Area_Basic1.CurrentColumnPath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001542C File Offset: 0x0001362C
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

		// Token: 0x0600015C RID: 348 RVA: 0x00015463 File Offset: 0x00013663
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001546B File Offset: 0x0001366B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00015474 File Offset: 0x00013674
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this._modleModule = this._bllModule.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this._modleModule != null)
					{
						this._bllModule.Delete(this._modleModule.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x040002BC RID: 700
		private YunEdu.BLL.BM_Areas _bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002BD RID: 701
		private YunEdu.Model.BM_Areas _modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040002BE RID: 702
		private XSDA.BLL.DA_Config_Module _bllModule = new XSDA.BLL.DA_Config_Module();

		// Token: 0x040002BF RID: 703
		private XSDA.Model.DA_Config_Module _modleModule = new XSDA.Model.DA_Config_Module();

		// Token: 0x040002C0 RID: 704
		protected HtmlForm form1;

		// Token: 0x040002C1 RID: 705
		protected Panel PnlAdminTop;

		// Token: 0x040002C2 RID: 706
		protected Area_Basic Area_Basic1;

		// Token: 0x040002C3 RID: 707
		protected TextBox txtKeywords;

		// Token: 0x040002C4 RID: 708
		protected Button btnSearch;

		// Token: 0x040002C5 RID: 709
		protected GridView gvInfo;

		// Token: 0x040002C6 RID: 710
		protected Panel pnlButtons;

		// Token: 0x040002C7 RID: 711
		protected AspNetPager AspNetPager1;

		// Token: 0x040002C8 RID: 712
		protected CheckBox chkAll1;

		// Token: 0x040002C9 RID: 713
		protected Button btnDel;

		// Token: 0x040002CA RID: 714
		protected HtmlInputButton btnAdd;
	}
}
