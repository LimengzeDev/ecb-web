using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Script.Serialization;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200001E RID: 30
	public class ecb_manager : IHttpHandler
	{
		// Token: 0x0600015E RID: 350 RVA: 0x0001D784 File Offset: 0x0001B984
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getList":
				this.GetEcbList(context);
				break;
			case "getRoomList":
				this.GetRoomList(context);
				break;
			case "getModel":
				this.GetEcbModel(context);
				break;
			case "delete":
				this.DeleteEcb(context);
				break;
			case "bindNewAddress":
				this.BindNewAddress(context);
				break;
			case "getSerialNo":
				this.GetSeriaNo(context);
				break;
			case "getONOFF":
				this.GetONOFF(context);
				break;
			case "getTimeByClass":
				this.GetTimeByClass(context);
				break;
			case "GetRoomListWithPlaceId":
				this.GetRoomListWithPlaceId(context);
				break;
			case "GetloupaiListWithPlaceId":
				this.GetloupaiListWithPlaceId(context);
				break;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001D8F0 File Offset: 0x0001BAF0
		private void GetEcbList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			string a = context.Request.QueryString["IsHeadTeacher"];
			string a2 = context.Request.QueryString["IsSchoolAdmin"];
			string text2 = context.Request.QueryString["UserName"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
				DataSet dataSet = new DataSet();
				if (a == "true" && a2 != "true")
				{
					dataSet = ecb_classbrands.GetEcbList(string.Concat(new string[]
					{
						"a.ColumnId=",
						num.ToString(),
						" AND BrandsType<4  and ClassId in (SELECT ID FROM JC_ClassInfos WHERE TeacherNo ='",
						text2,
						"' AND SchoolYear in (SELECT JC_TermInfos.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1 and  SchoolColumnId=",
						text,
						" )) "
					}));
				}
				else if (a2 == "true")
				{
					dataSet = ecb_classbrands.GetEcbList(" BrandsType<4 AND a.ColumnId=" + num.ToString());
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataSet.Tables[0];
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

		// Token: 0x06000160 RID: 352 RVA: 0x0001DB00 File Offset: 0x0001BD00
		private void GetEcbModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.Model.ecb_classbrands model = ecb_classbrands.GetModel(empty);
				if (model != null)
				{
					ECB.API.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(model.ClassId);
					if (model2 != null)
					{
						model.Name = model2.ClassName;
					}
					else
					{
						ECB.API.Model.ecb_FunctionRoom model3 = ecb_FunctionRoom.GetModel(model.ClassId);
						if (model3 != null)
						{
							model.Name = model3.RoomName;
						}
					}
					actionResult.code = true;
					actionResult.data = model;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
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

		// Token: 0x06000161 RID: 353 RVA: 0x0001DC48 File Offset: 0x0001BE48
		private void BindNewAddress(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["Id"];
			string name = context.Request.Form["AddressName"];
			string g = context.Request.Form["AddressCode"];
			string s = context.Request.Form["TypeCode"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
				ECB.API.Model.ecb_classbrands model = ecb_classbrands.GetModel(new Guid(text));
				if (model != null)
				{
					model.ClassId = new Guid(g);
					model.Name = name;
					model.BrandsType = new int?(int.Parse(s));
					if (ecb_classbrands.Update(model))
					{
						actionResult.code = true;
						actionResult.msg = "更改成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "更改失败";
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

		// Token: 0x06000162 RID: 354 RVA: 0x0001DD80 File Offset: 0x0001BF80
		private void DeleteEcb(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (ecb_classbrands.Delete(empty))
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
				actionResult.msg = "未获取到请假信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001DE34 File Offset: 0x0001C034
		private void GetRoomList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
				DataSet list = ecb_FunctionRoom.GetList("ColumnId=" + num.ToString());
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<ecb_manager.CollapseEntity> list2 = new List<ecb_manager.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_manager.CollapseEntity item = new ecb_manager.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["RoomName"].ToString(),
							parentId = text.ToString()
						};
						list2.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list2;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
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

		// Token: 0x06000164 RID: 356 RVA: 0x0001E024 File Offset: 0x0001C224
		private void GetRoomListWithPlaceId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
				DataSet list = ecb_FunctionRoom.GetList("ColumnId=" + num.ToString());
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<ecb_manager.CollapseEntity> list2 = new List<ecb_manager.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_manager.CollapseEntity item = new ecb_manager.CollapseEntity
						{
							id = dataRow["PlaceId"].ToString(),
							name = dataRow["RoomName"].ToString(),
							parentId = text.ToString()
						};
						list2.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list2;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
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

		// Token: 0x06000165 RID: 357 RVA: 0x0001E214 File Offset: 0x0001C414
		private void GetloupaiListWithPlaceId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.BLL.ecb_loupai_info ecb_loupai_info = new ECB.API.BLL.ecb_loupai_info();
				DataSet list = ecb_loupai_info.GetList("ColumnId=" + num.ToString());
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<ecb_manager.CollapseEntity> list2 = new List<ecb_manager.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_manager.CollapseEntity item = new ecb_manager.CollapseEntity
						{
							id = dataRow["PlaceId"].ToString(),
							name = dataRow["Name"].ToString(),
							parentId = text.ToString()
						};
						list2.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list2;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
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

		// Token: 0x06000166 RID: 358 RVA: 0x0001E404 File Offset: 0x0001C604
		private void GetSeriaNo(HttpContext context)
		{
			ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
			ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
			ECB.API.BLL.JC_GradeInfos jc_GradeInfos = new ECB.API.BLL.JC_GradeInfos();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["type"];
			string text3 = context.Request.Form["codestr"];
			string text4 = context.Request.Form["isHeadTeacher"];
			string teacherNo = context.Request.Form["UserName"];
			string text5 = context.Request.Form["IsSchoolAdmin"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string text6 = "ColumnId=" + num;
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(text2))
				{
					if (!string.IsNullOrEmpty(text3))
					{
						string text7 = text2;
						if (text7 != null)
						{
							if (!(text7 == "1"))
							{
								if (!(text7 == "2"))
								{
									if (text7 == "3")
									{
										if (!string.IsNullOrEmpty(text3))
										{
											list.AddRange(text3.Split(new char[]
											{
												','
											}, StringSplitOptions.RemoveEmptyEntries));
										}
									}
								}
								else if (!string.IsNullOrEmpty(text3))
								{
									list.AddRange(text3.Split(new char[]
									{
										','
									}, StringSplitOptions.RemoveEmptyEntries));
								}
							}
							else
							{
								text3 = DataSecurity.FilteSQLStr(text3);
								text3 = "'" + text3.Replace(",", "','") + "'";
								DataSet dataSet;
								if (text4.ToLower().Equals("true") && text5.ToLower().Equals("false"))
								{
									dataSet = jc_ClassInfos.GetClassList(num, teacherNo, text3);
								}
								else
								{
									dataSet = jc_ClassInfos.GetList(string.Concat(new object[]
									{
										"SchoolId=",
										num,
										" and (ID in (",
										text3,
										") or GradeId in (",
										text3,
										"))"
									}));
								}
								if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
								{
									foreach (object obj in dataSet.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj;
										list.Add(dataRow["ID"].ToString());
									}
								}
							}
						}
					}
					else
					{
						string text7 = text2;
						if (text7 != null)
						{
							if (!(text7 == "1"))
							{
								if (!(text7 == "2"))
								{
									if (text7 == "3")
									{
										DataSet list2 = new ECB.API.BLL.ecb_loupai_info().GetList("ColumnId=" + num);
										if (list2 != null && list2.Tables[0].Rows.Count > 0)
										{
											foreach (object obj2 in list2.Tables[0].Rows)
											{
												DataRow dataRow2 = (DataRow)obj2;
												list.Add(dataRow2["PlaceId"].ToString());
											}
										}
									}
								}
								else
								{
									DataSet list3 = ecb_FunctionRoom.GetList("ColumnId=" + num);
									if (list3 != null && list3.Tables[0].Rows.Count > 0)
									{
										foreach (object obj3 in list3.Tables[0].Rows)
										{
											DataRow dataRow3 = (DataRow)obj3;
											list.Add(dataRow3["PlaceId"].ToString());
										}
									}
								}
							}
							else
							{
								DataSet dataSet;
								if (text4.ToLower().Equals("true") && text5.ToLower().Equals("false"))
								{
									dataSet = jc_ClassInfos.GetClassList(num, teacherNo);
								}
								else
								{
									dataSet = jc_ClassInfos.GetClassBySchoolId(num.ToString());
								}
								if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
								{
									foreach (object obj4 in dataSet.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj4;
										list.Add(dataRow["ID"].ToString());
									}
								}
							}
						}
					}
					if (list.Count > 0)
					{
						string str = "'" + string.Join("','", list) + "'";
						if (text2 == "1")
						{
							text6 += " and a.ClassId";
						}
						else
						{
							text6 += " and a.PlaceId";
						}
						text6 = text6 + " in (" + str + ")";
					}
				}
				DataTable dataTable = ecb_classbrands.GetSeriaNo(text6).Tables[0];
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

		// Token: 0x06000167 RID: 359 RVA: 0x0001EBA4 File Offset: 0x0001CDA4
		private void GetONOFF(HttpContext context)
		{
			ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
			ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
			ECB.API.BLL.JC_GradeInfos jc_GradeInfos = new ECB.API.BLL.JC_GradeInfos();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["type"];
			string text3 = context.Request.Form["codestr"];
			string text4 = context.Request.Form["isHeadTeacher"];
			string strchar = context.Request.Form["UserName"];
			string input = context.Request.Form["TimeConfig"];
			string text5 = context.Request.Form["IsSchoolAdmin"];
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			List<ecb_manager.TimeClass> list = javaScriptSerializer.Deserialize<List<ecb_manager.TimeClass>>(input);
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					if (!string.IsNullOrEmpty(text3))
					{
						text3 = DataSecurity.FilteSQLStr(text3);
						text3 = "'" + text3.Replace(",", "','") + "'";
					}
					DataTable dataTable = new DataTable();
					string fileName = string.Empty;
					string tabName = string.Empty;
					string text6 = string.Empty;
					if (text2 == "0")
					{
						fileName = "a.*,ISNULL(b.GradeId,'" + Guid.Empty + "') GradeId";
						tabName = "dbo.ecb_classbrands a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID";
						text6 = " a.ColumnId='" + num + "'";
						if (text4.ToString().ToLower() == "true" && text5.ToString().ToLower() == "false")
						{
							text6 = text6 + " and b.TeacherNo='" + DataSecurity.FilteSQLStr(strchar) + "'";
						}
						dataTable = this.bllReboot.GetList(fileName, tabName, text6).Tables[0];
					}
					else if (text2 == "1")
					{
						fileName = "a.*,ISNULL(b.GradeId,'" + Guid.Empty + "') GradeId";
						tabName = "dbo.ecb_classbrands a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID";
						text6 = " a.ColumnId='" + num + "' AND b.Id IS NOT NULL";
						if (!string.IsNullOrEmpty(text3))
						{
							string text7 = text6;
							text6 = string.Concat(new string[]
							{
								text7,
								" AND (ClassId in (",
								text3,
								") or b.GradeId in (",
								text3,
								"))"
							});
						}
						else if (text4.ToString().ToLower() == "true" && text5.ToString().ToLower() == "false")
						{
							text6 = text6 + " and b.TeacherNo='" + DataSecurity.FilteSQLStr(strchar) + "'";
						}
						dataTable = this.bllReboot.GetList(fileName, tabName, text6).Tables[0];
					}
					else if (text2 == "2")
					{
						fileName = "a.*,'" + Guid.Empty + "' GradeId";
						tabName = "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_FunctionRoom b ON a.ClassId=b.ID";
						text6 = " a.ColumnId='" + num + "' AND b.Id IS NOT NULL";
						if (!string.IsNullOrEmpty(text3))
						{
							text6 = text6 + " AND ClassId IN (" + text3 + ")";
						}
						dataTable = this.bllReboot.GetList(fileName, tabName, text6).Tables[0];
					}
					else if (text2 == "3")
					{
						fileName = "a.*,'" + Guid.Empty + "' GradeId";
						tabName = "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_loupai_info b ON a.ClassId=b.ID";
						text6 = " a.ColumnId='" + num + "' AND b.Id IS NOT NULL";
						if (!string.IsNullOrEmpty(text3))
						{
							text6 = text6 + " AND ClassId IN (" + text3 + ")";
						}
						dataTable = this.bllReboot.GetList(fileName, tabName, text6).Tables[0];
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bllReboot.DeleteByClassId(dataRow["ClassId"].ToString());
						for (int i = 0; i < list.Count; i++)
						{
							ECB.API.Model.ecb_reboot_config ecb_reboot_config = new ECB.API.Model.ecb_reboot_config();
							ecb_reboot_config.ColumnId = new int?(num);
							ecb_reboot_config.ColumnPath = dataRow["ColumnPath"].ToString();
							ecb_reboot_config.GradeId = new Guid(dataRow["GradeId"].ToString());
							ecb_reboot_config.ClassId = new Guid(dataRow["ClassId"].ToString());
							ecb_reboot_config.IsEnable = 1;
							ecb_reboot_config.SeriaNo = dataRow["SeriaNo"].ToString();
							ecb_reboot_config.WeekId = i + 1;
							ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + list[i].startTime)));
							ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + list[i].endTime)));
							this.bllReboot.Add(ecb_reboot_config);
						}
					}
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001F210 File Offset: 0x0001D410
		private void GetTimeByClass(HttpContext context)
		{
			ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
			ECB.API.BLL.ecb_FunctionRoom ecb_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();
			ECB.API.BLL.JC_GradeInfos jc_GradeInfos = new ECB.API.BLL.JC_GradeInfos();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string text2 = context.Request.Form["type"];
			string text3 = context.Request.Form["codestr"];
			string text4 = context.Request.Form["isHeadTeacher"];
			string text5 = context.Request.Form["IsSchoolAdmin"];
			string teacherNo = context.Request.Form["UserName"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string text6 = "ColumnId=" + num;
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(text2))
				{
					if (!string.IsNullOrEmpty(text3))
					{
						string text7 = text2;
						if (text7 != null)
						{
							if (!(text7 == "1"))
							{
								if (!(text7 == "2"))
								{
									if (text7 == "3")
									{
										if (!string.IsNullOrEmpty(text3))
										{
											list.AddRange(text3.Split(new char[]
											{
												','
											}, StringSplitOptions.RemoveEmptyEntries));
										}
									}
								}
								else if (!string.IsNullOrEmpty(text3))
								{
									list.AddRange(text3.Split(new char[]
									{
										','
									}, StringSplitOptions.RemoveEmptyEntries));
								}
							}
							else
							{
								text3 = DataSecurity.FilteSQLStr(text3);
								text3 = "'" + text3.Replace(",", "','") + "'";
								DataSet dataSet;
								if (text4.ToLower().Equals("true") && text5.ToLower().Equals("false"))
								{
									dataSet = jc_ClassInfos.GetClassList(num, teacherNo, text3);
								}
								else
								{
									dataSet = jc_ClassInfos.GetList(string.Concat(new object[]
									{
										"SchoolId=",
										num,
										" and (ID in (",
										text3,
										") or GradeId in (",
										text3,
										"))"
									}));
								}
								if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
								{
									foreach (object obj in dataSet.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj;
										list.Add(dataRow["ID"].ToString());
									}
								}
							}
						}
					}
					else
					{
						string text7 = text2;
						if (text7 != null)
						{
							if (!(text7 == "1"))
							{
								if (!(text7 == "2"))
								{
									if (text7 == "3")
									{
										DataSet list2 = new ECB.API.BLL.ecb_loupai_info().GetList("ColumnId=" + num);
										if (list2 != null && list2.Tables[0].Rows.Count > 0)
										{
											foreach (object obj2 in list2.Tables[0].Rows)
											{
												DataRow dataRow2 = (DataRow)obj2;
												list.Add(dataRow2["ID"].ToString());
											}
										}
									}
								}
								else
								{
									DataSet list3 = ecb_FunctionRoom.GetList("ColumnId=" + num);
									if (list3 != null && list3.Tables[0].Rows.Count > 0)
									{
										foreach (object obj3 in list3.Tables[0].Rows)
										{
											DataRow dataRow3 = (DataRow)obj3;
											list.Add(dataRow3["ID"].ToString());
										}
									}
								}
							}
							else
							{
								DataSet dataSet;
								if (text4.ToLower().Equals("true"))
								{
									dataSet = jc_ClassInfos.GetClassList(num, teacherNo);
								}
								else
								{
									dataSet = jc_ClassInfos.GetClassBySchoolId(num.ToString());
								}
								if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
								{
									foreach (object obj4 in dataSet.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj4;
										list.Add(dataRow["ID"].ToString());
									}
								}
							}
						}
					}
					if (list.Count > 0)
					{
						DataTable dataTable = this.bllReboot.GetList(0, "ClassId='" + list[0] + "'", "WeekId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							actionResult.code = true;
							actionResult.data = dataTable;
						}
						else
						{
							actionResult.code = false;
						}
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0001F8CC File Offset: 0x0001DACC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000091 RID: 145
		private ECB.API.Model.ecb_classbrands modelClassBrande = new ECB.API.Model.ecb_classbrands();

		// Token: 0x04000092 RID: 146
		private ECB.API.BLL.ecb_reboot_config bllReboot = new ECB.API.BLL.ecb_reboot_config();

		// Token: 0x0200001F RID: 31
		private class CollapseEntity
		{
			// Token: 0x1700004F RID: 79
			// (get) Token: 0x0600016B RID: 363 RVA: 0x0001F900 File Offset: 0x0001DB00
			// (set) Token: 0x0600016C RID: 364 RVA: 0x0001F917 File Offset: 0x0001DB17
			public string name { get; set; }

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x0600016D RID: 365 RVA: 0x0001F920 File Offset: 0x0001DB20
			// (set) Token: 0x0600016E RID: 366 RVA: 0x0001F937 File Offset: 0x0001DB37
			public string id { get; set; }

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x0600016F RID: 367 RVA: 0x0001F940 File Offset: 0x0001DB40
			// (set) Token: 0x06000170 RID: 368 RVA: 0x0001F957 File Offset: 0x0001DB57
			public string parentId { get; set; }

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000171 RID: 369 RVA: 0x0001F960 File Offset: 0x0001DB60
			// (set) Token: 0x06000172 RID: 370 RVA: 0x0001F977 File Offset: 0x0001DB77
			public string path { get; set; }

			// Token: 0x04000093 RID: 147
			public List<ecb_manager.CollapseEntity> childs = new List<ecb_manager.CollapseEntity>();
		}

		// Token: 0x02000020 RID: 32
		private class TimeClass
		{
			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000174 RID: 372 RVA: 0x0001F994 File Offset: 0x0001DB94
			// (set) Token: 0x06000175 RID: 373 RVA: 0x0001F9AB File Offset: 0x0001DBAB
			public int value { get; set; }

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000176 RID: 374 RVA: 0x0001F9B4 File Offset: 0x0001DBB4
			// (set) Token: 0x06000177 RID: 375 RVA: 0x0001F9CB File Offset: 0x0001DBCB
			public string text { get; set; }

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000178 RID: 376 RVA: 0x0001F9D4 File Offset: 0x0001DBD4
			// (set) Token: 0x06000179 RID: 377 RVA: 0x0001F9EB File Offset: 0x0001DBEB
			public string startTime { get; set; }

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600017A RID: 378 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
			// (set) Token: 0x0600017B RID: 379 RVA: 0x0001FA0B File Offset: 0x0001DC0B
			public string endTime { get; set; }
		}
	}
}
