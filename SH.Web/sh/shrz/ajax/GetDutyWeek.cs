using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NXWRZ.BLL;
using NXWRZ.Model;
using SH.BLL;
using SH.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace SH.Web.sh.shrz.ajax
{
	// Token: 0x02000002 RID: 2
	public class GetDutyWeek : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] != null)
			{
				string text = context.Request["type"];
				string text2 = text;
				switch (text2)
				{
				case "GetBuilding":
					this.GetBuilding(context);
					break;
				case "DownloadTemplate":
					this.DownloadTemplate(context);
					break;
				case "GetScore":
					this.GetScore(context);
					break;
				case "SaveScore":
					this.SaveScore(context);
					break;
				case "MonthCount":
					this.MonthCount(context);
					break;
				case "ClassTeacherExamine":
					this.ClassTeacherExamine(context);
					break;
				case "GetDayReport":
					this.GetDayReport(context);
					break;
				case "GetWeekReport":
					this.GetWeekReport(context);
					break;
				case "GetGrade":
					this.GetGrade(context);
					break;
				case "GetMinDutyDay":
					context.Response.Write(this.MinDutyDay().ToString("yyyy-MM-dd"));
					break;
				case "GetRoomUsers":
					context.Response.Write(this.GetRoomUsers(context));
					break;
				case "SaveAbsentPeople":
					context.Response.Write(this.SaveAbsentPeople(context));
					break;
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002250 File Offset: 0x00000450
		private string SaveAbsentPeople(HttpContext context)
		{
			string text = "";
			DateTime dateTime = default(DateTime);
			DateTime.TryParse(context.Request["date"], out dateTime);
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["roomId"], out empty);
			if (dateTime >= this.MinDutyDay() && empty != Guid.Empty)
			{
				string reason = context.Request["reason"];
				Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
				string value = context.Request["users"];
				if (!string.IsNullOrEmpty(value))
				{
					dictionary = JsonConvert.DeserializeObject<Dictionary<Guid, bool>>(value);
				}
				foreach (Guid guid in dictionary.Keys)
				{
					DataTable dataTable = this.bllStu_out.GetList(string.Concat(new object[]
					{
						"RoomId='",
						empty,
						"'AND UserId='",
						guid,
						"'AND OutDate='",
						dateTime,
						"'"
					})).Tables[0];
					if (dictionary[guid])
					{
						if (dataTable.Rows.Count > 0)
						{
							SH.Model.shrz_stu_out shrz_stu_out = this.bllStu_out.DataRowToModel(dataTable.Rows[0]);
							if (shrz_stu_out.Reason != text)
							{
								YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(shrz_stu_out.UserId);
								if (model != null)
								{
									shrz_stu_out.ClassId = model.ClassID;
								}
								shrz_stu_out.Reason = reason;
								this.bllStu_out.Update(shrz_stu_out);
							}
						}
						else
						{
							SH.Model.shrz_stu_out shrz_stu_out = new SH.Model.shrz_stu_out();
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(guid);
							if (model != null)
							{
								shrz_stu_out.ClassId = model.ClassID;
							}
							shrz_stu_out.UserId = guid;
							shrz_stu_out.RoomId = empty;
							shrz_stu_out.OutDate = new DateTime?(dateTime);
							shrz_stu_out.Reason = reason;
							shrz_stu_out.CreateTime = new DateTime?(DateTime.Now);
							shrz_stu_out.CreateUserId = new Guid(this.ac.UserId);
							this.bllStu_out.Add(shrz_stu_out);
						}
					}
					else if (dataTable.Rows.Count > 0)
					{
						this.bllStu_out.Delete(new Guid(dataTable.Rows[0]["ID"].ToString()));
					}
				}
				text = this.bllStu_out.GetRecordCount(string.Concat(new object[]
				{
					"RoomId='",
					empty,
					"'AND OutDate='",
					dateTime,
					"'"
				})).ToString();
			}
			return text;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000025BC File Offset: 0x000007BC
		private string GetRoomUsers(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["roomId"], out empty);
			DateTime dateTime = default(DateTime);
			DateTime.TryParse(context.Request["date"], out dateTime);
			DataTable value = GetRecordByPageOrder.GetModel("sh_users INNER JOIN aspnet_Membership ON aspnet_Membership.UserId=sh_users.UserId LEFT JOIN shrz_stu_out ON shrz_stu_out.RoomId = sh_users.RoomId AND\tshrz_stu_out.UserId = sh_users.UserId AND OutDate='" + dateTime + "'", "CName name,sh_users.UserId id,(CASE WHEN shrz_stu_out.ID IS NOT NULL THEN 1 ELSE 0 END)selected,Reason", string.Concat(new object[]
			{
				"sh_users.ColumnId=",
				this.ac.modelAreaUser.ColumnID,
				" AND sh_users.RoomId='",
				empty,
				"'"
			}), null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002694 File Offset: 0x00000894
		private void GetBuilding(HttpContext context)
		{
			string strWhere = "ColumnId=" + this.ac.modelAreaUser.ColumnID + " Order By OrderId";
			if (this.ac.RoleLevel.Contains(6.ToString()) && !this.ac.RoleLevel.Contains(4.ToString()))
			{
				strWhere = string.Format("ColumnId={1} AND Id in(Select BuildingId from sh_room where Chatacter='{2}'AND sh_room.Id IN(SELECT RoomId FROM shrz_duty_users\r\n                    INNER JOIN JC_GradeInfos ON JC_GradeInfos.SchoolColumnId=shrz_duty_users.ColumnId AND JC_GradeInfos.GradeCode=shrz_duty_users.GradeCode\r\n                    INNER JOIN JC_StudentInfos ON JC_StudentInfos.GradeID=JC_GradeInfos.ID \r\n                    INNER JOIN sh_users ON sh_users.UserId=JC_StudentInfos.ID WHERE shrz_duty_users.UserId='{0}'AND shrz_duty_users.ColumnId={1}))Order By OrderId", this.ac.UserId, this.ac.modelAreaUser.ColumnID, 1);
			}
			DataTable dataTable = new SH.BLL.sh_building().GetList(strWhere).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.AppendFormat("<span bid='{0}' class='building'>{1}</span>", dataRow["Id"], dataRow["Name"]);
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027E8 File Offset: 0x000009E8
		private void DownloadTemplate(HttpContext context)
		{
			SH.Model.sh_building sh_building = new SH.Model.sh_building();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["buildingId"], out empty);
			if ((sh_building = this.bllBuilding.GetModel(empty)) != null)
			{
				string str = string.Format("Chatacter='{1}'AND BuildingId='{0}'AND sh_room.Id IN(SELECT sh_users.RoomId FROM sh_users WHERE sh_users.ColumnId=sh_room.ColumnId)", sh_building.Id, 1);
				if (this.ac.RoleLevel.Contains(6.ToString()) && !this.ac.RoleLevel.Contains(4.ToString()))
				{
					str = string.Format("Chatacter='{3}'AND BuildingId='{2}'AND sh_room.Id IN(SELECT RoomId FROM shrz_duty_users\r\n                    INNER JOIN JC_GradeInfos ON JC_GradeInfos.SchoolColumnId=shrz_duty_users.ColumnId AND JC_GradeInfos.GradeCode=shrz_duty_users.GradeCode\r\n                    INNER JOIN JC_StudentInfos ON JC_StudentInfos.GradeID=JC_GradeInfos.ID \r\n                    INNER JOIN sh_users ON sh_users.UserId=JC_StudentInfos.ID WHERE shrz_duty_users.UserId='{0}'AND shrz_duty_users.ColumnId={1})", new object[]
					{
						this.ac.UserId,
						this.ac.modelAreaUser.ColumnID,
						sh_building.Id,
						1
					});
				}
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
				IRow row = sheet.CreateRow(0);
				row.CreateCell(0).SetCellValue("室号");
				DataTable dataTable = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
				{
					"Category='",
					1,
					"'AND GradeCode=''AND ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					" ORDER BY OrderId"
				})).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					row.CreateCell(row.Cells.Count).SetCellValue(dataRow["Description"].ToString());
				}
				DataTable dataTable2 = this.bllRoom.GetList(str + " ORDER BY OrderId,Name").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					IRow row2 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
					row2.CreateCell(0).SetCellValue(dataRow["Name"].ToString());
				}
				string text = CodeTable.GetDirectoryTemp(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.files) + sh_building.Name + "宿舍打分模板.xls";
				string text2 = context.Server.MapPath("/");
				foreach (string text3 in text.Split(new char[]
				{
					'/'
				}))
				{
					if (!text3.Equals("") && !text3.Contains(".") && !text3.Contains(":"))
					{
						text2 = text2 + "\\" + text3;
						if (!Directory.Exists(text2.Replace("\\\\", "\\")))
						{
							Directory.CreateDirectory(text2);
						}
					}
				}
				using (new MemoryStream())
				{
					using (FileStream fileStream = new FileStream((context.Server.MapPath("/") + text.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
					{
						hssfworkbook.Write(fileStream);
					}
				}
				context.Response.Write(text);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002C48 File Offset: 0x00000E48
		private void GetScore(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["buildingId"], out empty);
			DateTime dateTime = default(DateTime);
			DateTime.TryParse(context.Request["date"], out dateTime);
			bool flag = dateTime >= this.MinDutyDay();
			DataTable dataTable = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
			{
				"Category='",
				1,
				"'AND GradeCode=''AND ColumnId=",
				this.ac.modelAreaUser.ColumnID,
				" ORDER BY OrderId"
			})).Tables[0];
			string str = string.Concat(new object[]
			{
				"Chatacter='",
				1,
				"'AND BuildingId='",
				empty,
				"'AND sh_room.Id IN(SELECT sh_users.RoomId FROM sh_users WHERE sh_users.ColumnId=sh_room.ColumnId)"
			});
			if (this.ac.RoleLevel.Contains(6.ToString()) && !this.ac.RoleLevel.Contains(4.ToString()))
			{
				str = string.Format("Chatacter='{3}'AND BuildingId='{2}'AND sh_room.Id IN(SELECT RoomId FROM shrz_duty_users\r\n                    INNER JOIN JC_GradeInfos ON JC_GradeInfos.SchoolColumnId=shrz_duty_users.ColumnId AND JC_GradeInfos.GradeCode=shrz_duty_users.GradeCode\r\n                    INNER JOIN JC_StudentInfos ON JC_StudentInfos.GradeID=JC_GradeInfos.ID \r\n                    INNER JOIN sh_users ON sh_users.UserId=JC_StudentInfos.ID WHERE shrz_duty_users.UserId='{0}'AND shrz_duty_users.ColumnId={1})", new object[]
				{
					this.ac.UserId,
					this.ac.modelAreaUser.ColumnID,
					empty,
					1
				});
			}
			DataTable dataTable2 = this.bllRoom.GetList(str + " ORDER BY ORDERID,Name").Tables[0];
			if (dataTable2.Rows.Count != 0)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"<table><thead><tr><th colspan=\"",
					dataTable.Rows.Count + 2,
					"\" id='tableDate'>",
					dateTime.ToString("yyyy.MM.dd"),
					"</th></tr><tr><th>室号</th>"
				}));
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<th>" + dataRow["Description"] + "</th>");
				}
				stringBuilder.Append("<th></th>");
				stringBuilder.Append("</tr></thead>");
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_GradeInfos", "GradeCode", "ID IN(SELECT distinct GradeID FROM JC_StudentInfos WHERE ID IN(SELECT UserId FROM sh_users WHERE RoomId='" + dataRow2["Id"] + "'))", null).Tables[0];
					dataTable3.Rows.Add(new object[]
					{
						""
					});
					DataTable dataTable4 = GetRecordByPageOrder.GetModel("JC_StudentInfos", "GradeID,ClassID,COUNT(0)PeopleNum", "ID IN(SELECT UserId FROM sh_users WHERE RoomId='" + dataRow2["Id"] + "')GROUP BY GradeID,ClassID", null).Tables[0];
					stringBuilder.Append("<tr><td>" + dataRow2["Name"] + "</td>");
					foreach (object obj3 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						string text = null;
						decimal num = 0m;
						string text2 = "";
						foreach (object obj4 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj4;
							SH.Model.shrz_records model = this.bllRecords.GetModel(new Guid(dataRow2["Id"].ToString()), new Guid(dataRow["Id"].ToString()), dateTime, new Guid(dataRow3["ClassId"].ToString()));
							if (model != null)
							{
								if (dataRow["ItemType"].ToString() == 2.ToString() && !string.IsNullOrEmpty(model.ItemValue))
								{
									text2 = model.ItemValue;
									break;
								}
								num += model.ItemScore;
							}
						}
						if (dataRow["ItemType"].ToString() == 2.ToString())
						{
							text = text2;
						}
						else
						{
							text = decimal.Round(num).ToString();
						}
						if (flag)
						{
							if (text == null)
							{
								foreach (object obj5 in dataTable3.Rows)
								{
									DataRow dataRow4 = (DataRow)obj5;
									text = GetRecordByPageOrder.GetModelField("nxwrz_items", "DefaultValue", string.Concat(new object[]
									{
										"ColumnId=",
										dataRow2["ColumnId"],
										" AND Category='",
										1,
										"'AND ItemType='",
										dataRow["ItemType"],
										"'AND GradeCode='",
										dataRow4["GradeCode"],
										"'"
									}));
									if (!string.IsNullOrEmpty(text))
									{
										break;
									}
								}
								if (dataRow["ItemType"].ToString() != 2.ToString() && text.Contains(".00"))
								{
									text = text.Replace(".00", "");
								}
							}
							stringBuilder.AppendFormat("<td><span class='down'></span><input rid='{1}' iid='{2}' type='tel' value='{0}'/><span class='up'></span></td>", text, dataRow2["Id"], dataRow["Id"]);
						}
						else
						{
							stringBuilder.AppendFormat("<td>{0}</td>", text);
						}
					}
					int recordCount = this.bllStu_out.GetRecordCount(string.Concat(new object[]
					{
						"RoomId='",
						dataRow2["Id"],
						"'AND OutDate='",
						dateTime,
						"'"
					}));
					stringBuilder.Append(string.Concat(new object[]
					{
						"<td><a href=\"javascript:void(0);\"",
						flag ? ("onclick=\"absentPeople(this,'" + dataRow2["Id"] + "');\"") : "",
						">缺勤(",
						recordCount,
						")</a></td>"
					}));
					stringBuilder.Append("</tr>");
				}
				stringBuilder.Append("<table>");
				context.Response.Write(stringBuilder);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000034AC File Offset: 0x000016AC
		private void SaveScore(HttpContext context)
		{
			string text = "";
			DateTime dateTime = default(DateTime);
			DateTime.TryParse(context.Request["date"], out dateTime);
			dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second, DateTime.Now.Millisecond);
			List<GetDutyWeek.Values> list = new List<GetDutyWeek.Values>();
			string value = context.Request["Values"];
			if (!string.IsNullOrEmpty(value))
			{
				list = (new JavaScriptSerializer().Deserialize(context.Request["Values"], typeof(List<GetDutyWeek.Values>)) as List<GetDutyWeek.Values>);
				if (dateTime >= this.MinDutyDay())
				{
					for (int i = 0; i < list.Count; i++)
					{
						SH.Model.sh_room model = this.bllRoom.GetModel(list[i].roomid);
						if (model != null)
						{
							NXWRZ.Model.nxwrz_items model2 = new NXWRZ.BLL.nxwrz_items().GetModel(list[i].itemid);
							if (model2 != null)
							{
								this.bllRecords.Delete(model.Id, list[i].itemid, dateTime);
								DataTable dataTable = GetRecordByPageOrder.GetModel("JC_StudentInfos", "GradeID,ClassID,COUNT(0)PeopleNum", "ID IN(SELECT UserId FROM sh_users WHERE RoomId='" + list[i].roomid + "')GROUP BY GradeID,ClassID", null).Tables[0];
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									NXWRZ.Model.nxwrz_dutys model3 = new NXWRZ.BLL.nxwrz_dutys().GetModel(new Guid(dataRow["GradeId"].ToString()), dateTime);
									if (model3 == null)
									{
										text = "101";
									}
									else
									{
										string itemValue = "";
										decimal num = 0m;
										if (model2.ItemType == 2.ToString())
										{
											itemValue = list[i].values;
										}
										else if (decimal.TryParse(list[i].values, out num))
										{
											num = decimal.Parse((double.Parse(dataRow["PeopleNum"].ToString()) / (double)model.HaveLivedCount * decimal.ToDouble(num)).ToString());
										}
										SH.Model.shrz_records shrz_records = new SH.Model.shrz_records();
										shrz_records.Id = Guid.NewGuid();
										shrz_records.ColumnId = new int?(model.ColumnId);
										shrz_records.ColumnPath = model.ColumnPath;
										shrz_records.GradeId = model3.GradeId;
										shrz_records.ItemId = model2.Id;
										shrz_records.RoomId = model.Id;
										shrz_records.ItemValue = itemValue;
										shrz_records.ItemScore = num;
										shrz_records.Week = new int?((int)dateTime.DayOfWeek);
										shrz_records.DutyId = model3.Id;
										shrz_records.UserId = new Guid(this.ac.UserId);
										shrz_records.CreateTime = new DateTime?(dateTime);
										shrz_records.ClassId = new Guid(dataRow["ClassId"].ToString());
										shrz_records.StuNum = int.Parse(dataRow["PeopleNum"].ToString());
										this.bllRecords.Add(shrz_records);
									}
								}
							}
						}
					}
					if (string.IsNullOrEmpty(text))
					{
						text = "1";
					}
					context.Response.Write(text);
				}
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000038F4 File Offset: 0x00001AF4
		private void MonthCount(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["GradeID"], out empty);
			NXWRZ.Model.nxwrz_months model = new NXWRZ.BLL.nxwrz_months().GetModel(new Guid(context.Request["DutyMonth"]));
			if (model != null)
			{
				string text = string.Concat(new object[]
				{
					"shrz_records.GradeId='",
					empty,
					"'AND shrz_records.CreateTime>='",
					model.StartTime.Value,
					"'AND shrz_records.CreateTime<='",
					model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0),
					"'"
				});
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"<tr><th colspan='{2}'>",
					model.StartTime.Value.ToString("yyyy.MM.dd"),
					" - ",
					model.EndTime.Value.ToString("yyyy.MM.dd"),
					"</th></tr>"
				}));
				DataTable dataTable = this.bllBuilding.GetList(0, "Id IN(SELECT DISTINCT BuildingId FROM shrz_records INNER JOIN sh_room ON sh_room.Id=shrz_records.RoomId WHERE " + text + ")", "OrderId,Name", "Name,Character").Tables[0];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(1.ToString(), "");
				dictionary.Add(2.ToString(), "");
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (dictionary.ContainsKey(dataTable.Rows[i]["Character"].ToString()))
					{
						if (dataTable.Rows.Count - i > 1)
						{
							Dictionary<string, string> dictionary2;
							string key;
							(dictionary2 = dictionary)[key = dataTable.Rows[i]["Character"].ToString()] = dictionary2[key] + dataTable.Rows[i]["Name"] + "、";
						}
						else
						{
							Dictionary<string, string> dictionary2;
							string key;
							(dictionary2 = dictionary)[key = dataTable.Rows[i]["Character"].ToString()] = dictionary2[key] + dataTable.Rows[i]["Name"];
						}
					}
				}
				stringBuilder.Append(string.Concat(new string[]
				{
					"<tr><th><div style=\"width:60px;text-align:right;\">项目</div><div>室号</div><div style=\"text-align:left;\">班级</div></th><th colspan='{0}'>男 生（",
					dictionary.Values.ElementAt(0),
					"）</th><th>总分</th><th>平均</th><th colspan='{1}'>女 生（",
					dictionary.Values.ElementAt(1),
					"）</th><th>总分</th><th>平均</th></tr>"
				}));
				int num = int.Parse(GetRecordByPageOrder.GetModelField(string.Concat(new string[]
				{
					"(SELECT COUNT(0)num FROM(SELECT DISTINCT ClassId,RoomId FROM shrz_records INNER JOIN sh_room ON sh_room.Id=shrz_records.RoomId INNER JOIN sh_building ON sh_building.Id=sh_room.BuildingId INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=shrz_records.ClassId WHERE ",
					text,
					"AND sh_building.Character='",
					dictionary.Keys.ElementAt(0),
					"')a GROUP BY a.ClassId)b"
				}), "ISNULL(MAX(b.num),0)", ""));
				int num2 = int.Parse(GetRecordByPageOrder.GetModelField(string.Concat(new string[]
				{
					"(SELECT COUNT(0)num FROM(SELECT DISTINCT ClassId,RoomId FROM shrz_records INNER JOIN sh_room ON sh_room.Id=shrz_records.RoomId INNER JOIN sh_building ON sh_building.Id=sh_room.BuildingId INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=shrz_records.ClassId WHERE ",
					text,
					"AND sh_building.Character='",
					dictionary.Keys.ElementAt(1),
					"')a GROUP BY a.ClassId)b"
				}), "ISNULL(MAX(b.num),0)", ""));
				DataTable dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(0, "GradeId='" + empty + "'", "OrderId").Tables[0];
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr><td rowspan='2'>" + dataRow["ClassName"] + "</td>");
					int? num3 = null;
					decimal? num4 = null;
					StringBuilder stringBuilder2 = new StringBuilder("<tr>");
					DataTable dataTable3 = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_building ON sh_building.Id=sh_room.BuildingId", "sh_room.Id,sh_room.Name", string.Format("sh_building.Character='{0}'AND sh_room.Id IN(SELECT DISTINCT RoomId FROM shrz_records WHERE {1}AND ClassId='{2}')ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name", dictionary.Keys.ElementAt(0), text, dataRow["Id"]), null).Tables[0];
					foreach (object obj2 in dataTable3.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						int num5 = 0;
						decimal num6 = 0m;
						DataTable dataTable4 = this.bllRecords.CountRoomscoreByClassid(new Guid(dataRow["Id"].ToString()), new Guid(dataRow2["Id"].ToString()), model.StartTime.Value, model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0), 1.ToString(), 1.ToString());
						if (dataTable4.Rows.Count > 0)
						{
							num5 = int.Parse(dataTable4.Rows[0]["stuNum"].ToString());
							num3 = ((num3 == null) ? new int?(num5) : (num3 + num5));
							num6 = decimal.Parse(dataTable4.Rows[0]["score"].ToString());
							num4 = ((num4 == null) ? new decimal?(num6) : (num4 + num6));
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td><div>",
							dataRow2["Name"],
							"</div><div>(",
							num5,
							")</div></td>"
						}));
						stringBuilder2.Append("<td>" + num6.ToString().Replace(".00", "") + "</td>");
					}
					for (int i = dataTable3.Rows.Count; i < num; i++)
					{
						stringBuilder.Append("<td></td>");
						stringBuilder2.Append("<td></td>");
					}
					StringBuilder stringBuilder3 = stringBuilder;
					string[] array = new string[5];
					array[0] = "<th>人数</th><th rowspan='2'>";
					array[1] = num4.ToString().Replace(".00", "");
					array[2] = "</th><th rowspan='2'>";
					string[] array2 = array;
					int num7 = 3;
					decimal? num8 = num4;
					int? num9 = num3;
					decimal? num10 = (num8 != null & num9 != null) ? new decimal?(num8.GetValueOrDefault() / num9.GetValueOrDefault()) : null;
					string text2;
					if (num10 != null)
					{
						num8 = num4;
						num9 = num3;
						text2 = decimal.Round(((num8 != null & num9 != null) ? new decimal?(num8.GetValueOrDefault() / num9.GetValueOrDefault()) : null).Value, 2).ToString();
					}
					else
					{
						text2 = null;
					}
					array2[num7] = text2;
					array[4] = "</th>";
					stringBuilder3.Append(string.Concat(array));
					stringBuilder2.Append("<td>" + num3 + "</td>");
					num3 = null;
					num4 = null;
					DataTable dataTable5 = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_building ON sh_building.Id=sh_room.BuildingId", "sh_room.Id,sh_room.Name", string.Format("sh_building.Character='{0}'AND sh_room.Id IN(SELECT DISTINCT RoomId FROM shrz_records WHERE {1}AND ClassId='{2}')ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name", dictionary.Keys.ElementAt(1), text, dataRow["Id"]), null).Tables[0];
					foreach (object obj3 in dataTable5.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						int num5 = 0;
						decimal num6 = 0m;
						DataTable dataTable4 = this.bllRecords.CountRoomscoreByClassid(new Guid(dataRow["Id"].ToString()), new Guid(dataRow2["Id"].ToString()), model.StartTime.Value, model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0), 1.ToString(), 1.ToString());
						if (dataTable4.Rows.Count > 0)
						{
							num5 = int.Parse(dataTable4.Rows[0]["stuNum"].ToString());
							num3 = ((num3 == null) ? new int?(num5) : (num3 + num5));
							num6 = decimal.Parse(dataTable4.Rows[0]["score"].ToString());
							num4 = ((num4 == null) ? new decimal?(num6) : (num4 + num6));
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td><div>",
							dataRow2["Name"],
							"</div><div>(",
							num5,
							")</div></td>"
						}));
						stringBuilder2.Append("<td>" + num6.ToString().Replace(".00", "") + "</td>");
					}
					for (int i = dataTable5.Rows.Count; i < num2; i++)
					{
						stringBuilder.Append("<td></td>");
						stringBuilder2.Append("<td></td>");
					}
					StringBuilder stringBuilder4 = stringBuilder;
					array = new string[5];
					array[0] = "<th>人数</th><th rowspan='2'>";
					array[1] = num4.ToString().Replace(".00", "");
					array[2] = "</th><th rowspan='2'>";
					string[] array3 = array;
					int num11 = 3;
					num8 = num4;
					num9 = num3;
					num10 = ((num8 != null & num9 != null) ? new decimal?(num8.GetValueOrDefault() / num9.GetValueOrDefault()) : null);
					string text3;
					if (num10 != null)
					{
						num8 = num4;
						num9 = num3;
						text3 = decimal.Round(((num8 != null & num9 != null) ? new decimal?(num8.GetValueOrDefault() / num9.GetValueOrDefault()) : null).Value, 2).ToString();
					}
					else
					{
						text3 = null;
					}
					array3[num11] = text3;
					array[4] = "</th>";
					stringBuilder4.Append(string.Concat(array));
					stringBuilder2.Append("<td>" + num3 + "</td>");
					stringBuilder.AppendLine(stringBuilder2.ToString());
				}
				context.Response.Write(string.Format(stringBuilder.ToString(), num + 1, num2 + 1, num + num2 + 7));
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000462C File Offset: 0x0000282C
		private void ClassTeacherExamine(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["GradeID"], out empty);
			NXWRZ.Model.nxwrz_months model = new NXWRZ.BLL.nxwrz_months().GetModel(new Guid(context.Request["DutyMonth"]));
			if (model != null)
			{
				Guid empty2 = Guid.Empty;
				Guid.TryParse(context.Request["Bracket"], out empty2);
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList(0, "gradeid='" + empty + "'", "orderid").Tables[0];
				string arg = string.Concat(new object[]
				{
					"shrz_records.GradeId='",
					empty,
					"'AND shrz_records.CreateTime>='",
					model.StartTime.Value,
					"'AND shrz_records.CreateTime<='",
					model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0),
					"'AND Category='",
					1,
					"'AND nxwrz_items.ItemType='",
					1,
					"'"
				});
				DataTable dataTable2 = GetRecordByPageOrder.GetModel(string.Format("(SELECT ClassId,RoomId,Character,SUM(ItemScore)score,MAX(StuNum)stuNum FROM shrz_records INNER JOIN sh_room ON sh_room.Id = shrz_records.RoomId INNER JOIN sh_building ON sh_building.Id = sh_room.BuildingId INNER JOIN nxwrz_items ON nxwrz_items.Id=shrz_records.ItemId AND IsSta=1 AND nxwrz_items.GradeCode=''WHERE {0} GROUP BY ClassId,RoomId,Character)a GROUP BY a.ClassId,a.Character", arg), "a.ClassId,a.Character,(SUM(a.score)/SUM(a.stuNum))'avg'", "", null).Tables[0];
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add("classid", typeof(string));
				dataTable3.Columns.Add("avgman", typeof(decimal));
				dataTable3.Columns.Add("avgwoman", typeof(decimal));
				dataTable3.Columns.Add("totalavg", typeof(decimal));
				dataTable3.Columns.Add("score", typeof(string));
				dataTable3.PrimaryKey = new DataColumn[]
				{
					dataTable3.Columns["classid"]
				};
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable3.NewRow();
					dataRow2["classid"] = dataRow["id"];
					decimal num = 0m;
					dataTable2.DefaultView.RowFilter = string.Concat(new object[]
					{
						"ClassID='",
						dataRow["id"],
						"'AND Character='",
						1,
						"'"
					});
					if (dataTable2.DefaultView.Count > 0)
					{
						num = decimal.Parse(dataTable2.DefaultView.ToTable().Rows[0]["avg"].ToString());
						dataRow2["avgman"] = decimal.Round(num, 2);
					}
					decimal num2 = 0m;
					dataTable2.DefaultView.RowFilter = string.Concat(new object[]
					{
						"ClassID='",
						dataRow["id"],
						"'AND Character='",
						2,
						"'"
					});
					if (dataTable2.DefaultView.Count > 0)
					{
						num2 = decimal.Parse(dataTable2.DefaultView.ToTable().Rows[0]["avg"].ToString());
						dataRow2["avgwoman"] = decimal.Round(num2, 2);
					}
					if (!string.IsNullOrEmpty(dataRow2["avgman"].ToString()) && !string.IsNullOrEmpty(dataRow2["avgwoman"].ToString()))
					{
						dataRow2["totalavg"] = decimal.Round((num + num2) / 2m, 2);
					}
					dataTable3.Rows.Add(dataRow2);
				}
				DataTable dataTable4 = new NXWRZ.BLL.nxwrz_bracket_item().GetList(0, string.Concat(new object[]
				{
					"BracketId='",
					empty2,
					"'AND ItemId IN(SELECT DISTINCT TOP 1 ItemId FROM nxwrz_items INNER JOIN nxwrz_bracket_item ON ItemId=nxwrz_items.Id WHERE Category='",
					1,
					"'AND GradeCode=''AND ItemType='",
					1,
					"'AND IsSta=1)"
				}), "Score desc").Tables[0];
				if (dataTable4.Rows.Count > 0)
				{
					NXWRZ.Model.nxwrz_items model2 = new NXWRZ.BLL.nxwrz_items().GetModel(new Guid(dataTable4.Rows[0]["ItemId"].ToString()));
					if (model2 != null && model2.SortType == 0.ToString())
					{
						dataTable3.DefaultView.Sort = "totalavg asc";
					}
					else if (model2 != null && model2.SortType == 1.ToString())
					{
						dataTable3.DefaultView.Sort = "totalavg desc";
					}
					dataTable3 = dataTable3.DefaultView.ToTable();
					dataTable3.PrimaryKey = new DataColumn[]
					{
						dataTable3.Columns["classid"]
					};
					int i = 0;
					foreach (object obj2 in dataTable4.Rows)
					{
						DataRow dataRow3 = (DataRow)obj2;
						if (i == dataTable3.Rows.Count)
						{
							break;
						}
						int num3 = i + (int)Math.Ceiling((double)dataTable3.Rows.Count * double.Parse(dataRow3["Rate"].ToString()) / 100.0);
						if (num3 > dataTable3.Rows.Count)
						{
							num3 = dataTable3.Rows.Count;
						}
						while (i < num3)
						{
							if (!string.IsNullOrEmpty(dataTable3.Rows[i]["totalavg"].ToString()))
							{
								foreach (DataRow dataRow4 in dataTable3.Select("totalavg='" + dataTable3.Rows[i]["totalavg"] + "'"))
								{
									DataRow dataRow5 = dataTable3.Rows.Find(dataRow4["classid"]);
									dataRow5["score"] = dataRow3["Score"];
									i = dataTable3.Rows.IndexOf(dataRow5);
								}
							}
							i++;
						}
					}
				}
				Guid empty3 = Guid.Empty;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dataTable4 = GetRecordByPageOrder.GetModel("nxwrz_bracket_item INNER JOIN nxwrz_items ON BracketId='" + empty2 + "'AND ItemId=nxwrz_items.Id", "ItemId,Rate,Score", string.Concat(new object[]
				{
					"Description='校服未着装人数'AND GradeCode=(select gradeCode from jc_gradeinfos where id='",
					empty,
					"')AND IsSta=1 AND ItemType!='",
					2,
					"'AND Category=",
					0,
					" ORDER BY Score DESC"
				}), null).Tables[0];
				if (dataTable4.Rows.Count > 0)
				{
					empty3 = new Guid(dataTable4.Rows[0]["ItemId"].ToString());
					NXWRZ.Model.nxwrz_items model2 = new NXWRZ.BLL.nxwrz_items().GetModel(empty3);
					string text = " ORDER BY totalscore ";
					if (model2 != null && model2.SortType == 1.ToString())
					{
						text = " ORDER BY totalscore desc ";
					}
					dataTable2 = GetRecordByPageOrder.GetModel("nxwrz_records", "ClassId,SUM(ItemScore)totalscore", string.Concat(new object[]
					{
						"GradeId='",
						empty,
						"'AND CreateTime>='",
						model.StartTime.Value,
						"'AND CreateTime<='",
						model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0),
						"' AND ItemId='",
						empty3,
						"'GROUP BY ClassId ",
						text
					}), null).Tables[0];
					int i = 0;
					foreach (object obj3 in dataTable4.Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						if (i == dataTable2.Rows.Count)
						{
							break;
						}
						int num3 = i + (int)Math.Ceiling((double)dataTable2.Rows.Count * double.Parse(dataRow3["Rate"].ToString()) / 100.0);
						if (num3 > dataTable2.Rows.Count)
						{
							num3 = dataTable2.Rows.Count;
						}
						while (i < num3)
						{
							foreach (DataRow dataRow4 in dataTable2.Select("totalscore='" + dataTable2.Rows[i]["totalscore"] + "'"))
							{
								dictionary.Add(dataRow4["classid"].ToString(), dataRow3["score"].ToString());
								i = dataTable2.Rows.IndexOf(dataRow4);
							}
							i++;
						}
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable5 = GetRecordByPageOrder.GetModel(string.Concat(new object[]
				{
					"nxwrz_items INNER JOIN nxwrz_records ON ItemId=nxwrz_items.Id AND GradeId='",
					empty,
					"'AND CreateTime>='",
					model.StartTime.Value,
					"'AND CreateTime<='",
					model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0),
					"'AND ItemId!='",
					empty3,
					"'"
				}), "DISTINCT nxwrz_items.Id,nxwrz_items.Description,SortType,OrderId", string.Concat(new object[]
				{
					"ItemType!='",
					2,
					"'AND IsSta=1 AND Category='",
					0,
					"'ORDER BY OrderId"
				}), null).Tables[0];
				dataTable2 = GetRecordByPageOrder.GetModel(string.Concat(new object[]
				{
					"nxwrz_records INNER JOIN nxwrz_items ON Category='",
					0,
					"'AND ItemType!='",
					2,
					"'AND IsSta=1"
				}), "ClassId,ItemId,SUM(ItemScore)totalscore", string.Concat(new object[]
				{
					"GradeId='",
					empty,
					"'AND ItemId!='",
					empty3,
					"'AND CreateTime>='",
					model.StartTime.Value,
					"'AND CreateTime<='",
					model.EndTime.Value.AddDays(1.0).AddMilliseconds(-1.0),
					"'AND ItemId=nxwrz_items.Id GROUP BY ClassId,ItemId"
				}), null).Tables[0];
				dataTable2.Columns.Add("score", typeof(string));
				dataTable2.PrimaryKey = new DataColumn[]
				{
					dataTable2.Columns["ClassId"],
					dataTable2.Columns["ItemId"]
				};
				foreach (object obj4 in dataTable5.Rows)
				{
					DataRow dataRow6 = (DataRow)obj4;
					stringBuilder.Append("<th colspan='2'>" + dataRow6["Description"] + "</th>");
					stringBuilder2.Append("<th>总分</th><th>得分</th>");
					dataTable4 = new NXWRZ.BLL.nxwrz_bracket_item().GetList(string.Concat(new object[]
					{
						"BracketId='",
						empty2,
						"'AND ItemId='",
						dataRow6["Id"],
						"'ORDER BY Score Desc"
					})).Tables[0];
					dataTable2.DefaultView.RowFilter = "ItemId='" + dataRow6["Id"] + "'";
					if (dataRow6["SortType"].ToString() == 0.ToString())
					{
						dataTable2.DefaultView.Sort = "totalscore asc";
					}
					else if (dataRow6["SortType"].ToString() == 1.ToString())
					{
						dataTable2.DefaultView.Sort = "totalscore desc";
					}
					DataTable dataTable6 = dataTable2.DefaultView.ToTable();
					int i = 0;
					foreach (object obj5 in dataTable4.Rows)
					{
						DataRow dataRow7 = (DataRow)obj5;
						if (i == dataTable6.Rows.Count)
						{
							break;
						}
						int num3 = i + (int)Math.Ceiling((double)dataTable6.Rows.Count * double.Parse(dataRow7["Rate"].ToString()) / 100.0);
						if (num3 > dataTable6.Rows.Count)
						{
							num3 = dataTable6.Rows.Count;
						}
						while (i < num3)
						{
							foreach (DataRow dataRow4 in dataTable6.Select("totalscore=" + dataTable6.Rows[i]["totalscore"]))
							{
								DataRow dataRow5 = dataTable2.Rows.Find(new object[]
								{
									dataRow4["classid"],
									dataRow4["itemid"]
								});
								dataRow5["score"] = dataRow7["Score"];
								i = dataTable6.Rows.IndexOf(dataRow4);
							}
							i++;
						}
					}
				}
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.AppendLine(string.Concat(new string[]
				{
					"<tr><th colspan='{0}'>",
					model.StartTime.Value.ToString("yyyy.MM.dd"),
					" - ",
					model.EndTime.Value.ToString("yyyy.MM.dd"),
					"</th></tr>"
				}));
				stringBuilder3.AppendLine("<tr><th rowspan='3'>班级</th><th colspan='{1}'>学生常规表现考核</th><th colspan='3'>班主任工作考核（30分）</th><th colspan='2'>其它</th><th rowspan='2'>月末累计</th></tr>");
				stringBuilder3.AppendLine("<tr><th colspan='4'>宿舍管理</th>" + stringBuilder.ToString() + "<th>班会</th><th>班主任会</th><th>晨会</th><th>活动</th><th>校服</th></tr>");
				stringBuilder3.AppendLine("<tr><th>男寝</th><th>女寝</th><th>均分</th><th>得分</th>" + stringBuilder2 + "<th>10分</th><th>10分</th><th>10分</th><th>得分</th><th>得分</th><th>总分</th</tr>");
				foreach (object obj6 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj6;
					string text2 = "";
					stringBuilder3.Append("<tr>");
					stringBuilder3.Append("<td>" + dataRow["ClassName"] + "</td>");
					DataRow dataRow2 = dataTable3.Rows.Find(dataRow["id"]);
					if (dataRow2 != null)
					{
						stringBuilder3.Append("<td>" + dataRow2["avgman"] + "</td>");
						stringBuilder3.Append("<td>" + dataRow2["avgwoman"] + "</td>");
						stringBuilder3.Append("<td>" + dataRow2["totalavg"] + "</td>");
						stringBuilder3.Append("<td>" + dataRow2["score"] + "</td>");
						text2 = dataRow2["score"].ToString();
					}
					else
					{
						stringBuilder3.Append("<td></td><td></td><td></td><td></td>");
					}
					foreach (object obj7 in dataTable5.Rows)
					{
						DataRow dataRow6 = (DataRow)obj7;
						DataRow dataRow5 = dataTable2.Rows.Find(new object[]
						{
							dataRow["id"],
							dataRow6["id"]
						});
						if (dataRow5 != null)
						{
							stringBuilder3.Append(string.Concat(new object[]
							{
								"<td>",
								dataRow5["totalscore"].ToString().Replace(".00", ""),
								"</td><td>",
								dataRow5["score"],
								"</td>"
							}));
							if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(dataRow5["score"].ToString()))
							{
								text2 = (int.Parse(text2) + int.Parse(dataRow5["score"].ToString())).ToString();
							}
							else if (string.IsNullOrEmpty(text2))
							{
								text2 = dataRow5["score"].ToString();
							}
						}
						else
						{
							stringBuilder3.Append("<td></td><td></td>");
						}
					}
					stringBuilder3.Append("<td></td><td></td><td></td><td></td>");
					if (dictionary.ContainsKey(dataRow["id"].ToString()))
					{
						stringBuilder3.Append("<td>" + dictionary[dataRow["id"].ToString()] + "</td>");
						if (!string.IsNullOrEmpty(text2))
						{
							text2 = (int.Parse(text2) + int.Parse(dictionary[dataRow["id"].ToString()])).ToString();
						}
						else
						{
							text2 = dictionary[dataRow["id"].ToString()].ToString();
						}
					}
					else
					{
						stringBuilder3.Append("<td></td>");
					}
					stringBuilder3.Append("<td style='color:red;'>" + text2 + "</td>");
					stringBuilder3.AppendLine("</tr>");
				}
				context.Response.Write(string.Format(stringBuilder3.ToString(), 11 + dataTable5.Rows.Count * 2, 4 + dataTable5.Rows.Count * 2));
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00005C78 File Offset: 0x00003E78
		private void GetDayReport(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["gradeId"], out empty);
			DateTime dateTime = default(DateTime);
			DateTime.TryParse(context.Request["currentDay"], out dateTime);
			if (dateTime != DateTime.MinValue)
			{
				NXWRZ.Model.nxwrz_dutys model = new NXWRZ.BLL.nxwrz_dutys().GetModel(empty, dateTime);
				if (model != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_users ON sh_users.RoomId=sh_room.Id INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=sh_users.UserId INNER JOIN sh_building ON sh_room.BuildingId=sh_building.Id", "BuildingId,sh_users.RoomId,sh_room.Name,sh_building.Name buildingname", string.Concat(new object[]
					{
						"Chatacter='",
						1,
						"'and JC_StudentInfos.GradeID='",
						empty,
						"'GROUP BY sh_room.BuildingId,sh_users.RoomId,sh_building.OrderId,sh_room.OrderId,sh_room.Name,sh_building.Name ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name"
					}), null).Tables[0];
					DataTable dataTable2 = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
					{
						"Category='",
						1,
						"'AND GradeCode=''AND IsSta=1 AND ColumnId=",
						this.ac.modelAreaUser.ColumnID,
						" ORDER BY OrderId"
					})).Tables[0];
					DataTable dataTable3 = new SH.BLL.shrz_records().GetList(string.Concat(new object[]
					{
						"GradeId='",
						model.GradeId,
						"'AND DutyId='",
						model.Id,
						"'AND Week=",
						(int)dateTime.DayOfWeek
					})).Tables[0];
					stringBuilder.AppendLine(string.Concat(new object[]
					{
						"<tr><th rowspan='2'></th><th rowspan='2'>室号</th><th colspan='",
						dataTable2.Rows.Count,
						"'>",
						dateTime.Year,
						".",
						dateTime.Month,
						".",
						dateTime.Day,
						"</th><th rowspan='2' style='color:red;'>合计</th></tr>"
					}));
					stringBuilder.Append("<tr>");
					if (dataTable2.Rows.Count == 0)
					{
						stringBuilder.Append("<th></th>");
					}
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<th>" + dataRow["Description"] + "</th>");
					}
					stringBuilder.Append("</tr>");
					DataTable dataTable4 = dataTable.DefaultView.ToTable();
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						dataTable4.DefaultView.RowFilter = "BuildingId='" + dataRow2["BuildingId"] + "'";
						if (dataTable4.DefaultView.Count > 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<tr><th rowspan='",
								dataTable4.DefaultView.Count + 1,
								"'>",
								dataRow2["buildingname"],
								"</th></tr>"
							}));
							dataTable4.DefaultView.RowFilter = "BuildingId <>'" + dataRow2["BuildingId"] + "'";
							dataTable4 = dataTable4.DefaultView.ToTable();
						}
						int num = 0;
						stringBuilder.Append("<tr><td>" + dataRow2["Name"] + "</td>");
						if (dataTable2.Rows.Count == 0)
						{
							stringBuilder.Append("<td></td>");
						}
						foreach (object obj3 in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							dataTable3.DefaultView.RowFilter = string.Concat(new object[]
							{
								"RoomId='",
								dataRow2["RoomId"],
								"'AND ItemId='",
								dataRow["Id"],
								"'"
							});
							if (dataTable3.DefaultView.Count > 0)
							{
								if (dataRow["ItemType"].ToString() != 2.ToString())
								{
									decimal num2 = 0m;
									foreach (object obj4 in dataTable3.DefaultView.ToTable().Rows)
									{
										DataRow dataRow3 = (DataRow)obj4;
										num2 += decimal.Parse(dataRow3["ItemScore"].ToString());
									}
									num2 = decimal.Round(num2);
									if (dataRow["ItemType"].ToString() == 1.ToString())
									{
										num += decimal.ToInt32(num2);
									}
									stringBuilder.Append("<td>" + decimal.ToInt32(num2) + "</td>");
								}
								else
								{
									stringBuilder.Append("<td>" + dataTable3.DefaultView.ToTable().Rows[0]["ItemValue"] + "</td>");
								}
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
						stringBuilder.Append("<td style='color:red;'>" + num + "</td>");
						stringBuilder.AppendLine("</tr>");
					}
					context.Response.Write(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000063A8 File Offset: 0x000045A8
		private void GetWeekReport(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request["gradeId"], out empty);
			DateTime dtTime = default(DateTime);
			DateTime.TryParse(context.Request["currentDay"], out dtTime);
			NXWRZ.Model.nxwrz_dutys model = new NXWRZ.BLL.nxwrz_dutys().GetModel(empty, dtTime);
			if (model != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				DataTable dataTable = GetRecordByPageOrder.GetModel("sh_room INNER JOIN sh_users ON sh_users.RoomId=sh_room.Id INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=sh_users.UserId INNER JOIN sh_building ON sh_room.BuildingId=sh_building.Id", "BuildingId,sh_users.RoomId,sh_room.Name,sh_building.Name buildingname", string.Format("Chatacter='{0}'and JC_StudentInfos.GradeID='{1}'GROUP BY sh_room.BuildingId,sh_users.RoomId,sh_building.OrderId,sh_room.OrderId,sh_room.Name,sh_building.Name ORDER BY sh_building.OrderId,sh_building.Name,sh_room.OrderId,sh_room.Name", 1, model.GradeId), null).Tables[0];
				DataTable dataTable2 = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
				{
					"Category='",
					1,
					"'AND GradeCode=''AND IsSta=1 AND ColumnId=",
					this.ac.modelAreaUser.ColumnID,
					" ORDER BY OrderId"
				})).Tables[0];
				stringBuilder.AppendLine("<tr><th rowspan='2'></th><th rowspan='2'>室号</th>");
				StringBuilder stringBuilder2 = new StringBuilder();
				DateTime t = model.StartTime.Value;
				DateTime value = model.EndTime.Value;
				while (t <= value)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<th colspan='",
						dataTable2.Rows.Count,
						"'>",
						t.Year,
						".",
						t.Month,
						".",
						t.Day,
						"</th>"
					}));
					if (dataTable2.Rows.Count == 0)
					{
						stringBuilder2.Append("<th></th>");
					}
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder2.Append("<th>" + dataRow["Description"] + "</th>");
					}
					t = t.AddDays(1.0);
				}
				stringBuilder.Append("<th rowspan='2' style='color:red;'>总计</th></tr>");
				stringBuilder.Append("<tr>" + stringBuilder2.ToString() + "</tr>");
				stringBuilder.Append("</tr>");
				DataTable dataTable3 = dataTable.DefaultView.ToTable();
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("<tr>");
					dataTable3.DefaultView.RowFilter = "BuildingId='" + dataRow2["BuildingId"] + "'";
					if (dataTable3.DefaultView.Count > 0)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<th rowspan='",
							dataTable3.DefaultView.Count,
							"'>",
							dataRow2["buildingname"],
							"</th>"
						}));
						dataTable3.DefaultView.RowFilter = "BuildingId <>'" + dataRow2["BuildingId"] + "'";
						dataTable3 = dataTable3.DefaultView.ToTable();
					}
					int num = 0;
					stringBuilder.Append("<td>" + dataRow2["Name"] + "</td>");
					t = model.StartTime.Value;
					value = model.EndTime.Value;
					while (t <= value)
					{
						DataTable dataTable4 = new SH.BLL.shrz_records().GetList(string.Concat(new object[]
						{
							"RoomId='",
							dataRow2["RoomId"],
							"'AND GradeId='",
							model.GradeId,
							"'AND DutyId='",
							model.Id,
							"'AND Week=",
							(int)t.DayOfWeek
						})).Tables[0];
						if (dataTable2.Rows.Count == 0)
						{
							stringBuilder.Append("<td></td>");
						}
						else
						{
							foreach (object obj3 in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								dataTable4.DefaultView.RowFilter = "ItemId='" + dataRow["Id"] + "'";
								if (dataTable4.DefaultView.Count > 0)
								{
									if (dataRow["ItemType"].ToString() != 2.ToString())
									{
										decimal num2 = 0m;
										foreach (object obj4 in dataTable4.DefaultView.ToTable().Rows)
										{
											DataRow dataRow3 = (DataRow)obj4;
											num2 += decimal.Parse(dataRow3["ItemScore"].ToString());
										}
										num2 = decimal.Round(num2);
										if (dataRow["ItemType"].ToString() == 1.ToString())
										{
											num += decimal.ToInt32(num2);
										}
										stringBuilder.Append("<td>" + decimal.ToInt32(num2) + "</td>");
									}
									else
									{
										stringBuilder.Append("<td>" + dataTable4.DefaultView.ToTable().Rows[0]["ItemValue"] + "</td>");
									}
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
							}
						}
						t = t.AddDays(1.0);
					}
					stringBuilder.Append("<td style='color:red;'>" + num + "</td>");
					stringBuilder.AppendLine("</tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00006B60 File Offset: 0x00004D60
		private void GetGrade(HttpContext context)
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[{\"name\":\"请选择年级\",\"value\":\"\"}");
			if (jc_TermInfos != null)
			{
				DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					jc_TermInfos.SchoolColumnId,
					" AND SchoolYear='",
					jc_TermInfos.SchoolYear,
					"'order by orderid"
				})).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						",{\"name\":\"",
						dataRow["GradeName"],
						"\",\"value\":\"",
						dataRow["id"],
						"\"}"
					}));
				}
			}
			stringBuilder.Append("]");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00006CD8 File Offset: 0x00004ED8
		public DateTime MinDutyDay()
		{
			DateTime result = DateTime.Now.Date;
			if (this.ac.RoleLevel.Contains(4.ToString()))
			{
				result = result.AddDays((double)(1 - result.Day));
			}
			else if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				result = result.AddDays((double)(DayOfWeek.Monday - result.DayOfWeek));
			}
			return result;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00006D68 File Offset: 0x00004F68
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000002 RID: 2
		private SH.BLL.shrz_records bllRecords = new SH.BLL.shrz_records();

		// Token: 0x04000003 RID: 3
		private SH.BLL.sh_building bllBuilding = new SH.BLL.sh_building();

		// Token: 0x04000004 RID: 4
		private SH.BLL.sh_room bllRoom = new SH.BLL.sh_room();

		// Token: 0x04000005 RID: 5
		private SH.BLL.shrz_stu_out bllStu_out = new SH.BLL.shrz_stu_out();

		// Token: 0x02000003 RID: 3
		private class Values
		{
			// Token: 0x04000006 RID: 6
			public Guid roomid = Guid.Empty;

			// Token: 0x04000007 RID: 7
			public Guid itemid = Guid.Empty;

			// Token: 0x04000008 RID: 8
			public string values = "";
		}
	}
}
