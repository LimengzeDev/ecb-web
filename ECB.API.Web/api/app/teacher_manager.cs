using System;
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
	// Token: 0x02000057 RID: 87
	public class teacher_manager : IHttpHandler
	{
		// Token: 0x060003AD RID: 941 RVA: 0x0004A1F8 File Offset: 0x000483F8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getTeacherModel"))
				{
					if (!(text2 == "updateTeacherInfo"))
					{
						if (text2 == "getTeacherInfo")
						{
							this.GetTeacherInfo(context);
						}
					}
					else
					{
						this.updateTeacherInfo(context);
					}
				}
				else
				{
					this.getTeacherModel(context);
				}
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0004A490 File Offset: 0x00048690
		private void GetTeacherInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid guid = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out guid);
			string text = context.Request.QueryString["userNo"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
				guid = userInfos.GetModelByUserNo(text).UserID;
			}
			if (guid != Guid.Empty)
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
				if (model != null)
				{
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string cname = model.CName;
					string photo = "";
					if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(configString + model.Photo))
					{
						photo = model.Photo;
					}
					string duty = string.Empty;
					ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
					ECB.API.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(model.UserId);
					if (modelByUserId != null)
					{
						duty = modelByUserId.UserTypeName;
					}
					actionResult.code = true;
					actionResult.data = new
					{
						UserId = guid,
						CName = cname,
						Photo = photo,
						Duty = duty
					};
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0004A5F0 File Offset: 0x000487F0
		private void getTeacherModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				DataTable dataTable = this.bll_UserInfos_Summarys.GetTNameList(" a.UserId='" + empty + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到教师信息";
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

		// Token: 0x060003B0 RID: 944 RVA: 0x0004A6F4 File Offset: 0x000488F4
		private void updateTeacherInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["id"];
			string userSummary = context.Request.Form["userSummary"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				this.model_UserInfos_Summarys = this.bll_UserInfos_Summarys.GetModel(new Guid(text));
				if (model != null)
				{
					if (this.model_UserInfos_Summarys != null)
					{
						this.model_UserInfos_Summarys.UserSummary = userSummary;
						this.model_UserInfos_Summarys.CreateDate = new DateTime?(DateTime.Now);
						if (this.bll_UserInfos_Summarys.Update(this.model_UserInfos_Summarys))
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
						this.model_UserInfos_Summarys = new ECB.API.Model.UserInfos_Summarys();
						this.model_UserInfos_Summarys.UserId = new Guid(text);
						this.model_UserInfos_Summarys.UserSummary = userSummary;
						this.model_UserInfos_Summarys.CreateDate = new DateTime?(DateTime.Now);
						if (this.bll_UserInfos_Summarys.Add(this.model_UserInfos_Summarys))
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
					actionResult.msg = "未获取到信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0004A8B8 File Offset: 0x00048AB8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400019A RID: 410
		private ECB.API.Model.UserInfos_Summarys model_UserInfos_Summarys = new ECB.API.Model.UserInfos_Summarys();

		// Token: 0x0400019B RID: 411
		private ECB.API.BLL.UserInfos_Summarys bll_UserInfos_Summarys = new ECB.API.BLL.UserInfos_Summarys();
	}
}
