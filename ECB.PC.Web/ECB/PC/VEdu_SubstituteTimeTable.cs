using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009B RID: 155
	public class VEdu_SubstituteTimeTable : AdminCommonJC
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x000529DC File Offset: 0x00050BDC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00052A18 File Offset: 0x00050C18
		private string GetDayWeek(int n)
		{
			string result = string.Empty;
			switch (n)
			{
			case 0:
				result = "星期日";
				break;
			case 1:
				result = "星期一";
				break;
			case 2:
				result = "星期二";
				break;
			case 3:
				result = "星期三";
				break;
			case 4:
				result = "星期四";
				break;
			case 5:
				result = "星期五";
				break;
			case 6:
				result = "星期六";
				break;
			case 7:
				result = "星期日";
				break;
			default:
				result = "";
				break;
			}
			return result;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00052AA8 File Offset: 0x00050CA8
		public string GetSubjectName(string SubjectCode, string DictText, DataTable dtSubject)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(DictText);
			if (flag)
			{
				result = DictText;
			}
			else
			{
				bool flag2 = SubjectCode == "CM";
				if (flag2)
				{
					result = "班会";
				}
				else
				{
					bool flag3 = SubjectCode == "0";
					if (flag3)
					{
						result = "自习";
					}
					else
					{
						bool flag4 = SubjectCode == "AMStudy";
						if (flag4)
						{
							result = "早自习";
						}
						else
						{
							DataRow[] array = dtSubject.Select("DictValue='" + SubjectCode + "'");
							bool flag5 = array.Length != 0;
							if (flag5)
							{
								result = array[0]["DictText"].ToString();
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00052B64 File Offset: 0x00050D64
		public void Bind()
		{
			YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(base.UserId));
			bool flag = modelByUserId != null;
			if (flag)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID));
				int teacherMaxNum = this.bll_TimeTable.GetTeacherMaxNum(modelByUserId.UserNo, curTerm.ID);
				DataTable dtClassTimeTable = this.bll_TimeTable.GetTeacherTimeTableList(modelByUserId.UserNo, curTerm.ID).Tables[0];
				this.BindTimeTable(teacherMaxNum, dtClassTimeTable);
				this.lblTitle.Text = "我的课表";
			}
			else
			{
				this.lblTitle.Text = "我的课表";
				this.lalTimeTable.Text = this.GetTimeTable();
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00052C2C File Offset: 0x00050E2C
		public void BindTimeTable(int _maxNum, DataTable dtClassTimeTable)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			DataTable dtSubject = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				for (int i = 1; i <= _maxNum; i++)
				{
					stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
					for (int j = 1; j <= 7; j++)
					{
						DataRow[] array = dtClassTimeTable.Select(string.Concat(new string[]
						{
							"Weekday='",
							j.ToString(),
							"' AND Number='",
							i.ToString(),
							"'"
						}));
						bool flag3 = array.Length != 0;
						if (flag3)
						{
							string text = string.Concat(new string[]
							{
								"  gradeid='",
								array[0]["GradeId"].ToString(),
								"'  subjectcode='",
								array[0]["SubjectCode"].ToString(),
								"'   weekname='",
								this.GetDayWeek(j),
								"'      classid='",
								array[0]["ClassId"].ToString(),
								"' weekid='",
								j.ToString(),
								"' sectionnum='",
								i.ToString(),
								"' ClassName='",
								array[0]["ClassName"].ToString(),
								"'"
							});
							stringBuilder.Append(string.Concat(new string[]
							{
								"<td class='classid'  style='cursor:pointer'  ",
								text,
								"><div>",
								this.GetSubjectName(array[0]["SubjectCode"].ToString(), array[0]["DictText"].ToString(), dtSubject),
								"<br/>",
								array[0]["ClassName"].ToString(),
								"</div></td>"
							}));
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			this.lalTimeTable.Text = stringBuilder.ToString();
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00052EC8 File Offset: 0x000510C8
		private string GetTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 1; i <= 8; i++)
			{
				stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
				for (int j = 1; j <= 7; j++)
				{
					stringBuilder.Append("<td></td>");
				}
				stringBuilder.Append("</tr>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040008E7 RID: 2279
		private ECB.PC.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x040008E8 RID: 2280
		private ecb_TimeTable bll_TimeTable = new ecb_TimeTable();

		// Token: 0x040008E9 RID: 2281
		protected HtmlForm form1;

		// Token: 0x040008EA RID: 2282
		protected Panel pnlSearch;

		// Token: 0x040008EB RID: 2283
		protected Area_Basic Area_Basic1;

		// Token: 0x040008EC RID: 2284
		protected HiddenField hidClassId;

		// Token: 0x040008ED RID: 2285
		protected HiddenField hidWeekId;

		// Token: 0x040008EE RID: 2286
		protected HiddenField hidSectionNum;

		// Token: 0x040008EF RID: 2287
		protected HiddenField hidClassName;

		// Token: 0x040008F0 RID: 2288
		protected HiddenField hidwkid;

		// Token: 0x040008F1 RID: 2289
		protected HiddenField hidscnum;

		// Token: 0x040008F2 RID: 2290
		protected HiddenField hidweekname;

		// Token: 0x040008F3 RID: 2291
		protected HiddenField hidGradeId;

		// Token: 0x040008F4 RID: 2292
		protected HiddenField hidcourse;

		// Token: 0x040008F5 RID: 2293
		protected Panel pnlTeacherTimeTable;

		// Token: 0x040008F6 RID: 2294
		protected Label lblTitle;

		// Token: 0x040008F7 RID: 2295
		protected Literal lalTimeTable;

		// Token: 0x040008F8 RID: 2296
		protected Panel pnlCourseTimeTable;

		// Token: 0x040008F9 RID: 2297
		protected HtmlGenericControl lading;
	}
}
