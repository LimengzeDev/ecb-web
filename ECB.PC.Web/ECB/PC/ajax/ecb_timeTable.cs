using System;
using System.Data;
using System.Text;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A6 RID: 166
	public class ecb_timeTable : IHttpHandler
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x0005FA2C File Offset: 0x0005DC2C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				string text2 = text;
				string text3 = text2;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text3);
				if (num <= 1989921927U)
				{
					if (num <= 876427871U)
					{
						if (num != 682575330U)
						{
							if (num == 876427871U)
							{
								if (text3 == "showClassTimeTable")
								{
									this.showClassTimeTable(context);
								}
							}
						}
						else if (text3 == "submitClassTimeTable")
						{
							this.submitClassTimeTable(context);
						}
					}
					else if (num != 1519339742U)
					{
						if (num != 1964620692U)
						{
							if (num == 1989921927U)
							{
								if (text3 == "GetTeacherInfo")
								{
									this.GetTeacherInfo(context);
								}
							}
						}
						else if (text3 == "GetTimeTableTotal")
						{
							this.GetTimeTableTotal(context);
						}
					}
					else if (text3 == "GetTeacherInfoCount")
					{
						this.GetTeacherInfoCount(context);
					}
				}
				else if (num <= 2701404293U)
				{
					if (num != 2058380588U)
					{
						if (num != 2295059946U)
						{
							if (num == 2701404293U)
							{
								if (text3 == "GetGradeTimeTableData")
								{
									this.GetGradeTimeTableData(context);
								}
							}
						}
						else if (text3 == "GetTimeTableData")
						{
							this.GetTimeTableData(context);
						}
					}
					else if (text3 == "GetTimeTableTitle")
					{
						this.GetTimeTableTitle(context);
					}
				}
				else if (num != 3115068025U)
				{
					if (num != 3679389170U)
					{
						if (num == 3771181372U)
						{
							if (text3 == "submitPlace")
							{
								this.submitPlace(context);
							}
						}
					}
					else if (text3 == "getTeaTimeTable")
					{
						this.getTeaTimeTable(context);
					}
				}
				else if (text3 == "getStudentTimeTable")
				{
					this.getStudentTimeTable(context);
				}
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0005FC6C File Offset: 0x0005DE6C
		private void GetTeacherInfoCount(HttpContext context)
		{
			int num = 0;
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["classlId"];
			string s = context.Request.Form["weekid"];
			string s2 = context.Request.Form["sectionnum"];
			string value = context.Request.Form["course"];
			bool flag = string.IsNullOrEmpty(value);
			if (flag)
			{
				value = Guid.NewGuid().ToString();
			}
			string text3 = context.Request.Form["GradeId"];
			string a = context.Request.Form["sub"];
			bool flag2 = string.IsNullOrEmpty(text3);
			if (flag2)
			{
				text3 = Guid.NewGuid().ToString();
			}
			this.modelTer = this.bllTer.GetModelByUserId(new Guid(this._ac.UserId));
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this._ac.modelAreaUser.ColumnID));
			StringBuilder stringBuilder = new StringBuilder();
			bool flag3 = this.modelTer != null;
			if (flag3)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" TeacherNo !='",
					this._ac.UserName,
					"' and a.TermID='",
					curTerm.ID.ToString(),
					"'  and b.StatusCode=1"
				}));
				bool flag4 = a == "1";
				if (flag4)
				{
					bool flag5 = !string.IsNullOrEmpty(text2);
					if (flag5)
					{
						stringBuilder.Append(" and a.ClassId='" + text2 + "'");
					}
				}
				else
				{
					bool flag6 = a == "2";
					if (flag6)
					{
						bool flag7 = !string.IsNullOrEmpty(text3);
						if (flag7)
						{
							stringBuilder.Append(" and a.GradeId='" + text3 + "'");
						}
					}
				}
				num = this.bll_TimeTable.GetTerRecordCount(int.Parse(s), int.Parse(s2), stringBuilder.ToString());
			}
			context.Response.Write(num);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0005FEC0 File Offset: 0x0005E0C0
		private void GetTeacherInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 10;
			int value = 1;
			string text = context.Request.Form["pageSize"];
			string text2 = context.Request.Form["currentPageIndex"];
			bool flag = !string.IsNullOrEmpty(text) && text != "0";
			if (flag)
			{
				int.TryParse(text, out num);
			}
			bool flag2 = !string.IsNullOrEmpty(text2) && text2 != "0";
			if (flag2)
			{
				int.TryParse(text2, out value);
			}
			string text3 = context.Request.Form["ColumnId"];
			string text4 = context.Request.Form["classlId"];
			string s = context.Request.Form["weekid"];
			string s2 = context.Request.Form["sectionnum"];
			string value2 = context.Request.Form["course"];
			bool flag3 = string.IsNullOrEmpty(value2);
			if (flag3)
			{
				value2 = Guid.NewGuid().ToString();
			}
			string text5 = context.Request.Form["GradeId"];
			bool flag4 = string.IsNullOrEmpty(text5);
			if (flag4)
			{
				text5 = Guid.NewGuid().ToString();
			}
			string text6 = context.Request.Form["sub"];
			this.modelTer = this.bllTer.GetModelByUserId(new Guid(this._ac.UserId));
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this._ac.modelAreaUser.ColumnID));
			bool flag5 = this.modelTer != null;
			if (flag5)
			{
				stringBuilder2.Append(string.Concat(new string[]
				{
					" TeacherNo !='",
					this._ac.UserName,
					"' and a.TermID='",
					curTerm.ID.ToString(),
					"'"
				}));
				bool flag6 = text6 == "1";
				if (flag6)
				{
					bool flag7 = !string.IsNullOrEmpty(text4);
					if (flag7)
					{
						stringBuilder2.Append(" and a.ClassId='" + text4 + "'");
					}
				}
				else
				{
					bool flag8 = text6 == "2";
					if (flag8)
					{
						bool flag9 = !string.IsNullOrEmpty(text5);
						if (flag9)
						{
							stringBuilder2.Append(" and a.GradeId='" + text5 + "'");
						}
					}
				}
				DataTable dataTable = this.bll_TimeTable.GetListByPage(int.Parse(s), int.Parse(s2), stringBuilder2.ToString(), Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				bool flag10 = dataTable.Rows.Count > 0;
				if (flag10)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text7 = "";
						bool flag11 = !string.IsNullOrEmpty(dataRow["Telephone"].ToString());
						if (flag11)
						{
							text7 = DESEncrypt.Decrypt(dataRow["Telephone"].ToString());
						}
						StringBuilder stringBuilder3 = stringBuilder;
						string[] array = new string[9];
						array[0] = "<tr><td>";
						int num2 = 1;
						object obj2 = dataRow["UserNo"];
						array[num2] = ((obj2 != null) ? obj2.ToString() : null);
						array[2] = "</td><td>";
						int num3 = 3;
						object obj3 = dataRow["TName"];
						array[num3] = ((obj3 != null) ? obj3.ToString() : null);
						array[4] = "</td><td style='text-align: left;'>";
						array[5] = this.TeachingSubject(dataRow["UserNo"].ToString(), curTerm.ID, text5, text4, text6);
						array[6] = "</td><td>";
						array[7] = text7;
						array[8] = "</td></tr>";
						stringBuilder3.Append(string.Concat(array));
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan=4>暂无数据</td></tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00060330 File Offset: 0x0005E530
		public string TeachingSubject(string TeacherNo, Guid TermId, string GradeId, string ClassId, string selectType)
		{
			string text = "";
			string[] array = new string[5];
			array[0] = "TeacherNo='";
			array[1] = TeacherNo;
			array[2] = "' AND  TermID='";
			int num = 3;
			Guid guid = TermId;
			array[num] = guid.ToString();
			array[4] = "'";
			string text2 = string.Concat(array);
			bool flag = !string.IsNullOrEmpty(GradeId) && selectType == "2";
			if (flag)
			{
				text2 = text2 + " AND GradeID='" + GradeId + "'";
			}
			bool flag2 = !string.IsNullOrEmpty(ClassId) && selectType == "1";
			if (flag2)
			{
				text2 = text2 + " AND ClassID='" + ClassId + "'";
			}
			DataTable dataTable = this.bll_TimeTable.GetTeachingSubject(text2).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string str = text;
				object obj2 = dataRow["DictText"];
				text = str + ((obj2 != null) ? obj2.ToString() : null) + "、";
			}
			bool flag3 = !string.IsNullOrEmpty(text);
			if (flag3)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00060498 File Offset: 0x0005E698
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

		// Token: 0x06000468 RID: 1128 RVA: 0x0006054C File Offset: 0x0005E74C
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

		// Token: 0x06000469 RID: 1129 RVA: 0x000605CC File Offset: 0x0005E7CC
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

		// Token: 0x0600046A RID: 1130 RVA: 0x00060688 File Offset: 0x0005E888
		private void showClassTimeTable(HttpContext context)
		{
			string empty = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.Form["classId"], out empty2);
			string text = context.Request.Form["type"];
			string text2 = context.Request.Form["Term"];
			string text3 = context.Request.Form["TeacherNO"];
			string arg = "";
			this.modelClassInfo = this.bllClassInfo.GetModel(empty2);
			bool flag = this.modelClassInfo != null;
			if (flag)
			{
				DataTable dataTable = this.bllTimetableConfig.GetList("TermID='" + ((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)).ID : Guid.Empty).ToString() + "'   ORDER BY Number DESC").Tables[0];
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					int maxNum = Convert.ToInt32(dataTable.Rows[0]["Number"]);
					DataTable classTimetable = this.bll_TimeTable.GetClassTimetable(Convert.ToInt32(this.modelClassInfo.SchoolId), this.modelClassInfo.ID);
					stringBuilder.Append(this.BindCourseTimeTable(maxNum, classTimetable, text, this.modelClassInfo.ID));
				}
				else
				{
					stringBuilder.Append("当前班级没有课表时间配置，请前往配置！");
				}
				arg = this.modelClassInfo.ClassName;
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			bool flag3 = text == "setClassTimeTable";
			if (flag3)
			{
				context.Response.Write(stringBuilder.ToString());
			}
			else
			{
				string s = string.Format("{{\"title\":\"{0}\",\"data\":\"{1}\"}}", arg, stringBuilder.ToString());
				context.Response.Write(s);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000608A4 File Offset: 0x0005EAA4
		private string SetTimeTable(int _maxNum, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType(new YunEdu.BLL.JC_TermInfos().GetCurTerm(this._ac.modelAreaUser.ColumnID).ID, this._ac.modelAreaUser.ColumnID, classId).Tables[0];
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
			DataTable dtCourse = this.bllGradeSubjectConfig.GetSubjectByClassID(classId.ToString(), "", true).Tables[0];
			for (int i = 1; i <= _maxNum; i++)
			{
				bool flag = i == num + num2 + 1;
				if (flag)
				{
					stringBuilder.Append("<tr><td colspan='9' style'height: 50px;'>==午休==</td></tr>");
				}
				stringBuilder.Append("<tr>");
				bool flag2 = num > 0;
				if (flag2)
				{
					bool flag3 = i == 1;
					if (flag3)
					{
						stringBuilder.Append("<td class='type' rowspan='" + num.ToString() + "'>早读</td>");
					}
				}
				bool flag4 = num2 > 0;
				if (flag4)
				{
					bool flag5 = i == num + 1;
					if (flag5)
					{
						stringBuilder.Append("<td class='type' rowspan='" + num2.ToString() + "'>上午</td>");
					}
				}
				bool flag6 = num3 > 0;
				if (flag6)
				{
					bool flag7 = i == num + num2 + 1;
					if (flag7)
					{
						stringBuilder.Append("<td class='type' rowspan='" + num3.ToString() + "'>下午</td>");
					}
				}
				bool flag8 = num4 > 0;
				if (flag8)
				{
					bool flag9 = i == num + num2 + num3 + 1;
					if (flag9)
					{
						stringBuilder.Append("<td class='type' rowspan='" + num4.ToString() + "'>晚自习</td>");
					}
				}
				stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
				for (int j = 1; j <= 7; j++)
				{
					bool flag10 = this.bllTimetableConfig.GetRecordCount(string.Concat(new string[]
					{
						"SchoolColumnID='",
						this.modelClassInfo.SchoolId,
						"' AND TermID='",
						((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)).ID : Guid.Empty).ToString(),
						"' AND Weekday=",
						j.ToString(),
						" AND Number=",
						i.ToString()
					})) > 0;
					if (flag10)
					{
						string text2 = string.Concat(new string[]
						{
							" dayofweek='",
							j.ToString(),
							"'  sectionnum='",
							i.ToString(),
							"' "
						});
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td class='classCourse'><div><select id='ddlCourse",
							j.ToString(),
							"|",
							i.ToString(),
							"'",
							text2,
							"onchange=\"selectCourse(this)\"><option value='-1'></option>",
							this.bindCourse(dtCourse, ""),
							"</select></div></td>"
						}));
					}
					else
					{
						stringBuilder.Append("<td></td>");
					}
				}
				stringBuilder.Append("</tr>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00060D04 File Offset: 0x0005EF04
		public string BindCourseTimeTable(int _maxNum, DataTable dtClassTimeTable, string _type, Guid classId)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28").Tables[0];
			DataTable dataTable2 = new ECB.PC.BLL.JC_Subjects().GetClassTeacher("ClassID='" + this.modelClassInfo.ID.ToString() + "'").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th></th><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				DataTable dataTable3 = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType(new YunEdu.BLL.JC_TermInfos().GetCurTerm(this._ac.modelAreaUser.ColumnID).ID, this._ac.modelAreaUser.ColumnID, classId).Tables[0];
				foreach (object obj in dataTable3.Rows)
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
				DataTable dtCourse = this.bllGradeSubjectConfig.GetSubjectByClassID(this.modelClassInfo.ID.ToString(), "", true).Tables[0];
				DataTable dtPlace = new ECB.PC.BLL.ecb_place().GetList(0, "ColumnId='" + this.modelClassInfo.SchoolId + "' AND CategoryCode !='03'", "CategoryCode,SortID").Tables[0];
				DataTable dataTable4 = this.bllTimetableConfig.GetList("TermID='" + ((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelClassInfo.SchoolId)).ID : Guid.Empty).ToString() + "'   ORDER BY Number DESC").Tables[0];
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
							string subCode = array[0]["SubjectCode"].ToString();
							string text2 = string.Concat(new string[]
							{
								" classid='",
								array[0]["ClassId"].ToString(),
								"' dayofweek='",
								j.ToString(),
								"'  sectionnum='",
								i.ToString(),
								"' "
							});
							bool flag13 = dataTable4.Select(" Weekday =" + j.ToString() + " AND Number=" + i.ToString()).Length != 0;
							if (flag13)
							{
								bool flag14 = _type == "setClassTimeTable";
								if (flag14)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<td class='classCourse'><div>科目：<select id='ddlCourse",
										j.ToString(),
										"|",
										i.ToString(),
										"'",
										text2,
										"onchange=\"selectCourse(this)\"><option value='-1'></option>",
										this.bindCourse(dtCourse, subCode),
										"</select></div>"
									}));
									stringBuilder.Append(string.Concat(new string[]
									{
										"<div>场地：<select id='ddlPlace",
										j.ToString(),
										"|",
										i.ToString(),
										"'",
										text2,
										"onchange=\"selectPlace(this)\">",
										this.bindPlace(dtPlace, array[0]["PlaceId"].ToString()),
										"</select></div></td>"
									}));
								}
								else
								{
									StringBuilder stringBuilder2 = stringBuilder;
									string[] array2 = new string[7];
									array2[0] = "<td class='classid'>";
									array2[1] = array[0]["SubjectName"].ToString();
									array2[2] = "<div>";
									int num6 = 3;
									object obj2 = array[0]["Name"];
									array2[num6] = ((obj2 != null) ? obj2.ToString() : null);
									array2[4] = "</div>";
									array2[5] = array[0]["CName"].ToString();
									array2[6] = "</td>";
									stringBuilder2.Append(string.Concat(array2));
								}
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
						else
						{
							bool flag15 = _type == "setClassTimeTable";
							if (flag15)
							{
								stringBuilder.Append("<td></td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				bool flag16 = _type == "setClassTimeTable";
				if (flag16)
				{
					stringBuilder.Append(this.SetTimeTable(_maxNum, classId));
				}
				else
				{
					stringBuilder.Append(this.GetTimeTable());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00061424 File Offset: 0x0005F624
		private void submitClassTimeTable(HttpContext context)
		{
			string str = "";
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			string text = context.Request.Form["subjectCode"];
			string text2 = context.Request.Form["weekDay"];
			string text3 = context.Request.Form["number"];
			Guid.TryParse(context.Request.Form["classId"], out empty);
			Guid.TryParse(context.Request.Form["teacherId"], out empty2);
			this.modelClassInfo = this.bllClassInfo.GetModel(empty);
			bool flag = this.modelClassInfo != null;
			if (flag)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(int.Parse(this.modelClassInfo.SchoolId));
				bool flag2 = curTerm != null;
				if (flag2)
				{
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					string[] array = new string[7];
					array[0] = " UserName in (select top 1 TeacherNo from JC_Subjects where ClassID='";
					int num = 1;
					Guid guid = empty;
					array[num] = guid.ToString();
					array[2] = "' and SubjectCode='";
					array[3] = text;
					array[4] = "'and SchoolYear='";
					array[5] = curTerm.SchoolYear;
					array[6] = "' and StatusCode=1)";
					DataTable dataTable = aspnet_Membership.GetList(string.Concat(array)).Tables[0];
					ECB.PC.BLL.ecb_TimeTable ecb_TimeTable = this.bll_TimeTable;
					string[] array2 = new string[6];
					array2[0] = "ClassId='";
					int num2 = 1;
					guid = empty;
					array2[num2] = guid.ToString();
					array2[2] = "' AND  Weekday=";
					array2[3] = text2;
					array2[4] = " AND Number=";
					array2[5] = text3;
					DataTable dataTable2 = ecb_TimeTable.GetList(string.Concat(array2)).Tables[0];
					bool flag3 = dataTable2.Rows.Count > 0;
					if (flag3)
					{
						bool flag4 = dataTable.Rows.Count > 0;
						if (flag4)
						{
							ECB.PC.BLL.ecb_TimeTable ecb_TimeTable2 = this.bll_TimeTable;
							string[] array3 = new string[11];
							array3[0] = "TeacherId ='";
							array3[1] = dataTable.Rows[0]["UserId"].ToString();
							array3[2] = "'  and Weekday=";
							array3[3] = text2;
							array3[4] = " and Number=";
							array3[5] = text3;
							array3[6] = " and TermID='";
							array3[7] = curTerm.ID.ToString();
							array3[8] = "' and ClassId<>'";
							int num3 = 9;
							guid = empty;
							array3[num3] = guid.ToString();
							array3[10] = "'";
							DataTable dataTable3 = ecb_TimeTable2.GetList(string.Concat(array3)).Tables[0];
							bool flag5 = dataTable3.Rows.Count <= 0 && this.bll_TimeTable.UpdateCourse(empty, Convert.ToInt32(text2), Convert.ToInt32(text3), text, new Guid(dataTable.Rows[0]["UserId"].ToString()));
							if (flag5)
							{
								str = "设置成功！";
							}
							else
							{
								str = "该任课教师当前存在上课安排！";
							}
						}
						else
						{
							str = "该科目没有任课教师！";
						}
					}
				}
			}
			else
			{
				str = "参数有误，请稍后重试";
			}
			string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
			context.Response.Write(s);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00061748 File Offset: 0x0005F948
		private void submitPlace(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			string text = context.Request.Form["weekDay"];
			string text2 = context.Request.Form["number"];
			Guid.TryParse(context.Request.Form["classId"], out empty);
			Guid.TryParse(context.Request.Form["placeId"], out empty2);
			this.modelClassInfo = this.bllClassInfo.GetModel(empty);
			bool flag = this.modelClassInfo != null;
			string str;
			if (flag)
			{
				ECB.PC.BLL.ecb_TimeTable ecb_TimeTable = this.bll_TimeTable;
				string[] array = new string[9];
				array[0] = " PlaceId='";
				int num = 1;
				Guid guid = empty2;
				array[num] = guid.ToString();
				array[2] = "' and Weekday=";
				array[3] = text;
				array[4] = " and Number=";
				array[5] = text2;
				array[6] = " and TermID=(select  TOP 1 ID from JC_TermInfos where ColumnId='";
				array[7] = this.modelClassInfo.SchoolId;
				array[8] = "' AND IsCurrentTerm=1)";
				DataTable dataTable = ecb_TimeTable.GetList(string.Concat(array)).Tables[0];
				ECB.PC.BLL.ecb_TimeTable ecb_TimeTable2 = this.bll_TimeTable;
				string[] array2 = new string[6];
				array2[0] = "ClassId='";
				int num2 = 1;
				guid = empty;
				array2[num2] = guid.ToString();
				array2[2] = "' AND  Weekday=";
				array2[3] = text;
				array2[4] = " AND Number=";
				array2[5] = text2;
				DataTable dataTable2 = ecb_TimeTable2.GetList(string.Concat(array2)).Tables[0];
				bool flag2 = dataTable.Rows.Count <= 0 && dataTable2.Rows.Count > 0;
				if (flag2)
				{
					bool flag3 = this.bll_TimeTable.UpdateTimeTablePlace(empty, Convert.ToInt32(text), Convert.ToInt32(text2), empty2);
					if (flag3)
					{
						str = "设置成功！";
					}
					else
					{
						str = "设置失败！";
					}
				}
				else
				{
					str = "该场地当前存在上课安排！";
				}
			}
			else
			{
				str = "参数有误，请稍后重试";
			}
			string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
			context.Response.Write(s);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00061954 File Offset: 0x0005FB54
		private string bindPlace(DataTable dtPlace, string placeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dtPlace.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = placeId == dataRow["Id"].ToString();
				if (flag)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					string[] array = new string[5];
					array[0] = "<option value='";
					int num = 1;
					object obj2 = dataRow["Id"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = "' selected='selected'>";
					array[3] = dataRow["Name"].ToString();
					array[4] = "</option>";
					stringBuilder2.Append(string.Concat(array));
				}
				else
				{
					StringBuilder stringBuilder3 = stringBuilder;
					string[] array2 = new string[5];
					array2[0] = "<option value='";
					int num2 = 1;
					object obj3 = dataRow["Id"];
					array2[num2] = ((obj3 != null) ? obj3.ToString() : null);
					array2[2] = "'>";
					array2[3] = dataRow["Name"].ToString();
					array2[4] = "</option>";
					stringBuilder3.Append(string.Concat(array2));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00061A94 File Offset: 0x0005FC94
		private void getStudentTimeTable(HttpContext context)
		{
			string empty = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.Form["studentId"], out empty2);
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(empty2);
			bool flag = model != null;
			if (flag)
			{
				DataTable dataTable = this.bllTimetableConfig.GetList("TermID='" + ((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId)).ID : Guid.Empty).ToString() + "'   ORDER BY Number DESC").Tables[0];
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					int num = Convert.ToInt32(dataTable.Rows[0]["Number"]);
					DataTable dataTable2 = this.bll_TimeTable.getStudentTimeTable(model.ID, model.ColumnId.Value).Tables[0];
					bool flag3 = dataTable2.Rows.Count > 0 && num > 0;
					if (flag3)
					{
						stringBuilder.Append("<tr><th></th><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
						int num2 = 0;
						int num3 = 0;
						int num4 = 0;
						int num5 = 0;
						DataTable dataTable3 = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType(new YunEdu.BLL.JC_TermInfos().GetCurTerm(model.ColumnId.Value).ID, this._ac.modelAreaUser.ColumnID, model.ClassID).Tables[0];
						foreach (object obj in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							int num6 = int.Parse(dataRow["Count"].ToString());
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
											num5 = num6;
										}
									}
									else
									{
										num4 = num6;
									}
								}
								else
								{
									num3 = num6;
								}
							}
							else
							{
								num2 = num6;
							}
						}
						for (int i = 1; i <= num; i++)
						{
							bool flag4 = i == num2 + num3 + 1;
							if (flag4)
							{
								stringBuilder.Append("<tr><td colspan='9' style'height: 50px;'>==午休==</td></tr>");
							}
							stringBuilder.Append("<tr>");
							bool flag5 = num2 > 0;
							if (flag5)
							{
								bool flag6 = i == 1;
								if (flag6)
								{
									stringBuilder.Append("<td class='type' rowspan='" + num2.ToString() + "'>早读</td>");
								}
							}
							bool flag7 = num3 > 0;
							if (flag7)
							{
								bool flag8 = i == num2 + 1;
								if (flag8)
								{
									stringBuilder.Append("<td class='type' rowspan='" + num3.ToString() + "'>上午</td>");
								}
							}
							bool flag9 = num4 > 0;
							if (flag9)
							{
								bool flag10 = i == num2 + num3 + 1;
								if (flag10)
								{
									stringBuilder.Append("<td class='type' rowspan='" + num4.ToString() + "'>下午</td>");
								}
							}
							bool flag11 = num5 > 0;
							if (flag11)
							{
								bool flag12 = i == num2 + num3 + num4 + 1;
								if (flag12)
								{
									stringBuilder.Append("<td class='type' rowspan='" + num5.ToString() + "'>晚自习</td>");
								}
							}
							stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
							for (int j = 1; j <= 7; j++)
							{
								DataRow[] array = dataTable2.Select(string.Concat(new string[]
								{
									"Weekday='",
									j.ToString(),
									"' AND Number='",
									i.ToString(),
									"'"
								}));
								bool flag13 = array.Length != 0;
								if (flag13)
								{
									StringBuilder stringBuilder2 = stringBuilder;
									string[] array2 = new string[7];
									array2[0] = "<td class='classCourse'><div>";
									int num7 = 1;
									object obj2 = array[0]["DictText"];
									array2[num7] = ((obj2 != null) ? obj2.ToString() : null);
									array2[2] = "</div><div>";
									int num8 = 3;
									object obj3 = array[0]["Name"];
									array2[num8] = ((obj3 != null) ? obj3.ToString() : null);
									array2[4] = "</div><div>";
									int num9 = 5;
									object obj4 = array[0]["TName"];
									array2[num9] = ((obj4 != null) ? obj4.ToString() : null);
									array2[6] = "</div></td>";
									stringBuilder2.Append(string.Concat(array2));
								}
								else
								{
									stringBuilder.Append("<td class='classCourse'></td>");
								}
							}
						}
						stringBuilder.Append("</tr>");
					}
				}
				else
				{
					stringBuilder.Append("当前班级没有课表时间配置，请前往配置！");
				}
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00061FCC File Offset: 0x000601CC
		private string bindCourse(DataTable dtCourse, string _subCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dtCourse.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = _subCode == dataRow["DictValue"].ToString();
				if (flag)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					string[] array = new string[5];
					array[0] = "<option value='";
					int num = 1;
					object obj2 = dataRow["DictValue"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = "' selected='selected'>";
					array[3] = dataRow["DictText"].ToString();
					array[4] = "</option>";
					stringBuilder2.Append(string.Concat(array));
				}
				else
				{
					StringBuilder stringBuilder3 = stringBuilder;
					string[] array2 = new string[5];
					array2[0] = "<option value='";
					int num2 = 1;
					object obj3 = dataRow["DictValue"];
					array2[num2] = ((obj3 != null) ? obj3.ToString() : null);
					array2[2] = "'>";
					array2[3] = dataRow["DictText"].ToString();
					array2[4] = "</option>";
					stringBuilder3.Append(string.Concat(array2));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0006210C File Offset: 0x0006030C
		private void getTeaTimeTable(HttpContext context)
		{
			string arg = "";
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["ColumnID"];
			string userNo = context.Request.QueryString["TeacherNo"];
			string g = context.Request.QueryString["TermId"];
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(userNo);
			bool flag = modelByUserNo != null;
			if (flag)
			{
				int teacherMaxNum = this.bll_TimeTable.GetTeacherMaxNum(modelByUserNo.UserNo, new Guid(g));
				DataTable dtClassTimeTable = this.bll_TimeTable.GetTeacherTimeTableList(modelByUserNo.UserNo, new Guid(g)).Tables[0];
				stringBuilder.Append(this.BindTimeTable(teacherMaxNum, dtClassTimeTable, "terTimeTable"));
				arg = modelByUserNo.TName;
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			string s = string.Format("{{\"title\":\"{0}\",\"data\":\"{1}\"}}", arg, stringBuilder.ToString());
			context.Response.Write(s);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00062214 File Offset: 0x00060414
		public string BindTimeTable(int _maxNum, DataTable dtClassTimeTable, string _type)
		{
			int num = 0;
			int num2 = 0;
			DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType(new YunEdu.BLL.JC_TermInfos().GetCurTerm(this._ac.modelAreaUser.ColumnID).ID, this._ac.modelAreaUser.ColumnID, Guid.Empty).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num3 = int.Parse(dataRow["Count"].ToString());
				string text = dataRow["LessonType"].ToString();
				string a = text;
				if (!(a == "0"))
				{
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							if (!(a == "3"))
							{
							}
						}
					}
					else
					{
						num2 = num3;
					}
				}
				else
				{
					num = num3;
				}
			}
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dtSubject = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28").Tables[0];
			bool flag2 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag2)
			{
				stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				for (int i = 1; i <= _maxNum; i++)
				{
					bool flag3 = i == num + num2 + 1;
					if (flag3)
					{
						stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
					}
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
						bool flag4 = array.Length != 0;
						if (flag4)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<td class='classid'>",
								this.GetSubjectName(array[0]["SubjectCode"].ToString(), array[0]["DictText"].ToString(), dtSubject),
								"<br/>",
								array[0]["ClassName"].ToString(),
								"</td>"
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00062524 File Offset: 0x00060724
		public void GetGradeTimeTableData(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string s = context.Request.Form["ColumnID"];
			string text = context.Request.Form["TermId"];
			string text2 = context.Request.Form["GradeId"];
			string text3 = context.Request.Form["ClassId"];
			string text4 = " 1=1 ";
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				text4 = text4 + " and a.TermId='" + text + "'";
			}
			bool flag2 = !string.IsNullOrEmpty(text2);
			if (flag2)
			{
				text4 = text4 + " and a.GradeId='" + text2 + "' ";
			}
			bool flag3 = !string.IsNullOrEmpty(text3);
			if (flag3)
			{
				text4 = text4 + " and a.ClassId='" + text3 + "' ";
			}
			int num = int.Parse(context.Request.Form["page"]);
			int num2 = int.Parse(context.Request.Form["limit"]);
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(s));
			bool flag4 = model != null;
			if (flag4)
			{
				DataTable dataTable = this.bll_TimeTable.GetGradeCount(text4).Tables[0];
				DataTable dataTable2 = this.bll_TimeTable.GetTimeTableList(text4 + " AND StartTime IS NOT NULL").Tables[0];
				DataTable dataTable3 = this.bll_TimeTable.GetList(" a.ClassId,b.ClassName,b.OrderId,b.GradeId ", "1=1 GROUP BY a.ClassId,b.ClassName,b.OrderId,b.GradeId", "dbo.ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID").Tables[0];
				bool flag5 = dataTable.Rows.Count > 0;
				if (flag5)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num3 = 0;
						DataTable dataTable4 = dataTable3;
						string str = " GradeId='";
						object obj2 = dataRow["ID"];
						DataRow[] array = dataTable4.Select(str + ((obj2 != null) ? obj2.ToString() : null) + "' ");
						bool flag6 = array.Length != 0;
						if (flag6)
						{
							foreach (DataRow dataRow2 in array)
							{
								bool flag7 = num3 == 0;
								if (flag7)
								{
									StringBuilder stringBuilder2 = stringBuilder;
									string[] array3 = new string[5];
									array3[0] = "<tr><td rowspan='";
									array3[1] = array.Length.ToString();
									array3[2] = "'><div style='width:50px'>";
									int num4 = 3;
									object obj3 = dataRow["GradeName"];
									array3[num4] = ((obj3 != null) ? obj3.ToString() : null);
									array3[4] = "</div></td>";
									stringBuilder2.Append(string.Concat(array3));
									num3 = 1;
								}
								else
								{
									stringBuilder.Append("<tr>");
								}
								StringBuilder stringBuilder3 = stringBuilder;
								string str2 = "<td width='80'>";
								object obj4 = dataRow2["ClassName"];
								stringBuilder3.Append(str2 + ((obj4 != null) ? obj4.ToString() : null) + "</td>");
								for (int j = 1; j <= 7; j++)
								{
									int num5 = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
									{
										" a.ColumnId=",
										model.ColumnID.ToString(),
										" AND a.TermId='",
										text,
										"' and a.Weekday='",
										j.ToString(),
										"' AND StartTime IS NOT NULL"
									}));
									bool flag8 = num5 < 8;
									if (flag8)
									{
										num5 = 8;
									}
									for (int k = 1; k <= num5; k++)
									{
										DataTable dataTable5 = dataTable2;
										string[] array4 = new string[7];
										array4[0] = "ClassId='";
										int num6 = 1;
										object obj5 = dataRow2["ClassId"];
										array4[num6] = ((obj5 != null) ? obj5.ToString() : null);
										array4[2] = "' AND Weekday='";
										array4[3] = j.ToString();
										array4[4] = "' AND Number='";
										array4[5] = k.ToString();
										array4[6] = "'";
										DataRow[] array5 = dataTable5.Select(string.Concat(array4));
										string where = "ClassId= '" + dataRow2["ClassId"].ToString() + "' ";
										bool flag9 = array5.Length != 0;
										if (flag9)
										{
											int num7 = this.colNum(where, j, k, array5[0]["SubjectCode"].ToString(), num5, dataTable2);
											stringBuilder.Append(string.Concat(new string[]
											{
												"<td colspan='",
												num7.ToString(),
												"'><div>",
												array5[0]["DictText"].ToString(),
												"<br/>",
												array5[0]["TName"].ToString(),
												"</div></td>"
											}));
											bool flag10 = num7 > 0;
											if (flag10)
											{
												k += num7 - 1;
											}
										}
										else
										{
											int num8 = this.colNum(where, j, k, "", num5, dataTable2);
											stringBuilder.Append("<td colspan='" + num8.ToString() + "'></td>");
											bool flag11 = num8 > 0;
											if (flag11)
											{
												k += num8 - 1;
											}
										}
									}
								}
								stringBuilder.Append("</tr>");
							}
						}
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan='100'>暂无数据</td></tr>");
					arg = "0";
				}
			}
			else
			{
				arg = "0";
				stringBuilder.Append("<tr><td colspan=''>暂无数据</td></tr>");
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":\"{2}\"}}", arg, arg2, stringBuilder.ToString());
			context.Response.Write(s2);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00062B04 File Offset: 0x00060D04
		public void GetTimeTableTotal(HttpContext context)
		{
			string text = context.Request.Form["ColumnID"];
			string text2 = context.Request.Form["TermId"];
			string text3 = context.Request.Form["strKey"];
			string a = context.Request.Form["type"];
			string text4 = context.Request.Form["GradeId"];
			string text5 = context.Request.Form["ClassId"];
			string text6 = " 1=1 ";
			string s = "";
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				text6 = text6 + " and a.ColumnId=" + text + " ";
			}
			bool flag2 = !string.IsNullOrEmpty(text2);
			if (flag2)
			{
				text6 = text6 + " and a.TermID='" + text2 + "' ";
			}
			bool flag3 = !string.IsNullOrEmpty(text4);
			if (flag3)
			{
				text6 = text6 + " and a.GradeId='" + text4 + "' ";
			}
			bool flag4 = !string.IsNullOrEmpty(text5);
			if (flag4)
			{
				text6 = text6 + " and a.ClassId='" + text5 + "' ";
			}
			bool flag5 = a == "StudentTimeTable";
			if (flag5)
			{
				bool flag6 = !string.IsNullOrEmpty(text3);
				if (flag6)
				{
					text6 += string.Format(" and (CHARINDEX('{0}',StudentCode)>0 or CHARINDEX('{0}',StudentName)>0) ", text3);
				}
				DataTable dataTable = this.bll_TimeTable.GetStudentCount(text6).Tables[0];
				bool flag7 = dataTable.Rows.Count == 1;
				if (flag7)
				{
					s = string.Format("{{\"count\":\"{0}\",\"stuName\":\"{1}\",\"classId\":\"{2}\"}}", dataTable.Rows.Count, dataTable.Rows[0]["StudentName"], dataTable.Rows[0]["ClassId"]);
				}
				else
				{
					s = string.Format("{{\"count\":\"{0}\"}}", dataTable.Rows.Count);
				}
			}
			bool flag8 = a == "TeacherTimeTable";
			if (flag8)
			{
				bool flag9 = !string.IsNullOrEmpty(text3);
				if (flag9)
				{
					text6 += string.Format(" and (CHARINDEX('{0}',TeacherNo)>0 or CHARINDEX('{0}',TName)>0) ", text3);
				}
				DataTable dataTable = this.bll_TimeTable.GetTeacherCount(text6 + " and b.TeacherNo !=''").Tables[0];
				bool flag10 = dataTable.Rows.Count == 1;
				if (flag10)
				{
					s = string.Format("{{\"count\":\"{0}\",\"code\":\"{1}\"}}", dataTable.Rows.Count, dataTable.Rows[0]["TeacherNo"]);
				}
				else
				{
					s = string.Format("{{\"count\":\"{0}\"}}", dataTable.Rows.Count);
				}
			}
			bool flag11 = a == "SchoolTimeTable";
			if (flag11)
			{
				DataTable dataTable = this.bll_TimeTable.GetClassCount(text6).Tables[0];
				s = string.Format("{{\"count\":\"{0}\"}}", dataTable.Rows.Count);
			}
			bool flag12 = a == "GradeTimeTable";
			if (flag12)
			{
				DataTable dataTable = this.bll_TimeTable.GetGradeCount(text6).Tables[0];
				s = string.Format("{{\"count\":\"{0}\"}}", dataTable.Rows.Count);
			}
			context.Response.Write(s);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00062E88 File Offset: 0x00061088
		public void GetTimeTableData(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string text = context.Request.Form["ColumnID"];
			string text2 = context.Request.Form["TermId"];
			string text3 = context.Request.Form["strKey"];
			string text4 = context.Request.Form["GradeId"];
			string text5 = context.Request.Form["ClassId"];
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int pageSize = int.Parse(context.Request.Form["limit"]);
			string a = context.Request.Form["type"].Trim();
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(text));
			bool flag = model != null;
			if (flag)
			{
				DataTable dataTable = this.bll_TimeTable.GetTimeTableList("a.ColumnId=" + model.ColumnID.ToString() + " AND StartTime IS NOT NULL").Tables[0];
				string text6 = " 1=1 ";
				bool flag2 = !string.IsNullOrEmpty(text2);
				if (flag2)
				{
					text6 = text6 + " and a.TermId='" + text2 + "'";
				}
				bool flag3 = !string.IsNullOrEmpty(text4);
				if (flag3)
				{
					text6 = text6 + " and a.GradeId='" + text4 + "' ";
				}
				bool flag4 = !string.IsNullOrEmpty(text5);
				if (flag4)
				{
					text6 = text6 + " and a.ClassId='" + text5 + "' ";
				}
				string text7 = " 1=1 ";
				bool flag5 = a == "StudentTimeTable";
				string tblName;
				string orderField;
				if (flag5)
				{
					bool flag6 = !string.IsNullOrEmpty(text3);
					if (flag6)
					{
						text6 += string.Format(" and (CHARINDEX('{0}',StudentCode)>0 or CHARINDEX('{0}',StudentName)>0) ", text3);
					}
					tblName = " (SELECT b.ClassID,b.StudentCode,b.StudentName FROM dbo.JC_StudentInfos b LEFT JOIN dbo.ecb_TimeTable a ON a.ClassID=b.ClassId where " + text6 + " GROUP BY b.ClassID,b.StudentCode,b.StudentName) AS t ";
					orderField = " t.StudentCode ";
				}
				else
				{
					bool flag7 = a == "TeacherTimeTable";
					if (flag7)
					{
						bool flag8 = !string.IsNullOrEmpty(text3);
						if (flag8)
						{
							text7 += string.Format(" and (CHARINDEX('{0}',UserNo)>0 or CHARINDEX('{0}',TName)>0) ", text3);
						}
						text7 += string.Format(" AND UserNo in (SELECT TeacherNo FROM dbo.ecb_TimeTable a LEFT JOIN JC_Subjects b ON a.ClassId=b.ClassID  and a.SubjectCode=b.SubjectCode AND StatusCode=1 AND a.ColumnId={0} and {1})", text, text6);
						tblName = " UserInfos ";
						orderField = "UserNo";
					}
					else
					{
						tblName = " (SELECT a.ClassId,b.ClassName,b.OrderId FROM dbo.ecb_TimeTable a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID  where " + text6 + " GROUP BY a.ClassId,b.ClassName,b.OrderId) AS t ";
						orderField = " t.OrderId,t.ClassName ";
						bool flag9 = a == "SchoolTimeTable";
						if (flag9)
						{
						}
					}
				}
				DataTable dataTable2 = GetRecordByPageOrder.GetList(tblName, pageSize, pageIndex, "* ", text7, orderField, null).Tables[0];
				bool flag10 = dataTable2.Rows.Count > 0;
				if (flag10)
				{
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						bool flag11 = a == "StudentTimeTable";
						if (flag11)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							string[] array = new string[11];
							array[0] = "<td width='65' class='td_TeaId'><a class='a_Style' id='";
							int num = 1;
							object obj2 = dataRow["ClassID"];
							array[num] = ((obj2 != null) ? obj2.ToString() : null);
							array[2] = "' stuname='";
							array[3] = dataRow["StudentName"].ToString();
							array[4] = "' onclick=\"GetOneStudentTime('";
							int num2 = 5;
							object obj3 = dataRow["ClassID"];
							array[num2] = ((obj3 != null) ? obj3.ToString() : null);
							array[6] = "','";
							int num3 = 7;
							object obj4 = dataRow["StudentName"];
							array[num3] = ((obj4 != null) ? obj4.ToString() : null);
							array[8] = "')\" href='javascript: void(0);' >";
							int num4 = 9;
							object obj5 = dataRow["StudentName"];
							array[num4] = ((obj5 != null) ? obj5.ToString() : null);
							array[10] = "</a></td>";
							stringBuilder2.Append(string.Concat(array));
						}
						bool flag12 = a == "TeacherTimeTable";
						if (flag12)
						{
							StringBuilder stringBuilder3 = stringBuilder;
							string[] array2 = new string[7];
							array2[0] = "<td width='65' class='td_TeaId'><a class='a_Style' id='";
							int num5 = 1;
							object obj6 = dataRow["UserNo"];
							array2[num5] = ((obj6 != null) ? obj6.ToString() : null);
							array2[2] = "'  onclick=GetOneTeacherTime('";
							int num6 = 3;
							object obj7 = dataRow["UserNo"];
							array2[num6] = ((obj7 != null) ? obj7.ToString() : null);
							array2[4] = "') href='javascript:void(0)' >";
							int num7 = 5;
							object obj8 = dataRow["TName"];
							array2[num7] = ((obj8 != null) ? obj8.ToString() : null);
							array2[6] = "</a></td>";
							stringBuilder3.Append(string.Concat(array2));
						}
						bool flag13 = a == "SchoolTimeTable";
						if (flag13)
						{
							StringBuilder stringBuilder4 = stringBuilder;
							string str = "<td width='80'>";
							object obj9 = dataRow["ClassName"];
							stringBuilder4.Append(str + ((obj9 != null) ? obj9.ToString() : null) + "</td>");
						}
						for (int i = 1; i <= 7; i++)
						{
							int num8 = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
							{
								" a.ColumnId=",
								model.ColumnID.ToString(),
								" AND a.TermId = '",
								text2,
								"' and a.Weekday='",
								i.ToString(),
								"' AND StartTime IS NOT NULL"
							}));
							bool flag14 = num8 < 8;
							if (flag14)
							{
								num8 = 8;
							}
							for (int j = 1; j <= num8; j++)
							{
								DataRow[] array3 = null;
								string where = "";
								bool flag15 = a == "StudentTimeTable";
								if (flag15)
								{
									DataTable dataTable3 = dataTable;
									string[] array4 = new string[7];
									array4[0] = "ClassId='";
									int num9 = 1;
									object obj10 = dataRow["ClassId"];
									array4[num9] = ((obj10 != null) ? obj10.ToString() : null);
									array4[2] = "' AND Weekday='";
									array4[3] = i.ToString();
									array4[4] = "' AND Number='";
									array4[5] = j.ToString();
									array4[6] = "'";
									array3 = dataTable3.Select(string.Concat(array4));
									where = "ClassId= '" + dataRow["ClassId"].ToString() + "' ";
								}
								bool flag16 = a == "TeacherTimeTable";
								if (flag16)
								{
									DataTable dataTable4 = dataTable;
									string[] array5 = new string[7];
									array5[0] = "TeacherNo='";
									int num10 = 1;
									object obj11 = dataRow["UserNo"];
									array5[num10] = ((obj11 != null) ? obj11.ToString() : null);
									array5[2] = "' AND Weekday='";
									array5[3] = i.ToString();
									array5[4] = "' AND Number='";
									array5[5] = j.ToString();
									array5[6] = "'";
									array3 = dataTable4.Select(string.Concat(array5));
									where = "TeacherNo= '" + dataRow["UserNo"].ToString() + "' ";
								}
								bool flag17 = a == "SchoolTimeTable";
								if (flag17)
								{
									DataTable dataTable5 = dataTable;
									string[] array6 = new string[7];
									array6[0] = "ClassId='";
									int num11 = 1;
									object obj12 = dataRow["ClassId"];
									array6[num11] = ((obj12 != null) ? obj12.ToString() : null);
									array6[2] = "' AND Weekday='";
									array6[3] = i.ToString();
									array6[4] = "' AND Number='";
									array6[5] = j.ToString();
									array6[6] = "'";
									array3 = dataTable5.Select(string.Concat(array6));
									where = "ClassId= '" + dataRow["ClassId"].ToString() + "' ";
								}
								bool flag18 = array3.Length != 0;
								if (flag18)
								{
									int num12 = this.colNum(where, i, j, array3[0]["SubjectCode"].ToString(), num8, dataTable);
									bool flag19 = a == "StudentTimeTable";
									if (flag19)
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<td colspan='",
											num12.ToString(),
											"'><div>",
											array3[0]["DictText"].ToString(),
											"<br/>",
											array3[0]["ClassName"].ToString(),
											"</div></td>"
										}));
									}
									bool flag20 = a == "TeacherTimeTable";
									if (flag20)
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<td colspan='",
											num12.ToString(),
											"'><div>",
											array3[0]["DictText"].ToString(),
											"<br/>",
											array3[0]["ClassName"].ToString(),
											"<br/>",
											array3[0]["TName"].ToString(),
											"</div></td>"
										}));
									}
									bool flag21 = a == "SchoolTimeTable";
									if (flag21)
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<td colspan='",
											num12.ToString(),
											"'><div>",
											array3[0]["DictText"].ToString(),
											"<br/>",
											array3[0]["TName"].ToString(),
											"</div></td>"
										}));
									}
									bool flag22 = num12 > 0;
									if (flag22)
									{
										j += num12 - 1;
									}
								}
								else
								{
									int num13 = this.colNum(where, i, j, "", num8, dataTable);
									stringBuilder.Append("<td colspan='" + num13.ToString() + "'></td>");
									bool flag23 = num13 > 0;
									if (flag23)
									{
										j += num13 - 1;
									}
								}
							}
						}
						stringBuilder.Append("</tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan='100'>暂无数据</td></tr>");
					arg = "0";
				}
			}
			else
			{
				arg = "0";
				stringBuilder.Append("<tr><td colspan=''>暂无数据</td></tr>");
			}
			string text8 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":\"{2}\"}}", arg, arg2, stringBuilder.ToString());
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000638D8 File Offset: 0x00061AD8
		public void GetTimeTableTitle(HttpContext context)
		{
			string text = "1";
			string text2 = "获取数据成功";
			int num = 0;
			string str = string.Empty;
			int num2 = 0;
			int.TryParse(context.Request.Form["ColumnID"], out num2);
			string text3 = context.Request.Form["termid"];
			string a = context.Request.Form["type"];
			bool flag = text3 != "-1" && !string.IsNullOrEmpty(text3);
			if (flag)
			{
				str = " and a.TermId='" + text3 + "'";
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text4 = "";
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(num2);
			bool flag2 = curTerm != null;
			if (flag2)
			{
				text4 = text4 + curTerm.SchoolYear + "学年" + curTerm.TermName;
			}
			string str2 = string.Format(" a.ColumnId = '{0}'  " + str, num2);
			DataTable dataTable = this.bll_TimeTable.GetTimeTableList(str2 + " AND StartTime IS NOT NULL").Tables[0];
			bool flag3 = dataTable.Rows.Count > 0;
			if (flag3)
			{
				int[] array = new int[7];
				int[] array2 = new int[7];
				for (int i = 1; i <= 7; i++)
				{
					int num3 = 0;
					DataRow[] array3 = dataTable.Select("Weekday='" + i.ToString() + "'", "Number desc");
					bool flag4 = array3.Length != 0;
					if (flag4)
					{
						num3 = int.Parse(array3[0]["Number"].ToString());
					}
					array[i - 1] = num3;
					bool flag5 = num3 < 8;
					if (flag5)
					{
						array2[i - 1] = 8;
					}
					else
					{
						array2[i - 1] = num3;
					}
				}
				num = array2[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr><th rowspan='2'></th>");
				bool flag6 = a == "GradeTimeTable";
				if (flag6)
				{
					stringBuilder.Append("<th rowspan='2'></th>");
				}
				stringBuilder.Append("<th colspan='" + array2[0].ToString() + "'>星期一</th>");
				stringBuilder.Append("<th colspan='" + array2[1].ToString() + "'>星期二</th>");
				stringBuilder.Append("<th colspan='" + array2[2].ToString() + "'>星期三</th>");
				stringBuilder.Append("<th colspan='" + array2[3].ToString() + "'>星期四</th>");
				stringBuilder.Append("<th colspan='" + array2[4].ToString() + "'>星期五</th>");
				stringBuilder.Append("<th colspan='" + array2[5].ToString() + "'>星期六</th>");
				stringBuilder.Append("<th colspan='" + array2[6].ToString() + "'>星期天</th>");
				stringBuilder.Append("</tr>");
				stringBuilder.Append("<tr>");
				for (int j = 1; j <= 7; j++)
				{
					for (int k = 1; k <= array2[j - 1]; k++)
					{
						stringBuilder.Append("<th>" + k.ToString() + "</th>");
					}
				}
				stringBuilder.Append("</tr>");
				stringBuilder.Append("</thead>");
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":\"{2}\",\"title\":\"{3}\",\"maxNum\":\"{4}\"}}", new object[]
			{
				text,
				text2,
				stringBuilder.ToString(),
				text4,
				num
			});
			context.Response.Write(s);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00063CD4 File Offset: 0x00061ED4
		public int colNum(string _where, int _week, int _num, string _courseid, int maxNum, DataTable dt)
		{
			string b = string.Empty;
			int num = 0;
			int i = _num;
			while (i <= maxNum)
			{
				bool flag = _courseid != "";
				if (flag)
				{
					DataRow[] array = dt.Select(string.Concat(new string[]
					{
						_where,
						" AND Weekday ='",
						_week.ToString(),
						"' AND Number='",
						i.ToString(),
						"' AND SubjectCode='",
						_courseid,
						"'"
					}));
					bool flag2 = array.Length != 0;
					if (flag2)
					{
						bool flag3 = i == _num;
						if (flag3)
						{
							b = array[0]["ClassId"].ToString();
							num++;
						}
						else
						{
							bool flag4 = array[0]["ClassId"].ToString() == b;
							if (flag4)
							{
								num++;
							}
							else
							{
								bool flag5 = num == 0;
								if (flag5)
								{
									return 1;
								}
								return num;
							}
						}
					}
					else
					{
						bool flag6 = num == 0;
						if (flag6)
						{
							return 1;
						}
						return num;
					}
				}
				else
				{
					DataRow[] array = dt.Select(string.Concat(new string[]
					{
						_where,
						" AND Weekday ='",
						_week.ToString(),
						"' AND Number='",
						i.ToString(),
						"'"
					}));
					bool flag7 = array.Length == 0;
					if (!flag7)
					{
						return 1;
					}
					bool flag8 = num == 0;
					if (flag8)
					{
						num++;
					}
					else
					{
						bool flag9 = _num != maxNum && _num % 2 == 1;
						if (flag9)
						{
							num++;
						}
					}
				}
				bool flag10 = _courseid == "" && num == 2;
				if (!flag10)
				{
					i++;
					continue;
				}
				return num;
			}
			return num;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00063EB8 File Offset: 0x000620B8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000956 RID: 2390
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000957 RID: 2391
		private ECB.PC.BLL.ecb_TimeTable bll_TimeTable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x04000958 RID: 2392
		private YunEdu.Model.UserInfos modelTer = new YunEdu.Model.UserInfos();

		// Token: 0x04000959 RID: 2393
		private YunEdu.BLL.UserInfos bllTer = new YunEdu.BLL.UserInfos();

		// Token: 0x0400095A RID: 2394
		private ECB.PC.Model.JC_ClassInfos modelClassInfo = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x0400095B RID: 2395
		private ECB.PC.BLL.JC_ClassInfos bllClassInfo = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x0400095C RID: 2396
		private YunEdu.BLL.JC_GradeSubjectConfig bllGradeSubjectConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x0400095D RID: 2397
		private ECB.PC.BLL.JC_TimetableConfig bllTimetableConfig = new ECB.PC.BLL.JC_TimetableConfig();
	}
}
