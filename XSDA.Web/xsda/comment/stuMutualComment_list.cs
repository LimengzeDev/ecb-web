using System;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000017 RID: 23
	public class stuMutualComment_list : AdminCommonJC
	{
		// Token: 0x0600008D RID: 141 RVA: 0x0000B258 File Offset: 0x00009458
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000B2BC File Offset: 0x000094BC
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
				this.chkAll1.Visible = (this.btnDel.Visible = false);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B350 File Offset: 0x00009550
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllComment.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_XS_Comment", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "case when CommentTime is null then GETDATE() else CommentTime END DESC", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000B3C0 File Offset: 0x000095C0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Type='" + 2 + "'");
			stringBuilder.AppendFormat(" AND CreatorType='{0}' AND StudentId!=CreatorUserId", 1);
			stringBuilder.AppendFormat(" AND (SchoolColumnPath='{0}'OR SchoolColumnPath like '{0}|%')", this.Area_Class1.CurrentColumnPath);
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and (StudentId='{0}' or CreatorUserId='{0}')", base.UserId);
				stringBuilder.AppendFormat(" and ID NOT IN(SELECT comment.ID FROM DA_XS_Comment comment WHERE comment.SchoolColumnId=DA_XS_Comment.SchoolColumnId AND comment.TermId=DA_XS_Comment.TermId AND comment.GradeId=DA_XS_Comment.GradeId AND comment.ClassId=DA_XS_Comment.ClassId AND comment.StudentId=DA_XS_Comment.StudentId AND comment.CreatorType='{0}' AND comment.StudentId!=comment.CreatorUserId AND comment.IsComment=0 AND comment.studentId='{1}')", 1, base.UserId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and (StudentId='{0}' or CreatorUserId='{0}')", base.StudentId);
				stringBuilder.AppendFormat(" and ID NOT IN(SELECT comment.ID FROM DA_XS_Comment comment WHERE comment.SchoolColumnId=DA_XS_Comment.SchoolColumnId AND comment.TermId=DA_XS_Comment.TermId AND comment.GradeId=DA_XS_Comment.GradeId AND comment.ClassId=DA_XS_Comment.ClassId AND comment.StudentId=DA_XS_Comment.StudentId AND comment.CreatorType='{0}' AND comment.StudentId!=comment.CreatorUserId AND comment.IsComment=0 AND comment.studentId='{1}')", 1, base.StudentId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					stringBuilder.AppendFormat(" and (ClassId in(select distinct id from JC_ClassInfos where JC_ClassInfos.SchoolYear=DA_XS_Comment.SchoolYear and TeacherNo='{0}'and JC_ClassInfos.GradeID='{1}')or ClassId in(select distinct ClassID from JC_Subjects where JC_Subjects.SchoolYear=DA_XS_Comment.SchoolYear and TeacherNo='{0}'and JC_Subjects.GradeID='{1}'))", base.UserName, this.Area_Class1.GradeId);
				}
				else
				{
					stringBuilder.AppendFormat(" and GradeId='{0}'", this.Area_Class1.GradeId);
				}
			}
			else if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				if (this.ddlSearchType.SelectedValue == "0")
				{
					stringBuilder.AppendFormat(" and Contents like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
				else
				{
					stringBuilder.AppendFormat(" and StudentId in (select id from JC_StudentInfos WHERE ColumnId=SchoolColumnId AND JC_StudentInfos.GradeID=DA_XS_Comment.GradeID AND JC_StudentInfos.ClassID=DA_XS_Comment.ClassID and StudentName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000B605 File Offset: 0x00009805
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000B60D File Offset: 0x0000980D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000B618 File Offset: 0x00009818
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && DataBinder.Eval(e.Row.DataItem, "isComment").ToString().ToUpper() == "TRUE")
			{
				Control control = e.Row.FindControl("spanComment");
				control.Visible = false;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000B678 File Offset: 0x00009878
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelComment = this.bllComment.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelComment != null)
					{
						this.bllComment.Delete(this.modelComment.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000B74C File Offset: 0x0000994C
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				this.modelBM = this.bllBM.GetModel(int.Parse(strSchoolId));
				if (this.modelBM != null)
				{
					result = this.modelBM.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000B794 File Offset: 0x00009994
		public string GetTermName(Guid termId)
		{
			string result = string.Empty;
			if (termId != Guid.Empty)
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(termId);
				if (model != null)
				{
					result = model.TermName;
				}
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000B7CC File Offset: 0x000099CC
		public string GetClassName(Guid classId)
		{
			string result = string.Empty;
			if (classId != Guid.Empty)
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(classId);
				if (model != null)
				{
					result = model.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000B804 File Offset: 0x00009A04
		public string GetStudentName(Guid studentId)
		{
			string text = string.Empty;
			if (studentId != Guid.Empty)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(studentId);
				if (model != null)
				{
					text = model.StudentName;
				}
			}
			if (studentId.ToString() == base.UserId)
			{
				text = "<span style=\"color:blue;\">" + text + "</span>";
			}
			return text;
		}

		// Token: 0x040000D4 RID: 212
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040000D5 RID: 213
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000D6 RID: 214
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x040000D7 RID: 215
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x040000D8 RID: 216
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000D9 RID: 217
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000DA RID: 218
		protected HtmlForm form1;

		// Token: 0x040000DB RID: 219
		protected Panel PnlAdminTop;

		// Token: 0x040000DC RID: 220
		protected Panel PnlSchool;

		// Token: 0x040000DD RID: 221
		protected Area_Class Area_Class1;

		// Token: 0x040000DE RID: 222
		protected CustomValidator CustomValidator2;

		// Token: 0x040000DF RID: 223
		protected DropDownList ddlSearchType;

		// Token: 0x040000E0 RID: 224
		protected TextBox txtKeywords;

		// Token: 0x040000E1 RID: 225
		protected Button btnSearch;

		// Token: 0x040000E2 RID: 226
		protected GridView gvInfo;

		// Token: 0x040000E3 RID: 227
		protected Panel pnlPage;

		// Token: 0x040000E4 RID: 228
		protected AspNetPager AspNetPager1;

		// Token: 0x040000E5 RID: 229
		protected Panel pnlButtons;

		// Token: 0x040000E6 RID: 230
		protected CheckBox chkAll1;

		// Token: 0x040000E7 RID: 231
		protected Button btnDel;
	}
}
