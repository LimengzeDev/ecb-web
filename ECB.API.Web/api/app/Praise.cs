using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000038 RID: 56
	public class Praise : IHttpHandler
	{
		// Token: 0x0600027C RID: 636 RVA: 0x00033358 File Offset: 0x00031558
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "getGradeInfo":
					this.getGradeInfo(context);
					break;
				case "getClassInfo":
					this.getClassInfo(context);
					break;
				case "getStudentList":
					this.getStudentList(context);
					break;
				case "getTopClassList":
					this.getTopClassList(context);
					break;
				case "addPraise":
					this.addPraise(context);
					break;
				case "GetHistoryDescList":
					this.GetHistoryDescList(context);
					break;
				case "GetPraiseByStudent":
					this.GetPraiseByStudent(context);
					break;
				case "PraiseStatistics":
					this.PraiseStatistics(context);
					break;
				case "Getdetail":
					this.Getdetail(context);
					break;
				}
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000334B4 File Offset: 0x000316B4
		private void Getdetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				DataTable data = this.bll_Praise.GetPraiseByID(id).Tables[0];
				actionResult.data = data;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00033528 File Offset: 0x00031728
		private void getGradeInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string teacherNo = context.Request.QueryString["UserName"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataTable dataTable = this.bll_FunctionSubject.getGradeInfo(teacherNo, schoolColumnId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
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

		// Token: 0x0600027F RID: 639 RVA: 0x00033614 File Offset: 0x00031814
		private void getClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string teacherNo = context.Request.QueryString["UserName"];
			string gradeid = context.Request.QueryString["GradeId"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataTable dataTable = this.bll_FunctionSubject.getClassInfo(teacherNo, schoolColumnId, gradeid).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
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

		// Token: 0x06000280 RID: 640 RVA: 0x00033718 File Offset: 0x00031918
		private void getStudentList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string classId = context.Request.QueryString["ClassId"];
			string gradeId = context.Request.QueryString["GradeId"];
			string stuName = context.Request.QueryString["StuName"];
			string columnId = context.Request.QueryString["columnId"];
			DataSet studentList = this.bll_Praise.GetStudentList(stuName, gradeId, classId, columnId);
			if (studentList != null && studentList.Tables.Count > 0 && studentList.Tables[0].Rows.Count > 0)
			{
				List<Praise.CollapseEntity> list = new List<Praise.CollapseEntity>();
				foreach (object obj in studentList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Praise.CollapseEntity item = new Praise.CollapseEntity
					{
						id = dataRow["ID"].ToString(),
						name = dataRow["StudentName"].ToString(),
						classid = dataRow["ClassID"].ToString(),
						gradeid = dataRow["GradeID"].ToString(),
						photo = dataRow["Photo"].ToString()
					};
					list.Add(item);
				}
				actionResult.code = true;
				actionResult.data = list;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获信息";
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

		// Token: 0x06000281 RID: 641 RVA: 0x00033944 File Offset: 0x00031B44
		private void getTopClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["ParentId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				if (text2 == "")
				{
					DataTable dataTable = new ECB.API.BLL.Ecb_PraiseType().GetList(0, string.Concat(new object[]
					{
						"ColumnId=",
						num,
						" and ParentId='",
						default(Guid).ToString(),
						"'"
					}), "OrderId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					DataTable dataTable = new ECB.API.BLL.Ecb_PraiseType().GetList(0, string.Concat(new object[]
					{
						"ColumnId=",
						num,
						" and ParentId='",
						text2,
						"'"
					}), "OrderId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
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

		// Token: 0x06000282 RID: 642 RVA: 0x00033B34 File Offset: 0x00031D34
		private void addPraise(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string g = context.Request.Form["TypeId"];
			string s = context.Request.Form["num"];
			string text2 = context.Request.Form["StudentStr"];
			string text3 = context.Request.Form["PraiseDesc"];
			string text4 = context.Request.Form["ClassStr"];
			string text5 = context.Request.Form["GradeStr"];
			string text6 = "";
			string[] array = new string[context.Request.Files.Count];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					ECB.API.Model.ecb_Praise ecb_Praise = new ECB.API.Model.ecb_Praise();
					ecb_Praise.ColumnId = model2.ColumnID;
					ecb_Praise.ColumnPath = model2.ColumnPath;
					ecb_Praise.TypeId = new Guid(g);
					ecb_Praise.PraiseLevel = int.Parse(s);
					if (text3 == "" || text3 == null)
					{
						ecb_Praise.PraiseDesc = this.bll_PraiseType.GetList(1, "ID='" + ecb_Praise.TypeId + "'", "ID").Tables[0].Rows[0]["Name"].ToString();
					}
					else
					{
						ecb_Praise.PraiseDesc = text3;
					}
					ecb_Praise.TermId = new Guid(new ECB.API.BLL.JC_TermInfos().GetList(1, " SchoolColumnId=" + model.ColumnID + " and IsCurrentTerm=1", "ID").Tables[0].Rows[0]["ID"].ToString());
					string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
					{
						CodeTable.FileType.images,
						model.ColumnID,
						model.UserId,
						DateTime.Now.ToString("yyyy"),
						DateTime.Now.ToString("MM")
					});
					string text7 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
					for (int i = 0; i < context.Request.Files.Count; i++)
					{
						HttpPostedFile httpPostedFile = context.Request.Files[i];
						if (httpPostedFile != null)
						{
							if (!Directory.Exists(text7))
							{
								Directory.CreateDirectory(text7);
							}
							array[i] = text6;
							httpPostedFile.SaveAs(text7 + httpPostedFile.FileName);
							text6 = text6 + (text7 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
						}
					}
					if (context.Request.Files.Count == 0)
					{
						ecb_Praise.ImgPath = null;
					}
					else
					{
						text6 = text6.Substring(0, text6.Length - 1);
						ecb_Praise.ImgPath = text6;
					}
					ecb_Praise.CreateUserId = new Guid(text);
					ecb_Praise.CreateTime = DateTime.Now;
					string[] array2 = text2.Split(new char[]
					{
						','
					});
					string[] array3 = text4.Split(new char[]
					{
						','
					});
					string[] array4 = text5.Split(new char[]
					{
						','
					});
					ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
					xy_app_msg.cateId = "07";
					xy_app_msg.catePath = "07";
					xy_app_msg.send_time = new DateTime?(DateTime.Now);
					xy_app_msg.send_userId = ecb_Praise.CreateUserId;
					xy_app_msg.msg_type = new int?(2);
					xy_app_msg.receive_type = new int?(3);
					xy_app_msg.msg_title = "学生表扬";
					ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
					xy_app_msg_receive.cateId = xy_app_msg.cateId;
					xy_app_msg_receive.catePath = xy_app_msg.catePath;
					xy_app_msg_receive.msg_title = xy_app_msg.msg_title;
					xy_app_msg_receive.send_time = xy_app_msg.send_time;
					for (int i = 0; i < array2.Length; i++)
					{
						ecb_Praise.ID = Guid.NewGuid();
						ecb_Praise.StudentId = new Guid(array2[i]);
						ecb_Praise.ClassId = new Guid(array3[i]);
						ecb_Praise.GradeId = new Guid(array4[i]);
						this.bll_Praise.Add(ecb_Praise);
						xy_app_msg.id = Guid.NewGuid();
						xy_app_msg.businessId = ecb_Praise.ID.ToString();
						string msg_content = string.Concat(new string[]
						{
							"{\"content\":\"您的小孩被",
							model.CName,
							"老师表扬啦。\",\"url\":\"/htmls/app-list/Praise-view.html?id=",
							ecb_Praise.ID.ToString(),
							"\",\"pcUrl\":\"\"}"
						});
						DataTable dataTable = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(ecb_Praise.StudentId).Tables[0];
						xy_app_msg.msg_content = msg_content;
						xy_app_msg.receive_num = new int?(dataTable.Rows.Count);
						new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								xy_app_msg_receive.msgId = xy_app_msg.id;
								xy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
								xy_app_msg_receive.msg_content = msg_content;
								new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
							}
						}
					}
					ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
					ecb_Active_School.ColumnId = new int?(ecb_Praise.ColumnId);
					ecb_Active_School.ColumnPath = ecb_Praise.ColumnPath;
					ecb_Active_School.ScoreType = new int?(4);
					ecb_Active_School.Score = new decimal?(1m);
					ecb_Active_School.ContinueDays = new int?(0);
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
					ecb_Active_School2.addActiveScore(ecb_Active_School);
					actionResult.code = true;
					actionResult.msg = "表扬成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000342F8 File Offset: 0x000324F8
		private void GetHistoryDescList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string typeId = context.Request.Form["ParentId"];
			string createUserId = context.Request.Form["userId"];
			int columnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataTable dataTable = this.bll_Praise.GetHistoryDescList(columnId, createUserId, typeId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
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

		// Token: 0x06000284 RID: 644 RVA: 0x000343FC File Offset: 0x000325FC
		private void GetPraiseByStudent(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string str = context.Request.QueryString["userId"];
			string text4 = context.Request.QueryString["id"];
			string text5 = context.Request.QueryString["teacherfamily"];
			string text6 = context.Request.QueryString["child"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				string showField = "a.*,b.Name,c.CName as TName,d.ClassName,e.StudentName";
				string text7 = "ecb_Praise a left join Ecb_PraiseType b on a.TypeId=b.ID ";
				text7 += "left join aspnet_Membership c on a.CreateUserId=c.UserID left join JC_ClassInfos d on a.ClassId=d.ID left join JC_StudentInfos e on a.StudentId=e.ID ";
				string strWhere;
				if (!string.IsNullOrEmpty(text4))
				{
					strWhere = "a.ID='" + text4 + "' and a.ColumnId=" + text;
				}
				else if (text5.Contains("true") && !string.IsNullOrEmpty(text6))
				{
					strWhere = "a.StudentId='" + text6 + "' and a.ColumnId=" + text;
				}
				else
				{
					strWhere = "a.CreateUserId='" + str + "' and a.ColumnId=" + text;
				}
				string orderField = "a.CreateTime desc";
				int count = GetRecordByPageOrder.GetCount(text7, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text7, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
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

		// Token: 0x06000285 RID: 645 RVA: 0x00034688 File Offset: 0x00032888
		private void PraiseStatistics(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string text = "1";
			string startDate = context.Request.QueryString["startDate"];
			string endDate = context.Request.QueryString["endDate"];
			string text2 = context.Request.QueryString["Grade"];
			string columnId = context.Request.QueryString["columnId"];
			DataTable dataTable;
			if (text2 == "0")
			{
				dataTable = this.bll_Praise.GetPraiseStatisticsList(startDate, endDate, columnId).Tables[0];
			}
			else
			{
				dataTable = this.bll_Praise.GetPraiseStatisticsList(startDate, endDate, columnId, text2).Tables[0];
			}
			if (dataTable.Rows.Count > 0)
			{
				text = "[";
				int num = dataTable.Rows.Count / 5;
				num += ((dataTable.Rows.Count % 5 > 0) ? 1 : 0);
				for (int i = 0; i < num; i++)
				{
					string text3 = "[";
					string text4 = "[";
					string text5 = "[";
					string text6 = "[";
					for (int j = i * 5; j < ((dataTable.Rows.Count > (i + 1) * 5) ? ((i + 1) * 5) : dataTable.Rows.Count); j++)
					{
						text3 = text3 + "\"" + dataTable.Rows[j]["Name"].ToString() + "\",";
						text4 = text4 + (int)dataTable.Rows[j]["stuNum"] + ",";
						text5 = text5 + (int)dataTable.Rows[j]["PraiseNum"] + ",";
						if (dataTable.Rows[j]["PraisePer"].ToString() != "0")
						{
							text6 = text6 + "\"" + ((double)((int)dataTable.Rows[j]["stuNum"]) * 1.0 / (double)((int)dataTable.Rows[j]["PraisePer"]) * 100.0).ToString("F2") + "\",";
						}
						else
						{
							object obj = text6;
							text6 = string.Concat(new object[]
							{
								obj,
								"\"",
								0,
								"\","
							});
						}
					}
					text3 = text3.Substring(0, text3.Length - 1) + "]";
					text4 = text4.Substring(0, text4.Length - 1) + "]";
					text5 = text5.Substring(0, text5.Length - 1) + "]";
					text6 = text6.Substring(0, text6.Length - 1) + "]";
					string text7 = text;
					text = string.Concat(new string[]
					{
						text7,
						"{\"GradeName\":",
						text3,
						",\"stuNum\":",
						text4,
						",\"PraiseNum\":",
						text5,
						",\"PraisePer\":",
						text6,
						"},"
					});
				}
				text = text.Substring(0, text.Length - 1) + "]";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, text);
			context.Response.Write(s);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00034AB0 File Offset: 0x00032CB0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000125 RID: 293
		private ECB.API.BLL.ecb_FunctionSubject bll_FunctionSubject = new ECB.API.BLL.ecb_FunctionSubject();

		// Token: 0x04000126 RID: 294
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000127 RID: 295
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000128 RID: 296
		private ECB.API.BLL.ecb_Praise bll_Praise = new ECB.API.BLL.ecb_Praise();

		// Token: 0x04000129 RID: 297
		private ECB.API.BLL.Ecb_PraiseType bll_PraiseType = new ECB.API.BLL.Ecb_PraiseType();

		// Token: 0x02000039 RID: 57
		private class CollapseEntity
		{
			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000288 RID: 648 RVA: 0x00034B04 File Offset: 0x00032D04
			// (set) Token: 0x06000289 RID: 649 RVA: 0x00034B1B File Offset: 0x00032D1B
			public string name { get; set; }

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600028A RID: 650 RVA: 0x00034B24 File Offset: 0x00032D24
			// (set) Token: 0x0600028B RID: 651 RVA: 0x00034B3B File Offset: 0x00032D3B
			public string id { get; set; }

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600028C RID: 652 RVA: 0x00034B44 File Offset: 0x00032D44
			// (set) Token: 0x0600028D RID: 653 RVA: 0x00034B5B File Offset: 0x00032D5B
			public string classid { get; set; }

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600028E RID: 654 RVA: 0x00034B64 File Offset: 0x00032D64
			// (set) Token: 0x0600028F RID: 655 RVA: 0x00034B7B File Offset: 0x00032D7B
			public string gradeid { get; set; }

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000290 RID: 656 RVA: 0x00034B84 File Offset: 0x00032D84
			// (set) Token: 0x06000291 RID: 657 RVA: 0x00034B9B File Offset: 0x00032D9B
			public string photo { get; set; }

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000292 RID: 658 RVA: 0x00034BA4 File Offset: 0x00032DA4
			// (set) Token: 0x06000293 RID: 659 RVA: 0x00034BBB File Offset: 0x00032DBB
			public string path { get; set; }

			// Token: 0x0400012A RID: 298
			public List<Praise.CollapseEntity> childs = new List<Praise.CollapseEntity>();
		}
	}
}
