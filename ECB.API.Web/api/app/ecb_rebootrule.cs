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
using Newtonsoft.Json.Linq;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000022 RID: 34
	public class ecb_rebootrule : IHttpHandler
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00020F68 File Offset: 0x0001F168
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "getRuleList":
					this.getRuleList(context);
					break;
				case "addRule":
					this.addRule(context);
					break;
				case "deleteRule":
					this.deleteRule(context);
					break;
				case "getBrandType":
					this.getBrandType(context);
					break;
				case "getLookBrand":
					this.getLookBrand(context);
					break;
				case "getMenWeiBrand":
					this.getMenWeiBrand(context);
					break;
				}
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00021070 File Offset: 0x0001F270
		private void getRuleList(HttpContext context)
		{
			int num = 10;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				string text2 = context.Request.QueryString["page"];
				if (!string.IsNullOrEmpty(text2) && text2 != "0")
				{
					int.TryParse(text2, out value);
				}
				int recordCount = this.bll_reboot_rule.GetRecordCount(" ColumnId=" + num2);
				int pageCount = (int)Math.Ceiling((double)recordCount / (double)num);
				string fileName = "*";
				string strWhere = "ColumnId=" + num2;
				DataTable dataTable = new Interface().GetListByPage(fileName, "(select id, ColumnID, ColumnPath, RuleName, Ids, CONVERT(nvarchar(100), BeginDate, 23) as BeginDate, CONVERT(nvarchar(100), EndDate, 23) EndDate, LastEditTime \r\n                                                                          from ecb_reboot_once\r\n                                                                          union\r\n                                                                          select id, ColumnID, ColumnPath, RuleName, Ids, '' BeginDate, '' EndDate, LastEditTime from ecb_reboot_rule) T", strWhere, " LastEditTime DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					List<ecb_rebootrule.CollapseInfo> list = new List<ecb_rebootrule.CollapseInfo>();
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string bootTime = "";
						string offTime = "";
						string text3 = "";
						DataTable dataTable2 = this.bll_reboot_time.GetList(1, "RuleId='" + dataRow["id"] + "' and BootTime!='' and OffTime!=''", "").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							bootTime = Convert.ToDateTime(dataTable2.Rows[0]["BootTime"]).ToString("HH:mm");
							offTime = Convert.ToDateTime(dataTable2.Rows[0]["OffTime"]).ToString("HH:mm");
						}
						DataTable dataTable3 = this.bll_reboot_time.GetList("RuleId='" + dataRow["id"] + "' order by WeekId").Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								text3 = text3 + dataRow2["WeekId"] + ",";
							}
						}
						if (text3 != "")
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
						this.getRangeType(dataRow["ids"].ToString());
						ecb_rebootrule.CollapseInfo item = new ecb_rebootrule.CollapseInfo
						{
							id = dataRow["id"].ToString(),
							name = dataRow["RuleName"].ToString(),
							bootTime = bootTime,
							offTime = offTime,
							typeId = this.typeId,
							typeName = this.typeName,
							RangeName = this.RangeName,
							RangeId = dataRow["ids"].ToString(),
							selectedList = this.selectedList,
							BandDay = text3,
							beginDate = dataRow["BeginDate"].ToString(),
							endDate = dataRow["EndDate"].ToString(),
							isLinShi = (dataRow["BeginDate"].ToString() != "")
						};
						list.Add(item);
					}
					if (list.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = list;
					}
					actionResult.pageCount = pageCount;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "暂无信息";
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

		// Token: 0x0600018B RID: 395 RVA: 0x00021590 File Offset: 0x0001F790
		public void getRangeType(string JsonDate)
		{
			this.typeId = "";
			this.typeName = "";
			this.RangeName = "";
			if (JsonDate == "{0}")
			{
				this.typeName = "全体";
				this.typeId = "0";
			}
			else
			{
				this.selectedList = "{";
				JObject jobject = (JObject)JsonConvert.DeserializeObject(JsonDate);
				if (jobject.Property("1") != null && jobject.Property("1").ToString() != "")
				{
					this.typeName += "班牌,";
					this.typeId += "1,";
					string text = jobject["1"].ToString();
					DataSet list = new ECB.API.BLL.ecb_reboot_rule().GetList("dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID", "a.*", " A.ID IN('" + text.Replace("|", "','") + "')", "B.OrderId,A.OrderId");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.RangeName = this.RangeName + dataRow["ClassName"] + ",";
						object obj2 = this.selectedList;
						this.selectedList = string.Concat(new object[]
						{
							obj2,
							"\"",
							dataRow["ID"],
							"\":{\"id\":\"",
							dataRow["ID"],
							"\",\"name\":\"",
							dataRow["ClassName"],
							"\",\"parentId\":\"",
							dataRow["GradeId"],
							"\",\"type\":\"1\"},"
						});
					}
				}
				if (jobject.Property("2") != null && jobject.Property("2").ToString() != "")
				{
					this.typeName += "功能室,";
					this.typeId += "2,";
					string text = jobject["2"].ToString();
					DataSet list = new ECB.API.BLL.ecb_FunctionRoom().GetList("ID IN('" + text.Replace("|", "','") + "')");
					foreach (object obj3 in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						this.RangeName = this.RangeName + dataRow["RoomName"] + ",";
						object obj2 = this.selectedList;
						this.selectedList = string.Concat(new object[]
						{
							obj2,
							"\"",
							dataRow["ID"],
							"\":{\"id\":\"",
							dataRow["ID"],
							"\",\"name\":\"",
							dataRow["RoomName"],
							"\",\"parentId\":\"",
							dataRow["ColumnId"],
							"\",\"type\":\"2\"},"
						});
					}
				}
				if (jobject.Property("3") != null && jobject.Property("3").ToString() != "")
				{
					this.typeName += "楼牌,";
					this.typeId += "3,";
					string text = jobject["3"].ToString();
					DataSet list = new ECB.API.BLL.ecb_loupai_info().GetList("ID IN('" + text.Replace("|", "','") + "')");
					foreach (object obj4 in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj4;
						this.RangeName = this.RangeName + dataRow["Name"] + ",";
						object obj2 = this.selectedList;
						this.selectedList = string.Concat(new object[]
						{
							obj2,
							"\"",
							dataRow["ID"],
							"\":{\"id\":\"",
							dataRow["ID"],
							"\",\"name\":\"",
							dataRow["Name"],
							"\",\"parentId\":\"",
							dataRow["ColumnId"],
							"\",\"type\":\"3\"},"
						});
					}
				}
				if (jobject.Property("4") != null && jobject.Property("4").ToString() != "")
				{
					this.typeName += "看板,";
					this.typeId += "4,";
					this.RangeName += "看板,";
					this.selectedList += "\"4\":{\"id\":\"4\",\"name\":\"看板\",\"type\":\"4\"},";
				}
				if (jobject.Property("5") != null && jobject.Property("5").ToString() != "")
				{
					this.typeName += "门卫牌,";
					this.typeId += "5,";
					this.RangeName += "门卫牌,";
					this.selectedList += "\"5\":{\"id\":\"5\",\"name\":\"门卫牌\",\"type\":\"5\"},";
				}
				if (this.typeId != "")
				{
					this.typeId = this.typeId.Substring(0, this.typeId.Length - 1);
				}
				if (this.typeName != "")
				{
					this.typeName = this.typeName.Substring(0, this.typeName.Length - 1);
				}
				if (this.RangeName != "")
				{
					this.RangeName = this.RangeName.Substring(0, this.RangeName.Length - 1);
				}
				if (this.selectedList != "" && this.selectedList != "{")
				{
					this.selectedList = this.selectedList.Substring(0, this.selectedList.Length - 1) + "}";
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00021D68 File Offset: 0x0001FF68
		private void addRule(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string ruleName = context.Request.QueryString["name"];
			string a = context.Request.QueryString["typetext"];
			string text2 = context.Request.QueryString["ids"];
			string text3 = context.Request.QueryString["userId"];
			string input = context.Request.QueryString["timeConfig"];
			string text4 = context.Request.QueryString["bootTime"];
			string text5 = context.Request.QueryString["offTime"];
			string value = context.Request.QueryString["isLinShi"];
			string text6 = context.Request.QueryString["beginDate"];
			string text7 = context.Request.QueryString["endDate"];
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			List<ecb_rebootrule.TimeClass> list = javaScriptSerializer.Deserialize<List<ecb_rebootrule.TimeClass>>(input);
			Guid userId;
			if (!string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out userId))
			{
				ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(userId);
				if (model != null)
				{
					string text8 = string.Empty;
					if (a == "全体")
					{
						DataTable dataTable = this.bll_classbrands.GetSeriaNo("ColumnId=" + model.ColumnID).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							for (int i = 0; i < dataTable.Rows.Count; i++)
							{
								text8 = text8 + dataTable.Rows[i]["SeriaNo"].ToString() + "|";
							}
						}
					}
					else
					{
						string text9 = text2.Remove(text2.Length - 1, 1).Remove(0, 1).Replace("\"", "");
						string[] array = text9.Split(new char[]
						{
							','
						});
						foreach (string text10 in array)
						{
							string[] array3 = text10.Split(new char[]
							{
								':'
							});
							string a2 = array3[0];
							string text11 = array3[1];
							text11 = "'" + text11.Replace("|", "','") + "'";
							string text12 = string.Empty;
							if (a2 == 1.ToString())
							{
								text12 = text12 + " a.ClassId in (" + text11 + ")";
							}
							else if (a2 == 2.ToString())
							{
								text12 = text12 + "a.PlaceId in (SELECT PlaceId FROM ecb_FunctionRoom WHERE ID in(" + text11 + "))";
							}
							else if (a2 == 3.ToString())
							{
								text12 = text12 + "a.PlaceId in (SELECT PlaceId FROM ecb_loupai_info WHERE ID in(" + text11 + "))";
							}
							DataTable dataTable = this.bll_classbrands.GetSeriaNo(text12).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								for (int i = 0; i < dataTable.Rows.Count; i++)
								{
									text8 = text8 + dataTable.Rows[i]["SeriaNo"].ToString() + "|";
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(text8))
					{
						text8 = text8.Substring(0, text8.Length - 1);
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bll_reboot_rule.Delete(new Guid(text));
						this.bll_reboot_once.Delete(new Guid(text));
						this.bll_reboot_time.DeletebyRule(new Guid(text));
					}
					if (Convert.ToBoolean(value))
					{
						this.model_reboot_once = new ECB.API.Model.ecb_reboot_once();
						this.model_reboot_once.id = Guid.NewGuid();
						this.model_reboot_once.ColumnID = new int?(model.ColumnID);
						this.model_reboot_once.ColumnPath = model.ColumnPath;
						this.model_reboot_once.RuleName = ruleName;
						if (a == "全体")
						{
							text2 = "{0}";
						}
						this.model_reboot_once.Ids = text2;
						this.model_reboot_once.LastEditTime = new DateTime?(DateTime.Now);
						this.model_reboot_once.LastEditor = model.UserId;
						this.model_reboot_once.BeginDate = new DateTime?(Convert.ToDateTime(text6));
						this.model_reboot_once.EndDate = new DateTime?(Convert.ToDateTime(text7));
						if (text6 != "" && text7 != "" && text4 != "" && text5 != "")
						{
							this.model_reboot_time = new ECB.API.Model.ecb_reboot_time();
							this.model_reboot_time.RuleId = this.model_reboot_once.id;
							this.model_reboot_time.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text4)));
							this.model_reboot_time.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text5)));
							this.bll_reboot_time.Add(this.model_reboot_time);
						}
						if (this.bll_reboot_once.GetRecordCount(string.Concat(new object[]
						{
							" Id !='",
							this.model_reboot_once.id,
							"' and RuleName='",
							this.model_reboot_once.RuleName,
							"'"
						})) > 0)
						{
							actionResult.code = false;
							actionResult.msg = "规则名称已存在！";
							context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented));
							return;
						}
						if (this.bll_reboot_once.Add(this.model_reboot_once))
						{
							actionResult.code = true;
							actionResult.msg = "保存成功";
							actionResult.data = text8;
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "保存失败";
						}
					}
					else
					{
						this.model_reboot_rule = new ECB.API.Model.ecb_reboot_rule();
						this.model_reboot_rule.Id = Guid.NewGuid();
						this.model_reboot_rule.ColumnId = new int?(model.ColumnID);
						this.model_reboot_rule.ColumnPath = model.ColumnPath;
						this.model_reboot_rule.RuleName = ruleName;
						if (a == "全体")
						{
							text2 = "{0}";
						}
						this.model_reboot_rule.Ids = text2;
						this.model_reboot_rule.LastEditTime = new DateTime?(DateTime.Now);
						this.model_reboot_rule.LastEditor = model.UserId;
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i].select && text4 != "" && text5 != "")
							{
								this.model_reboot_time = new ECB.API.Model.ecb_reboot_time();
								this.model_reboot_time.RuleId = this.model_reboot_rule.Id;
								this.model_reboot_time.WeekId = new int?(list[i].value);
								this.model_reboot_time.BootTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text4)));
								this.model_reboot_time.OffTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text5)));
								this.bll_reboot_time.Add(this.model_reboot_time);
							}
						}
						if (this.bll_reboot_rule.GetRecordCount(string.Concat(new object[]
						{
							" Id !='",
							this.model_reboot_rule.Id,
							"' and RuleName='",
							this.model_reboot_rule.RuleName,
							"'"
						})) > 0)
						{
							actionResult.code = false;
							actionResult.msg = "规则名称已存在！";
							context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented));
							return;
						}
						if (this.bll_reboot_rule.Add(this.model_reboot_rule))
						{
							actionResult.code = true;
							actionResult.msg = "保存成功";
							actionResult.data = text8;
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
					actionResult.msg = "未获取到信息";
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

		// Token: 0x0600018D RID: 397 RVA: 0x00022768 File Offset: 0x00020968
		private void deleteRule(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				try
				{
					this.bll_reboot_time.DeletebyRule(empty);
					this.bll_reboot_rule.Delete(empty);
					this.bll_reboot_once.Delete(empty);
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				catch (Exception)
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "提供的信息错误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0002283C File Offset: 0x00020A3C
		private void getBrandType(HttpContext context)
		{
			int num = 0;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				List<ecb_rebootrule.CollapseEntity> list = new List<ecb_rebootrule.CollapseEntity>();
				ecb_rebootrule.CollapseEntity collapseEntity = new ecb_rebootrule.CollapseEntity
				{
					id = "0",
					name = "全体",
					parentId = num.ToString()
				};
				foreach (CommonEnums.ecb_BrandType ecb_BrandType in (CommonEnums.ecb_BrandType[])Enum.GetValues(typeof(CommonEnums.ecb_BrandType)))
				{
					ecb_rebootrule.CollapseEntity collapseEntity2 = new ecb_rebootrule.CollapseEntity();
					ecb_rebootrule.CollapseEntity collapseEntity3 = collapseEntity2;
					int num2 = (int)ecb_BrandType;
					collapseEntity3.id = num2.ToString();
					collapseEntity2.name = CommonEnums.Getecb_BrandType(ecb_BrandType.ToString());
					collapseEntity2.parentId = collapseEntity.id;
					ecb_rebootrule.CollapseEntity item = collapseEntity2;
					collapseEntity.childs.Add(item);
				}
				list.Add(collapseEntity);
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x0600018F RID: 399 RVA: 0x000229EC File Offset: 0x00020BEC
		private void getLookBrand(HttpContext context)
		{
			int num = 0;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				List<ecb_rebootrule.CollapseEntity> list = new List<ecb_rebootrule.CollapseEntity>();
				ecb_rebootrule.CollapseEntity item = new ecb_rebootrule.CollapseEntity
				{
					id = "4",
					name = "看板",
					parentId = num.ToString()
				};
				list.Add(item);
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x06000190 RID: 400 RVA: 0x00022B0C File Offset: 0x00020D0C
		private void getMenWeiBrand(HttpContext context)
		{
			int num = 0;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				List<ecb_rebootrule.CollapseEntity> list = new List<ecb_rebootrule.CollapseEntity>();
				ecb_rebootrule.CollapseEntity item = new ecb_rebootrule.CollapseEntity
				{
					id = "5",
					name = "门卫牌",
					parentId = num.ToString()
				};
				list.Add(item);
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00022C2C File Offset: 0x00020E2C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000A1 RID: 161
		private string typeId = "";

		// Token: 0x040000A2 RID: 162
		private string typeName = "";

		// Token: 0x040000A3 RID: 163
		private string RangeName = "";

		// Token: 0x040000A4 RID: 164
		private string selectedList = "";

		// Token: 0x040000A5 RID: 165
		private ECB.API.Model.ecb_reboot_rule model_reboot_rule = new ECB.API.Model.ecb_reboot_rule();

		// Token: 0x040000A6 RID: 166
		private ECB.API.BLL.ecb_reboot_rule bll_reboot_rule = new ECB.API.BLL.ecb_reboot_rule();

		// Token: 0x040000A7 RID: 167
		private ECB.API.Model.ecb_reboot_once model_reboot_once = new ECB.API.Model.ecb_reboot_once();

		// Token: 0x040000A8 RID: 168
		private ECB.API.BLL.ecb_reboot_once bll_reboot_once = new ECB.API.BLL.ecb_reboot_once();

		// Token: 0x040000A9 RID: 169
		private ECB.API.Model.ecb_reboot_time model_reboot_time = new ECB.API.Model.ecb_reboot_time();

		// Token: 0x040000AA RID: 170
		private ECB.API.BLL.ecb_reboot_time bll_reboot_time = new ECB.API.BLL.ecb_reboot_time();

		// Token: 0x040000AB RID: 171
		private ECB.API.BLL.ecb_classbrands bll_classbrands = new ECB.API.BLL.ecb_classbrands();

		// Token: 0x02000023 RID: 35
		private class CollapseEntity
		{
			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000193 RID: 403 RVA: 0x00022CD0 File Offset: 0x00020ED0
			// (set) Token: 0x06000194 RID: 404 RVA: 0x00022CE7 File Offset: 0x00020EE7
			public string name { get; set; }

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000195 RID: 405 RVA: 0x00022CF0 File Offset: 0x00020EF0
			// (set) Token: 0x06000196 RID: 406 RVA: 0x00022D07 File Offset: 0x00020F07
			public string id { get; set; }

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000197 RID: 407 RVA: 0x00022D10 File Offset: 0x00020F10
			// (set) Token: 0x06000198 RID: 408 RVA: 0x00022D27 File Offset: 0x00020F27
			public string parentId { get; set; }

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000199 RID: 409 RVA: 0x00022D30 File Offset: 0x00020F30
			// (set) Token: 0x0600019A RID: 410 RVA: 0x00022D47 File Offset: 0x00020F47
			public string path { get; set; }

			// Token: 0x040000AC RID: 172
			public List<ecb_rebootrule.CollapseEntity> childs = new List<ecb_rebootrule.CollapseEntity>();
		}

		// Token: 0x02000024 RID: 36
		private class CollapseInfo
		{
			// Token: 0x1700005D RID: 93
			// (get) Token: 0x0600019C RID: 412 RVA: 0x00022D64 File Offset: 0x00020F64
			// (set) Token: 0x0600019D RID: 413 RVA: 0x00022D7B File Offset: 0x00020F7B
			public string id { get; set; }

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600019E RID: 414 RVA: 0x00022D84 File Offset: 0x00020F84
			// (set) Token: 0x0600019F RID: 415 RVA: 0x00022D9B File Offset: 0x00020F9B
			public string name { get; set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x00022DA4 File Offset: 0x00020FA4
			// (set) Token: 0x060001A1 RID: 417 RVA: 0x00022DBB File Offset: 0x00020FBB
			public string bootTime { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060001A2 RID: 418 RVA: 0x00022DC4 File Offset: 0x00020FC4
			// (set) Token: 0x060001A3 RID: 419 RVA: 0x00022DDB File Offset: 0x00020FDB
			public string offTime { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x00022DE4 File Offset: 0x00020FE4
			// (set) Token: 0x060001A5 RID: 421 RVA: 0x00022DFB File Offset: 0x00020FFB
			public string typeName { get; set; }

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x060001A6 RID: 422 RVA: 0x00022E04 File Offset: 0x00021004
			// (set) Token: 0x060001A7 RID: 423 RVA: 0x00022E1B File Offset: 0x0002101B
			public string typeId { get; set; }

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001A8 RID: 424 RVA: 0x00022E24 File Offset: 0x00021024
			// (set) Token: 0x060001A9 RID: 425 RVA: 0x00022E3B File Offset: 0x0002103B
			public string RangeName { get; set; }

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001AA RID: 426 RVA: 0x00022E44 File Offset: 0x00021044
			// (set) Token: 0x060001AB RID: 427 RVA: 0x00022E5B File Offset: 0x0002105B
			public string RangeId { get; set; }

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001AC RID: 428 RVA: 0x00022E64 File Offset: 0x00021064
			// (set) Token: 0x060001AD RID: 429 RVA: 0x00022E7B File Offset: 0x0002107B
			public string selectedList { get; set; }

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001AE RID: 430 RVA: 0x00022E84 File Offset: 0x00021084
			// (set) Token: 0x060001AF RID: 431 RVA: 0x00022E9B File Offset: 0x0002109B
			public string BandDay { get; set; }

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x00022EA4 File Offset: 0x000210A4
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x00022EBB File Offset: 0x000210BB
			public string beginDate { get; set; }

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x00022EC4 File Offset: 0x000210C4
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x00022EDB File Offset: 0x000210DB
			public string endDate { get; set; }

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x00022EE4 File Offset: 0x000210E4
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00022EFB File Offset: 0x000210FB
			public bool isLinShi { get; set; }
		}

		// Token: 0x02000025 RID: 37
		private class TimeClass
		{
			// Token: 0x1700006A RID: 106
			// (get) Token: 0x060001B7 RID: 439 RVA: 0x00022F0C File Offset: 0x0002110C
			// (set) Token: 0x060001B8 RID: 440 RVA: 0x00022F23 File Offset: 0x00021123
			public int value { get; set; }

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x060001B9 RID: 441 RVA: 0x00022F2C File Offset: 0x0002112C
			// (set) Token: 0x060001BA RID: 442 RVA: 0x00022F43 File Offset: 0x00021143
			public string text { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x060001BB RID: 443 RVA: 0x00022F4C File Offset: 0x0002114C
			// (set) Token: 0x060001BC RID: 444 RVA: 0x00022F63 File Offset: 0x00021163
			public bool select { get; set; }
		}
	}
}
