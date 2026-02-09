using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200001A RID: 26
	public class ecb_jjtzmode : IHttpHandler
	{
		// Token: 0x0600013B RID: 315 RVA: 0x0001B660 File Offset: 0x00019860
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "jjtzModeInfo":
					this.jjtzModeInfo(context);
					break;
				case "add":
					this.AddjjtzMode(context);
					break;
				case "getModel":
					this.GetjjtzModeModel(context);
					break;
				case "delete":
					this.DeletejjtzMode(context);
					break;
				case "GetClassList":
					this.GetClassList(context);
					break;
				case "GetClassBrandList":
					this.GetClassBrandList(context);
					break;
				case "GetSeriaNo":
					this.GetSeriaNo(context);
					break;
				}
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0001B784 File Offset: 0x00019984
		private void jjtzModeInfo(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string text4 = context.Request.QueryString["IsHeadTeacher"];
			string text5 = context.Request.QueryString["teacherNo"];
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
				string text6 = "*,";
				text6 += " case a.SendType ";
				text6 += " when 1 then STUFF(( SELECT ',' + v.GradeName FROM JC_GradeInfos v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.ID) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') ";
				text6 += " when 2 then STUFF(( SELECT ',' + v.ClassName FROM JC_ClassInfos v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') ";
				text6 += " when 3 then STUFF(( SELECT ',' + v.RoomName FROM ecb_FunctionRoom v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') ";
				text6 += " when 4 then STUFF(( SELECT ',' + v.Name FROM ecb_loupai_info v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') ";
				text6 += " end as Name ";
				string text7 = "ecb_welcome_message a";
				string text8 = " ";
				if (!string.IsNullOrEmpty(text5))
				{
					object obj = text8;
					text8 = string.Concat(new object[]
					{
						obj,
						" ColumnId=",
						num2,
						" and Type = 1 and (1=2 "
					});
					DataTable dataTable = this.bll_subject.GetTeachClass(num2, text5, "").Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						if (dataRow["PlaceId"] != null)
						{
							text8 = text8 + " or CHARINDEX('" + dataRow["PlaceId"].ToString() + "',Ids)>0 ";
						}
					}
					text8 += " )";
				}
				else
				{
					text8 = "ColumnId=" + num2 + " and Type = 1";
				}
				string orderField = "EndTime desc";
				int count = GetRecordByPageOrder.GetCount(text7, text8, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable2 = GetRecordByPageOrder.GetList(text7, num, pageIndex, text6, text8, orderField, null).Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					actionResult.data = dataTable2;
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

		// Token: 0x0600013D RID: 317 RVA: 0x0001BB4C File Offset: 0x00019D4C
		private void AddjjtzMode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string messageContent = context.Request.Form["content"];
			string text2 = context.Request.Form["DateBtnStart"];
			string text3 = context.Request.Form["DateBtnEnd"];
			string text4 = context.Request.Form["DateType"];
			string s = context.Request.Form["num"];
			string text5 = context.Request.Form["sendTypeCode"];
			string text6 = context.Request.Form["sendAreaCode"];
			string text7 = context.Request.Form["ID"];
			string a = context.Request.Form["action"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					ECB.API.Model.ecb_welcome_message ecb_welcome_message = new ECB.API.Model.ecb_welcome_message();
					ecb_welcome_message.ColumnId = new int?(model2.ColumnID);
					ecb_welcome_message.ColumnPath = model2.ColumnPath;
					ecb_welcome_message.MessageContent = messageContent;
					ecb_welcome_message.IsEnable = new int?(1);
					string text8;
					if (text2 == "请选择" && text3 == "请选择")
					{
						ecb_welcome_message.StarTime = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
						text8 = text4;
						if (text8 != null)
						{
							if (!(text8 == "天"))
							{
								if (!(text8 == "时"))
								{
									if (text8 == "分")
									{
										ecb_welcome_message.EndTime = new DateTime?(ecb_welcome_message.StarTime.Value.AddMinutes((double)int.Parse(s)));
									}
								}
								else
								{
									ecb_welcome_message.EndTime = new DateTime?(ecb_welcome_message.StarTime.Value.AddHours((double)int.Parse(s)));
								}
							}
							else
							{
								ecb_welcome_message.EndTime = new DateTime?(ecb_welcome_message.StarTime.Value.AddDays((double)int.Parse(s)));
							}
						}
					}
					else
					{
						ecb_welcome_message.StarTime = new DateTime?(DateTime.Parse(text2));
						ecb_welcome_message.EndTime = new DateTime?(DateTime.Parse(text3));
					}
					ecb_welcome_message.Type = new int?(1);
					string text9 = string.Empty;
					string str = "'" + text6.Replace("|", "','") + "'";
					text8 = text5;
					if (text8 != null)
					{
						if (!(text8 == "0"))
						{
							if (!(text8 == "1"))
							{
								if (!(text8 == "2"))
								{
									if (!(text8 == "3"))
									{
										if (text8 == "4")
										{
											text9 = text9 + "a.PlaceId in (SELECT PlaceId FROM ecb_loupai_info WHERE ID in(" + str + "))";
											ecb_welcome_message.SendType = new int?(4);
										}
									}
									else
									{
										text9 = text9 + "a.PlaceId in (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in(" + str + "))";
										ecb_welcome_message.SendType = new int?(3);
									}
								}
								else
								{
									text9 = text9 + " a.ClassId in (" + str + ")";
									ecb_welcome_message.SendType = new int?(2);
								}
							}
							else
							{
								text9 = text9 + " c.ID in (" + str + ")";
								ecb_welcome_message.SendType = new int?(1);
							}
						}
						else
						{
							ecb_welcome_message.SendType = new int?(0);
						}
					}
					ecb_welcome_message.Ids = text6;
					if (!string.IsNullOrEmpty(text9))
					{
						DataTable dataTable = this.bll_classbrands.GetSeriaNo(text9).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							string text10 = string.Empty;
							for (int i = 0; i < dataTable.Rows.Count; i++)
							{
								text10 = text10 + dataTable.Rows[i]["PlaceId"].ToString() + "|";
							}
							ecb_welcome_message.Ids = text10.Substring(0, text10.Length - 1);
						}
					}
					if (!string.IsNullOrEmpty(text7))
					{
						if (a == "againShow")
						{
							ecb_welcome_message.Id = Guid.NewGuid();
							if (this.bll_welcome_message.Add(ecb_welcome_message))
							{
								actionResult.code = true;
								actionResult.msg = "发布成功";
							}
							else
							{
								actionResult.code = false;
								actionResult.msg = "发布失败";
							}
						}
						else
						{
							ecb_welcome_message.Id = new Guid(text7);
							if (this.bll_welcome_message.Update(ecb_welcome_message))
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
						ecb_welcome_message.Id = Guid.NewGuid();
						if (this.bll_welcome_message.Add(ecb_welcome_message))
						{
							actionResult.code = true;
							actionResult.msg = "发布成功";
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "发布失败";
						}
					}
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

		// Token: 0x0600013E RID: 318 RVA: 0x0001C178 File Offset: 0x0001A378
		private void GetjjtzModeModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.Model.ecb_welcome_message messageModel = this.bll_welcome_message.GetMessageModel(empty);
				if (messageModel != null)
				{
					actionResult.code = true;
					actionResult.data = messageModel;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到公告信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x0600013F RID: 319 RVA: 0x0001C250 File Offset: 0x0001A450
		private void DeletejjtzMode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (this.bll_welcome_message.Delete(empty))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到公告信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001C2FC File Offset: 0x0001A4FC
		private void GetClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			string a = context.Request.QueryString["isHeadTeacher"];
			string text2 = context.Request.QueryString["userName"];
			actionResult.code = false;
			actionResult.msg = "未获取到请假信息";
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				List<ecb_jjtzmode.CollapseEntity> list = new List<ecb_jjtzmode.CollapseEntity>();
				MembershipUser user = Membership.GetUser(text2);
				string text3 = "";
				if (user != null)
				{
					text3 = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(user.ProviderUserKey.ToString()));
				}
				DataSet dataSet;
				if (a == "true" && !text3.Contains(4.ToString()))
				{
					dataSet = this.bll_grades.GetList("ID in(select GradeId from JC_ClassInfos where TeacherNo='" + text2 + "')");
				}
				else
				{
					dataSet = this.bll_grades.GetGradeBySchoolId(num.ToString());
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataSet list2;
						if (a == "true" && !text3.Contains(4.ToString()))
						{
							list2 = this.bll_class.GetList(string.Concat(new string[]
							{
								"GradeId='",
								dataRow["ID"].ToString(),
								"' and TeacherNo='",
								text2,
								"' "
							}));
						}
						else
						{
							list2 = this.bll_class.GetList("GradeId='" + dataRow["ID"].ToString() + "'");
						}
						if (list2.Tables[0].Rows.Count > 0)
						{
							ecb_jjtzmode.CollapseEntity collapseEntity = new ecb_jjtzmode.CollapseEntity
							{
								id = dataRow["ID"].ToString(),
								name = dataRow["GradeName"].ToString(),
								parentId = text.ToString()
							};
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								foreach (object obj2 in list2.Tables[0].Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									ecb_jjtzmode.CollapseEntity item = new ecb_jjtzmode.CollapseEntity
									{
										id = dataRow2["ID"].ToString(),
										name = dataRow2["ClassName"].ToString(),
										parentId = collapseEntity.id
									};
									collapseEntity.childs.Add(item);
								}
							}
							list.Add(collapseEntity);
						}
					}
				}
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x06000141 RID: 321 RVA: 0x0001C794 File Offset: 0x0001A994
		private void GetClassBrandList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataSet classBrandInClass = this.bll_classbrands.GetClassBrandInClass("ClassName is not null and ColumnId=" + num.ToString());
				if (classBrandInClass != null && classBrandInClass.Tables.Count > 0 && classBrandInClass.Tables[0].Rows.Count > 0)
				{
					List<ecb_jjtzmode.CollapseEntity> list = new List<ecb_jjtzmode.CollapseEntity>();
					foreach (object obj in classBrandInClass.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataSet list2 = this.bll_classbrands.GetList("ClassId='" + dataRow["ClassId"].ToString() + "'");
						if (list2.Tables[0].Rows.Count > 0)
						{
							ecb_jjtzmode.CollapseEntity collapseEntity = new ecb_jjtzmode.CollapseEntity
							{
								id = dataRow["ClassId"].ToString(),
								name = dataRow["Name"].ToString(),
								parentId = text.ToString()
							};
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								foreach (object obj2 in list2.Tables[0].Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									ecb_jjtzmode.CollapseEntity item = new ecb_jjtzmode.CollapseEntity
									{
										id = dataRow2["ID"].ToString(),
										name = dataRow2["SeriaNo"].ToString(),
										parentId = collapseEntity.id
									};
									collapseEntity.childs.Add(item);
								}
							}
							list.Add(collapseEntity);
						}
					}
					actionResult.code = true;
					actionResult.data = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到请假信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x06000142 RID: 322 RVA: 0x0001CAF0 File Offset: 0x0001ACF0
		private void GetSeriaNo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["codestr"];
			string text3 = context.Request.Form["code"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string str = "'" + text2.Replace(",", "','") + "'";
				string text4 = "ColumnId=" + text;
				string text5 = text3;
				switch (text5)
				{
				case "2":
					text4 = text4 + " and c.ID in (" + str + ")";
					break;
				case "3":
					text4 = text4 + " and a.PlaceId in (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in(" + str + "))";
					break;
				case "4":
					text4 = text4 + " and a.PlaceId in (SELECT PlaceId FROM ecb_loupai_info WHERE ID in(" + str + "))";
					break;
				case "5":
					text4 = text4 + " and b.ID in (" + str + ")";
					break;
				case "6":
					text4 = text4 + " and a.ID in (" + str + ")";
					break;
				}
				if (text2 == "0")
				{
					text4 = "ColumnId=" + text;
				}
				DataTable dataTable = this.bll_classbrands.GetSeriaNo(text4).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.msg = "";
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						ActionResult actionResult2 = actionResult;
						actionResult2.msg = actionResult2.msg + dataTable.Rows[i]["SeriaNo"].ToString() + "|";
					}
					actionResult.msg = actionResult.msg.Substring(0, actionResult.msg.Length - 1);
					actionResult.code = true;
					actionResult.data = dataTable;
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000080 RID: 128
		private ECB.API.BLL.ecb_welcome_message bll_welcome_message = new ECB.API.BLL.ecb_welcome_message();

		// Token: 0x04000081 RID: 129
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000082 RID: 130
		private ECB.API.BLL.JC_ClassInfos bll_class = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000083 RID: 131
		private ECB.API.BLL.ecb_classbrands bll_classbrands = new ECB.API.BLL.ecb_classbrands();

		// Token: 0x04000084 RID: 132
		private ECB.API.BLL.JC_Subjects bll_subject = new ECB.API.BLL.JC_Subjects();

		// Token: 0x0200001B RID: 27
		private class CollapseEntity
		{
			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000145 RID: 325 RVA: 0x0001CE38 File Offset: 0x0001B038
			// (set) Token: 0x06000146 RID: 326 RVA: 0x0001CE4F File Offset: 0x0001B04F
			public string name { get; set; }

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000147 RID: 327 RVA: 0x0001CE58 File Offset: 0x0001B058
			// (set) Token: 0x06000148 RID: 328 RVA: 0x0001CE6F File Offset: 0x0001B06F
			public string id { get; set; }

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000149 RID: 329 RVA: 0x0001CE78 File Offset: 0x0001B078
			// (set) Token: 0x0600014A RID: 330 RVA: 0x0001CE8F File Offset: 0x0001B08F
			public string parentId { get; set; }

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600014B RID: 331 RVA: 0x0001CE98 File Offset: 0x0001B098
			// (set) Token: 0x0600014C RID: 332 RVA: 0x0001CEAF File Offset: 0x0001B0AF
			public string path { get; set; }

			// Token: 0x04000085 RID: 133
			public List<ecb_jjtzmode.CollapseEntity> childs = new List<ecb_jjtzmode.CollapseEntity>();
		}
	}
}
