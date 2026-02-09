using System;
using System.IO;
using System.Web;

namespace XSBD.Web.xsbd.ajax
{
	// Token: 0x02000006 RID: 6
	public class UploadHandler : IHttpHandler
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00003D94 File Offset: 0x00001F94
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			string a = context.Request["type"];
			if (a == "del")
			{
				string text = context.Request["picurl"];
				try
				{
					File.Delete(context.Server.MapPath(text));
					context.Response.Write(text);
				}
				catch
				{
					context.Response.Write("error");
				}
			}
			else
			{
				HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
				string text2 = context.Request["photoName"];
				string path = context.Request["folder"].ToString();
				string text3 = HttpContext.Current.Server.MapPath(path) + "\\";
				if (httpPostedFile != null)
				{
					if (!Directory.Exists(text3))
					{
						Directory.CreateDirectory(text3);
					}
					string str = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
					string text4;
					if (string.IsNullOrEmpty(text2))
					{
						text4 = string.Concat(new string[]
						{
							DateTime.Now.Year.ToString(),
							DateTime.Now.Month.ToString(),
							DateTime.Now.Day.ToString(),
							DateTime.Now.Minute.ToString(),
							DateTime.Now.Second.ToString()
						});
					}
					else
					{
						text4 = text2;
					}
					DirectoryInfo directoryInfo = new DirectoryInfo(text3);
					foreach (FileInfo fileInfo in directoryInfo.GetFiles())
					{
						if (fileInfo.Name.Replace(fileInfo.Extension, "") == text4)
						{
							File.Delete(text3 + fileInfo.Name);
						}
					}
					string filename = text3 + text4 + "." + str;
					httpPostedFile.SaveAs(filename);
					string text5 = text3 + text4 + "." + str;
					string text6 = "";
					if (text5.ToLower().LastIndexOf("\\userfiles") >= 0)
					{
						text6 = text5.Substring(text5.ToLower().LastIndexOf("\\userfiles"));
					}
					if (text5.ToLower().LastIndexOf("\\upload") >= 0)
					{
						text6 = text5.Substring(text5.ToLower().LastIndexOf("\\upload"));
					}
					string s = text6.Replace("\\", "/");
					context.Response.Write(s);
				}
				else
				{
					context.Response.Write("");
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00004100 File Offset: 0x00002300
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
