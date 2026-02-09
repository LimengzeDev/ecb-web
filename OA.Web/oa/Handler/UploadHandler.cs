using System;
using System.IO;
using System.Web;

namespace OA.Web.oa.Handler
{
	// Token: 0x020000F9 RID: 249
	public class UploadHandler : IHttpHandler
	{
		// Token: 0x060005D0 RID: 1488 RVA: 0x00073690 File Offset: 0x00071890
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
			string path = context.Request["folder"].ToString();
			string text = HttpContext.Current.Server.MapPath(path) + "\\" + DateTime.Now.ToString("yyyyMM") + "\\";
			if (httpPostedFile != null)
			{
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string text2 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(httpPostedFile.FileName);
				string text3 = text + fileNameWithoutExtension + "." + text2;
				string text4 = "";
				if (File.Exists(text3))
				{
					int num = 1;
					while (File.Exists(text3))
					{
						text4 = string.Concat(new string[]
						{
							fileNameWithoutExtension,
							"(",
							num.ToString(),
							").",
							text2
						});
						text3 = text + text4;
						num++;
					}
					text3 = text + text4;
				}
				httpPostedFile.SaveAs(text3);
				if (text4.Equals(""))
				{
					string text5 = text + fileNameWithoutExtension + "." + text2;
					string text6 = text5.Substring(text5.ToLower().LastIndexOf("\\userfiles"));
					string s = text6.Replace("\\", "/");
					context.Response.Write(s);
				}
				else
				{
					string text5 = text + text4;
					string text7 = text5.Substring(text5.ToLower().LastIndexOf("\\userfiles"));
					string s = text7.Replace("\\", "/");
					context.Response.Write(s);
				}
			}
			else
			{
				context.Response.Write("0");
			}
			context.Response.End();
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x000738AE File Offset: 0x00071AAE
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
