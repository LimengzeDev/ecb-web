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

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000206 RID: 518
	public class GetWXDatas : IHttpHandler
	{
		// Token: 0x06000F0E RID: 3854 RVA: 0x0013DB00 File Offset: 0x0013BD00
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			}
			string text = context.Request.QueryString["type"];
			string key;
			switch (key = text)
			{
			case "getservice":
				this.GetAppPath();
				context.Response.Write(this._apiPath);
				return;
			case "getuser":
				this.GetUser(context);
				return;
			case "repairs_search":
				this.RepairsSearch(context);
				return;
			case "getmanagerphone":
				this.GetManagerPhone(context);
				return;
			case "saverepairs":
				this.Repairscu(context);
				return;
			case "approval_search":
				this.ApprocalSearch(context);
				return;
			case "approvaled_search":
				this.ApprocaledSearch(context);
				return;
			case "examine_search":
				this.ExamineSearch(context);
				return;
			case "examined_search":
				this.ExaminedSearch(context);
				return;
			case "getsettlelist":
				this.GetSettleList(context);
				return;
			case "getquerylist":
				this.GetQueryList(context);
				return;
			case "approvaledit":
				this.GetApprovalEdit(context);
				return;
			case "examineedit":
				this.GetExamineEdit(context);
				return;
			case "settle_search":
				this.SettleSearch(context);
				return;
			case "query_search":
				this.QuerySearch(context);
				return;
			case "settle":
				this.Settle(context);
				break;

				return;
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0013DD44 File Offset: 0x0013BF44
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

		// Token: 0x06000F10 RID: 3856 RVA: 0x0013DDB4 File Offset: 0x0013BFB4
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
					return;
				}
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0013DF80 File Offset: 0x0013C180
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

		// Token: 0x06000F12 RID: 3858 RVA: 0x0013E048 File Offset: 0x0013C248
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

		// Token: 0x06000F13 RID: 3859 RVA: 0x0013E110 File Offset: 0x0013C310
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

		// Token: 0x06000F14 RID: 3860 RVA: 0x0013E1D8 File Offset: 0x0013C3D8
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

		// Token: 0x06000F15 RID: 3861 RVA: 0x0013E34C File Offset: 0x0013C54C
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

		// Token: 0x06000F16 RID: 3862 RVA: 0x0013E4E4 File Offset: 0x0013C6E4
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

		// Token: 0x06000F17 RID: 3863 RVA: 0x0013E5AC File Offset: 0x0013C7AC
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

		// Token: 0x06000F18 RID: 3864 RVA: 0x0013E674 File Offset: 0x0013C874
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

		// Token: 0x06000F19 RID: 3865 RVA: 0x0013E794 File Offset: 0x0013C994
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

		// Token: 0x06000F1A RID: 3866 RVA: 0x0013E85C File Offset: 0x0013CA5C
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

		// Token: 0x06000F1B RID: 3867 RVA: 0x0013E924 File Offset: 0x0013CB24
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

		// Token: 0x06000F1C RID: 3868 RVA: 0x0013EA44 File Offset: 0x0013CC44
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

		// Token: 0x06000F1D RID: 3869 RVA: 0x0013EB0C File Offset: 0x0013CD0C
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

		// Token: 0x06000F1E RID: 3870 RVA: 0x0013EBD4 File Offset: 0x0013CDD4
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0013EC9C File Offset: 0x0013CE9C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F5B RID: 8027
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001F5C RID: 8028
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04001F5D RID: 8029
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001F5E RID: 8030
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04001F5F RID: 8031
		private string _apiPath = "http://localhost:3920/";

		// Token: 0x04001F60 RID: 8032
		private string _appkey = ConfigHelper.GetConfigString("WXapikey");

		// Token: 0x04001F61 RID: 8033
		private Dictionary<string, string> dict;

		// Token: 0x04001F62 RID: 8034
		private string userId = "";
	}
}
