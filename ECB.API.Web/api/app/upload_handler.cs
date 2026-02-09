using System;
using System.IO;
using System.Web;
using ECB.API.Common;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005C RID: 92
	public class upload_handler : IHttpHandler
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x0004DA68 File Offset: 0x0004BC68
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			HttpPostedFile httpPostedFile = context.Request.Files[0];
			string text = context.Request["UserId"];
			string text2 = context.Request["columnId"];
			if (httpPostedFile != null && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				string text3 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
				CodeTable.FileType fileType = CodeTable.FileType.files;
				string text4 = text3.ToLower();
				switch (text4)
				{
				case "mp4":
				case "avi":
				case "flv":
				case "rmvb":
				case "wmv":
					fileType = CodeTable.FileType.videos;
					break;
				case "jpeg":
				case "jpg":
				case "gif":
				case "png":
					fileType = CodeTable.FileType.images;
					break;
				}
				string text5 = context.Request["fileName"];
				string text6 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					fileType,
					text2,
					text,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text7 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text6);
				if (!Directory.Exists(text7))
				{
					Directory.CreateDirectory(text7);
				}
				string text8;
				if (string.IsNullOrEmpty(text5))
				{
					string[] array = new string[7];
					string[] array2 = array;
					int num2 = 0;
					int num = DateTime.Now.Year;
					array2[num2] = num.ToString();
					string[] array3 = array;
					int num3 = 1;
					num = DateTime.Now.Month;
					array3[num3] = num.ToString();
					string[] array4 = array;
					int num4 = 2;
					num = DateTime.Now.Day;
					array4[num4] = num.ToString();
					string[] array5 = array;
					int num5 = 3;
					num = DateTime.Now.Hour;
					array5[num5] = num.ToString();
					string[] array6 = array;
					int num6 = 4;
					num = DateTime.Now.Minute;
					array6[num6] = num.ToString();
					string[] array7 = array;
					int num7 = 5;
					num = DateTime.Now.Second;
					array7[num7] = num.ToString();
					string[] array8 = array;
					int num8 = 6;
					num = DateTime.Now.Millisecond;
					array8[num8] = num.ToString();
					text8 = string.Concat(array);
				}
				else
				{
					text8 = text5;
				}
				string s = text6 + text8 + "." + text3;
				string text9 = text7 + text8 + "." + text3;
				string str = "";
				if (File.Exists(text9))
				{
					int num9 = 2;
					while (File.Exists(text9))
					{
						str = string.Concat(new string[]
						{
							num9.ToString(),
							"_",
							text8,
							".",
							text3
						});
						text9 = text7 + str;
						num9++;
					}
					text9 = text7 + str;
				}
				httpPostedFile.SaveAs(text9);
				context.Response.Write(s);
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0004DE48 File Offset: 0x0004C048
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
