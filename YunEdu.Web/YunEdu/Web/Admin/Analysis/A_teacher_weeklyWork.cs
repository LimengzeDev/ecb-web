using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000049 RID: 73
	public class A_teacher_weeklyWork : AdminCommonJC
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x0001B028 File Offset: 0x00019228
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlSubject, new Site_Dictionary().GetList("DictTypeId=28 AND DictValue IN(SELECT DISTINCT SubjectCode FROM JC_GradeSubjectConfig WHERE ColumnId=" + base.modelAreaUser.ColumnID + ")").Tables[0], "", "DictText", "DictValue", "请选择科目排序", "");
				this.Bind();
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001B09C File Offset: 0x0001929C
		private void Bind()
		{
			string text = "";
			if (!string.IsNullOrEmpty(this.ddlSubject.SelectedValue))
			{
				text = " and SubjectCode='" + this.ddlSubject.SelectedValue + "'";
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = "#weeklywork" + DateTime.Now.ToString("mmsssfff").ToString();
			stringBuilder.Append("select TeacherNo,UserInfos.TName,SubjectCode INTO " + text2 + " FROM JC_Subjects,UserInfos ");
			stringBuilder.Append("WHERE UserNo=TeacherNo AND JC_Subjects.ColumnId=UserInfos.ColumnId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"AND JC_Subjects.ColumnId=",
				base.modelAreaUser.ColumnID,
				" AND StatusCode='1'",
				text,
				"  AND SchoolYear='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
				"'"
			}));
			stringBuilder.Append("ORDER BY SubjectCode,UserInfos.TName ");
			stringBuilder.Append("SELECT TeacherNo'编号',TName'教师',COUNT(TeacherNo)'周课时数' FROM " + text2 + " GROUP BY TeacherNo,TName  DROP TABLE " + text2);
			this.dtTeacher = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			this.gvInfo.Columns.Clear();
			foreach (object obj in this.dtTeacher.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				BoundField boundField = new BoundField();
				boundField.HeaderText = dataColumn.ColumnName;
				boundField.DataField = dataColumn.ColumnName;
				this.gvInfo.Columns.Add(boundField);
			}
			this.gvInfo.DataSource = this.dtTeacher;
			this.gvInfo.DataBind();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001B290 File Offset: 0x00019490
		protected void btnExport_Click(object sender, EventArgs e)
		{
			this.Bind();
			string text = DateTime.Now.ToString("yyyyMMdd") + "教师每周工作统计.xls";
			string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + text;
			DataToExcel.ExportEasy(this.dtTeacher, "", text2, base.Server.MapPath("/"));
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text));
			base.Response.TransmitFile(base.Server.MapPath(text2));
			base.Response.End();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0001B357 File Offset: 0x00019557
		protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040002E2 RID: 738
		private DataTable dtTeacher = new DataTable();

		// Token: 0x040002E3 RID: 739
		protected HtmlForm form1;

		// Token: 0x040002E4 RID: 740
		protected DropDownList ddlSubject;

		// Token: 0x040002E5 RID: 741
		protected Button btnExport;

		// Token: 0x040002E6 RID: 742
		protected GridView gvInfo;
	}
}
