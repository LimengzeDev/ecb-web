using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200002B RID: 43
	public class function_room : IHttpHandler
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00025868 File Offset: 0x00023A68
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetfunRoomList":
				this.GetfunRoomList(context);
				break;
			case "DelRoom":
				this.DelRoom(context);
				break;
			case "Getdetail":
				this.Getdetail(context);
				break;
			case "SaveRoom":
				this.SaveRoom(context);
				break;
			case "SetfunRoom":
				this.SetfunRoom(context);
				break;
			case "getFunctionRoomTimetable":
				this.getFunctionRoomTimetable(context);
				break;
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0002597C File Offset: 0x00023B7C
		private void SetfunRoom(HttpContext context)
		{
			string g = context.Request.QueryString["RoomId"];
			string g2 = context.Request.QueryString["ClassId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			string s = context.Request.QueryString["StartTime"];
			string s2 = context.Request.QueryString["EndTime"];
			string g3 = context.Request.QueryString["UserId"];
			string s3 = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			this.model_funsubject.ClassId = new Guid(g2);
			this.model_funsubject.ColumnId = int.Parse(s3);
			this.model_funsubject.ColumnPath = columnPath;
			this.model_funsubject.CreateTime = DateTime.Now;
			this.model_funsubject.CreateUserId = new Guid(g3);
			this.model_funsubject.StaTime = DateTime.Parse(s);
			this.model_funsubject.EndTime = DateTime.Parse(s2);
			this.model_funsubject.RoomId = new Guid(g);
			this.model_funsubject.SubjectCode = subjectCode;
			if (this.bll_funsubject.Add(this.model_funsubject))
			{
				context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
			}
			else
			{
				context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00025B1C File Offset: 0x00023D1C
		private void SaveRoom(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.Form["UserId"];
			string roomName = context.Request.Form["Name"];
			string roomAddress = context.Request.Form["RoomAdress"];
			string text2 = context.Request.Form["Id"];
			string text3 = context.Request.Form["images"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
			ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(empty);
			if (model != null)
			{
				List<string> list = new List<string>();
				if (context.Request.Files.Count > 0)
				{
					string text4 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
					{
						CodeTable.FileType.images,
						model.ColumnID,
						model.UserId,
						DateTime.Now.ToString("yyyy"),
						DateTime.Now.ToString("MM")
					});
					string text5 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text4);
					for (int i = 0; i < context.Request.Files.Count; i++)
					{
						HttpPostedFile httpPostedFile = context.Request.Files[i];
						if (httpPostedFile != null)
						{
							if (!Directory.Exists(text5))
							{
								Directory.CreateDirectory(text5);
							}
							string str = Guid.NewGuid().ToString() + ".jpg";
							httpPostedFile.SaveAs(text5 + str);
							list.Add(text4 + str);
						}
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					this.model_funroom = this.bll_funroom.GetModel(new Guid(text2));
					if (this.model_funroom != null)
					{
						this.model_funroom.ImgUrl = (string.IsNullOrEmpty(text3) ? string.Join("|", list) : (text3 + "|" + string.Join("|", list)));
						this.model_funroom.RoomName = roomName;
						this.model_funroom.RoomAddress = roomAddress;
						if (this.bll_funroom.Update(this.model_funroom))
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
						actionResult.msg = "未能获取到功能室信息";
					}
				}
				else
				{
					this.model_funroom.ImgUrl = text3 + "|" + string.Join("|", list);
					this.model_funroom.RoomName = roomName;
					this.model_funroom.RoomAddress = roomAddress;
					this.model_funroom.ColumnId = model.ColumnID;
					this.model_funroom.ColumnPath = model.ColumnPath;
					if (this.bll_funroom.Add(this.model_funroom))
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
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "登录信息失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00025F08 File Offset: 0x00024108
		private void Getdetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable value = this.bll_funroom.GetList("ID ='" + text + "'").Tables[0];
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00025F74 File Offset: 0x00024174
		private void DelRoom(HttpContext context)
		{
			string g = context.Request.QueryString["Id"];
			this.model_funroom = this.bll_funroom.GetModel(new Guid(g));
			string str;
			if (this.model_funroom != null)
			{
				this.bll_funroom.Del(new Guid(g));
				str = "1";
			}
			else
			{
				str = "0";
			}
			context.Response.Write("{\"code\":\"" + str + "\"}");
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00026004 File Offset: 0x00024204
		private void GetfunRoomList(HttpContext context)
		{
			string str = context.Request.QueryString["ColumnId"];
			string text = "1";
			string text2 = "获取数据成功！";
			string orderField = "ID";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DateTime now = DateTime.Now;
			string text3 = now.AddDays((double)(-(double)now.DayOfWeek + 1)).ToString("yyyy-MM-dd 0:00");
			string text4 = now.AddDays((double)((DayOfWeek)7 - now.DayOfWeek)).ToString("yyyy-MM-dd 23:59:59");
			string text5 = now.AddDays((double)(-(double)now.Day + 1)).ToString("yyyy-MM-dd 0:00");
			string text6 = now.AddMonths(1).AddDays((double)(-(double)now.AddMonths(1).Day + 1)).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("( SELECT ID,RoomName,RoomAddress,ColumnId,(SELECT COUNT(*)  FROM (SELECT PlaceId, ClassId,SubjectCode,ClassNum FROM dbo.ecb_kq_class_teacher WHERE PlaceId=a.ID GROUP BY PlaceId, ClassId,SubjectCode,ClassNum,CONVERT(VARCHAR(10),SignTime,23)) t) useCount,");
			stringBuilder.Append("(SELECT COUNT(1) FROM ( SELECT Id,PlaceId FROM dbo.ecb_kq_class_student UNION SELECT Id,PlaceId FROM dbo.ecb_kq_class_teacher ) t WHERE  t.PlaceId=a.ID) peoUseCount,");
			stringBuilder.Append(string.Concat(new string[]
			{
				"(SELECT COUNT(*)  FROM (SELECT PlaceId, ClassId,SubjectCode,ClassNum FROM dbo.ecb_kq_class_teacher WHERE PlaceId=a.ID AND SignTime>='",
				text3,
				"' AND SignTime<='",
				text4,
				"' GROUP BY PlaceId, ClassId,SubjectCode,ClassNum,CONVERT(VARCHAR(10),SignTime,23)) t) useWeekCount,"
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				"(SELECT COUNT(*)  FROM (SELECT PlaceId, ClassId,SubjectCode,ClassNum FROM dbo.ecb_kq_class_teacher WHERE PlaceId=a.ID AND SignTime>='",
				text5,
				"' AND SignTime<='",
				text6,
				"' GROUP BY PlaceId, ClassId,SubjectCode,ClassNum,CONVERT(VARCHAR(10),SignTime,23)) t) useMonthCount"
			}));
			stringBuilder.Append(" FROM dbo.ecb_FunctionRoom a ) tb ");
			string strWhere = " ColumnId =" + str;
			DataTable value = GetRecordByPageOrder.GetList(stringBuilder.ToString(), pageSize, pageIndex, "*", strWhere, orderField, null).Tables[0];
			int recordCount = this.bll_funroom.GetRecordCount(strWhere);
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"datas\":{2},\"count\":{3}}}", new object[]
			{
				text,
				text2,
				JsonConvert.SerializeObject(value),
				recordCount
			});
			context.Response.Write(s);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0002625C File Offset: 0x0002445C
		private void getFunctionRoomTimetable(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			int num = 0;
			int num2 = 0;
			string text = context.Request.QueryString["userName"];
			string text2 = context.Request.QueryString["columnId"];
			string text3 = context.Request.QueryString["weekday"];
			string text4 = context.Request.QueryString["placeId"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out num2);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				Guid.TryParse(text4, out empty2);
			}
			if (num > 0)
			{
				string text5 = "";
				if (!string.IsNullOrEmpty(text))
				{
					object obj = text5;
					text5 = string.Concat(new object[]
					{
						obj,
						"  a.weekday<=",
						num2,
						" and d.TeacherNo='",
						text,
						"' and a.PlaceId='",
						empty2,
						"'"
					});
				}
				else
				{
					object obj = text5;
					text5 = string.Concat(new object[]
					{
						obj,
						"  a.weekday<=",
						num2,
						" and a.PlaceId='",
						empty2,
						"'"
					});
				}
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				DataSet functionRoomTimetable = ecb_TimeTable.GetFunctionRoomTimetable(num, text5);
				if (functionRoomTimetable != null && functionRoomTimetable.Tables.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = functionRoomTimetable.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到功能室课表信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000204 RID: 516 RVA: 0x000264C4 File Offset: 0x000246C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000EB RID: 235
		private ECB.API.Model.ecb_FunctionRoom model_funroom = new ECB.API.Model.ecb_FunctionRoom();

		// Token: 0x040000EC RID: 236
		private ECB.API.BLL.ecb_FunctionRoom bll_funroom = new ECB.API.BLL.ecb_FunctionRoom();

		// Token: 0x040000ED RID: 237
		private ECB.API.Model.ecb_FunctionSubject model_funsubject = new ECB.API.Model.ecb_FunctionSubject();

		// Token: 0x040000EE RID: 238
		private ECB.API.BLL.ecb_FunctionSubject bll_funsubject = new ECB.API.BLL.ecb_FunctionSubject();

		// Token: 0x040000EF RID: 239
		private string _type = "";
	}
}
