using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x0200000D RID: 13
	public class School_BasicStat : AdminCommonJC
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00009300 File Offset: 0x00007500
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.BindData();
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00009370 File Offset: 0x00007570
		private void BindData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("bm_areas", this._strWhere, null);
			this.gvAreas.DataSource = GetRecordByPageOrder.GetList("bm_areas", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, this._strOrderConditon, null);
			if (this.AspNetPager1.RecordCount > 0)
			{
				this._dtStageDict = this.bll_dictionary.GetList("DictTypeId=92").Tables[0];
			}
			this.gvAreas.DataBind();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00009424 File Offset: 0x00007624
		private void GetWhere()
		{
			this._strWhere += " and IsDelete=0";
			if (!this.txtKeyword.Text.Trim().Equals(""))
			{
				this._strWhere = this._strWhere + " and ( areaName like '%" + DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()) + "%'";
				this._strWhere = this._strWhere + " OR ColumnId=" + base.modelAreaUser.ColumnID.ToString() + ") ";
			}
			if (this.Area_Basic.CurrentColumnId != null)
			{
				this.modelArea = this.bllArea.GetModel(this.Area_Basic.CurrentColumnId.Value);
				if (this.modelArea != null)
				{
					this._strWhere = this._strWhere + " and ( columnpath+'|' like '" + this.modelArea.ColumnPath + "|%' ) ";
					this.lblTitle.Text = this.modelArea.AreaName + "学校概况";
				}
			}
			this._strWhere = this._strWhere + " and columnpath+'|' like '" + base.modelAreaUser.ColumnPath + "|%'";
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00009584 File Offset: 0x00007784
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Literal literal = (Literal)e.Row.FindControl("ltlIndent");
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(dataRowView["ColumnId"].ToString());
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hlStage");
				string text = dataRowView["StageTypeCode"].ToString();
				List<string> list = new List<string>();
				foreach (string str in text.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					this._dtStageDict.DefaultView.RowFilter = "DictValue='" + str + "'";
					list.Add(this._dtStageDict.DefaultView[0]["DictText"].ToString());
				}
				hyperLink.Text = string.Join(",", list);
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("hlStudentCount");
				hyperLink2.Text = this.bll_student.GetRecordCount(string.Concat(new string[]
				{
					"ColumnId=",
					dataRowView["ColumnId"].ToString(),
					" and SchoolYear='",
					jc_TermInfos.SchoolYear,
					"' and IsGraduation=0"
				})).ToString();
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("hlTeacherCount");
				hyperLink3.Text = this.bll_userInfos.GetCountByStr("ColumnId=" + dataRowView["ColumnId"].ToString()).ToString();
				HyperLink hyperLink4 = (HyperLink)e.Row.FindControl("hlClassCount");
				hyperLink4.Text = this.bll_class.GetRecordCount(string.Concat(new string[]
				{
					"SchoolId=",
					dataRowView["ColumnId"].ToString(),
					" and SchoolYear='",
					jc_TermInfos.SchoolYear,
					"'"
				})).ToString();
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("4"))
				{
					literal.Text = "";
				}
				else if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("5"))
				{
					literal.Text = "&nbsp;&nbsp;";
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00009866 File Offset: 0x00007A66
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00009870 File Offset: 0x00007A70
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000037 RID: 55
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000038 RID: 56
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000039 RID: 57
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400003A RID: 58
		private YunEdu.BLL.UserInfos bll_userInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400003B RID: 59
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400003C RID: 60
		private YunEdu.BLL.Site_Dictionary bll_dictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400003D RID: 61
		public string _purl = string.Empty;

		// Token: 0x0400003E RID: 62
		public string _menuId = string.Empty;

		// Token: 0x0400003F RID: 63
		private DataTable _dtStageDict = new DataTable();

		// Token: 0x04000040 RID: 64
		private string _strWhere = " issub=0 and IsSchool=1";

		// Token: 0x04000041 RID: 65
		private string _strOrderConditon = "customOrderId asc,ColumnOrder asc";

		// Token: 0x04000042 RID: 66
		protected HtmlForm form1;

		// Token: 0x04000043 RID: 67
		protected Panel pnlSearch;

		// Token: 0x04000044 RID: 68
		protected Area_Basic Area_Basic;

		// Token: 0x04000045 RID: 69
		protected TextBox txtKeyword;

		// Token: 0x04000046 RID: 70
		protected Button btnSearch;

		// Token: 0x04000047 RID: 71
		protected Label lblTitle;

		// Token: 0x04000048 RID: 72
		protected GridView gvAreas;

		// Token: 0x04000049 RID: 73
		protected AspNetPager AspNetPager1;
	}
}
