using System;
using System.IO;
using System.Web;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x0200000A RID: 10
	public class UploadHandler : IHttpHandler
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00006338 File Offset: 0x00004538
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			string a = context.Request["type"];
			if (a == "fileDel")
			{
				string text = context.Request["path"];
				try
				{
					File.Delete(context.Server.MapPath(text));
					context.Response.Write(text);
					return;
				}
				catch
				{
					context.Response.Write("error");
					return;
				}
			}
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
				string text4 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
				string text5 = DateTime.Now.ToString("yyyyMMddHHmmssfff");
				string text6 = text3 + text5 + "." + text4;
				string text7 = "";
				if (File.Exists(text6))
				{
					int num = 2;
					while (File.Exists(text6))
					{
						text7 = string.Concat(new string[]
						{
							num.ToString(),
							"_",
							text5,
							".",
							text4
						});
						text6 = text3 + text7;
						num++;
					}
					text6 = text3 + text7;
				}
				httpPostedFile.SaveAs(text6);
				string text8;
				string s;
				if (text7.Equals(""))
				{
					text8 = text3 + text5 + "." + text4;
					string text9 = "";
					if (text8.ToLower().LastIndexOf("\\userfiles") >= 0)
					{
						text9 = text8.Substring(text8.ToLower().LastIndexOf("\\userfiles"));
					}
					if (text8.ToLower().LastIndexOf("\\upload") >= 0)
					{
						text9 = text8.Substring(text8.ToLower().LastIndexOf("\\upload"));
					}
					s = text9.Replace("\\", "/");
					context.Response.Write(s);
					return;
				}
				text8 = text3 + text7;
				string text10 = "";
				if (text8.ToLower().LastIndexOf("\\userfiles") >= 0)
				{
					text10 = text8.Substring(text8.ToLower().LastIndexOf("\\userfiles"));
				}
				if (text8.ToLower().LastIndexOf("\\upload") >= 0)
				{
					text10 = text8.Substring(text8.ToLower().LastIndexOf("\\upload"));
				}
				s = text10.Replace("\\", "/");
				context.Response.Write(s);
				return;
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00006664 File Offset: 0x00004864
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
