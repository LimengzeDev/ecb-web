using System;
using System.Data;
using System.Text;
using System.Web;
using DataAnalysis.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.Ajax
{
	// Token: 0x02000006 RID: 6
	public class TeacherCount : IHttpHandler
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00006C14 File Offset: 0x00004E14
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetTCount"))
					{
						if (!(text2 == "GetT_AgeCount"))
						{
							if (!(text2 == "GetTea_Count"))
							{
								if (!(text2 == "GetTea_AwardCount"))
								{
									if (text2 == "bindTeacherChart")
									{
										this.bindTeacherChart(context);
									}
								}
								else
								{
									this.GetTea_AwardCount(context);
								}
							}
							else
							{
								this.GetTea_Count(context);
							}
						}
						else
						{
							this.GetT_AgeCount(context);
						}
					}
					else
					{
						this.GetTCount(context);
					}
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00006CC0 File Offset: 0x00004EC0
		private void GetTCount(HttpContext context)
		{
			TeacherCount teacherCount = new TeacherCount();
			string text = "";
			string str = "";
			int num = 0;
			string text2 = this._ac.modelAreaUser.ColumnPath.ToString();
			int num2 = 0;
			DataTable dataTable = teacherCount.GetTeacherCountByYearList(string.Concat(new string[]
			{
				"(U.ColumnPath LIKE '",
				text2,
				"|%' OR  U.ColumnPath = '",
				text2,
				"') AND CreateDate IS NOT NULL  AND IsDelete=0 AND isOrg=0"
			})).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (num == 0)
				{
					str = dataRow["_Time"].ToString();
				}
				num2 += Convert.ToInt32(dataRow["_Count"].ToString());
				text = text + num2.ToString() + ",";
				num++;
			}
			text = text.Substring(0, text.Length - 1);
			context.Response.Write(text + "|" + str);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00006E20 File Offset: 0x00005020
		private void GetT_AgeCount(HttpContext context)
		{
			TeacherCount teacherCount = new TeacherCount();
			string str = "";
			string text = "";
			string text2 = this._ac.modelAreaUser.ColumnPath.ToString();
			DataTable dataTable = teacherCount.GetTeacherAgeList(string.Concat(new string[]
			{
				"LEN(NewCardId) > 16 AND ISDATE(SUBSTRING(NewCardId, 7, 8)) = 1 AND (ColumnPath LIKE '",
				this._ac.modelAreaUser.ColumnPath,
				"|%' OR ColumnPath = '",
				this._ac.modelAreaUser.ColumnPath,
				"') AND Sex IS NOT NULL"
			})).Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				str = string.Concat(new string[]
				{
					dataTable.Rows[0]["男20以下"].ToString(),
					",",
					dataTable.Rows[0]["男21-30"].ToString(),
					",",
					dataTable.Rows[0]["男31-40"].ToString(),
					",",
					dataTable.Rows[0]["男41-50"].ToString(),
					",",
					dataTable.Rows[0]["男51-60"].ToString(),
					",",
					dataTable.Rows[0]["男61以上"].ToString()
				});
				text = string.Concat(new string[]
				{
					"-",
					dataTable.Rows[0]["女20以下"].ToString(),
					",-",
					dataTable.Rows[0]["女21-30"].ToString(),
					",-",
					dataTable.Rows[0]["女31-40"].ToString(),
					",-",
					dataTable.Rows[0]["女41-50"].ToString(),
					",-",
					dataTable.Rows[0]["女51-60"].ToString(),
					",-",
					dataTable.Rows[0]["女61以上"].ToString()
				});
			}
			else
			{
				str += "0,0,0,0,0,0";
				text += "0,0,0,0,0,0";
			}
			context.Response.Write(str + "|" + text);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000711C File Offset: 0x0000531C
		private void GetTea_Count(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string a = context.Request.QueryString["dropEduStageCode"];
			string text = context.Request.QueryString["ddlSubject"];
			string text2 = context.Request.QueryString["ddlSex"];
			string text3 = context.Request.QueryString["ddlJobTitle"];
			string text4 = context.Request.QueryString["ddlQualification"];
			string text5 = context.Request.QueryString["ddlZGZType"];
			string text6 = context.Request.QueryString["txtminAge"];
			string text7 = context.Request.QueryString["txtmaxAge"];
			string text8 = context.Request.QueryString["txtminSeniority"];
			string text9 = context.Request.QueryString["txtmaxSeniority"];
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(columnID);
			if (this.model_BMareas != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder("a.ColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%' AND IsSub<>1");
				string str = "<th>乡镇</th><th>学校</th><th>学段</th><th>学科</th><th>性别</th><th>职称</th><th>学历</th><th>教师资格证</th><th>年龄</th><th>工龄</th><th>数量</th>";
				string text10 = "";
				if (this.model_BMareas.IsSchool == 0)
				{
					text10 = text10 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text10 = text10 + "<td>" + this.getCityName(this.model_BMareas.ColumnID) + "</td>";
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text10 = text10 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (a != "" && a != "-1")
				{
					if (a == "1")
					{
						text10 += "<td>幼儿园</td>";
						stringBuilder2.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=5))");
					}
					if (a == "2")
					{
						text10 += "<td>小学</td>";
						stringBuilder2.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=1))");
					}
					if (a == "3")
					{
						text10 += "<td>初中</td>";
						stringBuilder2.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=2))");
					}
					if (a == "4")
					{
						text10 += "<td>高中</td>";
						stringBuilder2.Append(" AND UserNo IN (SELECT TeacherNo FROM dbo.JC_Subjects WHERE GradeID IN (SELECT  ID FROM dbo.JC_GradeInfos WHERE EduStageCode=3))");
					}
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (text != "" && text != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28 AND DictValue='" + text + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text10 = text10 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append(" AND  UserNo IN (SELECT   TeacherNo FROM dbo.JC_Subjects WHERE SubjectCode='" + text + "' AND  StatusCode=1)");
					}
					else
					{
						text10 += "<td></td>";
					}
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (text2 != "" && text2 != "-1")
				{
					if (text2 == "1")
					{
						text10 += "<td>男</td>";
					}
					else if (text2 == "2")
					{
						text10 += "<td>女</td>";
					}
					else
					{
						text10 += "<td></td>";
					}
					stringBuilder2.Append("  AND Sex='" + text2 + "'");
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (text3 != "" && text3 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=9 AND DictValue='" + text3 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text10 = text10 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append("  AND JobTitleID='" + text3 + "'");
					}
					else
					{
						text10 += "<td></td>";
					}
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (text4 != "" && text4 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=4 AND DictValue='" + text4 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text10 = text10 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append("  AND  QualificationID='" + text4 + "'");
					}
					else
					{
						text10 += "<td></td>";
					}
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if (text5 != "" && text5 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=14 AND DictValue='" + text5 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text10 = text10 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append("  AND ZGZType='" + text5 + "'");
					}
					else
					{
						text10 += "<td></td>";
					}
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if ((text7 != "" && text7 != "-1") || (text6 != "" && text6 != "-1"))
				{
					string text11 = "";
					string text12 = "";
					if (text6 != "" && text6 != "-1")
					{
						text11 = text6 + " <=";
						stringBuilder2.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)>='" + text6 + "'");
					}
					if (text7 != "" && text7 != "-1")
					{
						text12 = "<= " + text7;
						stringBuilder2.Append(" AND floor(datediff(dd,BirthDay,getdate())/365.25)<='" + text6 + "'");
					}
					string text13 = text10;
					text10 = string.Concat(new string[]
					{
						text13,
						"<td>",
						text11,
						" 年龄 ",
						text12,
						"</td>"
					});
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				if ((text8 != "" && text8 != "-1") || (text9 != "" && text9 != "-1"))
				{
					string text11 = "";
					string text12 = "";
					if (text8 != "" && text8 != "-1")
					{
						text11 = text8 + " <=";
						stringBuilder2.Append("  AND floor(datediff(dd,WorkingTime,getdate())/365.25)>='" + text8 + "'");
					}
					if (text9 != "" && text9 != "-1")
					{
						text12 = "<= " + text9;
						stringBuilder2.Append(" AND floor(datediff(dd,WorkingTime,getdate())/365.25)<='" + text9 + "'");
					}
					string text13 = text10;
					text10 = string.Concat(new string[]
					{
						text13,
						"<td>",
						text11,
						" 工龄 ",
						text12,
						"</td>"
					});
				}
				else
				{
					text10 += "<td>不限</td>";
				}
				DataTable dataTable2 = this.bllTeacher.GetListOnBM_Areas(stringBuilder2.ToString()).Tables[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr>" + str + " </tr>");
				stringBuilder.Append("</thead>");
				stringBuilder.Append(" <tbody class='table-stats-result'>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr>",
					text10,
					" <td><a herf='javascript:void(0)' onclick='View()'>",
					dataTable2.Rows.Count,
					"</a></td></tr>"
				}));
				stringBuilder.Append(" </tbody>");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("<tr><td colspan='12'>暂无数据</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00007C14 File Offset: 0x00005E14
		private void GetTea_AwardCount(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int columnID;
			int.TryParse(context.Request.QueryString["columnId"], out columnID);
			string text = context.Request.QueryString["ddlYears"];
			string text2 = context.Request.QueryString["ddlLeave"];
			string text3 = context.Request.QueryString["ddlRank"];
			string text4 = context.Request.QueryString["txtTeacherName"];
			this.model_BMareas = new YunEdu.BLL.BM_Areas().GetModel(columnID);
			if (this.model_BMareas != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder("a.ColumnPath+'|'  LIKE '" + this.model_BMareas.ColumnPath + "|%' ");
				string str = "<th>乡镇</th><th>学校</th><th>教师</th><th>年度</th><th>级别</th><th>等级</th><th>数量</th>";
				string text5 = "";
				if (this.model_BMareas.IsSchool == 0)
				{
					text5 = text5 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text5 = text5 + "<td>" + this.getCityName(this.model_BMareas.ColumnID) + "</td>";
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				if (this.model_BMareas.IsSchool == 1 || this.model_BMareas.IsSchool == 2)
				{
					text5 = text5 + "<td>" + this.model_BMareas.AreaName + "</td>";
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				if (!string.IsNullOrEmpty(text4.Trim()))
				{
					text5 = text5 + "<td>" + text4 + "</td>";
					stringBuilder2.Append("  AND TName = '" + text4 + "'");
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				if (text != "" && text != "-1")
				{
					text5 = text5 + "<td>" + text + "年</td>";
					stringBuilder2.Append(string.Concat(new string[]
					{
						" AND ((B.CreateDate>='",
						text,
						"-1-1 0:0:0' AND B.CreateDate<='",
						text,
						"-12-30 23:59:59') OR ( C.CreateDate>='",
						text,
						"-1-1 0:0:0' AND C.CreateDate<='",
						text,
						"-12-30 23:59:59' ))"
					}));
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				if (text2 != "" && text2 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=22 AND DictValue='" + text2 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text5 = text5 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append(string.Concat(new string[]
						{
							" AND (B.LeveCode='",
							text2,
							"'  OR C.LeveCode='",
							text2,
							"' )"
						}));
					}
					else
					{
						text5 += "<td></td>";
					}
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				if (text3 != "" && text3 != "-1")
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=23 AND DictValue='" + text3 + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text5 = text5 + "<td>" + dataTable.Rows[0]["DictText"].ToString() + "</td>";
						stringBuilder2.Append(string.Concat(new string[]
						{
							" AND (B.RankCode='",
							text3,
							"'  OR C.RankCode='",
							text3,
							"' )"
						}));
					}
					else
					{
						text5 += "<td></td>";
					}
				}
				else
				{
					text5 += "<td>不限</td>";
				}
				DataTable dataTable2 = this.bllTeacher.GetAwardList(stringBuilder2.ToString()).Tables[0];
				stringBuilder.Append("<thead>");
				stringBuilder.Append("<tr>" + str + " </tr>");
				stringBuilder.Append("</thead>");
				stringBuilder.Append(" <tbody class='table-stats-result'>");
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr>",
					text5,
					" <td>",
					dataTable2.Rows.Count,
					"</td></tr>"
				}));
				stringBuilder.Append("</tbody>");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append("<tr><td colspan='12'>暂无数据</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000081C4 File Offset: 0x000063C4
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

		// Token: 0x06000037 RID: 55 RVA: 0x0000827C File Offset: 0x0000647C
		public void bindTeacherChart(HttpContext context)
		{
			string text = "1";
			string text2 = "获取数据成功";
			string text3 = "1";
			string text4 = "1";
			string text5 = "1";
			string txtBeginTime = context.Request.QueryString["start"];
			string txtEndTime = context.Request.QueryString["end"];
			string columnPath = context.Request.QueryString["columnPath"];
			string columnPaths = context.Request.QueryString["columnPaths"];
			string s = context.Request.QueryString["top"];
			string cname = context.Request.QueryString["tName"];
			string text6 = context.Request.QueryString["areaName"];
			string text7 = text6;
			string stageTypeCodes;
			if (text7 != null)
			{
				if (text7 == "幼儿园")
				{
					stageTypeCodes = "1";
					text6 = string.Empty;
					goto IL_15A;
				}
				if (text7 == "小学")
				{
					stageTypeCodes = "2";
					text6 = string.Empty;
					goto IL_15A;
				}
				if (text7 == "初中")
				{
					stageTypeCodes = "3";
					text6 = string.Empty;
					goto IL_15A;
				}
				if (text7 == "高中")
				{
					stageTypeCodes = "4";
					text6 = string.Empty;
					goto IL_15A;
				}
			}
			stageTypeCodes = string.Empty;
			IL_15A:
			DataTable dataTable = this.bllTeacher.getTeacherUseCondition(txtBeginTime, txtEndTime, columnPath, columnPaths, cname, 1, int.Parse(s), text6, stageTypeCodes).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				StringBuilder[] array = new StringBuilder[3];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new StringBuilder("[");
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					array[0].AppendFormat("\"{0}\",", dataTable.Rows[i]["TName"].ToString() + "&nbsp;&nbsp;<b>" + dataTable.Rows[i]["AreaName"].ToString() + "</b>");
					array[1].AppendFormat("{0},", dataTable.Rows[i]["ModuleCount"].ToString());
					array[2].AppendFormat("{0},", dataTable.Rows[i]["TotalDaySUM"].ToString());
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Remove(array[i].Length - 1, 1);
					array[i].Append("]");
				}
				text3 = array[0].ToString();
				text4 = array[1].ToString();
				text5 = array[2].ToString();
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"TName\":{2},\"ModuleCount\":{3},\"TotalDaySUM\":{4}}}", new object[]
			{
				text,
				text2,
				text3,
				text4,
				text5
			});
			context.Response.Write(s2);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000085DC File Offset: 0x000067DC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400000B RID: 11
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400000C RID: 12
		private YunEdu.Model.BM_Areas model_BMareas = new YunEdu.Model.BM_Areas();

		// Token: 0x0400000D RID: 13
		private TeacherCount bllTeacher = new TeacherCount();
	}
}
