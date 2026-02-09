using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules;
using OA.Modules.Page;
using OA.SSO;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000B0 RID: 176
	public class getAreaOperation : IHttpHandler
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00044CCC File Offset: 0x00042ECC
		public void ProcessRequest(HttpContext context)
		{
			this.sso_service_path = AppConnection.GetOauth(context.Request.Url.Authority.ToLower()).SSOServicePath;
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "arealist")
				{
					this.GetAreaList(context);
					return;
				}
				if (type == "synchronous")
				{
					this.Synchronous(context);
					return;
				}
				if (!(type == "syncteacher"))
				{
					return;
				}
				this.SyncTeacher(context);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00044D7C File Offset: 0x00042F7C
		private void GetAreaList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			this._orderCondition = "ColumnOrder asc";
			this.GetStringWhere(context);
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Areas", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string str;
					if (dataRow["ParentID"].ToString() == "0")
					{
						str = "<span style=\"font-weight:bold;\">" + dataRow["AreaName"].ToString() + "</span>";
					}
					else
					{
						str = "<span style=\"color:#CCC\">" + UIFunction.SpaceLength(int.Parse(dataRow["ColumnDepth"].ToString())) + "|&#8211;</span>" + dataRow["AreaName"].ToString();
					}
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append("<td>-</td>");
					this.sb.Append("<td>-</td>");
					this.sb.Append("<td>-</td>");
					this.sb.Append("<td>" + dataRow["ColumnOrder"].ToString() + "</td>");
					this.sb.Append("<td><a href=javascript:Synchronous();>同步数据</a> ");
					if (dataRow["ColumnDepth"].ToString() == "4")
					{
						this.sb.Append("<a href=javascript:SyncTeacher();>同步教师</a>");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Areas", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000450AC File Offset: 0x000432AC
		private void GetStringWhere(HttpContext context)
		{
			this.modeluser = this.blluser.GetModel(new Guid(this._ac.UserId));
			if (this.modeluser.ColumnPath.Length > 0)
			{
				string text = "(";
				text += this.modeluser.ColumnPath.Replace("|", ",");
				text += ")";
				this._strWhere = string.Concat(new string[]
				{
					"(columnId in ",
					text,
					") or ColumnPath like '",
					this.modeluser.ColumnPath,
					"%'"
				});
			}
			int num = 0;
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropCity"]))
			{
				int num2 = int.Parse(context.Request.QueryString["dropCity"]);
				if (num2 > 0 && num2 >= this.modeluser.ColumnId)
				{
					num = num2;
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropCounty"]))
			{
				int num3 = int.Parse(context.Request.QueryString["dropCounty"]);
				if (num3 > 0 && num3 >= this.modeluser.ColumnId)
				{
					num = num3;
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropSchool"]))
			{
				int num4 = int.Parse(context.Request.QueryString["dropSchool"]);
				if (num4 > 0 && num4 >= this.modeluser.ColumnId)
				{
					num = num4;
				}
			}
			if (num != 0)
			{
				this.modelarea = this.bllarea.GetModel(num);
				if (this.modelarea != null)
				{
					string text2 = "(";
					text2 += this.modelarea.ColumnPath.Replace("|", ",");
					text2 += ")";
					this._strWhere = string.Concat(new string[]
					{
						"(columnId in ",
						text2,
						") or ColumnPath like '",
						this.modelarea.ColumnPath,
						"%'"
					});
				}
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00045334 File Offset: 0x00043534
		private void Synchronous(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("ColumnPath", this._ac.modelAreaUser.ColumnPath);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this.sso_service_path),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/area", dictionary).Result;
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().Result;
				IList<getAreaOperation.AreaModel> list = JsonConvert.DeserializeObject<IList<getAreaOperation.AreaModel>>(result2);
				if (list != null)
				{
					foreach (getAreaOperation.AreaModel areaModel in list)
					{
						this.modelarea = this.bllarea.GetModel(areaModel.AreaID);
						if (this.modelarea == null)
						{
							try
							{
								this.modelarea = new OA.Model.OA_Areas();
								this.modelarea.ColumnID = areaModel.ColumnID;
								this.modelarea.AreaId = areaModel.AreaID;
								this.modelarea.AreaName = areaModel.AreaName;
								this.modelarea.ParentID = new int?(areaModel.ParentID);
								this.modelarea.AreaComment = "";
								this.modelarea.AreaPwd = "";
								this.modelarea.IsSchool = true;
								this.modelarea.HigherDepartments = "";
								this.modelarea.IsDirectlyUnder = false;
								this.modelarea.SchoolPeriod = "";
								this.modelarea.Location = "";
								this.modelarea.Address = "";
								this.modelarea.Postcode = "";
								this.modelarea.Phone = "";
								this.modelarea.PropeCode = 0;
								this.modelarea.IsMB = false;
								this.modelarea.UserName = areaModel.AreaName;
								this.modelarea.ColumnPath = areaModel.ColumnPath;
								this.bllarea.Add(this.modelarea);
							}
							catch (Exception)
							{
							}
						}
					}
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
				else
				{
					operateResult.Result = "数据接收失败，请检查网络！";
					operateResult.rType = "error";
				}
			}
			else
			{
				operateResult.Result = "数据接收失败，请检查网络！";
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000455FC File Offset: 0x000437FC
		private void SyncTeacher(HttpContext context)
		{
			new AdminHomePage.OperateResult();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("ColumnPath", this._ac.modelAreaUser.ColumnPath);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this.sso_service_path),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/teacher", dictionary).Result;
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().Result;
				IList<AuthUserModel> list = JsonConvert.DeserializeObject<IList<AuthUserModel>>(result2);
				if (list != null)
				{
					foreach (AuthUserModel authUserModel in list)
					{
						this.modeluser = this.blluser.GetModelByName(authUserModel.UserName);
						if (this.modeluser == null)
						{
							LocalUserBind.BindLocalUser(authUserModel);
						}
					}
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060003AB RID: 939 RVA: 0x000456FC File Offset: 0x000438FC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040008A6 RID: 2214
		private string sso_service_path = "";

		// Token: 0x040008A7 RID: 2215
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040008A8 RID: 2216
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040008A9 RID: 2217
		private OA.BLL.OA_Areas bllarea = new OA.BLL.OA_Areas();

		// Token: 0x040008AA RID: 2218
		private OA.Model.OA_Areas modelarea = new OA.Model.OA_Areas();

		// Token: 0x040008AB RID: 2219
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040008AC RID: 2220
		private string _type = "";

		// Token: 0x040008AD RID: 2221
		private string _page = "1";

		// Token: 0x040008AE RID: 2222
		private string _strWhere = "1=1";

		// Token: 0x040008AF RID: 2223
		private string _orderCondition = "CreateTime desc,UserID asc";

		// Token: 0x040008B0 RID: 2224
		private int _pageSize = 15;

		// Token: 0x040008B1 RID: 2225
		private StringBuilder sb = new StringBuilder();

		// Token: 0x020000B1 RID: 177
		public class AreaModel
		{
			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060003AD RID: 941 RVA: 0x00045794 File Offset: 0x00043994
			// (set) Token: 0x060003AE RID: 942 RVA: 0x0004579C File Offset: 0x0004399C
			public int ColumnID { get; set; }

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060003AF RID: 943 RVA: 0x000457A5 File Offset: 0x000439A5
			// (set) Token: 0x060003B0 RID: 944 RVA: 0x000457AD File Offset: 0x000439AD
			public string AreaID { get; set; }

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060003B1 RID: 945 RVA: 0x000457B6 File Offset: 0x000439B6
			// (set) Token: 0x060003B2 RID: 946 RVA: 0x000457BE File Offset: 0x000439BE
			public string AreaName { get; set; }

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060003B3 RID: 947 RVA: 0x000457C7 File Offset: 0x000439C7
			// (set) Token: 0x060003B4 RID: 948 RVA: 0x000457CF File Offset: 0x000439CF
			public int ParentID { get; set; }

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060003B5 RID: 949 RVA: 0x000457D8 File Offset: 0x000439D8
			// (set) Token: 0x060003B6 RID: 950 RVA: 0x000457E0 File Offset: 0x000439E0
			public string ColumnPath { get; set; }
		}
	}
}
