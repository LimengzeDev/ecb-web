using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000098 RID: 152
	public class JC_Timetable_Show : AdminCommonJC
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x00051F54 File Offset: 0x00050154
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.id);
				bool flag2 = this.id != Guid.Empty;
				if (flag2)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00051FB0 File Offset: 0x000501B0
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

		// Token: 0x060003FA RID: 1018 RVA: 0x0005206C File Offset: 0x0005026C
		public string GetTeacherName(string SubjectCode, DataTable dtCourse)
		{
			string result = string.Empty;
			bool flag = SubjectCode != "CM" && SubjectCode != "0" && SubjectCode != "AMStudy";
			if (flag)
			{
				DataRow[] array = dtCourse.Select(" SubjectCode='" + SubjectCode + "' ");
				bool flag2 = array.Length != 0;
				if (flag2)
				{
					result = array[0]["TName"].ToString();
				}
			}
			return result;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000520EC File Offset: 0x000502EC
		public void Bind()
		{
			this.modelClass = new ECB.PC.BLL.JC_ClassInfos().GetModel(this.id);
			ECB.PC.Model.ecb_place model = new ECB.PC.BLL.ecb_place().GetModel(this.id);
			bool flag = this.modelClass != null;
			if (flag)
			{
				int maxNumber = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
				{
					" a.ColumnId=",
					this.modelClass.SchoolId,
					" AND a.TermId='",
					((new JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClass.SchoolId)) != null) ? new JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClass.SchoolId)).ID : Guid.Empty).ToString(),
					"' AND a.ClassId='",
					this.modelClass.ID.ToString(),
					"' AND StartTime IS NOT NULL"
				}));
				DataTable classTimetable = this.bll_TimeTable.GetClassTimetable(Convert.ToInt32(this.modelClass.SchoolId), this.modelClass.ID);
				this.BindTimeTable(maxNumber, classTimetable, this.modelClass.ID);
				this.lblTitle.Text = this.modelClass.ClassName + "课表";
			}
			else
			{
				bool flag2 = model != null;
				if (flag2)
				{
					int maxNumber2 = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
					{
						" a.ColumnId=",
						model.ColumnId.ToString(),
						" AND a.TermId='",
						((new JC_TermInfos().GetCurTerm(model.ColumnId.Value) != null) ? new JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId)).ID : Guid.Empty).ToString(),
						"'  AND a.PlaceId='",
						model.Id.ToString(),
						"' AND StartTime IS NOT NULL"
					}));
					DataTable placeTimetable = this.bll_TimeTable.GetPlaceTimetable(Convert.ToInt32(model.ColumnId), model.Id);
					this.BindTimeTable(maxNumber2, placeTimetable, model.Id);
					this.lblTitle.Text = model.Name + "课表";
				}
				else
				{
					this.lblTitle.Text = "课表";
					this.lalTimeTable.Text = this.GetTimeTable();
				}
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0005238C File Offset: 0x0005058C
		public void BindTimeTable(int _maxNum, DataTable dtClassTimeTable, Guid Id)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th colspan='2'></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType((new JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID) != null) ? new JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID : Guid.Empty, base.modelAreaUser.ColumnID, Id).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num5 = int.Parse(dataRow["Count"].ToString());
					string text = dataRow["LessonType"].ToString();
					string a = text;
					if (!(a == "0"))
					{
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (a == "3")
								{
									num4 = num5;
								}
							}
							else
							{
								num3 = num5;
							}
						}
						else
						{
							num2 = num5;
						}
					}
					else
					{
						num = num5;
					}
				}
				for (int i = 1; i <= _maxNum; i++)
				{
					bool flag3 = i == num + num2 + 1;
					if (flag3)
					{
						stringBuilder.Append("<tr><td colspan='9' style'height: 50px;'>==午休==</td></tr>");
					}
					stringBuilder.Append("<tr>");
					bool flag4 = num > 0;
					if (flag4)
					{
						bool flag5 = i == 1;
						if (flag5)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num.ToString() + "'>早读</td>");
						}
					}
					bool flag6 = num2 > 0;
					if (flag6)
					{
						bool flag7 = i == num + 1;
						if (flag7)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num2.ToString() + "'>上午</td>");
						}
					}
					bool flag8 = num3 > 0;
					if (flag8)
					{
						bool flag9 = i == num + num2 + 1;
						if (flag9)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num3.ToString() + "'>下午</td>");
						}
					}
					bool flag10 = num4 > 0;
					if (flag10)
					{
						bool flag11 = i == num + num2 + num3 + 1;
						if (flag11)
						{
							stringBuilder.Append("<td class='type' rowspan='" + num4.ToString() + "'>晚自习</td>");
						}
					}
					stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
					for (int j = 1; j <= 7; j++)
					{
						DataRow[] array = dtClassTimeTable.Select(string.Concat(new string[]
						{
							"Weekday='",
							j.ToString(),
							"' AND Class='",
							i.ToString(),
							"'"
						}));
						bool flag12 = array.Length != 0;
						if (flag12)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							string[] array2 = new string[7];
							array2[0] = "<td class='classid'><div>";
							array2[1] = array[0]["SubjectName"].ToString();
							array2[2] = "<div>";
							int num6 = 3;
							object obj2 = array[0]["Name"];
							array2[num6] = ((obj2 != null) ? obj2.ToString() : null);
							array2[4] = "</div>";
							array2[5] = array[0]["CName"].ToString();
							array2[6] = "</div></td>";
							stringBuilder2.Append(string.Concat(array2));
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

		// Token: 0x060003FD RID: 1021 RVA: 0x00052790 File Offset: 0x00050990
		private string GetTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 1; i <= 8; i++)
			{
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
				for (int j = 1; j <= 7; j++)
				{
					stringBuilder.Append("<td></td>");
				}
				stringBuilder.Append("</tr>");
				bool flag = i == 4;
				if (flag)
				{
					stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040008C8 RID: 2248
		private Guid id = Guid.Empty;

		// Token: 0x040008C9 RID: 2249
		private ECB.PC.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x040008CA RID: 2250
		private ECB.PC.BLL.ecb_TimeTable bll_TimeTable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x040008CB RID: 2251
		private ECB.PC.Model.JC_ClassInfos modelClass = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x040008CC RID: 2252
		protected HtmlForm form1;

		// Token: 0x040008CD RID: 2253
		protected Panel pnlTeacherTimeTable;

		// Token: 0x040008CE RID: 2254
		protected Label lblTitle;

		// Token: 0x040008CF RID: 2255
		protected Literal lalTimeTable;
	}
}
