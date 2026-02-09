using System;
using System.IO;
using System.Web;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200010D RID: 269
	public class UploadHandler : IHttpHandler
	{
		// Token: 0x0600072B RID: 1835 RVA: 0x0009AE40 File Offset: 0x00099040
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
					return;
				}
				catch
				{
					context.Response.Write("error");
					return;
				}
			}
			HttpPostedFile httpPostedFile = context.Request.Files[0];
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
				string text5;
				if (string.IsNullOrEmpty(text2))
				{
					text5 = string.Concat(new string[]
					{
						DateTime.Now.Year.ToString(),
						DateTime.Now.Month.ToString(),
						DateTime.Now.Day.ToString(),
						DateTime.Now.Hour.ToString(),
						DateTime.Now.Minute.ToString(),
						DateTime.Now.Second.ToString(),
						DateTime.Now.Millisecond.ToString()
					});
				}
				else
				{
					text5 = text2;
				}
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
					else if (text8.ToLower().LastIndexOf("\\temp") >= 0)
					{
						text9 = text8.Substring(text8.ToLower().LastIndexOf("\\temp"));
					}
					else if (text8.ToLower().LastIndexOf("\\upload") >= 0)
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
				else if (text8.ToLower().LastIndexOf("\\temp") >= 0)
				{
					text10 = text8.Substring(text8.ToLower().LastIndexOf("\\temp"));
				}
				else if (text8.ToLower().LastIndexOf("\\upload") >= 0)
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0009B29C File Offset: 0x0009949C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
