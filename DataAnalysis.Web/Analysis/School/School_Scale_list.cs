using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x02000014 RID: 20
	public class School_Scale_list : AdminCommonJC
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000BC68 File Offset: 0x00009E68
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		private void BindData()
		{
			string where = this.GetWhere();
			if (base.Request.QueryString["areaType"] == "1")
			{
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("bm_areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID", where, null);
				this.gvAreas.DataSource = GetRecordByPageOrder.GetList("bm_areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.EduTypeCode", where, this._strOrderConditon, null);
			}
			else
			{
				string text = "BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID,(SELECT * FROM BM_Areas a WHERE a.ParentID=" + DataSecurity.FilteSQLStrAll(base.Request.QueryString["id"]) + " and IsSchool=1) c";
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
				this.gvAreas.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.EduTypeCode", where, this._strOrderConditon, null);
			}
			if (this.AspNetPager1.RecordCount > 0)
			{
				this._dtStageDict = this.bll_dictionary.GetList("DictTypeId=92").Tables[0];
				this._dtEduType = this.bll_dictionary.GetList("DictTypeId=32").Tables[0];
			}
			this.gvAreas.DataBind();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000BE2C File Offset: 0x0000A02C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" a.issub=0 and a.IsSchool=1 and a.IsDelete=0");
			if (base.Request.QueryString["areaType"] == "2")
			{
				stringBuilder.Append(" and (a.ColumnPath+'|' LIKE c.ColumnPath+'|%' OR a.ColumnPath=c.ColumnPath)");
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(base.Request.QueryString["id"]));
				if (this.modelArea != null)
				{
					stringBuilder.Append(" and ( a.columnpath+'|' like '" + this.modelArea.ColumnPath + "|%' ) ");
				}
			}
			else if (!string.IsNullOrEmpty(base.Request.QueryString["CurrentColumnId"]))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(base.Request.QueryString["CurrentColumnId"]));
				if (this.modelArea != null)
				{
					stringBuilder.Append(" and ( a.columnpath+'|' like '" + this.modelArea.ColumnPath + "|%' ) ");
				}
			}
			else
			{
				stringBuilder.Append(" and 1=2");
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["EduTypeCode"]))
			{
				stringBuilder.Append(" and b.EduTypeCode='" + base.Request.QueryString["EduTypeCode"] + "'");
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["EduStageCode"]))
			{
				stringBuilder.Append(" and charindex('|'+'" + base.Request.QueryString["EduStageCode"] + "'+'|','|'+a.StageTypeCode+'|')>0");
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["Keyword"]))
			{
				stringBuilder.Append(" and a.areaName like '%" + DataSecurity.FilteSQLStrAll(HttpUtility.UrlDecode(base.Request.QueryString["Keyword"]).Trim()) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000C080 File Offset: 0x0000A280
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Literal literal = (Literal)e.Row.FindControl("ltlIndent");
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(dataRowView["ColumnId"].ToString());
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hlEduType");
				string text = dataRowView["EduTypeCode"].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					this._dtEduType.DefaultView.RowFilter = "DictValue='" + text + "'";
					hyperLink.Text = this._dtEduType.DefaultView[0]["DictText"].ToString();
				}
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("hlStage");
				string text2 = dataRowView["StageTypeCode"].ToString();
				List<string> list = new List<string>();
				foreach (string str in text2.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					this._dtStageDict.DefaultView.RowFilter = "DictValue='" + str + "'";
					list.Add(this._dtStageDict.DefaultView[0]["DictText"].ToString());
				}
				hyperLink2.Text = string.Join(",", list);
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("hlStudentCount");
				hyperLink3.Text = this.bll_student.GetRecordCount(string.Concat(new string[]
				{
					"ColumnId=",
					dataRowView["ColumnId"].ToString(),
					" and SchoolYear='",
					jc_TermInfos.SchoolYear,
					"' and IsGraduation=0"
				})).ToString();
				HyperLink hyperLink4 = (HyperLink)e.Row.FindControl("hlTeacherCount");
				hyperLink4.Text = this.bll_userInfos.GetCountByStr("ColumnId=" + dataRowView["ColumnId"].ToString()).ToString();
				HyperLink hyperLink5 = (HyperLink)e.Row.FindControl("hlClassCount");
				hyperLink5.Text = this.bll_class.GetRecordCount(string.Concat(new string[]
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

		// Token: 0x06000076 RID: 118 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000C3EE File Offset: 0x0000A5EE
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040000B4 RID: 180
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000B5 RID: 181
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000B6 RID: 182
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000B7 RID: 183
		private YunEdu.BLL.UserInfos bll_userInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000B8 RID: 184
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000B9 RID: 185
		private YunEdu.BLL.Site_Dictionary bll_dictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000BA RID: 186
		public string _purl = string.Empty;

		// Token: 0x040000BB RID: 187
		public string _menuId = string.Empty;

		// Token: 0x040000BC RID: 188
		private DataTable _dtStageDict = new DataTable();

		// Token: 0x040000BD RID: 189
		private DataTable _dtEduType = new DataTable();

		// Token: 0x040000BE RID: 190
		private string _strOrderConditon = "a.customOrderId asc,a.ColumnOrder asc";

		// Token: 0x040000BF RID: 191
		protected HtmlForm form1;

		// Token: 0x040000C0 RID: 192
		protected Label lblTitle;

		// Token: 0x040000C1 RID: 193
		protected GridView gvAreas;

		// Token: 0x040000C2 RID: 194
		protected AspNetPager AspNetPager1;
	}
}
