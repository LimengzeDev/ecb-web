using System;
using System.IO;
using System.Web;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200002A RID: 42
	internal class DownloadFileCommandHandler : CommandHandlerBase
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00007A50 File Offset: 0x00006A50
		public override void SendResponse(HttpResponse response)
		{
			base.CheckConnector();
			response.ClearHeaders();
			response.Clear();
			response.ContentType = "application/octet-stream";
			try
			{
				base.CheckRequest();
			}
			catch (ConnectorException ex)
			{
				response.AddHeader("X-CKFinder-Error", ex.Number.ToString());
				if (ex.Number == 116)
				{
					response.StatusCode = 404;
				}
				else
				{
					response.StatusCode = 403;
				}
				response.End();
				return;
			}
			catch
			{
				response.AddHeader("X-CKFinder-Error", 110.ToString());
				response.StatusCode = 403;
				response.End();
				return;
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileView))
			{
				response.StatusCode = 403;
				response.End();
			}
			else
			{
				string text = HttpContext.Current.Request["FileName"];
				string path = Path.Combine(base.CurrentFolder.ServerPath, text);
				if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(Path.GetExtension(text)))
				{
					response.StatusCode = 403;
					response.End();
				}
				else if (!File.Exists(path) || Config.Current.CheckIsHiddenFile(text))
				{
					response.AddHeader("Content-Disposition", "attachment; filename=\"File not found - Please refresh and try again\"");
					response.StatusCode = 404;
					response.End();
				}
				else
				{
					if (base.Request["format"] == "text")
					{
						response.AddHeader("Content-Type", "text/plain; charset=utf-8");
					}
					else
					{
						response.AddHeader("Content-Disposition", "attachment; filename=\"" + text.Replace("\"", "\\\"") + "\"");
					}
					byte[] buffer = new byte[10000];
					Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					long num = stream.Length;
					while (num > 0L)
					{
						if (response.IsClientConnected)
						{
							int num2 = stream.Read(buffer, 0, 10000);
							response.OutputStream.Write(buffer, 0, num2);
							response.Flush();
							buffer = new byte[10000];
							num -= (long)num2;
						}
						else
						{
							num = -1L;
						}
					}
					stream.Close();
					response.End();
				}
			}
		}
	}
}
