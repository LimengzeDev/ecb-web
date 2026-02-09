using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005F RID: 95
	public class welcome_msg : IHttpHandler
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0004FD00 File Offset: 0x0004DF00
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetWelcomemsgList":
				this.GetWelcomemsgList(context);
				break;
			case "Delmsg":
				this.Delmsg(context);
				break;
			case "GetWelcomeMsgDetail":
				this.GetWelcomeMsgDetail(context);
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
			case "starShow":
				this.starShow(context);
				break;
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0004FE30 File Offset: 0x0004E030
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

		// Token: 0x060003EE RID: 1006 RVA: 0x0004FF88 File Offset: 0x0004E188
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
									text4 = text4 + " and PlaceId IN (SELECT PlaceId FROM ecb_loupai_info WHERE ID in (" + text6 + "))";
								}
							}
							else
							{
								text4 = text4 + " and PlaceId IN (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in (" + text6 + "))";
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

		// Token: 0x060003EF RID: 1007 RVA: 0x00050290 File Offset: 0x0004E490
		private void SaveMsg(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			string s = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string value = context.Request.Form["startime"];
			string value2 = context.Request.Form["endtime"];
			string messageContent = context.Request.Form["content"];
			string text2 = context.Request.Form["Type"];
			string text3 = context.Request.Form["Ids"];
			string a = context.Request.Form["action"];
			this.model_welcomemsg = new ECB.API.Model.ecb_welcome_message();
			this.model_welcomemsg.ColumnPath = columnPath;
			this.model_welcomemsg.ColumnId = new int?(int.Parse(s));
			this.model_welcomemsg.EndTime = new DateTime?(Convert.ToDateTime(value2));
			this.model_welcomemsg.MessageContent = messageContent;
			this.model_welcomemsg.StarTime = new DateTime?(Convert.ToDateTime(value));
			this.model_welcomemsg.Type = new int?(0);
			this.model_welcomemsg.IsEnable = new int?(1);
			this.model_welcomemsg.SendType = new int?(int.Parse(text2));
			string text4 = string.Empty;
			string str = "'" + text3.Replace("|", "','") + "'";
			string text5 = text2;
			if (text5 != null)
			{
				if (!(text5 == "0"))
				{
					if (!(text5 == "1"))
					{
						if (!(text5 == "2"))
						{
							if (!(text5 == "3"))
							{
								if (text5 == "4")
								{
									text4 = text4 + "a.PlaceId in (SELECT PlaceId FROM ecb_loupai_info WHERE ID in(" + str + "))";
								}
							}
							else
							{
								text4 = text4 + "a.PlaceId in (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in(" + str + "))";
							}
						}
						else
						{
							text4 = text4 + " a.ClassId in (" + str + ")";
						}
					}
					else
					{
						text4 = text4 + " c.ID in (" + str + ")";
					}
				}
			}
			this.model_welcomemsg.Ids = text3;
			if (!string.IsNullOrEmpty(text4))
			{
				DataTable dataTable = new ECB.API.BLL.ecb_classbrands().GetSeriaNo(text4).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					string text6 = string.Empty;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text6 = text6 + dataTable.Rows[i]["PlaceId"].ToString() + "|";
					}
					this.model_welcomemsg.Ids = text6.Substring(0, text6.Length - 1);
				}
			}
			if (!string.IsNullOrEmpty(text) && text != "null")
			{
				if (a == "againShow")
				{
					this.model_welcomemsg.Id = Guid.NewGuid();
					if (this.bll_welcomemsg.Add(this.model_welcomemsg))
					{
						context.Response.Write("{\"code\":\"1\",\"msg\":\"发布成功\"}");
					}
					else
					{
						context.Response.Write("{\"code\":\"0\",\"msg\":\"发布失败\"}");
					}
				}
				else
				{
					this.model_welcomemsg.Id = new Guid(text);
					if (this.bll_welcomemsg.Update(this.model_welcomemsg))
					{
						context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
					}
					else
					{
						context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
					}
				}
			}
			else
			{
				this.model_welcomemsg.Id = Guid.NewGuid();
				if (this.bll_welcomemsg.Add(this.model_welcomemsg))
				{
					context.Response.Write("{\"code\":\"1\",\"msg\":\"发布成功\"}");
				}
				else
				{
					context.Response.Write("{\"code\":\"0\",\"msg\":\"发布失败\"}");
				}
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000506F0 File Offset: 0x0004E8F0
		private void GetWelcomeMsgDetail(HttpContext context)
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

		// Token: 0x060003F1 RID: 1009 RVA: 0x00050A20 File Offset: 0x0004EC20
		private void Delmsg(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (text != "null")
			{
				this.bll_welcomemsg.Delete(new Guid(text));
			}
			context.Response.Write("{\"msg\":\"删除成功\"}");
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00050A7C File Offset: 0x0004EC7C
		private void GetWelcomemsgList(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string g = context.Request.QueryString["UserId"];
			string teacherNo = context.Request.QueryString["UserName"];
			string text2 = "1";
			string text3 = "获取数据成功！";
			string orderField = "StarTime DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			string text4 = "";
			string text5 = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(g));
			if (text5 == null)
			{
				text5 = "";
			}
			if (text5.Contains(4.ToString()))
			{
				text4 = " ColumnId =" + text + " and Type =0 ";
			}
			else if (text5.Contains(6.ToString()))
			{
				text4 = text4 + " ColumnId =" + text + " and Type =0 and (1=2 ";
				DataTable dataTable = this.bll_subject.GetTeachClass(int.Parse(text), teacherNo, "").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["PlaceId"] != null)
					{
						text4 = text4 + " or CHARINDEX('" + dataRow["PlaceId"].ToString() + "',Ids)>0 ";
					}
				}
				text4 += " )";
			}
			DataTable dataTable2 = GetRecordByPageOrder.GetList("ecb_welcome_message", pageSize, pageIndex, "*", text4, orderField, null).Tables[0];
			dataTable2.Columns.Add("idnames");
			if (dataTable2.Rows.Count > 0)
			{
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					string[] array = dataRow2["Ids"].ToString().TrimEnd(new char[]
					{
						'|'
					}).Split(new char[]
					{
						'|'
					});
					string text6 = "";
					string text7 = dataRow2["SendType"].ToString();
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
											dataRow2["idnames"] = text6.TrimEnd(new char[]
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
										dataRow2["idnames"] = text6.TrimEnd(new char[]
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
									dataRow2["idnames"] = text6.TrimEnd(new char[]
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
								dataRow2["idnames"] = text6.TrimEnd(new char[]
								{
									','
								});
							}
						}
						else
						{
							dataRow2["idnames"] = "全体";
						}
					}
				}
			}
			int recordCount = this.bll_welcomemsg.GetRecordCount(text4);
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

		// Token: 0x060003F3 RID: 1011 RVA: 0x00051204 File Offset: 0x0004F404
		private void starShow(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_welcomemsg = this.bll_welcomemsg.GetMessageModel(new Guid(text));
				if (this.model_welcomemsg != null)
				{
					TimeSpan value = Convert.ToDateTime(this.model_welcomemsg.EndTime) - Convert.ToDateTime(this.model_welcomemsg.StarTime);
					this.model_welcomemsg.StarTime = new DateTime?(DateTime.Now);
					this.model_welcomemsg.EndTime = new DateTime?(Convert.ToDateTime(this.model_welcomemsg.StarTime).Add(value));
					if (this.bll_welcomemsg.Update(this.model_welcomemsg))
					{
						actionResult.code = true;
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00051340 File Offset: 0x0004F540
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040001A6 RID: 422
		private ECB.API.Model.ecb_welcome_message model_welcomemsg = new ECB.API.Model.ecb_welcome_message();

		// Token: 0x040001A7 RID: 423
		private ECB.API.BLL.ecb_welcome_message bll_welcomemsg = new ECB.API.BLL.ecb_welcome_message();

		// Token: 0x040001A8 RID: 424
		private ECB.API.BLL.JC_Subjects bll_subject = new ECB.API.BLL.JC_Subjects();

		// Token: 0x040001A9 RID: 425
		private string _type = "";
	}
}
