using System;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000052 RID: 82
	public class student_manager : IHttpHandler
	{
		// Token: 0x06000368 RID: 872 RVA: 0x00044508 File Offset: 0x00042708
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getStudentModel"))
				{
					if (!(text2 == "updateStudentInfo"))
					{
						if (text2 == "getStudentInfo")
						{
							this.GetStudentInfo(context);
						}
					}
					else
					{
						this.updateStudentInfo(context);
					}
				}
				else
				{
					this.getStudentModel(context);
				}
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0004457C File Offset: 0x0004277C
		private void getStudentModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				this.model_Student = this.bll_Student.GetModel(empty);
				if (this.model_Student != null)
				{
					actionResult.code = true;
					actionResult.data = this.model_Student;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到班级信息";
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

		// Token: 0x0600036A RID: 874 RVA: 0x00044660 File Offset: 0x00042860
		private void updateStudentInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["id"];
			string selfIntroduction = context.Request.Form["selfIntroduction"];
			string motto = context.Request.Form["studentMotto"];
			string hobby = context.Request.Form["hobby"];
			string g = context.Request.Form["UserId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				this.model_Student = this.bll_Student.GetModel(new Guid(text));
				if (model != null && this.model_Student != null)
				{
					this.model_Student.SelfIntroduction = selfIntroduction;
					this.model_Student.Motto = motto;
					this.model_Student.Hobby = hobby;
					this.model_Student.CreateUserId = new Guid(g);
					this.model_Student.CreateDate = new DateTime?(DateTime.Now);
					if (this.bll_Student.Update(this.model_Student))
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
					actionResult.msg = "未获取到信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000449B8 File Offset: 0x00042BB8
		private void GetStudentInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out empty);
			if (empty != Guid.Empty)
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(empty);
				if (model != null)
				{
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string cname = model.CName;
					string photo = "";
					if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(configString + model.Photo))
					{
						photo = model.Photo;
					}
					string className = string.Empty;
					this.model_Student = this.bll_Student.GetModel(empty);
					ECB.API.Model.JC_ClassInfos model2 = this.bll_ClassInfo.GetModel(this.model_Student.ClassID);
					if (model2 != null)
					{
						className = model2.ClassName;
					}
					actionResult.code = true;
					actionResult.data = new
					{
						CName = cname,
						Photo = photo,
						ClassName = className
					};
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00044AF0 File Offset: 0x00042CF0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400017E RID: 382
		private ECB.API.Model.JC_StudentInfos model_Student = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x0400017F RID: 383
		private ECB.API.BLL.JC_StudentInfos bll_Student = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000180 RID: 384
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfo = new ECB.API.BLL.JC_ClassInfos();
	}
}
