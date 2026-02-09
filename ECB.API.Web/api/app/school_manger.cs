using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000044 RID: 68
	public class school_manger : IHttpHandler
	{
		// Token: 0x060002DD RID: 733 RVA: 0x0003880C File Offset: 0x00036A0C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getschoolinfo"))
				{
					if (!(text2 == "saveinfo"))
					{
						if (!(text2 == "getSchoolClaendar"))
						{
							if (text2 == "getRemack")
							{
								this.getRemack(context);
							}
						}
						else
						{
							this.getSchoolClaendar(context);
						}
					}
					else
					{
						this.saveinfo(context);
					}
				}
				else
				{
					this.getschoolinfo(context);
				}
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00038898 File Offset: 0x00036A98
		private void saveinfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string schoolMotto = context.Request.Form["schoolMotto"];
			string schoolDesc = context.Request.Form["schoolDesc"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_ecb_config = this.bll_ecb_config.GetModel(int.Parse(text));
				if (this.model_ecb_config != null)
				{
					this.model_ecb_config.SchoolMotto = schoolMotto;
					this.model_ecb_config.SchoolDesc = schoolDesc;
					if (this.bll_ecb_config.Update(this.model_ecb_config))
					{
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "保存失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000389B4 File Offset: 0x00036BB4
		private void getschoolinfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num = 0;
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			this.model_ecb_config = this.bll_ecb_config.GetModel(num);
			if (this.model_ecb_config != null)
			{
				actionResult.code = true;
				actionResult.data = this.model_ecb_config;
				actionResult.msg = new ECB.API.BLL.BM_Areas().GetModel(num).AreaName;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到学校信息";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00038A98 File Offset: 0x00036C98
		private void getSchoolClaendar(HttpContext context)
		{
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["type"];
			string text3 = context.Request.Form["date"];
			ActionResult actionResult = new ActionResult();
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				Guid id = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num).ID;
				ECB.API.Model.ecb_Record modelByTermId = this.bllRecord.GetModelByTermId(id);
				if (modelByTermId != null)
				{
					int num2 = 0;
					DateTime dateTime = modelByTermId.StaDate;
					StringBuilder stringBuilder = new StringBuilder();
					int num3 = 0;
					stringBuilder.Append("<table>");
					string[] array = new string[]
					{
						"一月",
						"二月",
						"三月",
						"四月",
						"五月",
						"六月",
						"七月",
						"八月",
						"九月",
						"十月",
						"十一月",
						"十二月"
					};
					DataTable dataTable = this.bllEvent.GetList("ColumnID=" + num).Tables[0];
					while (dateTime <= modelByTermId.EndDate)
					{
						num2++;
						StringBuilder stringBuilder2 = new StringBuilder();
						DateTime dateTime2 = dateTime;
						string str = "";
						if (num3 != dateTime2.Month)
						{
							stringBuilder2.Append(string.Concat(new object[]
							{
								"<tr><td colspan='8' class='titleDate'>",
								dateTime2.Year,
								"年",
								array[dateTime2.Month - 1],
								"</td></tr>"
							}));
						}
						stringBuilder2.Append("<tr>");
						stringBuilder2.Append(" <td class='week'> 第" + num2 + "周 </td>");
						int num4 = (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek);
						while (num4 <= 7 && dateTime <= modelByTermId.EndDate)
						{
							string text4 = "";
							if (dateTime.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
							{
								text4 = "active";
							}
							if (dateTime < Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
							{
								text4 = "nottap";
							}
							this.modelEvent = this.bllEvent.GetModel(modelByTermId.Id, dateTime);
							if (this.modelEvent != null)
							{
								if (this.modelEvent.Type == 1)
								{
									stringBuilder2.Append(string.Concat(new object[]
									{
										"<td class='tap ",
										text4,
										"' id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span>",
										dateTime.Day,
										"</span><br/>"
									}));
									stringBuilder2.Append("<span class='hoildy'>" + this.modelEvent.Remark + "</span>");
								}
								else
								{
									stringBuilder2.Append(string.Concat(new object[]
									{
										"<td class='tap ",
										text4,
										"' id=\"",
										dateTime.ToString("yyyy-MM-dd"),
										"\"><span>",
										dateTime.Day,
										"</span><br/>"
									}));
									stringBuilder2.Append("<span class='hoildy other'>•</span>");
								}
							}
							else
							{
								stringBuilder2.Append(string.Concat(new object[]
								{
									"<td class='tap ",
									text4,
									"' id=\"",
									dateTime.ToString("yyyy-MM-dd"),
									"\"><span>",
									dateTime.Day,
									"</span><br/>"
								}));
								stringBuilder2.Append("<span style='visibility: hidden'>•</span>");
							}
							stringBuilder2.Append("</td>");
							dateTime = dateTime.AddDays(1.0);
							num4++;
						}
						stringBuilder2.Append(str + "</tr>");
						num3 = dateTime2.Month;
						stringBuilder.Append(string.Format(stringBuilder2.ToString(), string.Concat(new object[]
						{
							dateTime.AddDays(-1.0).Month,
							"月",
							dateTime.AddDays(-1.0).Day,
							"日"
						})));
					}
					stringBuilder.Append("</table>");
					actionResult.msg = stringBuilder.ToString();
					actionResult.obj = modelByTermId;
				}
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00039020 File Offset: 0x00037220
		private void getRemack(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = "";
			string text2 = context.Request.Form["columnId"];
			string text3 = context.Request.Form["date"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out schoolColumnId))
			{
				Guid id = new ECB.API.BLL.JC_TermInfos().GetCurTerm(schoolColumnId).ID;
				ECB.API.Model.ecb_Record modelByTermId = this.bllRecord.GetModelByTermId(id);
				DateTime dateTime = Convert.ToDateTime(text3);
				ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
				int year = chineseLunisolarCalendar.GetYear(dateTime);
				int dayOfMonth = chineseLunisolarCalendar.GetDayOfMonth(dateTime);
				int month = chineseLunisolarCalendar.GetMonth(dateTime);
				int leapMonth = chineseLunisolarCalendar.GetLeapMonth(year);
				text = string.Format("农历{0}{1}月{2}{3}", new object[]
				{
					(month == leapMonth) ? "闰" : "",
					"无正二三四五六七八九十冬腊"[(leapMonth > 0 && leapMonth <= month) ? (month - 1) : month],
					"初十廿三"[((dayOfMonth == 10) ? (dayOfMonth - 1) : dayOfMonth) / 10],
					"十一二三四五六七八九"[dayOfMonth % 10]
				});
				string text4 = school_manger.ChineseTwentyFourDay(dateTime);
				if (modelByTermId != null)
				{
					DataTable dataTable = this.bllEvent.GetListRemark(string.Concat(new object[]
					{
						"RecordId='",
						modelByTermId.Id,
						"' AND ((StaDate<='",
						text3,
						"' AND EndDate>='",
						text3,
						"' AND Type!=2 ) OR (StaDate='",
						text3,
						"' AND Type=2))"
					})).Tables[0];
					DataRow dataRow = dataTable.NewRow();
					dataRow["Remark"] = text + text4;
					dataRow["Type"] = 1;
					bool flag = false;
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (dataRow2["Type"].ToString() == "1")
							{
								if (!string.IsNullOrEmpty(text4) && dataRow2["Remark"].ToString().Trim().IndexOf(text4.Trim()) == -1)
								{
									dataRow2["Remark"] = string.Concat(new object[]
									{
										text,
										text4,
										"  ",
										dataRow2["Remark"]
									});
								}
								else
								{
									dataRow2["Remark"] = text + "    " + dataRow2["Remark"];
								}
								flag = true;
							}
						}
						if (!flag)
						{
							dataTable.Rows.InsertAt(dataRow, 0);
						}
					}
					else
					{
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					actionResult.data = dataTable;
				}
				actionResult.msg = text;
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00039478 File Offset: 0x00037678
		public static string ChineseTwentyFourDay(DateTime date1)
		{
			string result = "";
			string[] array = new string[]
			{
				"小寒",
				"大寒",
				"立春",
				"雨水",
				"惊蛰",
				"春分",
				"清明",
				"谷雨",
				"立夏",
				"小满",
				"芒种",
				"夏至",
				"小暑",
				"大暑",
				"立秋",
				"处暑",
				"白露",
				"秋分",
				"寒露",
				"霜降",
				"立冬",
				"小雪",
				"大雪",
				"冬至"
			};
			int[] array2 = new int[]
			{
				0,
				21208,
				42467,
				63836,
				85337,
				107014,
				128867,
				150921,
				173149,
				195551,
				218072,
				240693,
				263343,
				285989,
				308563,
				331033,
				353350,
				375494,
				397447,
				419210,
				440795,
				462224,
				483532,
				504758
			};
			DateTime dateTime = new DateTime(1900, 1, 6, 2, 5, 0);
			int year = date1.Year;
			for (int i = 1; i <= 24; i++)
			{
				double value = 525948.76 * (double)(year - 1900) + (double)array2[i - 1];
				if (dateTime.AddMinutes(value).DayOfYear == date1.DayOfYear)
				{
					result = "    " + array[i - 1];
					break;
				}
			}
			return result;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00039628 File Offset: 0x00037828
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400014F RID: 335
		private ECB.API.BLL.ecb_config bll_ecb_config = new ECB.API.BLL.ecb_config();

		// Token: 0x04000150 RID: 336
		private ECB.API.Model.ecb_config model_ecb_config = new ECB.API.Model.ecb_config();

		// Token: 0x04000151 RID: 337
		private ECB.API.Model.ecb_Record modelRecord = new ECB.API.Model.ecb_Record();

		// Token: 0x04000152 RID: 338
		private ECB.API.BLL.ecb_Record bllRecord = new ECB.API.BLL.ecb_Record();

		// Token: 0x04000153 RID: 339
		private ECB.API.Model.ecb_Event modelEvent = new ECB.API.Model.ecb_Event();

		// Token: 0x04000154 RID: 340
		private ECB.API.BLL.ecb_Event bllEvent = new ECB.API.BLL.ecb_Event();
	}
}
