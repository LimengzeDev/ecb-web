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
	// Token: 0x02000047 RID: 71
	public class school_publicity : IHttpHandler
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0003BB8C File Offset: 0x00039D8C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetSchoolPublicityList":
				this.GetSchoolPublicityList(context);
				break;
			case "Delmsg":
				this.Delmsg(context);
				break;
			case "GetSchoolPublicityDetail":
				this.GetSchoolPublicityDetail(context);
				break;
			case "SaveMsg":
				this.SaveMsg(context);
				break;
			case "GetClassNo":
				this.GetClassNo(context);
				break;
			case "GetHeaderTeacherClass":
				this.GetHeaderTeacherClass(context);
				break;
			case "GetloupaiList":
				this.GetloupaiList(context);
				break;
			case "Stopshow":
				this.Stopshow(context);
				break;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0003BCD4 File Offset: 0x00039ED4
		private void Stopshow(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["Id"];
			string a = context.Request.QueryString["mode"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_welcomemsg = this.bll_welcomemsg.GetMessageModel(new Guid(text));
				if (this.model_welcomemsg != null)
				{
					if (a == "0")
					{
						this.model_welcomemsg.EndTime = new DateTime?(DateTime.Now);
					}
					else
					{
						this.model_welcomemsg.StarTime = new DateTime?(DateTime.Now);
					}
					if (this.bll_welcomemsg.Update(this.model_welcomemsg))
					{
						actionResult.code = true;
						ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
						string strWhere = string.Empty;
						if (this.model_welcomemsg.Ids == "0")
						{
							strWhere = "a.ColumnId=" + this.model_welcomemsg.ColumnId;
						}
						else
						{
							strWhere = " CHARINDEX('|'+CONVERT(NVARCHAR(255),a.PlaceId)+'|','|" + this.model_welcomemsg.Ids + "|')>0";
						}
						DataTable dataTable = ecb_classbrands.GetSeriaNo(strWhere).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							for (int i = 0; i < dataTable.Rows.Count; i++)
							{
								ActionResult actionResult2 = actionResult;
								actionResult2.msg = actionResult2.msg + dataTable.Rows[i]["SeriaNo"].ToString() + "|";
							}
							actionResult.msg = actionResult.msg.Substring(0, actionResult.msg.Length - 1);
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "操作失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "数据已丢失！";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0003BF10 File Offset: 0x0003A110
		private void GetloupaiList(HttpContext context)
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
					List<school_publicity.CollapseEntity> list2 = new List<school_publicity.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						school_publicity.CollapseEntity item = new school_publicity.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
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

		// Token: 0x06000303 RID: 771 RVA: 0x0003C100 File Offset: 0x0003A300
		private void GetHeaderTeacherClass(HttpContext context)
		{
			string str = context.Request.QueryString["UserName"];
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			string text = string.Empty;
			text = "[";
			DataTable dataTable = jc_ClassInfos.GetClassList(" b.TeacherNo = '" + str + "' AND b.SchoolYear in (SELECT JC_TermInfos.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1)").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text += "{";
					text = text + "\"id\":\"" + dataRow["ID"].ToString() + "\",";
					text = text + "\"text\":\"" + dataRow["ClassName"].ToString() + "\"";
					text += "},";
				}
				text = text.Substring(0, text.Length - 1);
				text += "]";
				context.Response.Write(text);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0003C258 File Offset: 0x0003A458
		private void GetClassNo(HttpContext context)
		{
			string text = context.Request.QueryString["Tp"];
			string text2 = context.Request.QueryString["Ids"];
			string text3 = context.Request.QueryString["ColumnId"];
			string text4 = "ColumnId = " + text3;
			string text5 = "";
			string text6 = "";
			if (text2 != "")
			{
				string[] array = text2.TrimEnd(new char[]
				{
					'|'
				}).Split(new char[]
				{
					'|'
				});
				foreach (string str in array)
				{
					text6 = text6 + "'" + str + "',";
				}
				text6 = text6.TrimEnd(new char[]
				{
					','
				});
			}
			string text7 = text;
			if (text7 != null)
			{
				if (!(text7 == "0"))
				{
					if (!(text7 == "1"))
					{
						if (!(text7 == "2"))
						{
							if (!(text7 == "3"))
							{
								if (text7 == "4")
								{
									text4 = text4 + " and PlaceId IN (SELECT PlaceId FROM ecb_loupai_info WHERE ID in (" + text2 + "))";
								}
							}
							else
							{
								text4 = text4 + " and PlaceId IN (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in (" + text2 + "))";
							}
						}
						else if (text2 != "0")
						{
							text4 = text4 + " and ClassId IN (" + text6 + ")";
						}
						else
						{
							text4 = text4 + " and ClassId IN (SELECT ID FROM JC_ClassInfos WHERE SchoolId =" + text3 + ")";
						}
					}
					else if (text2 != "0")
					{
						text4 = text4 + " and ClassId IN (SELECT j.ID FROM JC_ClassInfos j WHERE j.GradeId IN(" + text6 + "))";
					}
					else
					{
						text4 = text4 + " and ClassId IN (SELECT j.ID FROM JC_ClassInfos j WHERE j.GradeId IN(SELECT ID FROM JC_GradeInfos WHERE SchoolColumnId=" + text3 + "))";
					}
				}
				else
				{
					text4 += " and 1=1";
				}
			}
			DataTable dataTable = new ECB.API.BLL.ecb_classbrands().GetList(text4).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text5 = text5 + dataRow["SeriaNo"].ToString() + "|";
				}
				text5 = text5.TrimEnd(new char[]
				{
					'|'
				});
			}
			context.Response.Write("{\"SeriaNo\":\"" + text5 + "\"}");
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0003C560 File Offset: 0x0003A760
		private void SaveMsg(HttpContext context)
		{
			string text = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string value = context.Request.Form["startime"];
			string value2 = context.Request.Form["endtime"];
			string text2 = context.Request.QueryString["hengban"];
			string text3 = context.Request.QueryString["shuban"];
			string text4 = context.Request.Form["Type"];
			string text5 = context.Request.Form["Ids"];
			string text6 = context.Request.Form["UserId"];
			string text7 = context.Request.Form["Id"];
			string text8 = "";
			string text9 = "";
			this.model_welcomemsg.ColumnPath = columnPath;
			this.model_welcomemsg.ColumnId = new int?(int.Parse(text));
			this.model_welcomemsg.EndTime = new DateTime?(Convert.ToDateTime(value2));
			this.model_welcomemsg.StarTime = new DateTime?(Convert.ToDateTime(value));
			this.model_welcomemsg.Type = new int?(2);
			this.model_welcomemsg.IsEnable = new int?(1);
			this.model_welcomemsg.SendType = new int?(int.Parse(text4));
			string text10 = string.Empty;
			string str = "'" + text5.Replace("|", "','") + "'";
			string text11 = text4;
			if (text11 != null)
			{
				if (!(text11 == "0"))
				{
					if (!(text11 == "1"))
					{
						if (!(text11 == "2"))
						{
							if (!(text11 == "3"))
							{
								if (text11 == "4")
								{
									text10 = text10 + "a.PlaceId in (SELECT PlaceId FROM ecb_loupai_info WHERE ID in(" + str + "))";
								}
							}
							else
							{
								text10 = text10 + "a.PlaceId in (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in(" + str + "))";
							}
						}
						else
						{
							text10 = text10 + " a.ClassId in (" + str + ")";
						}
					}
					else
					{
						text10 = text10 + " c.ID in (" + str + ")";
					}
				}
			}
			this.model_welcomemsg.Ids = text5;
			if (!string.IsNullOrEmpty(text10))
			{
				DataTable dataTable = new ECB.API.BLL.ecb_classbrands().GetSeriaNo(text10).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					string text12 = string.Empty;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text12 = text12 + dataTable.Rows[i]["PlaceId"].ToString() + "|";
					}
					this.model_welcomemsg.Ids = text12.Substring(0, text12.Length - 1);
				}
			}
			if (context.Request.Files.Count > 0)
			{
				string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					CodeTable.FileType.images,
					text,
					text6,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text13 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
				for (int i = 0; i < context.Request.Files.Count; i++)
				{
					HttpPostedFile httpPostedFile = context.Request.Files[i];
					if (httpPostedFile != null)
					{
						if (!Directory.Exists(text13))
						{
							Directory.CreateDirectory(text13);
						}
						string str2 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
						string str3 = string.Concat(new string[]
						{
							DateTime.Now.Year.ToString(),
							DateTime.Now.Month.ToString(),
							DateTime.Now.Day.ToString(),
							DateTime.Now.Hour.ToString(),
							DateTime.Now.Minute.ToString(),
							DateTime.Now.Second.ToString(),
							DateTime.Now.Millisecond.ToString()
						});
						httpPostedFile.SaveAs(text13 + str3 + "." + str2);
						if (context.Request.Files.GetKey(i).Contains("hengban"))
						{
							text8 = text8 + (text13 + str3 + "." + str2).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
						}
						else
						{
							text9 = text9 + (text13 + str3 + "." + str2).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
						}
					}
				}
				if (text8.Length > 0)
				{
					text8 = text8.Substring(0, text8.Length - 1);
				}
				if (text9.Length > 0)
				{
					text9 = text9.Substring(0, text9.Length - 1);
				}
			}
			if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text3))
			{
				if (text8 != "" && text9 != "")
				{
					this.model_welcomemsg.MessageContent = string.Concat(new string[]
					{
						"{\"hengban\":[\"",
						text8,
						"|",
						text2,
						"\"],\"shuban\":[\"",
						text9,
						"|",
						text3,
						"\"]}"
					});
				}
				if (text8 != "" && text9 == "")
				{
					this.model_welcomemsg.MessageContent = string.Concat(new string[]
					{
						"{\"hengban\":[\"",
						text8,
						"|",
						text2,
						"\"],\"shuban\":[\"",
						text3,
						"\"]}"
					});
				}
				if (text8 == "" && text9 != "")
				{
					this.model_welcomemsg.MessageContent = string.Concat(new string[]
					{
						"{\"hengban\":[\"",
						text2,
						"\"],\"shuban\":[\"",
						text9,
						"|",
						text3,
						"\"]}"
					});
				}
				if (text8 == "" && text9 == "")
				{
					this.model_welcomemsg.MessageContent = string.Concat(new string[]
					{
						"{\"hengban\":[\"",
						text2,
						"\"],\"shuban\":[\"",
						text3,
						"\"]}"
					});
				}
			}
			else
			{
				this.model_welcomemsg.MessageContent = string.Concat(new string[]
				{
					"{\"hengban\":[\"",
					text8,
					"\"],\"shuban\":[\"",
					text9,
					"\"]}"
				});
			}
			if (!string.IsNullOrEmpty(text7) && text7 != "null")
			{
				this.model_welcomemsg.Id = new Guid(text7);
				if (this.bll_welcomemsg.Update(this.model_welcomemsg))
				{
					context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
				}
				else
				{
					context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
				}
			}
			else
			{
				this.model_welcomemsg.Id = Guid.NewGuid();
				if (this.bll_welcomemsg.Add(this.model_welcomemsg))
				{
					context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
				}
				else
				{
					context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
				}
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0003CE94 File Offset: 0x0003B094
		private void GetSchoolPublicityDetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_welcomemsg.GetList("Id ='" + text + "'").Tables[0];
				dataTable.Columns.Add("idnames");
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["Ids"].ToString() == "0")
						{
							if (dataRow["SendType"].ToString() == "0")
							{
								dataRow["idnames"] = "全体";
							}
							if (dataRow["SendType"].ToString() == "1")
							{
								dataRow["idnames"] = "全年级";
							}
							if (dataRow["SendType"].ToString() == "2")
							{
								dataRow["idnames"] = "全班级";
							}
							if (dataRow["SendType"].ToString() == "3")
							{
								dataRow["idnames"] = "全功能室";
							}
							if (dataRow["SendType"].ToString() == "4")
							{
								dataRow["idnames"] = "全楼牌";
							}
						}
						else
						{
							string[] array = dataRow["Ids"].ToString().TrimEnd(new char[]
							{
								'|'
							}).Split(new char[]
							{
								'|'
							});
							string text2 = "";
							foreach (string g in array)
							{
								ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(new Guid(g));
								if (model != null)
								{
									text2 = text2 + model.Name + ",";
								}
							}
							dataRow["idnames"] = text2.TrimEnd(new char[]
							{
								','
							});
						}
					}
				}
				IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
				{
					DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm"
				};
				context.Response.Write(JsonConvert.SerializeObject(dataTable, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0003D1C4 File Offset: 0x0003B3C4
		private void Delmsg(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (text != "null")
			{
				this.bll_welcomemsg.Delete(new Guid(text));
			}
			context.Response.Write("{\"msg\":\"删除成功\"}");
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0003D220 File Offset: 0x0003B420
		private void GetSchoolPublicityList(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string g = context.Request.QueryString["UserId"];
			string str = context.Request.QueryString["UserName"];
			string text2 = "1";
			string text3 = "获取数据成功！";
			string orderField = "StarTime DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			string strWhere = "";
			string text4 = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(g));
			if (text4 == null)
			{
				text4 = "";
			}
			if (text4.Contains(4.ToString()))
			{
				strWhere = " ColumnId =" + text + " and Type =2 ";
			}
			else if (text4.Contains(6.ToString()))
			{
				ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
				DataTable dataTable = jc_ClassInfos.GetClassList(" b.TeacherNo = '" + str + "' AND b.SchoolYear in (SELECT JC_TermInfos.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1)").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					string text5 = "";
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						object obj2 = text5;
						text5 = string.Concat(new object[]
						{
							obj2,
							" Ids = '",
							dataRow["ID"],
							"' or"
						});
					}
					text5 = text5.Substring(0, text5.Length - 2);
					strWhere = string.Concat(new string[]
					{
						" ColumnId =",
						text,
						" and Type =2 and (",
						text5,
						")"
					});
				}
			}
			DataTable dataTable2 = GetRecordByPageOrder.GetList("ecb_welcome_message", pageSize, pageIndex, "*", strWhere, orderField, null).Tables[0];
			dataTable2.Columns.Add("idnames");
			if (dataTable2.Rows.Count > 0)
			{
				foreach (object obj3 in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj3;
					string[] array = dataRow["Ids"].ToString().TrimEnd(new char[]
					{
						'|'
					}).Split(new char[]
					{
						'|'
					});
					string text6 = "";
					string text7 = dataRow["SendType"].ToString();
					if (text7 != null)
					{
						if (!(text7 == "0"))
						{
							if (!(text7 == "1"))
							{
								if (!(text7 == "2"))
								{
									if (!(text7 == "3"))
									{
										if (text7 == "4")
										{
											foreach (string text8 in array)
											{
												if (text8 != "" && text8 != "0")
												{
													ECB.API.Model.ecb_loupai_info model = new ECB.API.BLL.ecb_loupai_info().GetModel(new Guid(text8));
													if (model != null)
													{
														text6 = text6 + model.Name + ",";
													}
												}
												else if (text8 == "0")
												{
													text6 += "全楼牌";
												}
											}
											dataRow["idnames"] = text6.TrimEnd(new char[]
											{
												','
											});
										}
									}
									else
									{
										foreach (string text8 in array)
										{
											if (text8 != "" && text8 != "0")
											{
												ECB.API.Model.ecb_FunctionRoom model2 = new ECB.API.BLL.ecb_FunctionRoom().GetModel(new Guid(text8));
												if (model2 != null)
												{
													text6 = text6 + model2.RoomName + ",";
												}
											}
											else if (text8 == "0")
											{
												text6 += "全功能室";
											}
										}
										dataRow["idnames"] = text6.TrimEnd(new char[]
										{
											','
										});
									}
								}
								else
								{
									foreach (string text8 in array)
									{
										if (text8 != "" && text8 != "0")
										{
											ECB.API.Model.JC_ClassInfos model3 = new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(text8));
											if (model3 != null)
											{
												text6 = text6 + model3.ClassName + ",";
											}
										}
										else if (text8 == "0")
										{
											text6 += "全班级";
										}
									}
									dataRow["idnames"] = text6.TrimEnd(new char[]
									{
										','
									});
								}
							}
							else
							{
								foreach (string text8 in array)
								{
									if (text8 != "" && text8 != "0")
									{
										ECB.API.Model.JC_GradeInfos model4 = new ECB.API.BLL.JC_GradeInfos().GetModel(new Guid(text8));
										if (model4 != null)
										{
											text6 = text6 + model4.GradeName + ",";
										}
									}
									else if (text8 == "0")
									{
										text6 += "全年级";
									}
								}
								dataRow["idnames"] = text6.TrimEnd(new char[]
								{
									','
								});
							}
						}
						else
						{
							dataRow["idnames"] = "全校";
						}
					}
				}
			}
			int recordCount = this.bll_welcomemsg.GetRecordCount(strWhere);
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm"
			};
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"datas\":{2},\"count\":{3}}}", new object[]
			{
				text2,
				text3,
				JsonConvert.SerializeObject(dataTable2, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}),
				recordCount
			});
			context.Response.Write(s);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0003D9FC File Offset: 0x0003BBFC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400015F RID: 351
		private ECB.API.Model.ecb_welcome_message model_welcomemsg = new ECB.API.Model.ecb_welcome_message();

		// Token: 0x04000160 RID: 352
		private ECB.API.BLL.ecb_welcome_message bll_welcomemsg = new ECB.API.BLL.ecb_welcome_message();

		// Token: 0x04000161 RID: 353
		private string _type = "";

		// Token: 0x02000048 RID: 72
		private class CollapseEntity
		{
			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0003DA3C File Offset: 0x0003BC3C
			// (set) Token: 0x0600030C RID: 780 RVA: 0x0003DA53 File Offset: 0x0003BC53
			public string name { get; set; }

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x0600030D RID: 781 RVA: 0x0003DA5C File Offset: 0x0003BC5C
			// (set) Token: 0x0600030E RID: 782 RVA: 0x0003DA73 File Offset: 0x0003BC73
			public string id { get; set; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x0600030F RID: 783 RVA: 0x0003DA7C File Offset: 0x0003BC7C
			// (set) Token: 0x06000310 RID: 784 RVA: 0x0003DA93 File Offset: 0x0003BC93
			public string parentId { get; set; }

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000311 RID: 785 RVA: 0x0003DA9C File Offset: 0x0003BC9C
			// (set) Token: 0x06000312 RID: 786 RVA: 0x0003DAB3 File Offset: 0x0003BCB3
			public string path { get; set; }

			// Token: 0x04000162 RID: 354
			public List<school_publicity.CollapseEntity> childs = new List<school_publicity.CollapseEntity>();
		}
	}
}
