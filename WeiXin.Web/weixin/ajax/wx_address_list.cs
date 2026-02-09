using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x02000011 RID: 17
	public class wx_address_list : IHttpHandler
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00005844 File Offset: 0x00003A44
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string key;
			if (!string.IsNullOrEmpty(text) && (key = text) != null)
			{
				if (<PrivateImplementationDetails>{A50F70A3-CFD2-4DA9-A83F-3627DD8BD7A9}.$$method0x600005a-1 == null)
				{
					<PrivateImplementationDetails>{A50F70A3-CFD2-4DA9-A83F-3627DD8BD7A9}.$$method0x600005a-1 = new Dictionary<string, int>(8)
					{
						{
							"GetWxList",
							0
						},
						{
							"GetDeptList",
							1
						},
						{
							"GetUserList",
							2
						},
						{
							"DeleteUser",
							3
						},
						{
							"ImportUsers",
							4
						},
						{
							"AddUser",
							5
						},
						{
							"EditUser",
							6
						},
						{
							"SynchroUser",
							7
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{A50F70A3-CFD2-4DA9-A83F-3627DD8BD7A9}.$$method0x600005a-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.GetWxList(context);
						return;
					case 1:
						this.GetDeptList(context);
						return;
					case 2:
						this.GetUserList(context);
						return;
					case 3:
						this.DeleteUser(context);
						return;
					case 4:
						this.ImportUsers(context);
						return;
					case 5:
						this.AddUser(context);
						return;
					case 6:
						this.EditUser(context);
						return;
					case 7:
						this.SynchroUser(context);
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005968 File Offset: 0x00003B68
		private void GetWxList(HttpContext context)
		{
			YunEdu.BLL.wx_config wx_config = new YunEdu.BLL.wx_config();
			DataSet wxList = wx_config.GetWxList("");
			string s = string.Empty;
			if (wxList != null && wxList.Tables.Count > 0)
			{
				s = Json.DataTableToJSON(wxList.Tables[0], "ds");
			}
			context.Response.Write(s);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000059C4 File Offset: 0x00003BC4
		private void GetDeptList(HttpContext context)
		{
			string configId = context.Request.Form["ConfigId"];
			QyDeptApi qyDeptApi = new QyDeptApi(configId);
			QyGetDeptResult deptList = qyDeptApi.GetDeptList("");
			string s = string.Empty;
			if (deptList.errcode == ReturnCode_QY.请求成功)
			{
				s = JsonConvert.SerializeObject(deptList.department);
			}
			context.Response.Write(s);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005A20 File Offset: 0x00003C20
		private void GetUserList(HttpContext context)
		{
			Guid guid = Guid.Parse(context.Request.Form["ConfigId"]);
			string strchar = context.Request.Form["deptId"];
			string text = context.Request.Form["keywords"];
			int num = 10;
			int num2;
			int.TryParse(context.Request.Form["PageIndex"], out num2);
			if (num2 == 0)
			{
				num2 = 1;
			}
			string text2 = string.Format("CHARINDEX(',{0},',','+Department+',')>0 and CorpConfigId='{1}'", DataSecurity.FilteSQLStr(strchar), guid);
			text2 = text2 + " and ColumnPath like '" + this._ac.modelAreaUser.ColumnPath + "%'";
			if (!string.IsNullOrEmpty(text))
			{
				text2 += string.Format(" and (UserName like '{0}%' or UserCName like '{0}%' or Mobile like '{0}%')", DataSecurity.FilteSQLStr(text));
			}
			int count = GetRecordByPageOrder.GetCount("WX_Users", text2, null);
			DataSet list = GetRecordByPageOrder.GetList("WX_Users", num, num2, "*", text2, "UserCName", null);
			int num3 = (int)Math.Ceiling((double)count / (double)num);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num3);
			dictionary.Add("dt", list.Tables[0]);
			string s = string.Empty;
			s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005B80 File Offset: 0x00003D80
		private void DeleteUser(HttpContext context)
		{
			string text = context.Request.Form["ConfigId"];
			string text2 = context.Request.Form["userId"];
			QyUserApi qyUserApi = new QyUserApi(text);
			QyJsonResult qyJsonResult = qyUserApi.DeleteUser(text2);
			if (qyJsonResult.errcode == ReturnCode_QY.请求成功)
			{
				WeiXin.Model.WX_Users model = this.bll_wxuser.GetModel(text2, new Guid(text));
				this.bll_wxuser.Delete(model.Id);
			}
			context.Response.Write(JsonConvert.SerializeObject(qyJsonResult));
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005C08 File Offset: 0x00003E08
		private void ImportUsers(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string config = context.Request.Form["ConfigId"];
			int num = int.Parse(context.Request.Form["deptId"]);
			HttpFileCollection files = context.Request.Files;
			Random random = new Random();
			string path = "/temp/";
			string str = DateTime.Now.ToString("yyyyMMddHHmmss") + random.Next(1000, 9999) + "-wx_user-import";
			string str2 = str + ".xls";
			str + ".csv";
			string text = context.Server.MapPath(path);
			string text2 = text + str2;
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			files[0].SaveAs(text2);
			int num2 = 0;
			if (File.Exists(text2))
			{
				int num3;
				DataTable excelData = DataToExcel.getExcelData(text2, out num3);
				QyUserApi qyUserApi = new QyUserApi(config);
				foreach (object obj in excelData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					QyUser qyUser = new QyUser();
					qyUser.userid = dataRow["帐号"].ToString();
					qyUser.name = dataRow["姓名"].ToString();
					qyUser.department = new int[]
					{
						num
					};
					qyUser.position = dataRow["职位"].ToString();
					qyUser.mobile = dataRow["手机号"].ToString();
					qyUser.gender = null;
					qyUser.enable = 1;
					qyUser.email = dataRow["邮箱"].ToString();
					QyJsonResult qyJsonResult = qyUserApi.AddUser(qyUser);
					if (qyJsonResult.errcode == ReturnCode_QY.请求成功)
					{
						num2++;
					}
					else if (qyJsonResult.errcode == ReturnCode_QY.UserID已存在)
					{
						qyUser.enable = 1;
						qyUserApi.EditUser(qyUser);
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(string.Concat(new string[]
						{
							"{\"userid\": \"",
							qyUser.userid,
							"\",\"errmsg\": \"",
							qyJsonResult.errmsg,
							"\"}"
						}));
					}
				}
			}
			string s = string.Concat(new string[]
			{
				"{\"success_count\": ",
				num2.ToString(),
				",\"error_infos\":[",
				stringBuilder.ToString(),
				"]}"
			});
			context.Response.ContentType = "application/json";
			context.Response.Write(s);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005F10 File Offset: 0x00004110
		private void AddUser(HttpContext context)
		{
			QyJsonResult qyJsonResult = new QyJsonResult();
			try
			{
				string text = context.Request.Form["ConfigId"];
				string text2 = context.Request.Form["userId"];
				string text3 = context.Request.Form["name"];
				string text4 = context.Request.Form["deptId"];
				string position = context.Request.Form["position"];
				string mobile = context.Request.Form["mobile"];
				string gender = context.Request.Form["gender"];
				string email = context.Request.Form["email"];
				QyUserApi qyUserApi = new QyUserApi(text);
				qyJsonResult = qyUserApi.AddUser(new QyUser
				{
					userid = text2,
					name = text3,
					department = new int[]
					{
						int.Parse(text4)
					},
					position = position,
					mobile = mobile,
					gender = gender,
					email = email,
					enable = 1
				});
				if (qyJsonResult.errcode == ReturnCode_QY.请求成功)
				{
					WeiXin.Model.WX_Users wx_Users = new WeiXin.Model.WX_Users();
					wx_Users.UserName = text2;
					wx_Users.UserCName = text3;
					string userId = this.bll_users.GetUserId(text2);
					if (!string.IsNullOrEmpty(userId))
					{
						wx_Users.UserId = new Guid(userId);
						YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(wx_Users.UserId);
						wx_Users.ColumnId = new int?(model.ColumnID);
						wx_Users.ColumnPath = model.ColumnPath;
					}
					wx_Users.Mobile = mobile;
					wx_Users.Status = "4";
					wx_Users.RoleLevel = this.bll_roles.GetRoleLevel(AdminCommonJC.ApplicationId, wx_Users.UserId);
					wx_Users.Department = text4;
					wx_Users.CorpConfigId = new Guid(text);
					this.bll_wxuser.SynchroData(wx_Users);
				}
			}
			catch (Exception ex)
			{
				qyJsonResult.errcode = ReturnCode_QY.access_token超时;
				qyJsonResult.errmsg = ex.Message;
			}
			string s = JsonConvert.SerializeObject(qyJsonResult);
			context.Response.Write(s);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000616C File Offset: 0x0000436C
		private void EditUser(HttpContext context)
		{
			QyJsonResult qyJsonResult = new QyJsonResult();
			try
			{
				string text = context.Request.Form["ConfigId"];
				string text2 = context.Request.Form["userId"];
				string text3 = context.Request.Form["name"];
				string text4 = context.Request.Form["deptId"];
				string position = context.Request.Form["position"];
				string mobile = context.Request.Form["mobile"];
				string gender = context.Request.Form["gender"];
				string email = context.Request.Form["email"];
				QyUserApi qyUserApi = new QyUserApi(text);
				qyJsonResult = qyUserApi.EditUser(new QyUser
				{
					userid = text2,
					name = text3,
					department = new int[]
					{
						int.Parse(text4)
					},
					position = position,
					mobile = mobile,
					gender = gender,
					email = email,
					enable = 1
				});
				if (qyJsonResult.errcode == ReturnCode_QY.请求成功)
				{
					WeiXin.Model.WX_Users model = this.bll_wxuser.GetModel(text2, new Guid(text));
					model.UserName = text2;
					model.UserCName = text3;
					string userId = this.bll_users.GetUserId(text2);
					if (!string.IsNullOrEmpty(userId))
					{
						model.UserId = new Guid(userId);
						YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(model.UserId);
						model.ColumnId = new int?(model2.ColumnID);
						model.ColumnPath = model2.ColumnPath;
					}
					model.Mobile = mobile;
					model.Status = "4";
					model.RoleLevel = this.bll_roles.GetRoleLevel(AdminCommonJC.ApplicationId, model.UserId);
					model.Department = text4;
					model.CorpConfigId = new Guid(text);
					this.bll_wxuser.SynchroData(model);
				}
			}
			catch (Exception ex)
			{
				qyJsonResult.errcode = ReturnCode_QY.access_token超时;
				qyJsonResult.errmsg = ex.Message;
			}
			string s = JsonConvert.SerializeObject(qyJsonResult);
			context.Response.Write(s);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000063D4 File Offset: 0x000045D4
		private void SynchroUser(HttpContext context)
		{
			string text = context.Request.Form["ConfigId"];
			string deptId = context.Request.Form["deptId"];
			QyUserApi qyUserApi = new QyUserApi(text);
			QyGetUserListResult userList = qyUserApi.GetUserList(deptId);
			foreach (QyUser qyUser in userList.userlist)
			{
				WeiXin.Model.WX_Users wx_Users = new WeiXin.Model.WX_Users();
				wx_Users.UserName = qyUser.userid;
				wx_Users.UserCName = qyUser.name;
				string userId = this.bll_users.GetUserId(qyUser.userid);
				if (!string.IsNullOrEmpty(userId))
				{
					wx_Users.UserId = new Guid(userId);
					YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(wx_Users.UserId);
					wx_Users.ColumnId = new int?(model.ColumnID);
					wx_Users.ColumnPath = model.ColumnPath;
				}
				wx_Users.Mobile = qyUser.mobile;
				wx_Users.WeixinId = qyUser.weixinid;
				wx_Users.Avatar = qyUser.avatar;
				wx_Users.Status = qyUser.status;
				wx_Users.RoleLevel = this.bll_roles.GetRoleLevel(AdminCommonJC.ApplicationId, wx_Users.UserId);
				wx_Users.Department = string.Join<int>(",", qyUser.department);
				wx_Users.CorpConfigId = new Guid(text);
				this.bll_wxuser.SynchroData(wx_Users);
			}
			QyJsonResult qyJsonResult = new QyJsonResult();
			qyJsonResult.errcode = ReturnCode_QY.请求成功;
			context.Response.Write(JsonConvert.SerializeObject(qyJsonResult));
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000659C File Offset: 0x0000479C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008D RID: 141
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400008E RID: 142
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400008F RID: 143
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000090 RID: 144
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000091 RID: 145
		private WeiXin.BLL.WX_Users bll_wxuser = new WeiXin.BLL.WX_Users();
	}
}
