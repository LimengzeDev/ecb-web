using System;
using Newtonsoft.Json;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Helpers;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x02000006 RID: 6
	public class QyUserApi
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000239E File Offset: 0x0000059E
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000023A6 File Offset: 0x000005A6
		public string ConfigId { get; set; }

		// Token: 0x0600001A RID: 26 RVA: 0x000023AF File Offset: 0x000005AF
		public QyUserApi()
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023B7 File Offset: 0x000005B7
		public QyUserApi(string config)
		{
			this.ConfigId = config;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000023C8 File Offset: 0x000005C8
		public QyGetUserIdResult GetUserInfo(string code)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/getuserinfo?access_token=" + accessToken + "&code=" + code;
				return CommonHttpUtility.HttpGet<QyGetUserIdResult>(url, "");
			}
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000240C File Offset: 0x0000060C
		public QyGetUserResult GetUser(string userId)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/get?access_token=" + accessToken + "&userid=" + userId;
				return CommonHttpUtility.HttpGet<QyGetUserResult>(url, "");
			}
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002450 File Offset: 0x00000650
		public QyGetUserListResult GetUserList(string deptId)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = string.Concat(new string[]
				{
					"https://qyapi.weixin.qq.com/cgi-bin/user/list?access_token=",
					accessToken,
					"&department_id=",
					deptId,
					"&fetch_child=1&status=0"
				});
				return CommonHttpUtility.HttpGet<QyGetUserListResult>(url, "");
			}
			return null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000024B0 File Offset: 0x000006B0
		public QyJsonResult DeleteUser(string userId)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/delete?access_token=" + accessToken + "&userid=" + userId;
				return CommonHttpUtility.HttpGet<QyJsonResult>(url, "");
			}
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000024F4 File Offset: 0x000006F4
		public QyJsonResult AddUser(QyUser user)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/create?access_token=" + accessToken;
				string postDataStr = JsonConvert.SerializeObject(user);
				QyJsonResult qyJsonResult = CommonHttpUtility.HttpPost<QyJsonResult>(url, postDataStr);
				LogHelper.AddInfoLog(string.Format("微信添加用户,操作返回code:{0},返回信息：{1}！", qyJsonResult.errcode, qyJsonResult.errmsg));
				return qyJsonResult;
			}
			return null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002554 File Offset: 0x00000754
		public QyJsonResult EditUser(QyUser user)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/update?access_token=" + accessToken;
				string postDataStr = JsonConvert.SerializeObject(user);
				QyJsonResult qyJsonResult = CommonHttpUtility.HttpPost<QyJsonResult>(url, postDataStr);
				LogHelper.AddInfoLog(string.Format("微信修改用户,操作返回code:{0},返回信息：{1}！", qyJsonResult.errcode, qyJsonResult.errmsg));
				return qyJsonResult;
			}
			return null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000025B4 File Offset: 0x000007B4
		public UpdateUserSync UploadUserSync(QySyncUser user)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/batch/syncuser?access_token=" + accessToken;
				string postDataStr = JsonConvert.SerializeObject(user);
				UpdateUserSync updateUserSync = CommonHttpUtility.HttpPost<UpdateUserSync>(url, postDataStr);
				if (!string.IsNullOrEmpty(updateUserSync.jobid))
				{
					updateUserSync.errcode = ReturnCode_QY.请求成功;
					updateUserSync.errmsg = "created";
				}
				return updateUserSync;
			}
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002614 File Offset: 0x00000814
		public QyGetOpenIdResult ConvertToOpenId(string userId)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/user/convert_to_openid?access_token=" + accessToken + "&userid=" + userId;
				string postDataStr = "{\"userid\": \"" + userId + "\"}";
				return CommonHttpUtility.HttpPost<QyGetOpenIdResult>(url, postDataStr);
			}
			return null;
		}
	}
}
