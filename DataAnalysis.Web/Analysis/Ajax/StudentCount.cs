using System;
using System.Data;
using System.Text;
using System.Web;
using DataAnalysis.BLL;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.Ajax
{
	// Token: 0x02000004 RID: 4
	public class StudentCount : IHttpHandler
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00004AA0 File Offset: 0x00002CA0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "bindNational":
					this.bindNational(context);
					break;
				case "bindSchoolStageType":
					this.bindSchoolStageType(context);
					break;
				case "bindSubject":
					this.bindSubject(context);
					break;
				case "bindJobTitle":
					this.bindJobTitle(context);
					break;
				case "bindQualification":
					this.bindQualification(context);
					break;
				case "bindZGZType":
					this.bindZGZType(context);
					break;
				case "bindLeave":
					this.bindLeave(context);
					break;
				case "bindRank":
					this.bindRank(context);
					break;
				case "GetS_AgeCount":
					this.GetS_AgeCount(context);
					break;
				case "GetS_YearCount":
					this.GetS_YearCount(context);
					break;
				case "GetAnalysis_ChangeCount":
					this.GetAnalysis_ChangeCount(context);
					break;
				case "S_YeacTotal":
					this.S_YeacTotal(context);
					break;
				case "GetSta_Count":
					this.GetSta_Count(context);
					break;
				case "GetSta_AveCount":
					this.GetSta_AveCount(context);
					break;
				case "GetSta_HealthyCount":
					this.GetSta_HealthyCount(context);
					break;
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004CA8 File Offset: 0x00002EA8
		private void bindNational(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=1  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004CF4 File Offset: 0x00002EF4
		private void bindSchoolStageType(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=92  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004D40 File Offset: 0x00002F40
		private void bindSubject(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004D8C File Offset: 0x00002F8C
		private void bindJobTitle(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=9  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004DD8 File Offset: 0x00002FD8
		private void bindQualification(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=4  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004E24 File Offset: 0x00003024
		private void bindZGZType(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=14  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004E70 File Offset: 0x00003070
		private void bindLeave(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=22 ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004EBC File Offset: 0x000030BC
		private void bindRank(HttpContext context)
		{
			StudentCount.ActionResult actionResult = new StudentCount.ActionResult();
			DataTable data = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=23  ORDER  BY DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004F08 File Offset: 0x00003108
		private void GetS_AgeCount(HttpContext context)
		{
			StudentCount studentCount = new StudentCount();
			string str = "";
			string text = "";
			string text2 = this._ac.modelAreaUser.ColumnPath.ToString();
			DataTable dataTable = studentCount.GetStudentAgeList(string.Concat(new string[]
			{
				"LEN(IdCardNo) > 16 AND ISDATE(SUBSTRING(IdCardNo, 7, 8)) = 1 AND (ColumnPath LIKE '",
				text2,
				"|%' OR ColumnPath = '",
				text2,
				"') AND Sex IS NOT NULL AND StatusCode=1 AND IsGraduation=0"
			})).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				str = string.Concat(new string[]
				{
					dataTable.Rows[0]["男10以下"].ToString(),
					",",
					dataTable.Rows[0]["男11-13"].ToString(),
					",",
					dataTable.Rows[0]["男14-15"].ToString(),
					",",
					dataTable.Rows[0]["男16-18"].ToString(),
					",",
					dataTable.Rows[0]["男19-20"].ToString(),
					",",
					dataTable.Rows[0]["男21以上"].ToString()
				});
				text = string.Concat(new string[]
				{
					"-",
					dataTable.Rows[0]["女10以下"].ToString(),
					",-",
					dataTable.Rows[0]["女11-13"].ToString(),
					",-",
					dataTable.Rows[0]["女14-15"].ToString(),
					",-",
					dataTable.Rows[0]["女16-18"].ToString(),
					",-",
					dataTable.Rows[0]["女19-20"].ToString(),
					",-",
					dataTable.Rows[0]["女21以上"].ToString()
				});
			}
			else
			{
				str += "0,0,0,0,0,0";
				text += "0,0,0,0,0,0";
			}
			context.Response.Write(str + "|" + text);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000051E8 File Offset: 0x000033E8
		private void GetS_YearCount(HttpContext context)
		{
			string text = "";
			string text2 = "";
			int year = DateTime.Now.Year;
			DataTable dataTable = this.bllStudent.GetStudentAddList(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				this._ac.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				this._ac.modelAreaUser.ColumnPath,
				"') AND StatusCode=1  AND CreateDate IS NOT NULL"
			})).Tables[0];
			DataTable dataTable2 = this.bllStudent.GetStudentYearList(string.Concat(new string[]
			{
				"(ColumnPath LIKE '",
				this._ac.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				this._ac.modelAreaUser.ColumnPath,
				"') AND IsGraduation=1 AND SchoolYear IS NOT NULL"
			})).Tables[0];
			for (int i = year - 9; i <= year; i++)
			{
				if (dataTable.Select("_Year=" + i).Length > 0)
				{
					text = text + dataTable.Select("_Year=" + i)[0]["_Count"].ToString() + ",";
				}
				else
				{
					text += "0,";
				}
				if (dataTable2.Select("_Year=" + i).Length > 0)
				{
					text2 = text2 + dataTable2.Select("_Year=" + i)[0]["_Count"].ToString() + ",";
				}
				else
				{
					text2 += "0,";
				}
			}
			text = text.Substring(0, text.Length - 1);
			text2 = text2.Substring(0, text2.Length - 1);
			context.Response.Write(text + "|" + text2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005418 File Offset: 0x00003618
		private void GetAnalysis_ChangeCount(HttpContext context)
		{
			TeacherCount teacherCount = new TeacherCount();
			string text = "";
			int num = DateTime.Now.Year + 1;
			try
			{
				DataTable dataTable = this.bllStudent.GetStudentYearList(string.Concat(new string[]
				{
					"(ColumnPath LIKE '",
					this._ac.modelAreaUser.ColumnPath,
					"|%' OR ColumnPath = '",
					this._ac.modelAreaUser.ColumnPath,
					"') AND StatusCode=1 AND SchoolYear IS NOT NULL "
				})).Tables[0];
				DataTable dataTable2 = teacherCount.GetTeacherCountByYearList(string.Concat(new string[]
				{
					"(U.ColumnPath LIKE '",
					this._ac.modelAreaUser.ColumnPath,
					"|%' OR U.ColumnPath = '",
					this._ac.modelAreaUser.ColumnPath,
					"') AND CreateDate <>'' AND IsDelete=0 AND isOrg=0 AND UserStatus=0"
				})).Tables[0];
				for (int i = num - 9; i <= num; i++)
				{
					if (dataTable.Select("_Year=" + i).Length > 0 && dataTable2.Select("_Time=" + i).Length > 0)
					{
						int value = Convert.ToInt32(dataTable.Select("_Year=" + i)[0]["_Count"]);
						int value2 = Convert.ToInt32(dataTable2.Compute("SUM(_Count)", "_Time<=" + i));
						decimal num2 = Math.Round(Convert.ToDecimal(Convert.ToDecimal(value) / value2), 1);
						text = text + num2 + ",";
					}
					else
					{
						text += "0,";
					}
				}
			}
			catch (Exception ex)
			{
				throw;
			}
			text = text.Substring(0, text.Length - 1);
			context.Response.Write(text);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005654 File Offset: 0x00003854
		private void S_YeacTotal(HttpContext context)
		{
			string text = "";
			string text2 = "";
			int num = DateTime.Now.Year + 1;
			try
			{
				DataTable dataTable = this.bllStudent.GetStudentYearGradeList(string.Concat(new string[]
				{
					"(SchoolColumnPath LIKE '",
					this._ac.modelAreaUser.ColumnPath,
					"|%' OR SchoolColumnPath = '",
					this._ac.modelAreaUser.ColumnPath,
					"')  AND EduStageCode =2"
				})).Tables[0];
				DataTable dataTable2 = this.bllStudent.GetStudentYearGradeList(string.Concat(new string[]
				{
					"(SchoolColumnPath LIKE '",
					this._ac.modelAreaUser.ColumnPath,
					"|%' OR SchoolColumnPath = '",
					this._ac.modelAreaUser.ColumnPath,
					"') AND EduStageCode =3"
				})).Tables[0];
				for (int i = num - 9; i <= num; i++)
				{
					if (dataTable.Select("_Year=" + i).Length > 0)
					{
						int num2 = Convert.ToInt32(dataTable.Select("_Year=" + i)[0]["_Count"]);
						text = text + num2 + ",";
					}
					else
					{
						text += "0,";
					}
					if (dataTable2.Select("_Year=" + i).Length > 0)
					{
						int num2 = Convert.ToInt32(dataTable2.Select("_Year=" + i)[0]["_Count"]);
						text2 = text2 + num2 + ",";
					}
					else
					{
						text2 += "0,";
					}
				}
			}
			catch (Exception ex)
			{
				throw;
			}
			text = text.Substring(0, text.Length - 1);
			text2 = text2.Substring(0, text2.Length - 1);
			context.Response.Write(text + "|" + text2);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000058C0 File Offset: 0x00003AC0
		private void GetSta_Count(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string a = context.Request.QueryString["dropEduStageCode"];
			string text = context.Request.QueryString["ddlSex"];
			string text2 = context.Request.QueryString["ddlNational"];
			string text3 = context.Request.QueryString["txtminAge"];
			string text4 = context.Request.QueryString["txtmaxAge"];
			string text5 = context.Request.QueryString["ddlAttendSchoolCode"];
			string a2 = context.Request.QueryString["ddlLeftChildrenCode"];
			string text6 = context.Request.QueryString["ddloneparent"];
			string a3 = context.Request.QueryString["ddlchuoxue"];
			string a4 = context.Request.QueryString["ddlDeath"];
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(columnID);
			if (this.model_BMareas != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder("a.ColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%' AND IsSub<>1");
				string str = "<th>乡镇</th><th>学校</th><th>学段</th><th>性别</th><th>民族</th><th>年龄</th><th>寄宿</th><th>留守儿童</th><th>辍学</th><th>死亡</th><th>学生人数</th>";
				string text7 = "";
				if (this.model_BMareas.IsSchool == 0)
				{
					text7 = text7 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text7 = text7 + "<td>" + this.getCityName(this.model_BMareas.ColumnID) + "</td>";
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text7 = text7 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (a != "" && a != "-1")
				{
					if (a == "1")
					{
						text7 += "<td>幼儿园</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5)");
					}
					if (a == "2")
					{
						text7 += "<td>小学</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1)");
					}
					if (a == "3")
					{
						text7 += "<td>初中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2)");
					}
					if (a == "4")
					{
						text7 += "<td>高中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3)");
					}
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (text != "" && text != "-1")
				{
					if (text == "1")
					{
						text7 += "<td>男</td>";
					}
					else if (text == "2")
					{
						text7 += "<td>女</td>";
					}
					stringBuilder2.Append(" AND Sex='" + text + "'");
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (text2 != "" && text2 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=1 AND DictValue='" + text2 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text7 = text7 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append(" AND NationCode='" + text2 + "'");
					}
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if ((text4 != "" && text4 != "-1") || (text3 != "" && text3 != "-1"))
				{
					string text8 = "";
					string text9 = "";
					if (text3 != "" && text3 != "-1")
					{
						text8 = text3 + " <=";
						stringBuilder2.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)>='" + text3 + "'");
					}
					if (text4 != "" && text4 != "-1")
					{
						text9 = "<= " + text4;
						stringBuilder2.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)<='" + text4 + "'");
					}
					string text10 = text7;
					text7 = string.Concat(new string[]
					{
						text10,
						"<td>",
						text8,
						" 年龄 ",
						text9,
						"</td>"
					});
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (text5 != "" && text5 != "-1")
				{
					if (text5 == "1")
					{
						text7 += "<td>是</td>";
					}
					else
					{
						text7 += "<td>否</td>";
					}
					stringBuilder2.Append("  AND AttendSchoolCode ='" + text5 + "'");
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (a2 != "" && a2 != "-1")
				{
					if (a2 == "1")
					{
						text7 += "<td>是</td>";
						stringBuilder2.Append("  AND IsLeftChildrenCode <> 0");
					}
					else
					{
						text7 += "<td>否</td>";
						stringBuilder2.Append("  AND IsLeftChildrenCode =0");
					}
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (a3 != "" && a3 != "-1")
				{
					if (a3 == "1")
					{
						text7 += "<td>是</td>";
						stringBuilder2.Append("  AND StatusCode= '5'");
					}
					else
					{
						text7 += "<td>否</td>";
						stringBuilder2.Append("  AND StatusCode<> '5'");
					}
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				if (a4 != "" && a4 != "-1")
				{
					if (a4 == "1")
					{
						text7 += "<td>是</td>";
						stringBuilder2.Append("  AND StatusCode= '6'");
					}
					else
					{
						text7 += "<td>否</td>";
						stringBuilder2.Append("  AND StatusCode<> '6'");
					}
				}
				else
				{
					text7 += "<td>不限</td>";
				}
				DataTable dataTable2 = this.bllStudent.GetListOnBM_Areas(stringBuilder2.ToString()).Tables[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr>" + str + " </tr>");
				stringBuilder.Append("</thead>");
				stringBuilder.Append(" <tbody class='table-stats-result'>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr>",
					text7,
					" <td><a herf='javascript:void(0)' onclick='View()'>",
					dataTable2.Rows.Count,
					"</a></td></tr>"
				}));
				stringBuilder.Append("</tbody>");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("<tr><td colspan='12'>暂无数据</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000061E8 File Offset: 0x000043E8
		private void GetSta_AveCount(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string a = context.Request.QueryString["dropEduStageCode"];
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(columnID);
			if (this.model_BMareas != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder("a.ColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%'  AND IsSub<>1 ");
				string str = "";
				string str2 = "<th>乡镇</th><th>学校</th><th>学段</th><th>学生人数</th><th>班级数</th><th>平均班额</th>";
				string text = "";
				if (this.model_BMareas.IsSchool == 0)
				{
					text = text + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text = text + "<td>" + this.getCityName(this.model_BMareas.ColumnID) + "</td>";
				}
				else
				{
					text += "<td>不限</td>";
				}
				if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text = text + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else
				{
					text += "<td>不限</td>";
				}
				if (a != "" && a != "-1")
				{
					if (a == "1")
					{
						text += "<td>幼儿园</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5)");
						str = " AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5)";
					}
					if (a == "2")
					{
						text += "<td>小学</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1)");
						str = " AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1)";
					}
					if (a == "3")
					{
						text += "<td>初中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2)");
						str = " AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2)";
					}
					if (a == "4")
					{
						text += "<td>高中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3)");
						str = " AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3)";
					}
				}
				else
				{
					text += "<td>不限</td>";
				}
				DataTable dataTable = this.bllStudent.GetListOnBM_Areas(stringBuilder2.ToString()).Tables[0];
				DataTable dataTable2 = this.bllStudent.GetClassListOnBM_Areas("a.SchoolColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%'  AND IsSub<>1 " + str).Tables[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr>" + str2 + " </tr> </thead>");
				int count = dataTable.Rows.Count;
				int count2 = dataTable2.Rows.Count;
				double num = 0.0;
				if (count2 > 0)
				{
					num = Math.Round(double.Parse(((double)count / (double)count2).ToString()), 1);
				}
				stringBuilder.Append(" <tbody class='table-stats-result'>");
				stringBuilder.Append(string.Concat(new string[]
				{
					"<tr>",
					text,
					" <th><a herf='javascript:void(0)' onclick='StudentView()'>",
					count.ToString(),
					"</a></th><th><a herf='javascript:void(0)' onclick='ClassView()'>",
					count2.ToString(),
					"</a></th><th>",
					string.Format("{0:N1}", num),
					"</th></tr>"
				}));
				stringBuilder.Append(" </tbody>");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("<tr><td colspan='12'>暂无数据</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00006624 File Offset: 0x00004824
		private void GetSta_HealthyCount(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["classId"], out empty);
			string a = context.Request.QueryString["dropEduStageCode"];
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(columnID);
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(empty);
			if (this.model_BMareas != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder("a.ColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%'  AND IsSub<>1");
				string str = "<th>乡镇</th><th>学校</th><th>学段</th><th>班级</th><th>健康及格人数</th><th>总人数</th><th>学生体质健康及格率</th>";
				string text = "";
				if (this.model_BMareas.IsSchool == 0)
				{
					text = text + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text = text + "<td>" + this.getCityName(this.model_BMareas.ColumnID) + "</td>";
				}
				else
				{
					text += "<td>不限</td>";
				}
				if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text = text + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else
				{
					text += "<td>不限</td>";
				}
				if (a != "" && a != "-1")
				{
					if (a == "1")
					{
						text += "<td>幼儿园</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5)");
					}
					if (a == "2")
					{
						text += "<td>小学</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1)");
					}
					if (a == "3")
					{
						text += "<td>初中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2)");
					}
					if (a == "4")
					{
						text += "<td>高中</td>";
						stringBuilder2.Append(" AND GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3)");
					}
				}
				else
				{
					text += "<td>不限</td>";
				}
				if (model != null)
				{
					text = text + "<td>" + model.ClassName + "</td>";
					stringBuilder2.Append(" AND ClassId='" + model.ID + "'");
				}
				else
				{
					text += "<td>不限</td>";
				}
				DataTable dataTable = this.bllStudent.GetListOnBM_Areas(stringBuilder2.ToString()).Tables[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr>" + str + " </tr>");
				stringBuilder.Append("</thead>");
				int count = dataTable.Rows.Count;
				int num = dataTable.Select("HealthStatusCode='1'").Length;
				double num2 = 0.0;
				if (count > 0)
				{
					num2 = Math.Round(double.Parse(((double)num / (double)count).ToString()), 4);
					num2 *= 100.0;
				}
				stringBuilder.Append(" <tbody class='table-stats-result'>");
				stringBuilder.Append(string.Concat(new string[]
				{
					"<tr>",
					text,
					" <th><a herf='javascript:void(0)' onclick='HealthyView()'>",
					num.ToString(),
					"</a></th><td><a herf='javascript:void(0)' onclick='View()'>",
					count.ToString(),
					"</a></th><th>",
					string.Format("{0:N2}", num2),
					"%</td></tr>"
				}));
				stringBuilder.Append(" </tbody>");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("<tr><td colspan='12'>暂无数据</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00006AC8 File Offset: 0x00004CC8
		public string getCityName(int ColumnId)
		{
			string result = "";
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(ColumnId);
			if (this.model_BMareas != null)
			{
				string[] array = this.model_BMareas.ColumnPath.Split(new char[]
				{
					'|'
				});
				Array.Reverse(array);
				foreach (string value in array)
				{
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(value));
					if (model.IsSchool == 0)
					{
						result = model.AreaName;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x04000005 RID: 5
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000006 RID: 6
		private YunEdu.Model.BM_Areas model_BMareas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000007 RID: 7
		private StudentCount bllStudent = new StudentCount();

		// Token: 0x02000005 RID: 5
		public class ActionResult
		{
			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600002A RID: 42 RVA: 0x00006BAC File Offset: 0x00004DAC
			// (set) Token: 0x0600002B RID: 43 RVA: 0x00006BC3 File Offset: 0x00004DC3
			public string code { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600002C RID: 44 RVA: 0x00006BCC File Offset: 0x00004DCC
			// (set) Token: 0x0600002D RID: 45 RVA: 0x00006BE3 File Offset: 0x00004DE3
			public string msg { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600002E RID: 46 RVA: 0x00006BEC File Offset: 0x00004DEC
			// (set) Token: 0x0600002F RID: 47 RVA: 0x00006C03 File Offset: 0x00004E03
			public object data { get; set; }
		}
	}
}
