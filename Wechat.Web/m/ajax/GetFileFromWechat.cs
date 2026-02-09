using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Weixin.Apis;

namespace Wechat.Web.m.ajax
{
	// Token: 0x0200003E RID: 62
	public class GetFileFromWechat : IHttpHandler
	{
		// Token: 0x06000180 RID: 384 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			if (text != null)
			{
				if (text == "getfile")
				{
					this.GetFiles(context);
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001F628 File Offset: 0x0001D828
		private void GetFiles(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			QyUploadFileApi qyUploadFileApi = new QyUploadFileApi();
			string text = context.Request.Form["ImgMediaIds"];
			List<string> list = new List<string>();
			try
			{
				string directory = CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.images);
				if (!string.IsNullOrEmpty(text))
				{
					foreach (string media_id in text.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string text2 = qyUploadFileApi.DownLoadFile(directory, media_id);
						if (!string.IsNullOrEmpty(text2))
						{
							list.Add(text2);
						}
					}
					if (list.Count > 0)
					{
						dictionary["code"] = "0";
						dictionary["data"] = string.Join("|", list);
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "上传失败！";
					}
				}
				else
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "上传错误，未知参数！";
				}
			}
			catch (Exception)
			{
				dictionary["code"] = "3";
				dictionary["msg"] = "上传失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400010A RID: 266
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
