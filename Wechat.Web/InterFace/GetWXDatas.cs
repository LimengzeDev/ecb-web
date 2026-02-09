using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000036 RID: 54
	public class GetWXDatas : IHttpHandler
	{
		// Token: 0x06000134 RID: 308 RVA: 0x0001AA80 File Offset: 0x00018C80
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			}
			string text = context.Request.QueryString["type"];
			string text2 = text;
			switch (text2)
			{
			case "getservice":
				this.GetAppPath();
				context.Response.Write(this._apiPath);
				break;
			case "getuser":
				this.GetUser(context);
				break;
			case "repairs_search":
				this.RepairsSearch(context);
				break;
			case "getmanagerphone":
				this.GetManagerPhone(context);
				break;
			case "saverepairs":
				this.Repairscu(context);
				break;
			case "approval_search":
				this.ApprocalSearch(context);
				break;
			case "approvaled_search":
				this.ApprocaledSearch(context);
				break;
			case "examine_search":
				this.ExamineSearch(context);
				break;
			case "examined_search":
				this.ExaminedSearch(context);
				break;
			case "getsettlelist":
				this.GetSettleList(context);
				break;
			case "getquerylist":
				this.GetQueryList(context);
				break;
			case "approvaledit":
				this.GetApprovalEdit(context);
				break;
			case "examineedit":
				this.GetExamineEdit(context);
				break;
			case "settle_search":
				this.SettleSearch(context);
				break;
			case "query_search":
				this.QuerySearch(context);
				break;
			case "settle":
				this.Settle(context);
				break;
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0001ACFC File Offset: 0x00018EFC
		private void GetAppPath()
		{
			YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
			if (oauth_WebSites.GetRecordCount("AppKey='" + this._appkey + "'") > 0)
			{
				YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.GetModelList("AppKey='" + this._appkey + "'")[0];
				string siteDomain = oauth_WebSites2.SiteDomain;
				if (siteDomain != "")
				{
					this._apiPath = siteDomain;
				}
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001AD7C File Offset: 0x00018F7C
		private void GetUser(HttpContext context)
		{
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				string text = "";
				int num = 0;
				string text2 = "";
				YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(new Guid(this.userId));
				if (model != null)
				{
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.userId));
					DataSet areaInfo = new YunEdu.BLL.BM_Areas().GetAreaInfo(new Guid(this.userId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						text = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
						num = int.Parse(areaInfo.Tables[0].Rows[0]["ColumnId"].ToString());
						text2 = areaInfo.Tables[0].Rows[0]["ColumnDepth"].ToString();
					}
					context.Response.Write(string.Concat(new object[]
					{
						"{\"userName\":\"",
						cname,
						"\",\"userId\":\"",
						model.UserId,
						"\",\"ColumnPath\":\"",
						text,
						"\",\"ColumnDepth\":\"",
						text2,
						"\",\"columnId\":\"",
						num,
						"\"}"
					}));
				}
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0001AF68 File Offset: 0x00019168
		private void SettleSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/settle/settlelist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0001B040 File Offset: 0x00019240
		private void QuerySearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/query/querylist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0001B118 File Offset: 0x00019318
		private void RepairsSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/repairs/repairslist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0001B1F0 File Offset: 0x000193F0
		private void GetManagerPhone(HttpContext context)
		{
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(new Guid(this.userId));
				if (model != null)
				{
					foreach (object obj in DbHelperSQL.Query("select u.UserId,u.MobilePhone from dbo.aspnet_Roles r join dbo.aspnet_UsersInRoles uir on r.RoleId=uir.RoleId join dbo.aspnet_Membership u on uir.UserId=u.UserId  where r.ColumnID=" + model.ColumnID + " and RoleName='学校管理员'", DbHelperSQL.CommonConnection).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (model != null && dataRow["MobilePhone"].ToString() != null && dataRow["MobilePhone"].ToString() != "")
						{
							string text = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
							if (text != "")
							{
								context.Response.Write("{\"phone\":\"" + text + "\"}");
							}
						}
						context.Response.Write("");
					}
				}
				context.Response.Write("");
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0001B398 File Offset: 0x00019598
		private void Repairscu(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["Site"];
			string value2 = context.Request.Form["Name"];
			string value3 = context.Request.Form["Brand"];
			string value4 = context.Request.Form["Model"];
			string value5 = context.Request.Form["Describe"];
			string value6 = context.Request.Form["ManagerPhone"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("Site", value);
			this.dict.Add("Name", value2);
			this.dict.Add("Brand", value3);
			this.dict.Add("Model", value4);
			this.dict.Add("Describe", value5);
			this.dict.Add("ManagerPhone", value6);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/repairs/sendrepairs", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0001B544 File Offset: 0x00019744
		private void ApprocalSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/approvallist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0001B61C File Offset: 0x0001981C
		private void ApprocaledSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/approvaledlist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0001B6F4 File Offset: 0x000198F4
		private void GetApprovalEdit(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["id"];
			string value2 = context.Request.Form["tongguo"];
			string value3 = context.Request.Form["remark"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("id", value);
			this.dict.Add("remark", value3);
			this.dict.Add("tongguo", value2);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/approvaledit", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0001B824 File Offset: 0x00019A24
		private void ExamineSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/examinelist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001B8FC File Offset: 0x00019AFC
		private void ExaminedSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/examinedlist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001B9D4 File Offset: 0x00019BD4
		private void GetExamineEdit(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["id"];
			string value2 = context.Request.Form["tongguo"];
			string value3 = context.Request.Form["remark"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("id", value);
			this.dict.Add("remark", value3);
			this.dict.Add("tongguo", value2);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/check/examineedit", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001BB04 File Offset: 0x00019D04
		private void GetSettleList(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/settle/settlelist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001BBDC File Offset: 0x00019DDC
		private void GetQueryList(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/settle/querylist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		private void Settle(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["id"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("id", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/settle/settle", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0001BD8C File Offset: 0x00019F8C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000F0 RID: 240
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040000F1 RID: 241
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040000F2 RID: 242
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000F3 RID: 243
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x040000F4 RID: 244
		private string _apiPath = "http://localhost:3920/";

		// Token: 0x040000F5 RID: 245
		private string _appkey = ConfigHelper.GetConfigString("WXapikey");

		// Token: 0x040000F6 RID: 246
		private Dictionary<string, string> dict = null;

		// Token: 0x040000F7 RID: 247
		private string userId = "";
	}
}
