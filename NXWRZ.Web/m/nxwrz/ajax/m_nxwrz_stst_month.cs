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

namespace NXWRZ.Web.m.nxwrz.ajax
{
	// Token: 0x02000004 RID: 4
	public class m_nxwrz_stst_month : IHttpHandler
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002998 File Offset: 0x00000B98
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated)
			{
				this._adminHomePage.CheckIsHistory(false);
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GetExamineStat"))
					{
						return;
					}
					this.GetExamineStat(context);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000029F4 File Offset: 0x00000BF4
		private void GetExamineStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["GradeID"], out empty3);
			Guid.TryParse(context.Request.QueryString["DutyMonth"], out empty);
			Guid.TryParse(context.Request.QueryString["Bracket"], out empty2);
			Guid.TryParse(context.Request.QueryString["FileId"], out empty4);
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00003AB0 File Offset: 0x00001CB0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000007 RID: 7
		private AdminCommonJC _adminHomePage = new AdminCommonJC();

		// Token: 0x04000008 RID: 8
		private YunEdu.Model.JC_GradeInfos model_Grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000009 RID: 9
		private YunEdu.BLL.JC_GradeInfos bll_Grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400000A RID: 10
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400000B RID: 11
		private NXWRZ.Model.nxwrz_months model_months = new NXWRZ.Model.nxwrz_months();

		// Token: 0x0400000C RID: 12
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x0400000D RID: 13
		private NXWRZ.Model.nxwrz_dutys model_dutys = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x0400000E RID: 14
		private NXWRZ.BLL.nxwrz_dutys bll_dutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x0400000F RID: 15
		private NXWRZ.BLL.nxwrz_items bll_items = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x04000010 RID: 16
		private NXWRZ.BLL.nxwrz_bracket_item bll_bracketItem = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x04000011 RID: 17
		private NXWRZ.BLL.nxwrz_reports bll_reports = new NXWRZ.BLL.nxwrz_reports();

		// Token: 0x04000012 RID: 18
		private NXWRZ.BLL.nxwrz_records bll_records = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x04000013 RID: 19
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();
	}
}
