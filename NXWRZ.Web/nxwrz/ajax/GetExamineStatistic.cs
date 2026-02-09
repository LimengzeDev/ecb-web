using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz.ajax
{
	// Token: 0x02000007 RID: 7
	public class GetExamineStatistic : IHttpHandler
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000056A0 File Offset: 0x000038A0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (!(a == "GetExamineStat"))
				{
					if (!(a == "GetExaReports"))
					{
						if (a == "GetStat")
						{
							this.GetStat(context);
							return;
						}
						if (a == "GetStuAttenteStat")
						{
							this.GetStuAttenteStat(context);
							return;
						}
						if (!(a == "GetStuAttenteShow"))
						{
							return;
						}
						this.GetStuAttenteShow(context);
						return;
					}
				}
				else
				{
					try
					{
						this.GetExamineStat(context);
						return;
					}
					catch (Exception ex)
					{
						context.Response.Write(ex + ex.StackTrace);
						return;
					}
				}
				this.GetExaReports(context);
				return;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000576C File Offset: 0x0000396C
		private void GetExamineStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["GradeID"], out empty3);
			Guid.TryParse(context.Request.QueryString["DutyMonth"], out empty);
			Guid.TryParse(context.Request.QueryString["Bracket"], out empty2);
			int num = 1;
			int num2 = 0;
			if (empty3 != Guid.Empty && empty != Guid.Empty && empty2 != Guid.Empty)
			{
				this.model_Grade = this.bll_Grade.GetModel(empty3);
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				int num3 = 0;
				this.model_months = this.bll_months.GetModel(empty);
				if (this.model_months != null)
				{
					num3 = Convert.ToDateTime(this.model_months.StartTime).AddDays(7.0).Month;
				}
				DateTime dateTime = Convert.ToDateTime(this.model_months.StartTime);
				DateTime dateTime2 = Convert.ToDateTime(this.model_months.EndTime).AddDays(1.0);
				int num4 = DateTime.DaysInMonth(Convert.ToDateTime(this.model_months.StartTime).Year, num3);
				num2 = this.bll_dutys.GetRecordCount(string.Concat(new object[]
				{
					"StartTime>='",
					this.model_months.StartTime,
					"' AND  EndTime <='",
					dateTime2,
					"' AND  GradeId='",
					this.model_Grade.ID,
					"'"
				}));
				num2 += 2;
				DataTable dataTable = this.bll_items.GetList(string.Concat(new object[]
				{
					"(GradeCode='",
					this.model_Grade.GradeCode,
					"' or GradeCode='') and Category='",
					Convert.ToInt32(CommonEnum.Category.xwrz),
					"' and IsSta=1 and ColumnId=",
					this._adminHomePage.modelAreaUser.ColumnID,
					" ORDER BY GradeCode, OrderId"
				})).Tables[0];
				DataTable dataTable2 = this.bll_Class.GetList(0, string.Concat(new object[]
				{
					"GradeId='",
					this.model_Grade.ID,
					"'  AND ID IN( SELECT ClassId FROM dbo.nxwrz_records WHERE ItemId IN (SELECT id FROM dbo.nxwrz_items WHERE IsSta=1 AND Category=0 AND ColumnId='",
					this._adminHomePage.modelAreaUser.ColumnID,
					"' AND (GradeCode ='",
					this.model_Grade.GradeCode,
					"' OR GradeCode='')) AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
					dateTime,
					"' AND  EndTime <='",
					dateTime2,
					"' )) "
				}), "OrderId").Tables[0];
				double num5 = (double)dataTable2.Rows.Count;
				NXWRZ.Model.nxwrz_items nxwrz_items = new NXWRZ.Model.nxwrz_items();
				Guid qjitemId = Guid.Empty;
				nxwrz_items = this.bll_items.GetModel(this._adminHomePage.modelAreaUser.ColumnID, this.model_Grade.GradeCode, "请假人数");
				if (nxwrz_items != null)
				{
					qjitemId = nxwrz_items.Id;
				}
				Dictionary<string, Dictionary<string, decimal>> dictionary = new Dictionary<string, Dictionary<string, decimal>>();
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num6 = 100;
						DataTable dataTable3 = this.bll_bracketItem.GetList(string.Concat(new object[]
						{
							"ItemId='",
							new Guid(dataRow["Id"].ToString()),
							"' AND BracketId='",
							empty2,
							"' ORDER BY Score DESC"
						})).Tables[0];
						List<int> list = new List<int>();
						double num7 = num5;
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							int num8 = (int)Math.Ceiling(num7 * Convert.ToDouble(Convert.ToInt32(dataRow2["Rate"].ToString()) * 100 / num6) / 100.0);
							num6 -= Convert.ToInt32(dataRow2["Rate"].ToString());
							if ((double)num8 >= num7)
							{
								list.Add((int)num7);
								break;
							}
							num7 -= (double)num8;
							list.Add(num8);
						}
						DataTable dataTable4 = this.bll_items.GetScoreList(this._adminHomePage.modelAreaUser.ColumnID, Convert.ToInt32(this.model_Grade.GradeCode), new Guid(dataRow["Id"].ToString()), this.model_Grade.ID, dataRow["SortType"].ToString(), dateTime, dateTime2, qjitemId, this.model_months.Id, num4).Tables[0];
						DataTable dataTable5 = dataTable4.DefaultView.ToTable(true, new string[]
						{
							"score"
						});
						int num9 = 0;
						for (int i = 0; i < list.Count; i++)
						{
							int num10 = 0;
							for (int j = 1; j < list[i] + 1; j++)
							{
								if (num9 < dataTable5.Rows.Count)
								{
									DataRow[] array = dataTable4.Select("Score='" + dataTable5.Rows[num9]["Score"] + "'");
									foreach (DataRow dataRow3 in array)
									{
										string key = dataRow3["ClassId"].ToString();
										decimal value = decimal.Parse(dataTable3.Rows[i]["Score"].ToString());
										string key2 = dataRow["Id"].ToString();
										if (!dictionary.ContainsKey(key))
										{
											dictionary.Add(key, new Dictionary<string, decimal>
											{
												{
													key2,
													value
												}
											});
										}
										else if (!dictionary[key].ContainsKey(key2))
										{
											dictionary[key].Add(key2, value);
										}
										num10++;
									}
									num9++;
									if (num10 >= list[i])
									{
										break;
									}
								}
							}
						}
						stringBuilder2.Append(dataRow["Description"].ToString() + "、");
						if (dataRow["Description"].ToString() == "晨跑终点缺席人数")
						{
							int num11 = num2 + 2;
							stringBuilder3.Append(string.Concat(new object[]
							{
								"<th colspan='",
								num11,
								"'>",
								dataRow["Description"].ToString(),
								"</th>"
							}));
						}
						else
						{
							stringBuilder3.Append(string.Concat(new object[]
							{
								"<th colspan='",
								num2,
								"'>",
								dataRow["Description"].ToString(),
								"</th>"
							}));
						}
						if (num2 == 2)
						{
							stringBuilder4.Append("<td>总数</td>");
							if (dataRow["Description"].ToString() == "晨跑终点缺席人数")
							{
								stringBuilder4.Append("<td>可请假</td><td>月缺席</td>");
								num += 2;
							}
							stringBuilder4.Append("<td class='zsColor'>得分</td>");
							num += 2;
						}
						else
						{
							for (int l = 1; l < num2 - 1; l++)
							{
								stringBuilder4.Append("<td>" + l.ToString() + "</td>");
								if (l == num2 - 2)
								{
									stringBuilder4.Append("<td>总数</td>");
									if (dataRow["Description"].ToString() == "晨跑终点缺席人数")
									{
										stringBuilder4.Append("<td>可请假</td><td>月缺席</td>");
										num += 2;
									}
									stringBuilder4.Append("<td class='zsColor'>得分</td>");
									num += 2;
								}
								num++;
							}
						}
					}
				}
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr><th colspan=\"",
					num,
					"\">",
					num3,
					"月份",
					this.model_Grade.GradeName,
					stringBuilder2.ToString().Substring(0, stringBuilder2.ToString().Length - 1),
					"检查结果统计表</th></tr>"
				}));
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr><th colspan=\"",
					num,
					"\">",
					string.Format("{0:yyyy.MM.dd}", Convert.ToDateTime(this.model_months.StartTime)),
					" - ",
					string.Format("{0:yyyy.MM.dd}", Convert.ToDateTime(this.model_months.EndTime)),
					"</th></tr>"
				}));
				stringBuilder.Append("<tr><th>班级</th>" + stringBuilder3.ToString() + "</tr>");
				stringBuilder.Append("<tr><td></td>" + stringBuilder4.ToString() + "</tr>");
				DataTable dataTable6 = this.bll_dutys.GetList(string.Concat(new object[]
				{
					"StartTime>='",
					this.model_months.StartTime,
					"' AND  EndTime <='",
					dateTime2,
					"' AND  GradeId='",
					this.model_Grade.ID,
					"' ORDER BY StartTime"
				})).Tables[0];
				string[] array3 = new string[num2 - 2];
				if (dataTable6.Rows.Count > 0)
				{
					int num12 = 0;
					foreach (object obj3 in dataTable6.Rows)
					{
						DataRow dataRow4 = (DataRow)obj3;
						array3[num12] = dataRow4["Id"].ToString();
						num12++;
					}
				}
				if (dataTable2.Rows.Count > 0)
				{
					foreach (object obj4 in dataTable2.Rows)
					{
						DataRow dataRow5 = (DataRow)obj4;
						List<string> list2 = new List<string>();
						list2 = this.bll_subject.GetTeachClassIds(this._adminHomePage.modelAreaUser.ColumnID, this._adminHomePage.UserName, "").Split(new char[]
						{
							','
						}).ToList<string>();
						if (list2.Contains("'" + dataRow5["Id"].ToString() + "'"))
						{
							stringBuilder.Append("<tr class='t-c'>");
						}
						else
						{
							stringBuilder.Append("<tr>");
						}
						double num13 = 0.0;
						stringBuilder.Append("<td>" + dataRow5["ClassName"] + "</td>");
						foreach (object obj5 in dataTable.Rows)
						{
							DataRow dataRow6 = (DataRow)obj5;
							DataTable dataTable7 = this.bll_items.GetScoreList(this._adminHomePage.modelAreaUser.ColumnID, Convert.ToInt32(this.model_Grade.GradeCode), new Guid(dataRow6["Id"].ToString()), this.model_Grade.ID, dataRow6["SortType"].ToString(), dateTime, dateTime2, qjitemId, this.model_months.Id, num4).Tables[0];
							for (int m = 0; m <= num2 - 3; m++)
							{
								double recordSum = this.bll_items.GetRecordSum(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), new Guid(array3[m].ToString()));
								if (this.bll_records.Exists(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), dateTime, dateTime2))
								{
									stringBuilder.Append("<td>" + recordSum.ToString() + "</td>");
									num13 += recordSum;
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
								if (m == num2 - 3)
								{
									decimal num14 = 0m;
									if (dictionary.ContainsKey(dataRow5["Id"].ToString()) && dictionary[dataRow5["Id"].ToString()].ContainsKey(dataRow6["Id"].ToString()))
									{
										num14 = dictionary[dataRow5["Id"].ToString()][dataRow6["Id"].ToString()];
									}
									if (this.bll_records.Exists(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), dateTime, dateTime2))
									{
										DataRow[] array4 = dataTable7.Select("ClassId='" + dataRow5["Id"] + "'");
										if (array4.Length > 0)
										{
											stringBuilder.Append("<td>" + num13 + "</td>");
										}
										else
										{
											stringBuilder.Append("<td></td>");
										}
										if (dataRow6["Description"].ToString() == "晨跑终点缺席人数")
										{
											if (array4.Length > 0)
											{
												decimal d = Convert.ToDecimal(array4[0]["nsrs"]);
												decimal d2 = Convert.ToDecimal(array4[0]["cpcs"]);
												decimal d3 = d2 / num4;
												decimal d4 = d * d3 * 3m;
												int num15 = (int)Math.Ceiling(d4);
												stringBuilder.Append("<td>" + Math.Ceiling(d4).ToString() + "</td>");
												int num16 = (int)num13 - num15;
												if (num16 >= 0)
												{
													stringBuilder.Append("<td>" + num16 + "</td>");
												}
												else
												{
													stringBuilder.Append("<td>0</td>");
												}
											}
											else
											{
												stringBuilder.Append("<td></td><td></td>");
											}
										}
										num13 = 0.0;
										stringBuilder.Append("<td class='zsColor'>" + num14 + "</td>");
									}
									else
									{
										if (dataRow6["Description"].ToString() == "晨跑终点缺席人数")
										{
											stringBuilder.Append("<td></td><td></td>");
										}
										stringBuilder.Append("<td></td><td></td>");
									}
								}
							}
						}
						stringBuilder.Append("</tr>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00006874 File Offset: 0x00004A74
		private void GetStuAttenteStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			NXWRZ.BLL.nxwrz_StuAttence_Detailed nxwrz_StuAttence_Detailed = new NXWRZ.BLL.nxwrz_StuAttence_Detailed();
			Dictionary<DateTime, DateTime> dictionary = new Dictionary<DateTime, DateTime>();
			bool flag = false;
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["GradeID"], out empty);
			DataTable dataTable = this.bll_Class.GetList("GradeId='" + empty + "'", "*", "OrderId").Tables[0];
			DataTable dataTable2 = this.bll_months.GetList(" ColumnId='" + this._adminHomePage.modelAreaUser.ColumnID + "' ORDER BY StartTime").Tables[0];
			if (dataTable2.Rows.Count > 0 && dataTable2 != null)
			{
				stringBuilder.Append("<tr><td></td>");
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (nxwrz_StuAttence_Detailed.Exists(string.Concat(new object[]
					{
						"ClassId IN (SELECT ID FROM dbo.JC_ClassInfos WHERE GradeId='",
						empty,
						"') AND CreateDate>='",
						Convert.ToDateTime(dataRow["StartTime"].ToString()),
						"' AND CreateDate<'",
						Convert.ToDateTime(dataRow["EndTime"].ToString()).AddDays(1.0),
						"'"
					})))
					{
						string text = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
						text = text.Substring(2, 8);
						string text2 = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
						text2 = text2.Substring(2, 8);
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td>",
							text,
							"至",
							text2,
							"</td>"
						}));
						dictionary.Add(Convert.ToDateTime(dataRow["StartTime"].ToString()), Convert.ToDateTime(dataRow["EndTime"].ToString()).AddDays(1.0));
						flag = true;
					}
				}
				stringBuilder.Append("</tr>");
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>" + dataRow2["ClassName"] + "</td>");
					foreach (DateTime dateTime in dictionary.Keys)
					{
						int recordCount = nxwrz_StuAttence_Detailed.GetRecordCount(string.Concat(new object[]
						{
							"ClassId = '",
							dataRow2["Id"],
							"' AND CreateDate>='",
							dateTime.ToString("yyyy-MM-dd"),
							"' AND CreateDate<'",
							dictionary[dateTime].ToString("yyyy-MM-dd"),
							"'"
						}));
						if (recordCount > 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a href='javascript:void(0)' onclick='Show(\"",
								dataRow2["Id"],
								"\",\"",
								dateTime,
								"\",\"",
								dictionary[dateTime],
								"\")'>",
								recordCount,
								"</a></td>"
							}));
						}
						else
						{
							stringBuilder.Append("<td>" + recordCount + "</td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			if (!flag)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append("<tr><td colspan=\"4\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00006D60 File Offset: 0x00004F60
		private void GetStuAttenteShow(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			NXWRZ.BLL.nxwrz_StuAttence_Detailed nxwrz_StuAttence_Detailed = new NXWRZ.BLL.nxwrz_StuAttence_Detailed();
			new YunEdu.BLL.JC_StudentInfos();
			NXWRZ.BLL.nxwrz_StuAttence nxwrz_StuAttence = new NXWRZ.BLL.nxwrz_StuAttence();
			NXWRZ.Model.nxwrz_StuAttence nxwrz_StuAttence2 = new NXWRZ.Model.nxwrz_StuAttence();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["ClassId"], out empty);
			DateTime maxValue = DateTime.MaxValue;
			DateTime.TryParse(context.Request.QueryString["_StartTime"], out maxValue);
			DateTime maxValue2 = DateTime.MaxValue;
			DateTime.TryParse(context.Request.QueryString["_EndTime"], out maxValue2);
			DataTable dataTable = nxwrz_StuAttence_Detailed.GetList("StudentName,n.CreateDate,StuAttenceId", "dbo.nxwrz_StuAttence_Detailed n LEFT JOIN dbo.JC_StudentInfos s ON n.StudentId=s.ID", string.Concat(new object[]
			{
				"n.CreateDate>='",
				maxValue,
				"' AND n.CreateDate<'",
				maxValue2,
				"' and N.ClassId='",
				empty,
				"' order by StudentName, n.CreateDate"
			})).Tables[0];
			TimeSpan timeSpan = maxValue2 - maxValue;
			for (int i = 0; i < timeSpan.Days; i++)
			{
				DataRow[] array = dataTable.Select(string.Concat(new object[]
				{
					"CreateDate>='",
					maxValue.AddDays((double)i),
					"' AND CreateDate<'",
					maxValue.AddDays((double)(i + 1)),
					"'"
				}));
				if (array.Length > 0)
				{
					nxwrz_StuAttence2 = nxwrz_StuAttence.GetModel(new Guid(array[0]["StuAttenceId"].ToString()));
					if (nxwrz_StuAttence2 != null && !string.IsNullOrEmpty(nxwrz_StuAttence2.Reason))
					{
						stringBuilder.Append("<tr><td style='width:70px;' rowspan='2'>" + maxValue.AddDays((double)i).ToString("yyyy-MM-dd") + "</td><td  style='width:580px;;overflow: hidden;    white-space: initial;text-overflow: inherit;    text-align: left;line-height: 2;'>");
					}
					else
					{
						stringBuilder.Append("<tr><td style='width:70px;'>" + maxValue.AddDays((double)i).ToString("yyyy-MM-dd") + "</td><td  style='width:580px;;overflow: hidden;    white-space: initial;text-overflow: inherit;    text-align: left;line-height: 2;'>");
					}
					foreach (DataRow dataRow in array)
					{
						stringBuilder.Append(dataRow["StudentName"] + "、");
					}
					string value = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
					stringBuilder = new StringBuilder();
					stringBuilder.Append(value);
					stringBuilder.Append("</td></tr>");
					if (nxwrz_StuAttence2 != null && !string.IsNullOrEmpty(nxwrz_StuAttence2.Reason))
					{
						stringBuilder.Append("<tr><td  style='width:580px;;overflow: hidden;    white-space: initial;text-overflow: inherit;    text-align: left;line-height: 2;'> 备注：" + nxwrz_StuAttence2.Reason + "</td></tr>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00007030 File Offset: 0x00005230
		private void GetStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["GradeID"], out empty3);
			Guid.TryParse(context.Request.QueryString["DutyMonth"], out empty);
			Guid.TryParse(context.Request.QueryString["Bracket"], out empty2);
			Guid.TryParse(context.Request.QueryString["ID"], out empty4);
			int num = 1;
			int num2 = 0;
			if (empty3 != Guid.Empty && empty != Guid.Empty && empty2 != Guid.Empty)
			{
				this.model_Grade = this.bll_Grade.GetModel(empty3);
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				int num3 = 0;
				this.model_months = this.bll_months.GetModel(empty);
				if (this.model_months != null)
				{
					num3 = Convert.ToDateTime(this.model_months.StartTime).AddDays(7.0).Month;
				}
				DateTime dateTime = Convert.ToDateTime(this.model_months.StartTime);
				DateTime dateTime2 = Convert.ToDateTime(this.model_months.EndTime).AddDays(1.0);
				int num4 = DateTime.DaysInMonth(Convert.ToDateTime(this.model_months.StartTime).Year, num3);
				num2 = this.bll_dutys.GetRecordCount(string.Concat(new object[]
				{
					"StartTime>='",
					this.model_months.StartTime,
					"' AND  EndTime <='",
					dateTime2,
					"' AND  GradeId='",
					this.model_Grade.ID,
					"'"
				}));
				num2 += 2;
				DataTable dataTable = this.bll_items.GetList(string.Concat(new object[]
				{
					" ColumnId='",
					this.model_Grade.SchoolColumnId,
					"' AND (GradeCode='",
					this.model_Grade.GradeCode,
					"' or GradeCode='') and Category='",
					Convert.ToInt32(CommonEnum.Category.xwrz),
					"' and IsSta=1  ORDER BY GradeCode, OrderId"
				})).Tables[0];
				DataTable dataTable2 = this.bll_Class.GetList(0, string.Concat(new object[]
				{
					"GradeId='",
					this.model_Grade.ID,
					"'  AND ID IN( SELECT ClassId FROM dbo.nxwrz_records WHERE ItemId IN (SELECT id FROM dbo.nxwrz_items WHERE IsSta=1 AND Category=0 AND ColumnId='",
					this._adminHomePage.modelAreaUser.ColumnID,
					"' AND (GradeCode ='",
					this.model_Grade.GradeCode,
					"' OR GradeCode='')) AND DutyId IN(SELECT Id FROM dbo.nxwrz_dutys WHERE StartTime>='",
					dateTime,
					"' AND  EndTime <='",
					dateTime2,
					"' )) "
				}), "OrderId").Tables[0];
				double num5 = (double)dataTable2.Rows.Count;
				NXWRZ.Model.nxwrz_items nxwrz_items = new NXWRZ.Model.nxwrz_items();
				Guid qjitemId = Guid.Empty;
				nxwrz_items = this.bll_items.GetModel(this._adminHomePage.modelAreaUser.ColumnID, this.model_Grade.GradeCode, "请假人数");
				if (nxwrz_items != null)
				{
					qjitemId = nxwrz_items.Id;
				}
				Dictionary<string, Dictionary<string, decimal>> dictionary = new Dictionary<string, Dictionary<string, decimal>>();
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable3 = this.bll_bracketItem.GetList(string.Concat(new object[]
						{
							"ItemId='",
							new Guid(dataRow["Id"].ToString()),
							"' AND BracketId='",
							empty2,
							"' ORDER BY Score DESC"
						})).Tables[0];
						List<int> list = new List<int>();
						double num6 = num5;
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							int num7 = (int)Math.Ceiling(num5 * Convert.ToDouble(dataRow2["Rate"].ToString()) / 100.0);
							if ((double)num7 >= num6)
							{
								list.Add((int)num6);
								break;
							}
							num6 -= (double)num7;
							list.Add(num7);
						}
						DataTable dataTable4 = this.bll_items.GetScoreList(this._adminHomePage.modelAreaUser.ColumnID, Convert.ToInt32(this.model_Grade.GradeCode), new Guid(dataRow["Id"].ToString()), this.model_Grade.ID, dataRow["SortType"].ToString(), dateTime, dateTime2, qjitemId, this.model_months.Id, num4, empty4).Tables[0];
						DataTable dataTable5 = dataTable4.DefaultView.ToTable(true, new string[]
						{
							"score"
						});
						int num8 = 0;
						for (int i = 0; i < list.Count; i++)
						{
							int num9 = 0;
							for (int j = 1; j < list[i] + 1; j++)
							{
								if (num8 < dataTable5.Rows.Count)
								{
									DataRow[] array = dataTable4.Select("Score='" + dataTable5.Rows[num8]["Score"] + "'");
									foreach (DataRow dataRow3 in array)
									{
										string key = dataRow3["ClassId"].ToString();
										decimal value = decimal.Parse(dataTable3.Rows[i]["Score"].ToString());
										string key2 = dataRow["Id"].ToString();
										if (!dictionary.ContainsKey(key))
										{
											dictionary.Add(key, new Dictionary<string, decimal>
											{
												{
													key2,
													value
												}
											});
										}
										else if (!dictionary[key].ContainsKey(key2))
										{
											dictionary[key].Add(key2, value);
										}
										num9++;
									}
									num8++;
									if (num9 >= list[i])
									{
										break;
									}
								}
							}
						}
						stringBuilder2.Append(dataRow["Description"].ToString() + "、");
						if (dataRow["Description"].ToString() == "晨跑终点缺席人数")
						{
							int num10 = num2 + 3;
							stringBuilder3.Append(string.Concat(new object[]
							{
								"<th colspan='",
								num10,
								"'>",
								dataRow["Description"].ToString(),
								"</th>"
							}));
						}
						else
						{
							stringBuilder3.Append(string.Concat(new object[]
							{
								"<th colspan='",
								num2,
								"'>",
								dataRow["Description"].ToString(),
								"</th>"
							}));
						}
						for (int l = 1; l <= num2 - 1; l++)
						{
							if (l != num2 - 1)
							{
								if (dataRow["Description"].ToString() == "晨跑终点缺席人数" && l == 1)
								{
									stringBuilder4.Append("<td>本月可请假人数</td><td>实际缺席人数</td><td>超过请假人数</td>");
									num += 3;
								}
								stringBuilder4.Append("<td>" + l.ToString() + "</td>");
								num++;
							}
							else
							{
								stringBuilder4.Append("<td>总分</td><td>得分</td>");
								num += 2;
							}
						}
					}
				}
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr><th colspan=\"",
					num,
					"\">",
					num3,
					"月份",
					this.model_Grade.GradeName,
					stringBuilder2.ToString().Substring(0, stringBuilder2.ToString().Length - 1),
					"检查结果统计表</th></tr>"
				}));
				stringBuilder.Append(string.Concat(new object[]
				{
					"<tr><th colspan=\"",
					num,
					"\">",
					string.Format("{0:yyyy.MM.dd}", Convert.ToDateTime(this.model_months.StartTime)),
					" - ",
					string.Format("{0:yyyy.MM.dd}", Convert.ToDateTime(this.model_months.EndTime)),
					"</th></tr>"
				}));
				stringBuilder.Append("<tr><th>班级</th>" + stringBuilder3.ToString() + "</tr>");
				stringBuilder.Append("<tr><td></td>" + stringBuilder4.ToString() + "</tr>");
				DataTable dataTable6 = this.bll_dutys.GetList(string.Concat(new object[]
				{
					"StartTime>='",
					this.model_months.StartTime,
					"' AND  EndTime <='",
					dateTime2,
					"' AND  GradeId='",
					this.model_Grade.ID,
					"' ORDER BY StartTime"
				})).Tables[0];
				string[] array3 = new string[num2 - 2];
				if (dataTable6.Rows.Count > 0)
				{
					int num11 = 0;
					foreach (object obj3 in dataTable6.Rows)
					{
						DataRow dataRow4 = (DataRow)obj3;
						array3[num11] = dataRow4["Id"].ToString();
						num11++;
					}
				}
				if (dataTable2.Rows.Count > 0)
				{
					foreach (object obj4 in dataTable2.Rows)
					{
						DataRow dataRow5 = (DataRow)obj4;
						List<string> list2 = new List<string>();
						list2 = this.bll_subject.GetTeachClassIds(this._adminHomePage.modelAreaUser.ColumnID, this._adminHomePage.UserName, "").Split(new char[]
						{
							','
						}).ToList<string>();
						if (list2.Contains("'" + dataRow5["Id"].ToString() + "'"))
						{
							stringBuilder.Append("<tr class='t-c'>");
						}
						else
						{
							stringBuilder.Append("<tr>");
						}
						stringBuilder.Append("<td>" + dataRow5["ClassName"] + "</td>");
						int num12 = 0;
						foreach (object obj5 in dataTable.Rows)
						{
							DataRow dataRow6 = (DataRow)obj5;
							DataTable dataTable7 = this.bll_items.GetScoreList(this._adminHomePage.modelAreaUser.ColumnID, Convert.ToInt32(this.model_Grade.GradeCode), new Guid(dataRow6["Id"].ToString()), this.model_Grade.ID, dataRow6["SortType"].ToString(), dateTime, dateTime2, qjitemId, this.model_months.Id, num4, empty4).Tables[0];
							for (int m = 0; m <= num2 - 2; m++)
							{
								if (m != num2 - 2)
								{
									DataRow[] array4 = dataTable7.Select("ClassId='" + dataRow5["Id"] + "'");
									if (dataRow6["Description"].ToString() == "晨跑终点缺席人数" && m == 0)
									{
										if (array4.Length > 0)
										{
											int num13 = Convert.ToInt32(array4[0]["QJScore"]);
											Convert.ToInt32(array4[0]["Score"]);
											decimal d = Convert.ToDecimal(array4[0]["nsrs"]);
											decimal d2 = Convert.ToDecimal(array4[0]["cpcs"]);
											decimal d3 = d2 / num4;
											decimal d4 = d * d3 * 3m;
											int num14 = (int)Math.Ceiling(d4);
											stringBuilder.Append("<td>" + Math.Ceiling(d4).ToString() + "</td>");
											stringBuilder.Append("<td>" + num13 + "</td>");
											int num15 = num13 - num14;
											if (num15 >= 0)
											{
												stringBuilder.Append("<td>" + num15 + "</td>");
												num12 += num15;
											}
											else
											{
												stringBuilder.Append("<td>0</td>");
											}
										}
										else
										{
											stringBuilder.Append("<td></td><td></td><td></td>");
										}
									}
									double recordSum = this.bll_items.GetRecordSum(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), new Guid(array3[m].ToString()));
									if (this.bll_records.Exists(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), dateTime, dateTime2))
									{
										stringBuilder.Append("<td>" + recordSum.ToString() + "</td>");
									}
									else
									{
										stringBuilder.Append("<td></td>");
									}
								}
							}
							decimal num16 = 0m;
							if (dictionary.ContainsKey(dataRow5["Id"].ToString()) && dictionary[dataRow5["Id"].ToString()].ContainsKey(dataRow6["Id"].ToString()))
							{
								num16 = dictionary[dataRow5["Id"].ToString()][dataRow6["Id"].ToString()];
							}
							if (this.bll_records.Exists(new Guid(dataRow5["Id"].ToString()), new Guid(dataRow6["Id"].ToString()), dateTime, dateTime2))
							{
								DataRow[] array5 = dataTable7.Select("ClassId='" + dataRow5["Id"] + "'");
								if (array5.Length > 0)
								{
									stringBuilder.Append("<td>" + array5[0]["Score"].ToString() + "</td>");
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
								stringBuilder.Append("<td class='dfBg'>" + num16 + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td><td></td>");
							}
						}
						stringBuilder.Append("</tr>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00008108 File Offset: 0x00006308
		private void GetExaReports(HttpContext context)
		{
			string s = "";
			string g = context.Request.QueryString["DutyMonth"];
			string g2 = context.Request.QueryString["Bracket"];
			string g3 = context.Request.QueryString["GradeId"];
			Guid fileId = Guid.Empty;
			if (this.bll_reports.Exists(new Guid(g), new Guid(g3)))
			{
				s = "false";
			}
			else
			{
				NXWRZ.Model.nxwrz_reports nxwrz_reports = new NXWRZ.Model.nxwrz_reports();
				nxwrz_reports.Id = Guid.NewGuid();
				nxwrz_reports.ColumnId = new int?(this._adminHomePage.modelAreaUser.ColumnID);
				nxwrz_reports.ColumnPath = this._adminHomePage.modelAreaUser.ColumnPath;
				nxwrz_reports.DutyMonthId = new Guid(g);
				nxwrz_reports.BracketId = new Guid(g2);
				nxwrz_reports.GradeId = new Guid(g3);
				nxwrz_reports.AddTime = new DateTime?(DateTime.Now);
				nxwrz_reports.UserId = this._adminHomePage.modelAreaUser.UserId;
				fileId = nxwrz_reports.Id;
				if (this.bll_reports.Add(nxwrz_reports))
				{
					this.model_months = this.bll_months.GetModel(new Guid(g));
					DateTime startTime = Convert.ToDateTime(this.model_months.StartTime);
					DateTime endTime = Convert.ToDateTime(this.model_months.EndTime).AddDays(1.0);
					DataTable dataTable = this.bll_File.GetList(this._adminHomePage.modelAreaUser.ColumnID, new Guid(g3), startTime, endTime).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_File = new NXWRZ.Model.nxwrz_File();
						this.model_File.FileId = fileId;
						this.model_File.ClassId = new Guid(dataRow["ClassId"].ToString());
						int recordCount = this.bll_File.GetRecordCount("JC_StudentInfos", string.Concat(new object[]
						{
							"ColumnId='",
							this._adminHomePage.modelAreaUser.ColumnID,
							"'  and StatusCode=1 and ClassID='",
							new Guid(dataRow["ClassId"].ToString()),
							"' AND Sex=2"
						}));
						this.model_File.SchoolGirl = new int?(recordCount);
						int recordCount2 = this.bll_File.GetRecordCount("JC_StudentInfos", string.Concat(new object[]
						{
							"id IN(SELECT UserId FROM sh_users WHERE ColumnId=",
							this._adminHomePage.modelAreaUser.ColumnID,
							")  and StatusCode=1 AND ClassID='",
							new Guid(dataRow["ClassId"].ToString()),
							"'"
						}));
						this.model_File.Boarders = new int?(recordCount2);
						this.bll_File.Add(this.model_File);
					}
					s = "true";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000848C File Offset: 0x0000668C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000020 RID: 32
		private AdminCommonJC _adminHomePage = new AdminCommonJC();

		// Token: 0x04000021 RID: 33
		private YunEdu.Model.JC_GradeInfos model_Grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000022 RID: 34
		private YunEdu.BLL.JC_GradeInfos bll_Grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000023 RID: 35
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000024 RID: 36
		private NXWRZ.Model.nxwrz_months model_months = new NXWRZ.Model.nxwrz_months();

		// Token: 0x04000025 RID: 37
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x04000026 RID: 38
		private NXWRZ.Model.nxwrz_dutys model_dutys = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x04000027 RID: 39
		private NXWRZ.BLL.nxwrz_dutys bll_dutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000028 RID: 40
		private NXWRZ.BLL.nxwrz_items bll_items = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x04000029 RID: 41
		private NXWRZ.BLL.nxwrz_bracket_item bll_bracketItem = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x0400002A RID: 42
		private NXWRZ.BLL.nxwrz_reports bll_reports = new NXWRZ.BLL.nxwrz_reports();

		// Token: 0x0400002B RID: 43
		private NXWRZ.BLL.nxwrz_records bll_records = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x0400002C RID: 44
		private NXWRZ.Model.nxwrz_File model_File = new NXWRZ.Model.nxwrz_File();

		// Token: 0x0400002D RID: 45
		private NXWRZ.BLL.nxwrz_File bll_File = new NXWRZ.BLL.nxwrz_File();

		// Token: 0x0400002E RID: 46
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();
	}
}
