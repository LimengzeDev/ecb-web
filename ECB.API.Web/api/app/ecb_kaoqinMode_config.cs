using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200001C RID: 28
	public class ecb_kaoqinMode_config : IHttpHandler
	{
		// Token: 0x0600014E RID: 334 RVA: 0x0001CECC File Offset: 0x0001B0CC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "add"))
					{
						if (!(text2 == "getModel"))
						{
							if (!(text2 == "getAttendanceMode"))
							{
								if (text2 == "GetkqModelList")
								{
									this.GetkqModelList(context);
								}
							}
							else
							{
								this.GetAttendanceMode(context);
							}
						}
						else
						{
							this.GetkqModeModel(context);
						}
					}
					else
					{
						this.AddkqMode(context);
					}
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001CF64 File Offset: 0x0001B164
		private void AddkqMode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["ID"];
			string attendanceMode = context.Request.QueryString["kqModeCode"];
			string enableAttedanceMode = context.Request.QueryString["EnablekqModeCode"];
			string inClassTitle = context.Request.QueryString["InClassTitle"];
			string testTitle = context.Request.QueryString["TestTitle"];
			string afterSchoolBanner = context.Request.QueryString["AfterSchoolBanner"];
			string a = context.Request.QueryString["state"];
			string s = context.Request.QueryString["num"];
			string text3 = context.Request.QueryString["RedFlagCount"];
			string s2 = context.Request.QueryString["timeSpan"];
			string teaWorkTime = context.Request.QueryString["teaWorkTime"];
			string a2 = context.Request.QueryString["isSchoolkq"];
			string s3 = context.Request.QueryString["videoType"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					try
					{
						ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
						ECB.API.Model.ecb_config ecb_config = new ECB.API.Model.ecb_config();
						if (text2 != "")
						{
							ecb_config = this.bll_config.GetModel(new Guid(text2));
						}
						ecb_config.ColumnId = model2.ColumnID;
						ecb_config.ColumnPath = model2.ColumnPath;
						ecb_config.AttendanceMode = attendanceMode;
						ecb_config.EnableAttedanceMode = enableAttedanceMode;
						ecb_config.InClassTitle = inClassTitle;
						ecb_config.TestTitle = testTitle;
						ecb_config.AfterSchoolBanner = afterSchoolBanner;
						ecb_config.RedFlagCount = new int?((!string.IsNullOrEmpty(text3)) ? int.Parse(text3) : 1);
						if (a == "true")
						{
							ecb_config.IsContinuousSignOnce = new int?(1);
						}
						else
						{
							ecb_config.IsContinuousSignOnce = new int?(0);
						}
						ecb_config.StartPoint = new int?(int.Parse(s));
						ecb_config.TimeSpan = new int?(int.Parse(s2));
						ecb_config.TeaWorkTime = teaWorkTime;
						if (a2 == "true")
						{
							ecb_config.IsArriveSchoolAttendance = 1;
						}
						else
						{
							ecb_config.IsArriveSchoolAttendance = 0;
						}
						ecb_config.VideoType = new int?(int.Parse(s3));
						if (text2 != "")
						{
							if (this.bll_config.Update(ecb_config))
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
						else if (this.bll_config.Add(ecb_config))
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
					catch (Exception ex)
					{
						actionResult.code = false;
						actionResult.msg = ex.StackTrace;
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

		// Token: 0x06000150 RID: 336 RVA: 0x0001D370 File Offset: 0x0001B570
		private void GetAttendanceMode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = this.bll_Dictionary.GetList("DictTypeId='93'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "1";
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

		// Token: 0x06000151 RID: 337 RVA: 0x0001D418 File Offset: 0x0001B618
		private void GetkqModelList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = this.bll_Dictionary.GetList("DictTypeId='93'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				List<ecb_kaoqinMode_config.CollapseEntity> list = new List<ecb_kaoqinMode_config.CollapseEntity>();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					ecb_kaoqinMode_config.CollapseEntity item = new ecb_kaoqinMode_config.CollapseEntity
					{
						id = dataRow["DictValue"].ToString(),
						name = dataRow["DictText"].ToString(),
						parentId = "0"
					};
					list.Add(item);
				}
				actionResult.code = true;
				actionResult.data = list;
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

		// Token: 0x06000152 RID: 338 RVA: 0x0001D57C File Offset: 0x0001B77C
		private void GetkqModeModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataTable dataTable = this.bll_config.GetConfigList("ColumnId=" + text.ToString()).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
					actionResult.obj = this.bll_config.GetClassCount(columnId).Tables[0].Rows[0][0].ToString();
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "1";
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0001D6BC File Offset: 0x0001B8BC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008A RID: 138
		private ECB.API.BLL.ecb_config bll_config = new ECB.API.BLL.ecb_config();

		// Token: 0x0400008B RID: 139
		private ECB.API.BLL.Site_Dictionary bll_Dictionary = new ECB.API.BLL.Site_Dictionary();

		// Token: 0x0200001D RID: 29
		private class CollapseEntity
		{
			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000155 RID: 341 RVA: 0x0001D6F0 File Offset: 0x0001B8F0
			// (set) Token: 0x06000156 RID: 342 RVA: 0x0001D707 File Offset: 0x0001B907
			public string name { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x06000157 RID: 343 RVA: 0x0001D710 File Offset: 0x0001B910
			// (set) Token: 0x06000158 RID: 344 RVA: 0x0001D727 File Offset: 0x0001B927
			public string id { get; set; }

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000159 RID: 345 RVA: 0x0001D730 File Offset: 0x0001B930
			// (set) Token: 0x0600015A RID: 346 RVA: 0x0001D747 File Offset: 0x0001B947
			public string parentId { get; set; }

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x0600015B RID: 347 RVA: 0x0001D750 File Offset: 0x0001B950
			// (set) Token: 0x0600015C RID: 348 RVA: 0x0001D767 File Offset: 0x0001B967
			public string path { get; set; }

			// Token: 0x0400008C RID: 140
			public List<ecb_kaoqinMode_config.CollapseEntity> childs = new List<ecb_kaoqinMode_config.CollapseEntity>();
		}
	}
}
