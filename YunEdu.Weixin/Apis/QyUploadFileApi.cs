using System;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x02000005 RID: 5
	public class QyUploadFileApi
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022CF File Offset: 0x000004CF
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000022D7 File Offset: 0x000004D7
		public string ConfigId { get; set; }

		// Token: 0x06000014 RID: 20 RVA: 0x000022E0 File Offset: 0x000004E0
		public QyUploadFileApi()
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000022E8 File Offset: 0x000004E8
		public QyUploadFileApi(string configId)
		{
			this.ConfigId = configId;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000022F8 File Offset: 0x000004F8
		public UploadTempFile UploadTempFile(FileType type, string file)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/media/upload?access_token=" + accessToken + "&type=" + type.ToString();
				UploadTempFile uploadTempFile = CommonHttpUtility.HttpPostFile<UploadTempFile>(url, file);
				uploadTempFile.errcode = ReturnCode_QY.请求成功;
				uploadTempFile.errmsg = "upload ok";
				return uploadTempFile;
			}
			return null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002354 File Offset: 0x00000554
		public string DownLoadFile(string path, string media_id)
		{
			string result = string.Empty;
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken) && !string.IsNullOrEmpty(media_id))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/media/get?access_token=" + accessToken + "&media_id=" + media_id;
				result = CommonHttpUtility.HttpGetFile(url, path);
			}
			return result;
		}
	}
}
