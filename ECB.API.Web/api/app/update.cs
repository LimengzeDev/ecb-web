using System;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005B RID: 91
	public class update : IHttpHandler
	{
		// Token: 0x060003CF RID: 975 RVA: 0x0004D684 File Offset: 0x0004B884
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "check"))
				{
					if (!(text2 == "GetUpdateDetail"))
					{
						if (text2 == "UpdateMsgStatus")
						{
							this.UpdateMsgStatus(context);
						}
					}
					else
					{
						this.GetUpdateDetail(context);
					}
				}
				else
				{
					this.check(context);
				}
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0004D6F8 File Offset: 0x0004B8F8
		private void check(HttpContext context)
		{
			string s = "{\"code\":false,\"msg\":\"已是最新版本！\"}";
			try
			{
				Version v = new Version(context.Request.QueryString["version"]);
				string appid = context.Request.QueryString["appid"];
				string client = context.Request.QueryString["client"];
				ECB.API.BLL.xy_app_version xy_app_version = new ECB.API.BLL.xy_app_version();
				ECB.API.Model.xy_app_version model = xy_app_version.GetModel(appid, client, 1);
				if (model != null)
				{
					Version v2 = new Version(model.version);
					if (v2 > v)
					{
						s = string.Format("{{ \"code\": true, \"version\": \"{0}\",\"title\": \"{1}\",\"note\":\"{2}\",\"url\": \"{3}\"}}", new object[]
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
				s = "{\"code\":false,\"msg\":\"检查更新失败！\"}";
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0004D818 File Offset: 0x0004BA18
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

		// Token: 0x060003D2 RID: 978 RVA: 0x0004D93C File Offset: 0x0004BB3C
		public void UpdateMsgStatus(HttpContext context)
		{
			string arg = "0";
			string arg2 = "处理失败！";
			string arg3 = "";
			try
			{
				string text = context.Request.Form["ids"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.TrimEnd(new char[]
					{
						','
					});
					ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
					if (xy_app_msg_receive.readlmsglist(text))
					{
						arg = "1";
						arg2 = "处理成功！";
					}
					else
					{
						arg2 = "发生错误！";
					}
				}
				else
				{
					arg2 = "不需要更新";
				}
			}
			catch (Exception ex)
			{
				arg = "-1";
				arg2 = "错误：" + ex.Message.Replace("\r\n", "");
			}
			finally
			{
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"dt\":\"{2}\"}}", arg, arg2, arg3);
				context.Response.Write(s);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0004DA4C File Offset: 0x0004BC4C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
