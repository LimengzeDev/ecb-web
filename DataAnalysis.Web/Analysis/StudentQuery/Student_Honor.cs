using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000017 RID: 23
	public class Student_Honor : AdminCommonJC
	{
		// Token: 0x06000080 RID: 128 RVA: 0x0000CC68 File Offset: 0x0000AE68
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["Id"] != null)
			{
				this._studentId = new Guid(base.Request.QueryString["Id"]);
			}
			if (!base.IsPostBack)
			{
				if (!(this._studentId != Guid.Empty))
				{
					throw new Exception("非法的参数！");
				}
				this.Bind();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000CCEE File Offset: 0x0000AEEE
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		public void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentHonors", where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_StudentHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "CreateDate desc", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000CD70 File Offset: 0x0000AF70
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UserID='" + this._studentId + "'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (AwardsName like '%{0}%' or ToAwardsUnit like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000CDEC File Offset: 0x0000AFEC
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				result = model.AreaName;
			}
			return result;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000CE2C File Offset: 0x0000B02C
		public string GetTermName(Guid TermId)
		{
			string result = string.Empty;
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(TermId);
			if (model != null)
			{
				result = model.TermName;
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000CE60 File Offset: 0x0000B060
		public string GetGradeName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		public string GetClassName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				this.modelClassInfos = this.bllClassInfos.GetModel(new Guid(obj.ToString()));
				if (this.modelClassInfos != null)
				{
					result = this.modelClassInfos.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000CF00 File Offset: 0x0000B100
		public string GetStudentName(object obj)
		{
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel((Guid)obj);
			string result;
			if (model != null)
			{
				result = model.StudentName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (list.Tables[0].Rows.Count > 0)
					{
						result = list.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000D060 File Offset: 0x0000B260
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000D06A File Offset: 0x0000B26A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000D074 File Offset: 0x0000B274
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				object obj = DataBinder.Eval(e.Row.DataItem, "IsPassTeacher");
				bool flag = false;
				bool.TryParse(DataBinder.Eval(e.Row.DataItem, "IsPassTeacher").ToString(), out flag);
				bool flag2 = false;
				bool.TryParse(DataBinder.Eval(e.Row.DataItem, "IsPassSchool").ToString(), out flag2);
				if (flag)
				{
					Control control = e.Row.FindControl("spanEdit");
					if (control != null)
					{
						control.Visible = false;
					}
				}
				this.modelClassInfos = this.bllClassInfos.GetModel((Guid)DataBinder.Eval(e.Row.DataItem, "ClassID"));
				if (!string.IsNullOrEmpty(this.modelClassInfos.TeacherNo) && base.UserName == this.modelClassInfos.TeacherNo && flag)
				{
					Button button = e.Row.FindControl("btnClassHomepage") as Button;
					button.Visible = true;
					bool flag3 = (bool)DataBinder.Eval(e.Row.DataItem, "IsShowInClass");
					if (flag3)
					{
						button.Text = "班级主页取消";
						button.CssClass = "btnRed check-action";
					}
					else
					{
						button.Text = "班级主页显示";
					}
				}
				if (base.RoleLevel.Contains(4.ToString()) && flag2)
				{
					Button button2 = e.Row.FindControl("btnSchoolHomepage") as Button;
					button2.Visible = true;
					bool flag4 = (bool)DataBinder.Eval(e.Row.DataItem, "IsShowInSchool");
					if (flag4)
					{
						button2.Text = "学校主页取消";
						button2.CssClass = "btnRed check-action";
					}
					else
					{
						button2.Text = "学校主页显示";
					}
				}
			}
		}

		// Token: 0x040000DC RID: 220
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000DD RID: 221
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040000DE RID: 222
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000DF RID: 223
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x040000E0 RID: 224
		private YunEdu.BLL.JC_StudentHonors bllStudentHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x040000E1 RID: 225
		private Guid _studentId;

		// Token: 0x040000E2 RID: 226
		protected HtmlForm form1;

		// Token: 0x040000E3 RID: 227
		protected Panel pnlButtons;

		// Token: 0x040000E4 RID: 228
		protected TextBox txtKeywords;

		// Token: 0x040000E5 RID: 229
		protected Button btnSearch;

		// Token: 0x040000E6 RID: 230
		protected GridView gvData;

		// Token: 0x040000E7 RID: 231
		protected Panel pnlPage;

		// Token: 0x040000E8 RID: 232
		protected AspNetPager AspNetPager1;
	}
}
