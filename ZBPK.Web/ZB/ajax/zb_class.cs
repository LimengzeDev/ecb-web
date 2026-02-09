using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB.ajax
{
	// Token: 0x0200000F RID: 15
	public class zb_class : IHttpHandler
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00009D48 File Offset: 0x00007F48
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GetSubjectTable":
					this.GetSubjectTable(context);
					break;
				case "GetLeftStudentInfo":
					this.GetLeftStudentInfo(context);
					break;
				case "GetRightStudentInfo":
					this.GetRightStudentInfo(context);
					break;
				case "leftToRight":
					this.leftToRight(context);
					break;
				case "rightToLeft":
					this.rightToLeft(context);
					break;
				case "GetWaitStudent":
					this.GetWaitStudent(context);
					break;
				case "GetStudentAll":
					this.GetStudentAll(context);
					break;
				case "GetStudentByClass":
					this.GetStudentByClass(context);
					break;
				case "GetNotArrangeStudent":
					this.GetNotArrangeStudent(context);
					break;
				case "AllNotSelectStudent":
					this.AllNotSelectStudent(context);
					break;
				case "IsScoreUpdate":
					this.IsScoreUpdate(context);
					break;
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00009EDC File Offset: 0x000080DC
		private void GetSubjectTable(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["select_config_id"];
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					string[] source = model.Subjects.Split(new char[]
					{
						','
					});
					List<string> list3 = new List<string>();
					list3 = source.ToList<string>();
					int i = 0;
					while (i < list3.Count)
					{
						List<string> list4 = new List<string>();
						for (int j = 0; j < list3.Count; j++)
						{
							if (list3[i] != list3[j])
							{
								for (int k = 0; k < list3.Count; k++)
								{
									if (list3[j] != list3[k] && list3[i] != list3[k] && !list4.Contains(list3[k]))
									{
										list.Add(string.Concat(new string[]
										{
											list3[i],
											",",
											list3[j],
											",",
											list3[k]
										}));
									}
								}
								list4.Add(list3[j]);
							}
						}
						list3.Remove(list3[i]);
					}
					list3 = source.ToList<string>();
					i = 0;
					while (i < list3.Count)
					{
						List<string> list4 = new List<string>();
						for (int j = 0; j < list3.Count; j++)
						{
							if (list3[i] != list3[j])
							{
								list2.Add(list3[i] + "," + list3[j]);
							}
						}
						list3.Remove(list3[i]);
					}
					int num = 0;
					stringBuilder.Append("<tr style='background-color: #f9f9f9; height:50px;'><th style='width:160px;'>组合</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							break;
						}
						stringBuilder.Append("<th><a href='javascript:void(0)' style='color: #337ab7; text-decoration: none;' onclick=\"selectGroup('" + text3 + "')\">");
						string[] array = text3.Split(new char[]
						{
							','
						});
						foreach (string subjectCode in array)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(subjectCode, Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								stringBuilder.Append(this.model_Subject.SubjectName.Substring(0, 1) ?? "");
							}
						}
						stringBuilder.Append("</a></th>");
						num++;
					}
					stringBuilder.Append("</tr>");
					num = 0;
					stringBuilder.Append("<tr style=' height:40px;'><th style='width:160px;'>总人数</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							break;
						}
						DataTable dataTable = this.bll_Student.GetListByRecord(string.Concat(new object[]
						{
							"ColumnId='",
							text,
							"'  and [_Subjects]='",
							text3,
							"' and GradeId  ='",
							model.GradeId,
							"' "
						})).Tables[0];
						stringBuilder.Append("<td>" + dataTable.Rows.Count + "</td>");
						num++;
					}
					stringBuilder.Append("</tr>");
					num = 0;
					stringBuilder.Append("<tr style='background-color: #f9f9f9; height:50px;'><th style='width:160px;'>剩余人数</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							break;
						}
						DataTable dataTable = this.bll_Student.GetListByRecord(string.Concat(new object[]
						{
							"ColumnId='",
							text,
							"'  and [_Subjects]='",
							text3,
							"' and GradeId  ='",
							model.GradeId,
							"' and ClassId='",
							Guid.Empty,
							"' "
						})).Tables[0];
						stringBuilder.Append("<td>" + dataTable.Rows.Count + "</td>");
						num++;
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("|");
					num = 0;
					stringBuilder.Append("<tr style='background-color: #f9f9f9; height:50px;'><th style='width:160px;'>组合</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							stringBuilder.Append("<th><a href='javascript:void(0)' style='color: #337ab7; text-decoration: none;' onclick=\"selectGroup('" + text3 + "')\">");
							string[] array = text3.Split(new char[]
							{
								','
							});
							foreach (string subjectCode in array)
							{
								this.model_Subject = this.bll_Subject.GetModelBySubjectCode(subjectCode, Convert.ToInt32(text));
								if (this.model_Subject != null)
								{
									stringBuilder.Append(this.model_Subject.SubjectName.Substring(0, 1) ?? "");
								}
							}
							stringBuilder.Append("</a></th>");
						}
						num++;
					}
					stringBuilder.Append("</tr>");
					num = 0;
					stringBuilder.Append("<tr style=' height:40px;'><th style='width:160px;'>总人数</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							DataTable dataTable = this.bll_Student.GetListByRecord(string.Concat(new object[]
							{
								"ColumnId='",
								text,
								"'  and [_Subjects]='",
								text3,
								"' and GradeId  ='",
								model.GradeId,
								"' "
							})).Tables[0];
							stringBuilder.Append("<td>" + dataTable.Rows.Count + "</td>");
						}
						num++;
					}
					stringBuilder.Append("</tr>");
					num = 0;
					stringBuilder.Append("<tr style='background-color: #f9f9f9; height:50px;'><th style='width:160px;'>剩余人数</th>");
					foreach (string text3 in list)
					{
						if (num >= 10)
						{
							DataTable dataTable = this.bll_Student.GetListByRecord(string.Concat(new object[]
							{
								"ColumnId='",
								text,
								"'  and [_Subjects]='",
								text3,
								"' and GradeId  ='",
								model.GradeId,
								"' and ClassId='",
								Guid.Empty,
								"' "
							})).Tables[0];
							stringBuilder.Append("<td>" + dataTable.Rows.Count + "</td>");
						}
						num++;
					}
					stringBuilder.Append("</tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000A870 File Offset: 0x00008A70
		private void GetLeftStudentInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["Combination"];
			string text3 = context.Request.Form["select_config_id"];
			string[] array = text2.Split(new char[]
			{
				','
			});
			int num = 0;
			int num2 = 0;
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th style='width: 50px;'><input type='checkbox' id='chkAll1' onclick=\"selectAll1();\"></th><th>姓名</th><th>性别</th>");
			foreach (string text4 in array)
			{
				this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text4, Convert.ToInt32(text));
				if (this.model_Subject != null)
				{
					stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
				}
			}
			stringBuilder.Append("<th>语数英</th></tr>");
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					DataTable dataTable = this.bll_Student.GetListByRecord(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"'  AND ClassId='",
						Guid.Empty,
						"'  and [_Subjects]='",
						text2,
						"' and GradeId  ='",
						model.GradeId,
						"' "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num3 = 1;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							decimal studentScore = new ZBPK.BLL.pk_Score().GetStudentScore("StudentId='" + dataRow["StudentID"] + "' AND SubjectCode IN(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName LIKE '%语文%' OR SubjectName LIKE '%数学%' OR  SubjectName LIKE '%英语%')");
							if (num3 % 2 == 0)
							{
								stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
							}
							else
							{
								stringBuilder.Append("<tr>");
							}
							stringBuilder.Append("<td class='center'><input type='checkbox' id='chkItem1' name='chkItem1' value='" + dataRow["StudentID"] + "'></td>");
							stringBuilder.Append("<td class='left'>" + dataRow["StudentName"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
								num++;
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
								num2++;
							}
							if (array.Length > 0 && array[0] != "-1" && array[0] != "-2")
							{
								foreach (string text4 in array)
								{
									decimal studentScore2 = new ZBPK.BLL.pk_Score().GetStudentScore(string.Concat(new object[]
									{
										"StudentId='",
										dataRow["StudentID"],
										"' AND SubjectCode ='",
										text4,
										"'"
									}));
									stringBuilder.Append("<td>" + studentScore2 + "</td>");
								}
							}
							if (studentScore > 0m)
							{
								stringBuilder.Append("<td class='right'>" + studentScore + "</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'></td>");
							}
							stringBuilder.Append("</tr>");
							num3++;
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"|<div class='table-switch-data default'><span>总数：<em class='maxCount'>",
							dataTable.Rows.Count,
							"</em></span><span>男：<em class='manCount'>",
							num,
							"</em></span><span>女：<em class='womanCount'>",
							num2,
							"</em></span></div>"
						}));
					}
					else
					{
						stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000AD88 File Offset: 0x00008F88
		private void GetRightStudentInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["ClassId"];
			string text3 = context.Request.Form["select_config_id"];
			string text4 = context.Request.Form["Combination"];
			string[] array = new string[6];
			int num = 0;
			int num2 = 0;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = Guid.NewGuid().ToString();
			}
			string[] array2 = text4.Split(new char[]
			{
				','
			});
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th style='width: 50px;'><input type='checkbox' id='chkAll2' onclick=\"selectAll2();\"></th><th>姓名</th><th>性别</th>");
			foreach (string text5 in array2)
			{
				this.model_Subject = this.bll_Subject.GetModelBySubjectCode(text5, Convert.ToInt32(text));
				if (this.model_Subject != null)
				{
					stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
				}
			}
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					if (model.RuleCode != 1)
					{
						string[] array4 = model.Subjects.Split(new char[]
						{
							','
						});
						for (int j = 0; j < array4.Length; j++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array4[j], Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								array[j] = this.model_Subject.SubjectName;
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
					}
				}
			}
			stringBuilder.Append("<th>语数英</th></tr>");
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model != null)
				{
					DataTable dataTable = this.bll_Student.GetList(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"'  AND ClassId='",
						text2,
						"' and GradeId='",
						model.GradeId,
						"'  "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num3 = 1;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							decimal studentScore = new ZBPK.BLL.pk_Score().GetStudentScore("StudentId='" + dataRow["ID"] + "' AND SubjectCode IN(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName LIKE '%语文%' OR SubjectName LIKE '%数学%' OR  SubjectName LIKE '%英语%')");
							if (num3 % 2 == 0)
							{
								stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
							}
							else
							{
								stringBuilder.Append("<tr>");
							}
							stringBuilder.Append("<td class='center'><input type='checkbox' name='chkItem2' id='chkItem2' value='" + dataRow["ID"] + "'></td>");
							stringBuilder.Append("<td class='left'>" + dataRow["StudentName"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
								num++;
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
								num2++;
							}
							if (array2.Length > 0 && array2[0] != "-1" && array2[0] != "-2")
							{
								foreach (string text5 in array2)
								{
									decimal studentScore2 = new ZBPK.BLL.pk_Score().GetStudentScore(string.Concat(new object[]
									{
										"StudentId='",
										dataRow["ID"],
										"' AND SubjectCode ='",
										text5,
										"'"
									}));
									stringBuilder.Append("<td>" + studentScore2 + "</td>");
								}
							}
							if (model.RuleCode != 1)
							{
								DataTable dataTable2 = new ZBPK.BLL.pk_Score().GetList((int)Convert.ToInt16(text), model.GradeId, " StudentID='" + dataRow["ID"] + "'").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									foreach (object obj2 in dataTable2.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										decimal d = 0m;
										if (dataTable2.Columns.Contains(array[0].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[0].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[0].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[1].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[1].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[1].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[2].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[2].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[2].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[3].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[3].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[3].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[4].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[4].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[4].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[5].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[5].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[5].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
									}
								}
								else
								{
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td>");
								}
							}
							if (studentScore > 0m)
							{
								stringBuilder.Append("<td class='right'>" + studentScore + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
							stringBuilder.Append("</tr>");
							num3++;
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"|<div class='table-switch-data default'><span>总数：<em class='maxCount'>",
							dataTable.Rows.Count,
							"</em></span><span>男：<em class='manCount'>",
							num,
							"</em></span><span>女：<em class='womanCount'>",
							num2,
							"</em></span></div>"
						}));
					}
					else
					{
						stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000B7CC File Offset: 0x000099CC
		private void leftToRight(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ClassId"];
			string text2 = context.Request.Form["StudentList"];
			if (string.IsNullOrEmpty(text))
			{
				text = Guid.Empty.ToString();
			}
			string[] array = text2.Split(new char[]
			{
				','
			});
			foreach (string text3 in array)
			{
				this.model_Student = this.bll_Student.GetModel(new Guid(text3.ToString()));
				this.model_Student.ClassId = new Guid(text);
				this.bll_Student.Update(this.model_Student);
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000B8C4 File Offset: 0x00009AC4
		private void rightToLeft(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["StudentList"];
			string[] array = text.Split(new char[]
			{
				','
			});
			foreach (string text2 in array)
			{
				this.model_Student = this.bll_Student.GetModel(new Guid(text2.ToString()));
				this.model_Student.ClassId = Guid.Empty;
				this.bll_Student.Update(this.model_Student);
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000B97C File Offset: 0x00009B7C
		private void GetWaitStudent(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = context.Request.Form["ColumnId"];
			string text = context.Request.Form["StudentList"];
			string text2 = context.Request.Form["select_config_id"];
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
			string[] array = new string[6];
			int num = 0;
			int num2 = 0;
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th style='width: 50px;'><input type='checkbox' id='chkAll1' onclick=\"selectAll1();\"></th><th>姓名</th><th>性别</th>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				if (model != null)
				{
					if (model.RuleCode != 1)
					{
						string[] array2 = model.Subjects.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array2.Length; i++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array2[i], Convert.ToInt32(value));
							if (this.model_Subject != null)
							{
								array[i] = this.model_Subject.SubjectName;
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
					}
				}
			}
			stringBuilder.Append("<th>语数英</th></tr>");
			string[] array3 = text.Split(new char[]
			{
				','
			});
			text = "";
			foreach (string text3 in array3)
			{
				if (text != "")
				{
					text = text + ",'" + text3 + "'";
				}
				else
				{
					text = "'" + text3 + "'";
				}
			}
			if (text != "''" && !string.IsNullOrEmpty(text))
			{
				DataTable dataTable = new DataTable();
				if (model != null)
				{
					if (model.RuleCode == 1)
					{
						dataTable = this.bll_Student.GetList("Id in (" + text + ") ").Tables[0];
					}
					else
					{
						dataTable = this.bll_Student.GetList("Id in (" + text + ") ").Tables[0];
					}
				}
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num3 = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						Guid empty = Guid.Empty;
						if (num3 % 2 == 0)
						{
							stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
						}
						else
						{
							stringBuilder.Append("<tr>");
						}
						if (model.RuleCode == 1)
						{
							empty = new Guid(dataRow["Id"].ToString());
						}
						else
						{
							empty = new Guid(dataRow["Id"].ToString());
						}
						stringBuilder.Append("<td class='center'><input type='checkbox' id='chkItem1' name='chkItem1' value='" + empty + "'></td>");
						stringBuilder.Append("<td class='left'>" + dataRow["StudentName"] + "</td>");
						if (dataRow["sex"].ToString() == "1")
						{
							stringBuilder.Append("<td class='center'>男</td>");
							num++;
						}
						else
						{
							stringBuilder.Append("<td class='center'>女</td>");
							num2++;
						}
						if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
						{
							if (model != null)
							{
								if (model.RuleCode != 1)
								{
									DataTable dataTable2 = new ZBPK.BLL.pk_Score().GetList((int)Convert.ToInt16(value), model.GradeId, " StudentID='" + empty + "'").Tables[0];
									if (dataTable2.Rows.Count > 0)
									{
										foreach (object obj2 in dataTable2.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											decimal d = 0m;
											if (dataTable2.Columns.Contains(array[0].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[0].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[0].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
											if (dataTable2.Columns.Contains(array[1].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[1].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[1].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
											if (dataTable2.Columns.Contains(array[2].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[2].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[2].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
											if (dataTable2.Columns.Contains(array[3].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[3].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[3].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
											if (dataTable2.Columns.Contains(array[4].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[4].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[4].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
											if (dataTable2.Columns.Contains(array[5].ToString()))
											{
												stringBuilder.Append("<td class='right'>" + dataRow2[array[5].ToString()] + "</td>");
												d += Convert.ToDecimal(dataRow2[array[5].ToString()].ToString());
											}
											else
											{
												stringBuilder.Append("<td></td>");
											}
										}
									}
									else
									{
										stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td>");
									}
								}
							}
						}
						decimal studentScore = new ZBPK.BLL.pk_Score().GetStudentScore("StudentId='" + empty + "' AND SubjectCode IN(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName LIKE '%语文%' OR SubjectName LIKE '%数学%' OR  SubjectName LIKE '%英语%')");
						if (studentScore > 0m)
						{
							stringBuilder.Append("<td class='right'>" + studentScore + "</td>");
						}
						else
						{
							stringBuilder.Append("<td class='center'></td>");
						}
						stringBuilder.Append("</tr>");
						num3++;
					}
					stringBuilder.Append(string.Concat(new object[]
					{
						"|<div class='table-switch-data default'><span>总数：<em class='maxCount'>",
						dataTable.Rows.Count,
						"</em></span><span>男：<em class='manCount'>",
						num,
						"</em></span><span>女：<em class='womanCount'>",
						num2,
						"</em></span></div>"
					}));
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000C334 File Offset: 0x0000A534
		private void GetStudentAll(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["select_config_id"];
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th>班级</th><th>总数</th><th>男</th><th>女</th><th>查看学生</th></tr>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					DataTable dataTable = this.bll_Student.GetListByClass(string.Concat(new object[]
					{
						"s.ColumnId='",
						text,
						"'  AND s.GradeId='",
						model.GradeId,
						"' AND ClassId!='",
						Guid.Empty,
						"'     "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num = 1;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (num % 2 == 0)
							{
								stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
							}
							else
							{
								stringBuilder.Append("<tr>");
							}
							stringBuilder.Append("<td class='left'>" + dataRow["ClassName"] + "</td>");
							stringBuilder.Append("<td class='center'>" + dataRow["总人数"] + "</td>");
							stringBuilder.Append("<td class='center'>" + dataRow["男"] + "</td>");
							stringBuilder.Append("<td class='center'>" + dataRow["女"] + "</td>");
							stringBuilder.Append("<td class='center'><a href='javascript:void(0)' style='color: #2c9ae8;text-decoration: none;' onclick=\"SelectStudent('" + dataRow["ClassId"] + "');\" >查看学生</a></td>");
							stringBuilder.Append("</tr>");
							num++;
						}
					}
					else
					{
						stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"5\">未获取到相关信息！</td></tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"5\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"5\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000C604 File Offset: 0x0000A804
		private void GetStudentByClass(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["ClassId"];
			string text3 = context.Request.Form["select_config_id"];
			string value = context.Request.Form["PageIndex"];
			int num = 0;
			string[] array = new string[6];
			ZBPK.Model.fb_class model = new ZBPK.BLL.fb_class().GetModel(new Guid(text2));
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th>姓名</th><th>身份证</th><th>性别</th>");
			if (text3 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text3))
			{
				ZBPK.Model.xk_select_config model2 = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model2 != null)
				{
					if (model2.RuleCode == 1)
					{
						stringBuilder.Append("<th>选修科目</th>");
					}
					else
					{
						string[] array2 = model2.Subjects.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array2.Length; i++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array2[i], Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								array[i] = this.model_Subject.SubjectName;
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
						stringBuilder.Append("<th>语数英</th><th>总分</th>");
					}
				}
			}
			stringBuilder.Append("</tr>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				DataTable dataTable = new DataTable();
				ZBPK.Model.xk_select_config model2 = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text3));
				if (model2 != null)
				{
					if (model2.RuleCode == 1)
					{
						dataTable = this.bll_Student.GetListByRecordPage("ClassId='" + text2 + "'", Convert.ToInt32(Convert.ToInt32(value) - 1) * 10 + 1, Convert.ToInt32(Convert.ToInt32(value)) * 10).Tables[0];
						num = this.bll_Student.GetListByRecord("ClassId='" + text2 + "'").Tables[0].Rows.Count;
					}
					else
					{
						dataTable = this.bll_Student.GetListByPage(string.Concat(new string[]
						{
							"ColumnId='",
							text,
							"'  AND ClassId='",
							text2,
							"'"
						}), "StudentName", Convert.ToInt32(Convert.ToInt32(value) - 1) * 10 + 1, Convert.ToInt32(Convert.ToInt32(value)) * 10).Tables[0];
						num = this.bll_Student.GetRecordCount(string.Concat(new string[]
						{
							"ColumnId='",
							text,
							"'  AND ClassId='",
							text2,
							"'"
						}));
					}
				}
				DataTable dataTable2 = this.bll_Student.GetListByRecord("ClassId='" + text2 + "'").Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num2 = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (num2 % 2 == 0)
						{
							stringBuilder.Append("<tr style='background-color: #F9F9F9;' class='stuCount'>");
						}
						else
						{
							stringBuilder.Append("<tr class='stuCount'>");
						}
						stringBuilder.Append("<td class='left'>\u3000" + dataRow["StudentName"] + "</td>");
						stringBuilder.Append("<td class='center'>" + dataRow["IdCardNo"] + "</td>");
						if (dataRow["sex"].ToString() == "1")
						{
							stringBuilder.Append("<td class='center'>男</td>");
						}
						else
						{
							stringBuilder.Append("<td class='center'>女</td>");
						}
						if (model2 != null)
						{
							if (model2.RuleCode == 1)
							{
								stringBuilder.Append("<td class='center'>");
								DataRow[] array3 = dataTable2.Select("StudentID='" + dataRow["StudentID"] + "'");
								if (array3.Length > 0)
								{
									string[] array4 = array3[0]["_Subjects"].ToString().Split(new char[]
									{
										','
									});
									if (array4 != null)
									{
										foreach (string subjectCode in array4)
										{
											this.model_Subject = this.bll_Subject.GetModelBySubjectCode(subjectCode, Convert.ToInt32(text));
											if (this.model_Subject != null)
											{
												stringBuilder.Append(this.model_Subject.SubjectName + "、");
											}
										}
										stringBuilder = new StringBuilder(stringBuilder.ToString().Substring(0, stringBuilder.Length - 1));
									}
									stringBuilder.Append("</td>");
								}
							}
							else
							{
								DataTable dataTable3 = new ZBPK.BLL.pk_Score().GetList((int)Convert.ToInt16(text), model2.GradeId, string.Concat(new object[]
								{
									"ClassId='",
									text2,
									"' and StudentID='",
									dataRow["Id"],
									"'"
								})).Tables[0];
								if (dataTable3.Rows.Count > 0)
								{
									foreach (object obj2 in dataTable3.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										decimal num3 = 0m;
										if (dataTable3.Columns.Contains(array[0].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[0].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[0].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable3.Columns.Contains(array[1].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[1].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[1].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable3.Columns.Contains(array[2].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[2].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[2].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable3.Columns.Contains(array[3].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[3].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[3].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable3.Columns.Contains(array[4].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[4].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[4].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable3.Columns.Contains(array[5].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[5].ToString()] + "</td>");
											num3 += Convert.ToDecimal(dataRow2[array[5].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										decimal d = 0m;
										decimal d2 = 0m;
										decimal d3 = 0m;
										if (dataTable3.Columns.Contains("语文"))
										{
											d = Convert.ToDecimal(dataRow2["语文"].ToString());
										}
										if (dataTable3.Columns.Contains("数学"))
										{
											d2 = Convert.ToDecimal(dataRow2["数学"].ToString());
										}
										if (dataTable3.Columns.Contains("英语"))
										{
											d3 = Convert.ToDecimal(dataRow2["英语"].ToString());
										}
										decimal num4 = d + d2 + d3;
										stringBuilder.Append("<td class='right'>" + num4 + "</td>");
										num3 += num4;
										stringBuilder.Append("<td class='right'>" + num3 + "</td>");
									}
								}
								else
								{
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
								}
							}
						}
						stringBuilder.Append("</tr>");
						num2++;
					}
					stringBuilder.Append("|" + model.ClassName);
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString() + "|" + num.ToString());
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
		private void GetNotArrangeStudent(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["select_config_id"];
			string[] array = new string[6];
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th>姓名</th><th>身份证</th><th>性别</th>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					if (model.RuleCode == 1)
					{
						stringBuilder.Append("<th>选修科目一</th><th>选修科目二</th><th>选修科目三</th>");
					}
					else
					{
						string[] array2 = model.Subjects.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array2.Length; i++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array2[i], Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								array[i] = this.model_Subject.SubjectName;
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
						stringBuilder.Append("<th>语数英</th><th>总分</th>");
					}
				}
			}
			stringBuilder.Append("<th>操作</th></tr>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					DataTable dataTable = new DataTable();
					if (model.RuleCode == 1)
					{
						dataTable = this.bll_Student.GetListByNotClass(string.Concat(new object[]
						{
							"ColumnId='",
							text,
							"'  AND GradeId='",
							model.GradeId,
							"' AND ClassId='",
							Guid.Empty,
							"'     "
						})).Tables[0];
					}
					else
					{
						dataTable = this.bll_Student.GetList(string.Concat(new object[]
						{
							"ColumnId='",
							text,
							"'  AND GradeId='",
							model.GradeId,
							"' AND ClassId='",
							Guid.Empty,
							"'     "
						})).Tables[0];
					}
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num = 1;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (num % 2 == 0)
							{
								stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
							}
							else
							{
								stringBuilder.Append("<tr>");
							}
							stringBuilder.Append("<td class='left'>" + dataRow["StudentName"] + "</td>");
							stringBuilder.Append("<td class='left'>" + dataRow["IdCardNo"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
							}
							if (model.RuleCode == 1)
							{
								string[] array3 = dataRow["_Subjects"].ToString().Split(new char[]
								{
									','
								});
								if (array3 != null && array3.Length == 3)
								{
									foreach (string subjectCode in array3)
									{
										this.model_Subject = this.bll_Subject.GetModelBySubjectCode(subjectCode, Convert.ToInt32(text));
										if (this.model_Subject != null)
										{
											stringBuilder.Append("<td class='center'>" + this.model_Subject.SubjectName + "</td>");
										}
									}
								}
								else
								{
									stringBuilder.Append("<td></td><td></td><td></td>");
								}
							}
							else
							{
								DataTable dataTable2 = new ZBPK.BLL.pk_Score().GetList((int)Convert.ToInt16(text), model.GradeId, string.Concat(new object[]
								{
									"ClassId='",
									dataRow["ClassId"],
									"' and StudentID='",
									dataRow["Id"],
									"'"
								})).Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									foreach (object obj2 in dataTable2.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										decimal num2 = 0m;
										if (dataTable2.Columns.Contains(array[0].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[0].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[0].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[1].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[1].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[1].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[2].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[2].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[2].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[3].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[3].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[3].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[4].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[4].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[4].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[5].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[5].ToString()] + "</td>");
											num2 += Convert.ToDecimal(dataRow2[array[5].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										decimal d = 0m;
										decimal d2 = 0m;
										decimal d3 = 0m;
										if (dataTable2.Columns.Contains("语文"))
										{
											d = Convert.ToDecimal(dataRow2["语文"].ToString());
										}
										if (dataTable2.Columns.Contains("数学"))
										{
											d2 = Convert.ToDecimal(dataRow2["数学"].ToString());
										}
										if (dataTable2.Columns.Contains("英语"))
										{
											d3 = Convert.ToDecimal(dataRow2["英语"].ToString());
										}
										decimal num3 = d + d2 + d3;
										stringBuilder.Append("<td class='right'>" + num3 + "</td>");
										num2 += num3;
										stringBuilder.Append("<td class='right'>" + num2 + "</td>");
									}
								}
								else
								{
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
								}
							}
							if (model.RuleCode == 1)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td class='center'><a href='javascript:void(0)' id='btnEdit' style='color: #2c9ae8;text-decoration: none;' onclick=\"Edit('",
									dataRow["Id"],
									"','",
									dataRow["_Subjects"].ToString(),
									"','1');\" >编辑</a> </td>"
								}));
							}
							else
							{
								stringBuilder.Append("<td class='center'><a href='javascript:void(0)' id='btnEdit' style='color: #2c9ae8;text-decoration: none;' onclick=\"Edit('" + dataRow["Id"] + "','99,99,99','2');\" >编辑</a> </td>");
							}
							stringBuilder.Append("</tr>");
							num++;
						}
					}
					else
					{
						stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"12\">未获取到相关信息！</td></tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"12\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"12\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		private void Delete(HttpContext context)
		{
			string s = "false";
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["StudentId"];
			if (!string.IsNullOrEmpty(text2) && text2 != Guid.Empty.ToString())
			{
				if (this.bll_Student.Delete(new Guid(text2)))
				{
					s = "true";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000DD60 File Offset: 0x0000BF60
		private void AllNotSelectStudent(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.Form["select_config_id"];
			string[] array = new string[6];
			int num = 0;
			int num2 = 0;
			stringBuilder.Append("<tr style='background-color: #ECECEC;'><th style='width: 50px;'><input type='checkbox' id='chkAll1' onclick=\"selectAll1();\"></th><th>姓名</th><th>性别</th>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					if (model.RuleCode == 1)
					{
						string[] array2 = model.Subjects.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array2.Length; i++)
						{
							this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array2[i], Convert.ToInt32(text));
							if (this.model_Subject != null)
							{
								array[i] = this.model_Subject.SubjectName;
								stringBuilder.Append("<th>" + this.model_Subject.SubjectName + "</th>");
							}
						}
					}
				}
			}
			stringBuilder.Append("<th>语数英</th></tr>");
			if (text2 != Guid.Empty.ToString() && !string.IsNullOrEmpty(text2))
			{
				ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(new Guid(text2));
				if (model != null)
				{
					DataTable dataTable = this.bll_Student.GetList(string.Concat(new object[]
					{
						"ColumnId='",
						text,
						"'  AND GradeId  ='",
						model.GradeId,
						"' and classId='",
						Guid.Empty,
						"' "
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num3 = 1;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							decimal studentScore = new ZBPK.BLL.pk_Score().GetStudentScore("StudentId='" + dataRow["Id"] + "' AND SubjectCode IN(SELECT SubjectCode FROM dbo.pk_subjects WHERE SubjectName LIKE '%语文%' OR SubjectName LIKE '%数学%' OR  SubjectName LIKE '%英语%')");
							if (num3 % 2 == 0)
							{
								stringBuilder.Append("<tr style='background-color: #F9F9F9;'>");
							}
							else
							{
								stringBuilder.Append("<tr>");
							}
							stringBuilder.Append("<td class='center'><input type='checkbox' id='chkItem1' name='chkItem1' value='" + dataRow["Id"] + "'></td>");
							stringBuilder.Append("<td class='left'>" + dataRow["StudentName"] + "</td>");
							if (dataRow["sex"].ToString() == "1")
							{
								stringBuilder.Append("<td class='center'>男</td>");
								num++;
							}
							else
							{
								stringBuilder.Append("<td class='center'>女</td>");
								num2++;
							}
							if (model.RuleCode == 1)
							{
								DataTable dataTable2 = new ZBPK.BLL.pk_Score().GetList((int)Convert.ToInt16(text), model.GradeId, " StudentID='" + dataRow["Id"] + "'").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									foreach (object obj2 in dataTable2.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										decimal d = 0m;
										if (dataTable2.Columns.Contains(array[0].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[0].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[0].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[1].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[1].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[1].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[2].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[2].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[2].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[3].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[3].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[3].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[4].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[4].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[4].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataTable2.Columns.Contains(array[5].ToString()))
										{
											stringBuilder.Append("<td class='right'>" + dataRow2[array[5].ToString()] + "</td>");
											d += Convert.ToDecimal(dataRow2[array[5].ToString()].ToString());
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
									}
								}
								else
								{
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td>");
								}
							}
							if (studentScore > 0m)
							{
								stringBuilder.Append("<td class='center'>" + studentScore + "</td>");
							}
							else
							{
								stringBuilder.Append("<td class='center'></td>");
							}
							stringBuilder.Append("</tr>");
							num3++;
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"|<div class='table-switch-data default'><span>总数：<em class='maxCount'>",
							dataTable.Rows.Count,
							"</em></span><span>男：<em class='manCount'>",
							num,
							"</em></span><span>女：<em class='womanCount'>",
							num2,
							"</em></span></div>"
						}));
					}
					else
					{
						stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td style='text-align: center;background-color: #F9F9F9; ' colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000E5E8 File Offset: 0x0000C7E8
		private void IsScoreUpdate(HttpContext context)
		{
			string text = context.Request.Form["ColumnId"];
			string idCardNo = context.Request.Form["IdCardNo"];
			this.model_Student = this.bll_Student.GetModel(idCardNo);
			int num = 0;
			if (this.model_Student != null)
			{
				if (new ZBPK.BLL.pk_Score().GetRecordCount("StudentId='" + this.model_Student.Id + "'") > 0)
				{
					num = 1;
				}
			}
			context.Response.Write(num.ToString());
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000E690 File Offset: 0x0000C890
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000CF RID: 207
		private ZBPK.BLL.fb_students bll_Student = new ZBPK.BLL.fb_students();

		// Token: 0x040000D0 RID: 208
		private ZBPK.Model.fb_students model_Student = new ZBPK.Model.fb_students();

		// Token: 0x040000D1 RID: 209
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x040000D2 RID: 210
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();
	}
}
