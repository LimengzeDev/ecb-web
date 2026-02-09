using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace.oa
{
	// Token: 0x0200020D RID: 525
	public class SmsApi : IHttpHandler
	{
		// Token: 0x06000F61 RID: 3937 RVA: 0x00142BD0 File Offset: 0x00140DD0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GongWenMessage"))
					{
						return;
					}
					this.GongWenMessage(context);
				}
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00142C34 File Offset: 0x00140E34
		private void GongWenMessage(HttpContext context)
		{
			string text = context.Request.QueryString["sendUserId"];
			string value = context.Request.QueryString["receivers"];
			string str = context.Request.QueryString["title"];
			string text2 = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
			{
				YunEdu.Model.BM_Areas area = new YunEdu.Model.BM_Areas();
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(value);
				area = this.GetModelArea(new Guid(text));
				string cname = aspnet_Users.GetCName(new Guid(text));
				string content = cname + "发送了一条公文“" + str + "”给您，请登录教育云查收。";
				DataTable sendList = sms_send.PrepareSendTable(CodeTable.PaymentModule.GongWen, "公文下发", area, text, dataTable, content);
				sms_send.SendMessage(sendList);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string url = string.Empty;
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["UserId"] != null && !string.IsNullOrEmpty(dataRow["UserId"].ToString()))
						{
							YunEdu.Model.aspnet_Users model = aspnet_Users.GetModel(new Guid(dataRow["UserId"].ToString()));
							YunEdu.Model.BM_Areas modelArea = this.GetModelArea(model.UserId);
							DataSet module = new YunEdu.BLL.aspnet_Modules_m().GetModule("oaTeacher", modelArea.ColumnID, "ModuleUrl like '%gongwen_look.html%'");
							if (module != null && module.Tables.Count > 0 && module.Tables[0].Rows.Count > 0)
							{
								string text3 = DESEncrypt.Encrypt(module.Tables[0].Rows[0]["ModuleId"].ToString());
								string text4 = module.Tables[0].Rows[0]["ModuleUrl"].ToString();
								if (text4.IndexOf("?") > 0)
								{
									text4 = text4.Substring(0, text4.LastIndexOf('?'));
								}
								url = string.Concat(new string[]
								{
									HttpContext.Current.Request.Url.Authority,
									text4,
									"?t=",
									text3,
									"&ctlId=btnShow&id=",
									text2,
									"&MenuId=",
									text3,
									"&category=oa&IsXiaFa=1"
								});
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = cname + "发送了一条公文“" + str + "”给您，请查收";
								qyArticlesNews.description = "新的公文，点击查看详情";
								qyArticlesNews.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/salary.png";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
								qyNewsMessage.touser = model.UserName;
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
					}
				}
			}
			string text5 = "{\"code\":\"ok\"}";
			string str2 = context.Request.QueryString["jsoncallback"];
			text5 = str2 + "(" + text5 + ")";
			context.Response.Write(text5);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x0014301C File Offset: 0x0014121C
		private YunEdu.Model.BM_Areas GetModelArea(Guid userId)
		{
			DataSet areaInfo = this.bllArea.GetAreaInfo(userId);
			if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
			{
				return this.bllArea.DataTableToList(areaInfo.Tables[0])[0];
			}
			return null;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x0014307F File Offset: 0x0014127F
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F73 RID: 8051
		private AdminCommonJC _common = new AdminCommonJC();

		// Token: 0x04001F74 RID: 8052
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();
	}
}
