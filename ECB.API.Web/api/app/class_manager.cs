using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000008 RID: 8
	public class class_manager : IHttpHandler
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getTeacherClass"))
				{
					if (!(text2 == "getModel"))
					{
						if (!(text2 == "updateExtInfo"))
						{
							if (text2 == "GetMyTeacherClass")
							{
								this.GetMyTeacherClass(context);
							}
						}
						else
						{
							this.UpdateClassExtInfo(context);
						}
					}
					else
					{
						this.GetClassModel(context);
					}
				}
				else
				{
					this.GetTeacherClass(context);
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000CB70 File Offset: 0x0000AD70
		private void GetMyTeacherClass(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num = 0;
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			string text2 = context.Request.QueryString["userName"];
			if (!string.IsNullOrEmpty(text2) && num > 0)
			{
				DataSet teachClass = new ECB.API.BLL.JC_Subjects().GetTeachClass(num, text2, "");
				if (teachClass != null && teachClass.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = teachClass.Tables[0];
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

		// Token: 0x06000074 RID: 116 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		private void GetTeacherClass(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num = 0;
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			string text2 = context.Request.QueryString["userName"];
			if (!string.IsNullOrEmpty(text2) && num > 0)
			{
				DataSet classList = this.bll_class.GetClassList(num, text2);
				if (classList != null && classList.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = classList.Tables[0];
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

		// Token: 0x06000075 RID: 117 RVA: 0x0000CDE4 File Offset: 0x0000AFE4
		private void GetClassModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_class.GetModel(empty);
				if (model != null)
				{
					actionResult.code = true;
					actionResult.data = model;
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

		// Token: 0x06000076 RID: 118 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		private void UpdateClassExtInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["userId"];
			string aliasName = context.Request.Form["aliasName"];
			string classMotto = context.Request.Form["classMotto"];
			string classDesc = context.Request.Form["classDesc"];
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text2));
				ECB.API.Model.JC_ClassInfos model2 = this.bll_class.GetModel(new Guid(text));
				if (model != null && model2 != null)
				{
					model2.AliasName = aliasName;
					model2.ClassMotto = classMotto;
					model2.ClassDesc = classDesc;
					if (this.bll_class.Update(model2))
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000D028 File Offset: 0x0000B228
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000028 RID: 40
		private ECB.API.BLL.JC_ClassInfos bll_class = new ECB.API.BLL.JC_ClassInfos();
	}
}
