using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using ECB.API.Web.api.app;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000068 RID: 104
	public class EcbInfo
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x00060AE4 File Offset: 0x0005ECE4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getEcbMode":
				this.getEcbMode(context, 0);
				break;
			case "getWarning":
				this.getEcbMode(context, 1);
				break;
			case "getSchoolSpread":
				this.getEcbMode(context, 2);
				break;
			case "getRebootConfig":
				this.GetRebootConfig(context);
				break;
			case "IsShutDown":
				this.IsShutDown(context);
				break;
			case "getWeekRebootConfig":
				this.getWeekRebootConfig(context);
				break;
			case "editClassRebootConfig":
				this.editClassRebootConfig(context);
				break;
			case "GetWebSorkct":
				this.GetWebSorkct(context);
				break;
			case "CheckVersion":
				this.CheckVersion(context);
				break;
			case "GetUpdateDetail":
				this.GetUpdateDetail(context);
				break;
			case "SaveEcbInfo":
				this.SaveEcbInfo(context);
				break;
			case "GetEcbConfig":
				this.GetEcbConfig(context);
				break;
			case "GetEcbInfo":
				this.GetEcbInfo(context);
				break;
			case "GetClassBrande":
				this.GetClassBrande(context);
				break;
			case "DeleteEcb":
				this.DeleteEcbBySeriaNo(context);
				break;
			case "CheckAuth":
				this.CheckAuth(context);
				break;
			case "getClassBrandInfo":
				this.GetClassBrandInfo(context);
				break;
			case "getBrandeStatus":
				this.getBrandeStatus(context);
				break;
			case "ecbStatistics":
				this.ecbStatistics(context);
				break;
			case "GetEcbInfoBySeriaNo":
				this.GetEcbInfoBySeriaNo(context);
				break;
			case "DelayShutDown":
				this.DelayShutDown(context);
				break;
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00060D94 File Offset: 0x0005EF94
		private void getEcbMode(HttpContext context, int Type)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string strWhere = string.Format("type='{0}' and StarTime <= GETDATE() AND GETDATE() <= EndTime AND ( ids='0' OR CHARINDEX('{1}',ids)>0)", Type, guid);
				DataTable dataTable = new ECB.API.BLL.ecb_welcome_message().GetList(1, strWhere, "StarTime desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable.Rows[0]["MessageContent"];
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00060E6C File Offset: 0x0005F06C
		private void getRebootConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			actionResult.code = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			bool flag2 = false;
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(empty);
				if (this.model_ClassInfos != null)
				{
					DataTable dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", "GradeId='" + this.model_ClassInfos.GradeId + "' AND IsEnable=1 AND  BootTime <>'' AND  OffTime <>''").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						DateTime now = DateTime.Now;
						int num = Convert.ToInt32(DateTime.Now.DayOfWeek);
						if (num == 0)
						{
							num = 7;
						}
						dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
						{
							"GradeId='",
							this.model_ClassInfos.GradeId,
							"' AND WeekId='",
							num,
							"' AND IsEnable=1 AND ClassId='",
							this.model_ClassInfos.ID,
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count <= 0)
						{
							dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
							{
								"GradeId='",
								this.model_ClassInfos.GradeId,
								"' AND WeekId='",
								num,
								"' AND IsEnable=1"
							})).Tables[0];
						}
						if (dataTable.Rows.Count > 0)
						{
							if (!string.IsNullOrEmpty(dataTable.Rows[0]["BootTime"].ToString()))
							{
								DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								if (t > DateTime.Now)
								{
									dictionary.Add("BootTime", Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
									flag = true;
								}
							}
							if (!string.IsNullOrEmpty(dataTable.Rows[0]["OffTime"].ToString()))
							{
								DateTime t2 = Convert.ToDateTime(Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								if (t2 > DateTime.Now)
								{
									dictionary.Add("OffTime", Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
									flag2 = true;
								}
							}
						}
						if (!flag || !flag2)
						{
							dictionary = this.GetTime(flag, flag2, now, num, dictionary, this.model_ClassInfos);
						}
					}
				}
				if (dictionary.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dictionary;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000612AC File Offset: 0x0005F4AC
		public Dictionary<string, string> GetTime(bool isBoot, bool isOff, DateTime toDay, int _weekDay, Dictionary<string, string> dictTimes, ECB.API.Model.JC_ClassInfos model_ClassInfos)
		{
			toDay = toDay.AddDays(1.0);
			_weekDay = Convert.ToInt32(toDay.DayOfWeek);
			if (_weekDay == 0)
			{
				_weekDay = 7;
			}
			if (!isBoot || !isOff)
			{
				int recordCount = new ECB.API.BLL.JC_HoliDay().GetRecordCount(string.Concat(new object[]
				{
					"GradeId='",
					model_ClassInfos.GradeId,
					"' AND Holiday ='",
					toDay.ToString("yyyy-MM-dd"),
					"' "
				}));
				if (recordCount <= 0)
				{
					DataTable dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
					{
						"GradeId='",
						model_ClassInfos.GradeId,
						"' AND WeekId='",
						_weekDay,
						"' AND IsEnable=1 AND ClassId='",
						model_ClassInfos.ID,
						"'"
					})).Tables[0];
					if (dataTable.Rows.Count <= 0)
					{
						dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
						{
							"GradeId='",
							model_ClassInfos.GradeId,
							"' AND WeekId='",
							_weekDay,
							"' AND IsEnable=1"
						})).Tables[0];
					}
					if (dataTable.Rows.Count > 0)
					{
						if (!isBoot && !string.IsNullOrEmpty(dataTable.Rows[0]["BootTime"].ToString()))
						{
							dictTimes.Add("BootTime", Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString(toDay.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							isBoot = true;
						}
						if (!isOff && !string.IsNullOrEmpty(dataTable.Rows[0]["OffTime"].ToString()))
						{
							dictTimes.Add("OffTime", Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString(toDay.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							isOff = true;
						}
					}
				}
				if (!isBoot || !isOff)
				{
					this.GetTime(isBoot, isOff, toDay, _weekDay, dictTimes, model_ClassInfos);
				}
			}
			return dictTimes;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00061588 File Offset: 0x0005F788
		private void GetRebootConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			actionResult.code = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			bool flag2 = false;
			string text = context.Request.QueryString["SeriaNo"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_classbrands.GetList(1, "SeriaNo='" + text + "'", "LastEditTime desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					int num = (int)dataTable.Rows[0]["BrandsType"];
					Guid guid = (Guid)dataTable.Rows[0]["ClassId"];
					int num2 = (int)dataTable.Rows[0]["ColumnId"];
					DateTime now = DateTime.Now;
					int num3 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					ECB.API.Model.ecb_Record modelByColumnId = new ECB.API.BLL.ecb_Record().GetModelByColumnId(num2);
					if (modelByColumnId != null)
					{
						DataTable dataTable2 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"RecordId = '",
							modelByColumnId.Id,
							"' AND Type= 2 AND StaDate= '",
							now.ToString("yyyy-MM-dd"),
							"'"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable2.Rows[0]["EndDate"].ToString()))
						{
							num3 = (int)Convert.ToDateTime(dataTable2.Rows[0]["EndDate"].ToString()).DayOfWeek;
						}
					}
					if (num3 == 0)
					{
						num3 = 7;
					}
					DataTable dataTable3 = this.bll_reboot_once.GetRebootByDay(DateTime.Now, guid, num, num2).Tables[0];
					DataTable dataTable4 = this.bll_reboot_rule.GetList(string.Concat(new object[]
					{
						"ColumnId='",
						num2,
						"' and  (CHARINDEX(cast('",
						guid,
						"' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(",
						num,
						" as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}')"
					})).Tables[0];
					DataTable dataTable5 = this.bll_reboot_time.GetRebootByWeek(num3, guid, num, num2).Tables[0];
					if (dataTable3.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable3.Rows[0]["BootTime"].ToString()) && !string.IsNullOrEmpty(dataTable3.Rows[0]["OffTime"].ToString()) && new ECB.API.BLL.ecb_reboot_once().GetRecordCount(string.Concat(new object[]
					{
						"ColumnId='",
						num2,
						"' and  (CHARINDEX(cast('",
						guid,
						"' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(",
						num,
						" as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}')"
					})) > 0)
					{
						dictionary.Add("BootTime", Convert.ToDateTime(dataTable3.Rows[0]["BootTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"));
						dictionary.Add("OffTime", Convert.ToDateTime(dataTable3.Rows[0]["OffTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"));
					}
					else if (dataTable4.Rows.Count > 0 && dataTable5.Rows.Count > 0)
					{
						if (!string.IsNullOrEmpty(dataTable5.Rows[0]["BootTime"].ToString()))
						{
							DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataTable5.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							if (t > DateTime.Now)
							{
								dictionary.Add("BootTime", Convert.ToDateTime(dataTable5.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								flag = true;
							}
						}
						if (!string.IsNullOrEmpty(dataTable5.Rows[0]["OffTime"].ToString()))
						{
							DateTime t2 = Convert.ToDateTime(Convert.ToDateTime(dataTable5.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							if (t2 > DateTime.Now)
							{
								dictionary.Add("OffTime", Convert.ToDateTime(dataTable5.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								flag2 = true;
							}
						}
						if (!flag || !flag2)
						{
							dictionary = this.GetNextTime(flag, flag2, now, num3, dictionary, num, guid, num2);
						}
					}
					else
					{
						actionResult.msg = "未找到该班牌今天的开关机数据";
					}
				}
				else
				{
					actionResult.msg = "未找到该班牌的开关机规则";
				}
				if (dictionary.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dictionary;
				}
			}
			else
			{
				actionResult.msg = "未获取到班牌编号";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00061BF0 File Offset: 0x0005FDF0
		public Dictionary<string, string> GetNextTime(bool isBoot, bool isOff, DateTime toDay, int _weekDay, Dictionary<string, string> dictTimes, int brandsType, Guid classId, int columnId)
		{
			toDay = toDay.AddDays(1.0);
			_weekDay = Convert.ToInt32(toDay.DayOfWeek);
			ECB.API.Model.ecb_Record modelByColumnId = new ECB.API.BLL.ecb_Record().GetModelByColumnId(columnId);
			if (modelByColumnId != null)
			{
				DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
				{
					"RecordId = '",
					modelByColumnId.Id,
					"' AND Type= 2 AND StaDate= '",
					toDay.ToString("yyyy-MM-dd"),
					"'"
				})).Tables[0];
				if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
				{
					_weekDay = (int)Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek;
				}
			}
			if (_weekDay == 0)
			{
				_weekDay = 7;
			}
			if (!isBoot || !isOff)
			{
				int num = 0;
				if (brandsType == 1)
				{
					if (this.model_ClassInfos != null)
					{
						if (modelByColumnId != null)
						{
							num = new ECB.API.BLL.ecb_Event().GetRecordCount(string.Concat(new object[]
							{
								"RecordId = '",
								modelByColumnId.Id,
								"' AND Type=1 AND StaDate<= '",
								toDay.ToString("yyyy-MM-dd"),
								"' AND endDate>= '",
								toDay.ToString("yyyy-MM-dd"),
								"'"
							}));
						}
					}
				}
				if (num <= 0)
				{
					DataTable dataTable2 = this.bll_reboot_time.GetRebootByWeek(_weekDay, classId, brandsType, columnId).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						if (!isBoot && !string.IsNullOrEmpty(dataTable2.Rows[0]["BootTime"].ToString()))
						{
							dictTimes.Add("BootTime", Convert.ToDateTime(dataTable2.Rows[0]["BootTime"]).ToString(toDay.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							isBoot = true;
						}
						if (!isOff && !string.IsNullOrEmpty(dataTable2.Rows[0]["OffTime"].ToString()))
						{
							dictTimes.Add("OffTime", Convert.ToDateTime(dataTable2.Rows[0]["OffTime"]).ToString(toDay.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							isOff = true;
						}
					}
				}
				if (!isBoot || !isOff)
				{
					this.GetNextTime(isBoot, isOff, toDay, _weekDay, dictTimes, brandsType, classId, columnId);
				}
			}
			return dictTimes;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00061F30 File Offset: 0x00060130
		private void IsShutDown(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			actionResult.code = false;
			string text = context.Request.QueryString["SeriaNo"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_classbrands.GetList(1, "SeriaNo='" + text + "'", "LastEditTime desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					int brandsType = (int)dataTable.Rows[0]["BrandsType"];
					Guid classId = (Guid)dataTable.Rows[0]["ClassId"];
					int columnId = (int)dataTable.Rows[0]["ColumnId"];
					DateTime now = DateTime.Now;
					DataTable dataTable2 = this.bll_reboot_once.GetRebootByDay(DateTime.Now, classId, brandsType, columnId).Tables[0];
					if (dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable2.Rows[0]["BootTime"].ToString()) && !string.IsNullOrEmpty(dataTable2.Rows[0]["OffTime"].ToString()))
					{
						DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
						if (DateTime.Now < t)
						{
							actionResult.code = true;
						}
						DateTime t2 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
						if (t2 < DateTime.Now)
						{
							actionResult.code = true;
						}
					}
					else
					{
						int num = Convert.ToInt32(DateTime.Now.DayOfWeek);
						ECB.API.Model.ecb_Record modelByColumnId = new ECB.API.BLL.ecb_Record().GetModelByColumnId(columnId);
						if (modelByColumnId != null)
						{
							DataTable dataTable3 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
							{
								"RecordId = '",
								modelByColumnId.Id,
								"' AND Type= 2 AND StaDate= '",
								now.ToString("yyyy-MM-dd"),
								"'"
							})).Tables[0];
							if (dataTable3.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable3.Rows[0]["EndDate"].ToString()))
							{
								num = (int)Convert.ToDateTime(dataTable3.Rows[0]["EndDate"].ToString()).DayOfWeek;
							}
						}
						if (num == 0)
						{
							num = 7;
						}
						DataTable dataTable4 = this.bll_reboot_time.GetRebootByWeek(num, classId, brandsType, columnId).Tables[0];
						if (dataTable4.Rows[0]["BootTime"].ToString() != "" && dataTable4.Rows[0]["OffTime"].ToString() != "")
						{
							if (new ECB.API.BLL.ecb_Event().GetRecordCount(string.Concat(new object[]
							{
								"RecordId = '",
								modelByColumnId.Id,
								"' AND Type= 1 AND StaDate<= '",
								now.ToString("yyyy-MM-dd"),
								"' AND endDate>= '",
								now.ToString("yyyy-MM-dd"),
								"'"
							})) > 0)
							{
								actionResult.code = true;
							}
							else
							{
								DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataTable4.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								if (DateTime.Now < t)
								{
									actionResult.code = true;
								}
								DateTime t2 = Convert.ToDateTime(Convert.ToDateTime(dataTable4.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								if (t2 < DateTime.Now)
								{
									actionResult.code = true;
								}
							}
						}
						else
						{
							actionResult.code = true;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0006246C File Offset: 0x0006066C
		private void DelayShutDown(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			actionResult.code = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			string text = context.Request.QueryString["SeriaNo"];
			string text2 = context.Request.QueryString["time"];
			DateTime t;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && DateTime.TryParse(DateTime.Now.ToString("yyyy-MM-dd ") + text2, out t))
			{
				DataTable dataTable = this.bll_classbrands.GetList(1, "SeriaNo='" + text + "'", "LastEditTime desc").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					int num = (int)dataTable.Rows[0]["BrandsType"];
					Guid guid = (Guid)dataTable.Rows[0]["ClassId"];
					int num2 = (int)dataTable.Rows[0]["ColumnId"];
					DateTime now = DateTime.Now;
					int num3 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					if (num3 == 0)
					{
						num3 = 7;
					}
					DataTable dataTable2 = this.bll_reboot_rule.GetList(string.Concat(new object[]
					{
						"ColumnId='",
						num2,
						"' and  (CHARINDEX(cast('",
						guid,
						"' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(",
						num,
						" as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}')"
					})).Tables[0];
					DataTable dataTable3 = this.bll_reboot_time.GetRebootByWeek(num3, guid, num, num2).Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						if (!string.IsNullOrEmpty(dataTable3.Rows[0]["BootTime"].ToString()))
						{
							DateTime t2 = Convert.ToDateTime(Convert.ToDateTime(dataTable3.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							if (t2 > t)
							{
								dictionary.Add("BootTime", Convert.ToDateTime(dataTable3.Rows[0]["BootTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
								flag = true;
							}
						}
						if (!string.IsNullOrEmpty(dataTable3.Rows[0]["OffTime"].ToString()))
						{
							DateTime t3 = Convert.ToDateTime(Convert.ToDateTime(dataTable3.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							if (t3 > t)
							{
								dictionary.Add("OffTime", Convert.ToDateTime(dataTable3.Rows[0]["OffTime"]).ToString(now.ToString("yyyy-MM-dd") + " HH:mm:ss"));
							}
							else
							{
								dictionary.Add("OffTime", t.ToString("yyyy-MM-dd HH:mm:ss"));
							}
						}
						if (!flag)
						{
							dictionary = this.GetNextTime(flag, true, now, num3, dictionary, num, guid, num2);
						}
					}
					else if (dataTable2.Rows.Count > 0)
					{
						dictionary = this.GetNextTime(flag, true, now, num3, dictionary, num, guid, num2);
					}
					else
					{
						dictionary.Add("BootTime", DateTime.Now.AddYears(1).ToString("yyyy-MM-dd HH:mm:ss"));
					}
					if (dataTable.Rows[0]["IsTest"].ToString() != "1")
					{
						ECB.API.Model.aspnet_Roles model = new ECB.API.BLL.aspnet_Roles().GetModel("ecb_Admin", num2);
						if (model != null)
						{
							DataTable listByRole = new ECB.API.BLL.aspnet_Membership().GetListByRole(model.RoleId);
							foreach (object obj in listByRole.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
								{
									string text3 = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
									if (!string.IsNullOrEmpty(text3))
									{
										ECB.API.Model.BM_Areas model2 = new ECB.API.BLL.BM_Areas().GetModel(1);
										bool flag2 = SmsManager.SendNoValidate(CodeTable.PaymentModule.Free, "异常开机提醒", model2, model2.UserId.ToString(), dataRow["UserId"].ToString(), dataRow["CName"].ToString(), text3, "班牌:" + dataTable.Rows[0]["Name"] + "异常开机,敬请注意!");
									}
								}
							}
						}
					}
				}
				else
				{
					dictionary.Add("BootTime", DateTime.Now.AddYears(1).ToString("yyyy-MM-dd HH:mm:ss"));
				}
				if (dictionary.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dictionary;
				}
			}
			else
			{
				actionResult.msg = "未获取到班牌编号";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00062ABC File Offset: 0x00060CBC
		private void getWeekRebootConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<RebootConfig> list = new List<RebootConfig>();
			Guid empty = Guid.Empty;
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(empty);
				if (this.model_ClassInfos != null)
				{
					for (int i = 1; i <= 7; i++)
					{
						DataTable dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
						{
							"ClassId='",
							this.model_ClassInfos.ID,
							"'  AND WeekId='",
							i,
							"' AND IsEnable=1"
						}), "GradeId,WeekId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							RebootConfig rebootConfig = new RebootConfig();
							rebootConfig.Week = i;
							if (!string.IsNullOrEmpty(dataTable.Rows[0]["BootTime"].ToString()))
							{
								rebootConfig.BootTime = Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString("HH:mm");
							}
							if (!string.IsNullOrEmpty(dataTable.Rows[0]["OffTime"].ToString()))
							{
								rebootConfig.OffTime = Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString("HH:mm");
							}
							list.Add(rebootConfig);
						}
						else
						{
							dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
							{
								"GradeId='",
								this.model_ClassInfos.GradeId,
								"'  AND WeekId='",
								i,
								"' AND IsEnable=1  AND ClassId='",
								Guid.Empty,
								"'"
							}), "GradeId,WeekId").Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								RebootConfig rebootConfig = new RebootConfig();
								rebootConfig.Week = i;
								if (!string.IsNullOrEmpty(dataTable.Rows[0]["BootTime"].ToString()))
								{
									rebootConfig.BootTime = Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString("HH:mm");
								}
								if (!string.IsNullOrEmpty(dataTable.Rows[0]["OffTime"].ToString()))
								{
									rebootConfig.OffTime = Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString("HH:mm");
								}
								list.Add(rebootConfig);
							}
						}
					}
					if (list.Count > 0)
					{
						actionResult.data = list;
						actionResult.code = true;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00062E6C File Offset: 0x0006106C
		private void editClassRebootConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<RebootConfig> list = new List<RebootConfig>();
			Guid empty = Guid.Empty;
			DateTime now = DateTime.Now;
			int num = 0;
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["rebootTime"];
			string text3 = context.Request.QueryString["offTime"];
			string text4 = context.Request.QueryString["week"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty) && !string.IsNullOrEmpty(text4) && int.TryParse(text4, out num))
			{
				if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text3))
				{
					this.model_ClassInfos = this.bll_ClassInfos.GetModel(empty);
					if (this.model_ClassInfos != null)
					{
						DataTable dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
						{
							"ClassId='",
							this.model_ClassInfos.ID,
							"' AND WeekId='",
							num,
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							ECB.API.Model.ecb_reboot_config ecb_reboot_config = new ECB.API.BLL.ecb_reboot_config().GetModel(new Guid(dataTable.Rows[0]["Id"].ToString()));
							if (!string.IsNullOrEmpty(text2))
							{
								ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + text2)));
							}
							if (!string.IsNullOrEmpty(text3))
							{
								ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + text3)));
							}
							ecb_reboot_config.IsEnable = 1;
							ecb_reboot_config.WeekId = num;
							if (new ECB.API.BLL.ecb_reboot_config().Update(ecb_reboot_config))
							{
								actionResult.msg = "修改成功！";
								actionResult.code = true;
							}
							else
							{
								actionResult.msg = "修改失败！";
								actionResult.code = false;
							}
						}
						else
						{
							ECB.API.Model.ecb_reboot_config ecb_reboot_config = new ECB.API.Model.ecb_reboot_config();
							ecb_reboot_config.Id = Guid.NewGuid();
							ecb_reboot_config.ColumnId = new int?(Convert.ToInt32(this.model_ClassInfos.SchoolId));
							ecb_reboot_config.ColumnPath = this.model_ClassInfos.SchoolColumnPath;
							ecb_reboot_config.GradeId = this.model_ClassInfos.GradeId;
							ecb_reboot_config.ClassId = this.model_ClassInfos.ID;
							if (!string.IsNullOrEmpty(text2))
							{
								ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + text2)));
							}
							else
							{
								dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
								{
									"GradeId='",
									this.model_ClassInfos.GradeId,
									"' AND WeekId='",
									num,
									"' AND ClassId='",
									Guid.Empty,
									"'"
								})).Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									ecb_reboot_config.BootTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + Convert.ToDateTime(dataTable.Rows[0]["BootTime"]).ToString("HH:mm"))));
								}
							}
							if (!string.IsNullOrEmpty(text3))
							{
								ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + text3)));
							}
							else
							{
								dataTable = this.bllInterface.GetList("*", "ecb_reboot_config", string.Concat(new object[]
								{
									"GradeId='",
									this.model_ClassInfos.GradeId,
									"' AND WeekId='",
									num,
									"' AND ClassId='",
									Guid.Empty,
									"'"
								})).Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									ecb_reboot_config.OffTime = new DateTime?(Convert.ToDateTime(now.ToString("yyyy-MM-dd " + Convert.ToDateTime(dataTable.Rows[0]["OffTime"]).ToString("HH:mm"))));
								}
							}
							ecb_reboot_config.IsEnable = 1;
							ecb_reboot_config.WeekId = num;
							if (new ECB.API.BLL.ecb_reboot_config().Add(ecb_reboot_config))
							{
								actionResult.msg = "修改成功！";
								actionResult.code = true;
							}
							else
							{
								actionResult.msg = "修改失败！";
								actionResult.code = false;
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00063410 File Offset: 0x00061610
		private void GetWebSorkct(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				DataTable brandsInfo = new ECB.API.BLL.ecb_classbrands().getBrandsInfo(id);
				if (brandsInfo.Rows.Count > 0)
				{
					DataTable dataTable = this.bllInterface.GetList(1, "[WebSorket],[Port]", "[ecb_WebSorket]", "[ColumnId]=" + brandsInfo.Rows[0]["columnid"] + "AND isenable=1", "").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						string arg = dataTable.Rows[0]["WebSorket"].ToString();
						context.Response.Write(arg + ":" + dataTable.Rows[0]["Port"]);
						return;
					}
				}
			}
			int num;
			if (int.TryParse(context.Request.QueryString["columnId"], out num))
			{
				DataTable dataTable = this.bllInterface.GetList(1, "[WebSorket],[Port]", "[ecb_WebSorket]", "[ColumnId]=" + num + "AND isenable=1", "").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					string arg = dataTable.Rows[0]["WebSorket"].ToString();
					context.Response.Write(arg + ":" + dataTable.Rows[0]["Port"]);
					return;
				}
			}
			context.Response.Write("");
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00063600 File Offset: 0x00061800
		public static bool ValidateIPAddress(string ipAddress)
		{
			Regex regex = new Regex("^((25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))\\.){3}(25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))$");
			return ipAddress != "" && regex.IsMatch(ipAddress.Trim());
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00063640 File Offset: 0x00061840
		private void SaveEcbInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["uid"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
				DataTable dataTable = ecb_classbrands.GetList(1, "SeriaNo='" + DataSecurity.FilterSqlKeyword(text).Trim() + "'", "Id").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					ECB.API.Model.ecb_classbrands model = ecb_classbrands.GetModel(new Guid(dataTable.Rows[0]["ID"].ToString()));
					Guid guid;
					if (Guid.TryParse(context.Request.QueryString["id"], out guid))
					{
						DataTable brandsInfo = ecb_classbrands.getBrandsInfo(guid);
						if (brandsInfo.Rows.Count > 0)
						{
							model.PlaceId = guid;
							DataTable dataTable2 = this.bll_ClassInfos.GetList(0, string.Format("PlaceId='{0}' and SchoolYear in (select SchoolYear from JC_TermInfos where SchoolColumnId={1} and IsCurrentTerm=1)", guid, brandsInfo.Rows[0]["ColumnId"]), "ClassTypeCode").Tables[0];
							if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["ID"].ToString() != "")
							{
								model.ClassId = new Guid(dataTable2.Rows[0]["ID"].ToString());
							}
							else
							{
								model.ClassId = Guid.Empty;
							}
							model.Name = brandsInfo.Rows[0]["Name"].ToString();
						}
					}
					int value;
					if (int.TryParse(context.Request.QueryString["brandType"], out value))
					{
						model.BrandsType = new int?(value);
					}
					if (ecb_classbrands.Update(model))
					{
						actionResult.code = true;
					}
				}
				else
				{
					actionResult.msg = "设备信息未绑定!";
				}
			}
			else
			{
				actionResult.msg = "设备编号有误!";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000638CC File Offset: 0x00061ACC
		private void GetEcbInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				DataTable brandsInfo = new ECB.API.BLL.ecb_classbrands().getBrandsInfo(id);
				if (brandsInfo.Rows.Count > 0)
				{
					actionResult.data = brandsInfo;
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00063964 File Offset: 0x00061B64
		private void CheckVersion(HttpContext context)
		{
			string s = "{\"code\":0,\"msg\":\"已是最新版本！\"}";
			try
			{
				Version v = new Version(context.Request.QueryString["version"]);
				string appid = context.Request.QueryString["appid"];
				string client = context.Request.QueryString["client"];
				string text = context.Request.QueryString["uid"];
				if (!string.IsNullOrEmpty(text))
				{
					ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
					ECB.API.Model.ecb_classbrands modelBySeriaNo = ecb_classbrands.GetModelBySeriaNo(DataSecurity.FilterSqlKeyword(text).Trim());
					if (modelBySeriaNo != null && modelBySeriaNo.Version != context.Request.QueryString["version"])
					{
						modelBySeriaNo.Version = context.Request.QueryString["version"];
						ecb_classbrands.Update(modelBySeriaNo);
					}
				}
				ECB.API.BLL.xy_app_version xy_app_version = new ECB.API.BLL.xy_app_version();
				int columnid;
				ECB.API.Model.xy_app_version model;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnid))
				{
					model = xy_app_version.GetModel(appid, client, columnid);
				}
				else
				{
					model = xy_app_version.GetModel(appid, client, 1);
				}
				if (model != null)
				{
					Version v2 = new Version(model.version);
					if (v2 > v)
					{
						s = string.Format("{{ \"code\": 1, \"version\": \"{0}\",\"title\": \"{1}\",\"note\":\"{2}\",\"url\": \"{3}\"}}", new object[]
						{
							model.version,
							model.title,
							model.note,
							model.url
						});
					}
				}
			}
			catch (Exception ex)
			{
				s = "{\"code\":-1,\"msg\":\"检查更新失败！\"}";
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00063B70 File Offset: 0x00061D70
		private void GetUpdateDetail(HttpContext context)
		{
			string s = "";
			string arg = "1";
			string arg2 = "获取数据成功！";
			string arg3 = "";
			try
			{
				string input = context.Request.QueryString["id"];
				ECB.API.BLL.xy_app_version xy_app_version = new ECB.API.BLL.xy_app_version();
				ECB.API.Model.xy_app_version model = xy_app_version.GetModel(Guid.Parse(input));
				if (model != null)
				{
					IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
					{
						DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
					};
					arg3 = JsonConvert.SerializeObject(model, Formatting.Indented, new JsonConverter[]
					{
						isoDateTimeConverter
					});
					s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"dt\":{2}}}", arg, arg2, arg3);
				}
				else
				{
					s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"dt\":\"{2}\"}}", arg, arg2, arg3);
				}
			}
			catch (Exception ex)
			{
				arg = "-1";
				arg2 = "错误：" + ex.Message.Replace("\r\n", "");
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"dt\":\"{2}\"}}", arg, arg2, arg3);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00063C94 File Offset: 0x00061E94
		private void GetEcbConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnid"], out columnId))
			{
				ECB.API.Model.ecb_config model = new ECB.API.BLL.ecb_config().GetModel(columnId);
				if (model != null)
				{
					actionResult.code = true;
					actionResult.data = model;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00063D10 File Offset: 0x00061F10
		private void GetClassBrande(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			int num = (int)DateTime.Now.DayOfWeek;
			int num2;
			if (int.TryParse(context.Request.QueryString["columnId"], out num2))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num2);
				if (curTerm != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId =(select TOP 1 ID from ecb_Record where TermId='",
						curTerm.ID,
						"') AND StaDate='",
						DateTime.Now.ToString("yyyy-MM-dd"),
						"' and EndDate is not null and Type=2"
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						num = (int)Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek;
					}
				}
			}
			if (num == 0)
			{
				num = 7;
			}
			int num3;
			Guid guid;
			if (int.TryParse(context.Request.QueryString["columnId"], out num2) && int.TryParse(context.Request.QueryString["brandsType"], out num3) && num3 == 1 && Guid.TryParse(context.Request.QueryString["gradeId"], out guid))
			{
				ECB.API.Model.JC_TermInfos curTerm2 = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num2);
				if (curTerm2 != null)
				{
					DataTable dataTable2 = new DataTable("dt");
					DataColumn column = new DataColumn("SeriaNo", Type.GetType("System.String"));
					DataColumn column2 = new DataColumn("DictText", Type.GetType("System.String"));
					DataColumn column3 = new DataColumn("TName", Type.GetType("System.String"));
					DataColumn column4 = new DataColumn("ClassName", Type.GetType("System.String"));
					DataColumn column5 = new DataColumn("nextSubjectName", Type.GetType("System.String"));
					DataColumn column6 = new DataColumn("isCurr", Type.GetType("System.String"));
					DataColumn column7 = new DataColumn("RoomName", Type.GetType("System.String"));
					dataTable2.Columns.Add(column);
					dataTable2.Columns.Add(column2);
					dataTable2.Columns.Add(column3);
					dataTable2.Columns.Add(column4);
					dataTable2.Columns.Add(column5);
					dataTable2.Columns.Add(column6);
					dataTable2.Columns.Add(column7);
					int num4 = 0;
					DataTable dataTable3 = this.bllInterface.GetList("CASE WHEN CONVERT(DATETIME, CONVERT(varchar(100), EndTime, 14))>=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14)) AND CONVERT(DATETIME, CONVERT(varchar(100), StartTime, 14))<=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14))  THEN 1 ELSE 0 END isCurr , *", "JC_TimetableConfig", string.Concat(new object[]
					{
						"TermID='",
						curTerm2.ID,
						"' AND Weekday=",
						num,
						" AND CONVERT(DATETIME, CONVERT(varchar(100), EndTime, 14)) >=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14))  "
					}), "Number").Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						num4 = Convert.ToInt32(dataTable3.Rows[0]["Number"].ToString());
						if (Convert.ToInt32(dataTable3.Rows[0]["isCurr"].ToString()) == 1)
						{
							num4++;
						}
					}
					DataTable dataTable4 = this.bllInterface.GetList("a.* , b.ClassName", "ecb_classbrands a left join JC_ClassInfos b on a.ClassId=b.ID ", string.Concat(new object[]
					{
						"a.BrandsType=1 and a.ColumnId='",
						num2,
						"' AND GradeId='",
						guid,
						"'"
					}), " OrderId").Tables[0];
					foreach (object obj in dataTable4.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable5 = this.bllInterface.GetList("DictText,TName,c.ClassName,a.Number,a.Weekday", " ecb_TimeTable a left join JC_TimetableConfig b on  b.Number = a.Number and b.Weekday = a.Weekday and a.TermID=b.TermID LEFT  JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.JC_Subjects d ON d.ClassId=a.ClassID AND d.SubjectCode=a.SubjectCode and d.StatusCode=1  LEFT JOIN dbo.Site_Dictionary e ON e.DictTypeId=28 AND e.DictValue=a.SubjectCode ", string.Concat(new object[]
						{
							" a.ColumnId=",
							num2,
							" and a.TermID='",
							curTerm2.ID,
							"' and  CONVERT(DATETIME, CONVERT(varchar(100), StartTime, 14)) <=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14)) AND CONVERT(DATETIME, CONVERT(varchar(100), EndTime, 14)) >=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14))  AND  a.Weekday=",
							num,
							" and  a.ClassId='",
							dataRow["ClassId"].ToString(),
							"' "
						}), "b.Weekday,b.Number").Tables[0];
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2["ClassName"] = dataRow["ClassName"].ToString();
						dataRow2["SeriaNo"] = dataRow["SeriaNo"].ToString();
						dataRow2["nextSubjectName"] = null;
						dataRow2["isCurr"] = null;
						if (dataTable3.Rows.Count > 0)
						{
							dataRow2["isCurr"] = dataTable3.Rows[0]["isCurr"].ToString();
						}
						dataRow2["RoomName"] = null;
						if (dataTable5.Rows.Count > 0)
						{
							dataRow2["DictText"] = dataTable5.Rows[0]["DictText"].ToString();
							dataRow2["TName"] = dataTable5.Rows[0]["TName"].ToString();
						}
						else
						{
							if (dataTable3.Rows.Count > 0 && Convert.ToInt32(dataTable3.Rows[0]["isCurr"].ToString()) == 1)
							{
								DataTable dataTable6 = this.bllInterface.GetList("RoomName", "ecb_TimeTable a left join ecb_FunctionRoom b on a.PlaceId=b.ID", string.Concat(new object[]
								{
									"a.TermID='",
									curTerm2.ID,
									"' and a.ClassId='",
									dataRow["ClassId"].ToString(),
									"' and  Weekday='",
									num,
									"' and Number='",
									num4,
									"'"
								})).Tables[0];
								if (dataTable6.Rows.Count > 0)
								{
									dataRow2["RoomName"] = "当前课程在" + dataTable6.Rows[0]["RoomName"].ToString() + "上课";
								}
								else
								{
									dataRow2["RoomName"] = "当前没有课程！";
								}
							}
							dataRow2["DictText"] = null;
							dataRow2["TName"] = null;
						}
						DataTable dataTable7 = this.bllInterface.GetList("DictText", "ecb_TimeTable a LEFT JOIN dbo.JC_Subjects d ON d.ClassId=a.ClassID AND d.SubjectCode=a.SubjectCode and d.StatusCode=1  LEFT JOIN dbo.Site_Dictionary e ON e.DictTypeId=28 AND e.DictValue=a.SubjectCode", string.Concat(new object[]
						{
							"a.TermID='",
							curTerm2.ID,
							"' and a.ClassId='",
							dataRow["ClassId"].ToString(),
							"' and  Weekday='",
							num,
							"' and Number='",
							num4,
							"'"
						})).Tables[0];
						if (dataTable7.Rows.Count > 0)
						{
							dataRow2["nextSubjectName"] = dataTable7.Rows[0]["DictText"].ToString();
						}
						dataTable2.Rows.Add(dataRow2);
					}
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = dataTable2;
					}
				}
			}
			else if (int.TryParse(context.Request.QueryString["columnId"], out num2) && int.TryParse(context.Request.QueryString["brandsType"], out num3) && num3 == 2)
			{
				ECB.API.Model.JC_TermInfos curTerm2 = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num2);
				if (curTerm2 != null)
				{
					DataTable dataTable2 = new DataTable("dt");
					DataColumn column7 = new DataColumn("RoomName", Type.GetType("System.String"));
					DataColumn column = new DataColumn("SeriaNo", Type.GetType("System.String"));
					DataColumn column2 = new DataColumn("DictText", Type.GetType("System.String"));
					DataColumn column3 = new DataColumn("TName", Type.GetType("System.String"));
					DataColumn column4 = new DataColumn("ClassName", Type.GetType("System.String"));
					dataTable2.Columns.Add(column7);
					dataTable2.Columns.Add(column);
					dataTable2.Columns.Add(column2);
					dataTable2.Columns.Add(column3);
					dataTable2.Columns.Add(column4);
					DataTable dataTable8 = this.bllInterface.GetList("a.* , b.RoomName", "ecb_classbrands a left join ecb_FunctionRoom b on a.PlaceId=b.PlaceId ", "a.BrandsType=2 and a.ColumnId='" + num2 + "'", " RoomName").Tables[0];
					foreach (object obj2 in dataTable8.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						DataTable dataTable5 = this.bllInterface.GetList("d.SubjectCode,DictText,TName,c.ClassName", " ecb_TimeTable a left join JC_TimetableConfig b on b.Number = a.Number and b.Weekday = a.Weekday and a.TermID=b.TermID LEFT  JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID LEFT JOIN dbo.JC_Subjects d ON d.ClassId=a.ClassID AND d.SubjectCode=a.SubjectCode and d.StatusCode=1  LEFT JOIN dbo.Site_Dictionary e ON e.DictTypeId=28 AND e.DictValue=a.SubjectCode ", string.Concat(new object[]
						{
							" a.ColumnId=",
							num2,
							" and a.TermID='",
							curTerm2.ID,
							"' and  CONVERT(DATETIME, CONVERT(varchar(100), StartTime, 14)) <=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14)) AND CONVERT(DATETIME, CONVERT(varchar(100), EndTime, 14)) >=CONVERT(DATETIME, CONVERT(varchar(100), GETDATE(), 14))  AND  a.Weekday=",
							num,
							" and  a.PlaceId='",
							dataRow["ClassId"].ToString(),
							"' "
						}), "b.Weekday,b.Number").Tables[0];
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2["RoomName"] = dataRow["RoomName"].ToString();
						dataRow2["SeriaNo"] = dataRow["SeriaNo"].ToString();
						if (dataTable5.Rows.Count > 0)
						{
							dataRow2["DictText"] = dataTable5.Rows[0]["DictText"].ToString();
							dataRow2["TName"] = dataTable5.Rows[0]["TName"].ToString();
							dataRow2["ClassName"] = dataTable5.Rows[0]["ClassName"].ToString();
						}
						else
						{
							dataRow2["DictText"] = null;
							dataRow2["TName"] = null;
							dataRow2["ClassName"] = null;
						}
						dataTable2.Rows.Add(dataRow2);
					}
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = dataTable2;
					}
				}
			}
			else if (int.TryParse(context.Request.QueryString["columnId"], out num2))
			{
				DataTable dataTable9 = this.bllInterface.GetList("*", "dbo.ecb_classbrands", "ColumnId=" + num2 + " AND BrandsType<4 ", "BrandsType").Tables[0];
				string text = "";
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				foreach (object obj3 in dataTable9.Rows)
				{
					DataRow dataRow = (DataRow)obj3;
					text = text + dataRow["SeriaNo"].ToString() + "|";
					if (dataRow["BrandsType"].ToString() == "1")
					{
						num5++;
					}
					if (dataRow["BrandsType"].ToString() == "2")
					{
						num6++;
					}
					if (dataRow["BrandsType"].ToString() == "3")
					{
						num7++;
					}
				}
				if (text.Length > 0)
				{
					actionResult.obj = text.Substring(0, text.Length - 1);
					actionResult.obj1 = num5;
					actionResult.obj2 = num6;
					actionResult.obj3 = num7;
				}
				actionResult.data = dataTable9;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00064BB0 File Offset: 0x00062DB0
		private void DeleteEcbBySeriaNo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["seriaNo"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.ecb_classbrands modelBySeriaNo = this.bll_classbrands.GetModelBySeriaNo(text);
				if (modelBySeriaNo != null)
				{
					this.bll_classbrands.ResetBySeriaNo(text);
					actionResult.code = true;
				}
				else
				{
					actionResult.msg = "没有获取到班牌绑定信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00064C44 File Offset: 0x00062E44
		private void CheckAuth(HttpContext context)
		{
			int num = 0;
			string text = context.Request.QueryString["webUrl"];
			string text2 = context.Request.QueryString["uid"];
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			if (int.TryParse(context.Request.QueryString["columnId"], out num) && !string.IsNullOrEmpty(text))
			{
				try
				{
					if (!string.IsNullOrEmpty(text2) && this.bll_classbrands.GetRecordCount(string.Concat(new object[]
					{
						"ColumnId=",
						num,
						" AND SeriaNo='",
						DataSecurity.FilteSQLStr(text2),
						"'"
					})) == 0)
					{
						actionResult.msg = "设备信息未绑定";
						context.Response.Write(JsonConvert.SerializeObject(actionResult));
						return;
					}
					text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
					bool flag = false;
					string text3 = DESEncrypt.Encrypt(text, "Xue@Yun%66");
					ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
					ECB.API.Model.JC_Config model = jc_Config.GetModel(num, text3);
					string text4;
					if (model != null)
					{
						if (string.IsNullOrWhiteSpace(model.AuthResult))
						{
							flag = true;
						}
						else
						{
							text4 = DESEncrypt.Decrypt(model.AuthResult, "Xue@Yun%66");
							if (string.IsNullOrWhiteSpace(text4))
							{
								flag = true;
							}
							else
							{
								JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
								AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text4);
								if (DateTime.Now > authResult.NextAuthTime)
								{
									flag = true;
								}
							}
						}
					}
					else
					{
						ECB.API.Model.BM_Areas model2 = new ECB.API.BLL.BM_Areas().GetModel(num);
						model = jc_Config.GetModel(model2.ColumnPath, text3);
						if (model == null)
						{
							actionResult.msg = "配置信息不存在或错误";
							context.Response.Write(JsonConvert.SerializeObject(actionResult));
							return;
						}
						if (string.IsNullOrWhiteSpace(model.AuthResult))
						{
							flag = true;
						}
						else
						{
							text4 = DESEncrypt.Decrypt(model.AuthResult, "Xue@Yun%66");
							if (string.IsNullOrWhiteSpace(text4))
							{
								flag = true;
							}
							else
							{
								JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
								AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text4);
								if (DateTime.Now > authResult.NextAuthTime)
								{
									flag = true;
								}
							}
						}
					}
					try
					{
						if (model.RegisterCode.Length != 80)
						{
							actionResult.msg = "授权码不合法！";
							context.Response.Write(JsonConvert.SerializeObject(actionResult));
							return;
						}
						DESEncrypt.Decrypt(model.RegisterCode, "Xue@Yun%66*taozhi");
					}
					catch
					{
						actionResult.msg = "授权码不合法！";
						context.Response.Write(JsonConvert.SerializeObject(actionResult));
						return;
					}
					if (flag)
					{
						RequestHelper requestHelper = new RequestHelper();
						string url = "http://api.jxncxy.com/api/auth.ashx";
						string transData = string.Format("action=AuthLicense&DomainName={0}&LicenseKey={1}&UserIP={2}&UserName={3}&Remarks={4}", new object[]
						{
							text3,
							model.RegisterCode,
							context.Request.UserHostAddress,
							"",
							""
						});
						string authResult2 = requestHelper.RequestWithPost(url, transData, "application/x-www-form-urlencoded");
						model.AuthResult = authResult2;
						jc_Config.Update(model);
					}
					text4 = DESEncrypt.Decrypt(model.AuthResult, "Xue@Yun%66");
					if (!string.IsNullOrWhiteSpace(text4))
					{
						JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
						AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text4);
						string status = authResult.status;
						if (status != null)
						{
							if (status == "1")
							{
								if (authResult.IsExpire == 1)
								{
									if (authResult.ExpireDo == 2)
									{
										actionResult.code = true;
										actionResult.msg = authResult.ExpireContent;
									}
									else if (authResult.ExpireDo == 1)
									{
										actionResult.msg = authResult.ExpireContent;
									}
								}
								else
								{
									actionResult.code = true;
									actionResult.msg = "";
								}
								goto IL_4DA;
							}
							if (status == "2")
							{
								actionResult.msg = "已暂停服务";
								goto IL_4DA;
							}
							if (status == "3")
							{
								actionResult.msg = authResult.Remarks;
								goto IL_4DA;
							}
						}
						actionResult.msg = authResult.msg;
						IL_4DA:;
					}
					else
					{
						actionResult.msg = "获取LicenseKey认证失败";
					}
				}
				catch (Exception ex)
				{
					actionResult.msg = "LicenseKey认证出现错误：" + ex.Message;
				}
			}
			else
			{
				actionResult.msg = "认证参数非法";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000651B8 File Offset: 0x000633B8
		private void GetClassBrandInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["seriaNo"].ToString();
			string text2 = context.Request.QueryString["url"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.ecb_classbrands modelBySeriaNo = this.bll_classbrands.GetModelBySeriaNo(text);
				if (modelBySeriaNo != null)
				{
					actionResult.code = true;
					actionResult.data = modelBySeriaNo;
					DataTable dataTable = this.bll_classbrands.getUpFindWebUrl(modelBySeriaNo.ColumnPath, text2.Replace("http://", "")).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						string text3 = dataTable.Rows[0]["DomainName"].ToString();
						if (!string.IsNullOrEmpty(text3))
						{
							text3 = DESEncrypt.Decrypt(text3, "Xue@Yun%66");
							actionResult.obj = text3;
							actionResult.obj1 = dataTable.Rows[0]["AreaId"].ToString();
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "webUrl为空";
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "通过ColumnPath没有找到webUrl";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "没有获取到班牌绑定信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00065354 File Offset: 0x00063554
		private void getBrandeStatus(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string value = context.Request.QueryString["columnId"].ToString();
			string text = context.Request.QueryString["webUrl"];
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(Convert.ToInt32(value));
				if (model != null)
				{
					text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
					string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
					ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
					ECB.API.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnPath, domainName);
					string text2 = "";
					if (model2 != null && !string.IsNullOrEmpty(model2.SchoolIds))
					{
						string[] array = model2.SchoolIds.Split(new char[]
						{
							','
						});
						foreach (string str in array)
						{
							text2 = text2 + "'" + str + "',";
						}
						if (text2 != "")
						{
							text2 = text2.Substring(0, text2.Length - 1);
						}
						int recordCount = this.bll_classbrands.GetRecordCount("ColumnId in(" + text2 + ") AND BrandsType IN (1,2,3)");
						int recordCount2 = this.bll_classbrands.GetRecordCount("ColumnId in(" + text2 + ")  AND IsOnline=1  AND BrandsType IN (1,2,3)");
						int recordCount3 = this.bll_classbrands.GetRecordCount("ColumnId in(" + text2 + ")  AND IsOnline=0  AND BrandsType IN (1,2,3)");
						string text3 = string.Concat(new object[]
						{
							"{\"all\":\"",
							recordCount,
							"\",\"Online\":\"",
							recordCount2,
							"\",\"Offline\":\"",
							recordCount3,
							"\"}"
						});
						context.Response.Write(text3.ToString());
					}
				}
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000655A0 File Offset: 0x000637A0
		private void ecbStatistics(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["ColumnId"];
			string text = context.Request.QueryString["webUrl"];
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string str = "";
			decimal num = 0m;
			int areaId;
			if (int.TryParse(s, out areaId) && !string.IsNullOrEmpty(text))
			{
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(areaId, domainName);
				string text6 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str2 in array)
					{
						text6 = text6 + "'" + str2 + "',";
					}
					if (text6 != "")
					{
						text6 = text6.Substring(0, text6.Length - 1);
					}
					string text7 = context.Request.QueryString["BrandsType"];
					text7 = ((!string.IsNullOrEmpty(text7)) ? (" and BrandsType=" + text7) : string.Concat(new object[]
					{
						" and BrandsType in (",
						1,
						",",
						2,
						",",
						3,
						")"
					}));
					string text8 = "a.ColumnId,COUNT(1) as orderall";
					object obj = text8;
					text8 = string.Concat(new object[]
					{
						obj,
						",(select COUNT(Id) from ecb_classbrands v where BrandsType=",
						1,
						" and v.ColumnId=a.ColumnId) as order1"
					});
					obj = text8;
					text8 = string.Concat(new object[]
					{
						obj,
						",(select COUNT(Id) from ecb_classbrands v where BrandsType=",
						2,
						" and v.ColumnId=a.ColumnId) as order2"
					});
					obj = text8;
					text8 = string.Concat(new object[]
					{
						obj,
						",(select COUNT(Id) from ecb_classbrands v where BrandsType=",
						3,
						" and v.ColumnId=a.ColumnId) as order3"
					});
					string text9 = string.Concat(new object[]
					{
						" a.ColumnId IN ( ",
						text6,
						") and BrandsType in (",
						1,
						",",
						2,
						",",
						3,
						")"
					});
					text9 += " group by a.ColumnId order by ";
					if (!string.IsNullOrEmpty(context.Request.QueryString["BrandsType"]))
					{
						if (int.Parse(context.Request.QueryString["BrandsType"]) == 1)
						{
							text9 += " order1 desc,a.ColumnId ";
						}
						if (int.Parse(context.Request.QueryString["BrandsType"]) == 2)
						{
							text9 += " order2 desc,a.ColumnId ";
						}
						if (int.Parse(context.Request.QueryString["BrandsType"]) == 3)
						{
							text9 += " order3 desc,a.ColumnId ";
						}
					}
					else
					{
						text9 += " orderall desc,a.ColumnId ";
					}
					DataTable dataTable = this.bllInterface.GetList(text8, "ecb_classbrands a", text9).Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						int num2 = (int)dataRow["ColumnId"];
						ECB.API.Model.BM_Areas model2 = new ECB.API.BLL.BM_Areas().GetModel(num2);
						if (model2 != null)
						{
							text2 = text2 + "\"" + model2.AreaName + "\",";
							DataTable dataTable2 = this.bllInterface.GetList("max(BrandsType) as BrandsType,max(IsOnline) as IsOnline,max(isnull(OnlineTime,0)) as OnlineTime", "ecb_classbrands", string.Concat(new object[]
							{
								"ColumnId=",
								num2,
								text7,
								" GROUP BY SeriaNo"
							})).Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								text3 = text3 + dataTable2.Select("IsOnline=1").Count<DataRow>() + ",";
								text4 = text4 + dataTable2.Select("IsOnline=0").Count<DataRow>() + ",";
								text5 = text5 + (decimal)dataTable2.Compute("sum(OnlineTime)", "true") + ",";
								num += (decimal)dataTable2.Compute("sum(OnlineTime)", "true");
							}
							else
							{
								text5 += "0,";
								text3 += "0,";
								text4 += "0,";
							}
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"{\"schooldata\":[",
					this.Substring(text2),
					"],\"startdata\":[",
					this.Substring(text3),
					"],\"enddata\":[",
					this.Substring(text4),
					"],\"startHour\":[",
					this.Substring(text5),
					"],\"code\":1,\"totalStartHour\":",
					num,
					"}"
				}));
			}
			else
			{
				stringBuilder.Append("{\"xdata\":[],\"ydata\":[],\"code\":\"" + str + "\"}");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00065C94 File Offset: 0x00063E94
		public string Substring(string _text)
		{
			string text = _text;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00065CC8 File Offset: 0x00063EC8
		private void GetEcbInfoBySeriaNo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["seriaNo"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.ecb_classbrands modelBySeriaNo = this.bll_classbrands.GetModelBySeriaNo(text);
				if (modelBySeriaNo != null)
				{
					actionResult.code = true;
					actionResult.data = modelBySeriaNo;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "没有获取到班牌绑定信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x040001E4 RID: 484
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040001E5 RID: 485
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x040001E6 RID: 486
		private ECB.API.BLL.ecb_classbrands bll_classbrands = new ECB.API.BLL.ecb_classbrands();

		// Token: 0x040001E7 RID: 487
		private ECB.API.BLL.ecb_reboot_time bll_reboot_time = new ECB.API.BLL.ecb_reboot_time();

		// Token: 0x040001E8 RID: 488
		private ECB.API.BLL.ecb_reboot_rule bll_reboot_rule = new ECB.API.BLL.ecb_reboot_rule();

		// Token: 0x040001E9 RID: 489
		private ECB.API.BLL.ecb_reboot_once bll_reboot_once = new ECB.API.BLL.ecb_reboot_once();

		// Token: 0x040001EA RID: 490
		private Interface bllInterface = new Interface();
	}
}
