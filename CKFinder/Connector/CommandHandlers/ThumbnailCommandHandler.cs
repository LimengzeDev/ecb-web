using System;
using System.IO;
using System.Web;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000019 RID: 25
	internal class ThumbnailCommandHandler : CommandHandlerBase
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00005BA8 File Offset: 0x00004BA8
		public override void SendResponse(HttpResponse response)
		{
			base.CheckConnector();
			try
			{
				base.CheckRequest();
			}
			catch (ConnectorException ex)
			{
				response.AddHeader("X-CKFinder-Error", ex.Number.ToString());
				response.StatusCode = 403;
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
			if (!Config.Current.Thumbnails.Enabled)
			{
				response.AddHeader("X-CKFinder-Error", 501.ToString());
				response.StatusCode = 403;
				response.End();
			}
			else if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileView))
			{
				response.AddHeader("X-CKFinder-Error", 103.ToString());
				response.StatusCode = 403;
				response.End();
			}
			else
			{
				bool flag = false;
				string text = HttpContext.Current.Request["FileName"];
				string text2 = Path.Combine(base.CurrentFolder.ThumbsServerPath, text);
				if (!Connector.CheckFileName(text))
				{
					response.AddHeader("X-CKFinder-Error", 109.ToString());
					response.StatusCode = 403;
					response.End();
				}
				else if (Config.Current.CheckIsHiddenFile(text))
				{
					response.AddHeader("X-CKFinder-Error", 117.ToString() + " - Hidden folder");
					response.StatusCode = 404;
					response.End();
				}
				else
				{
					if (!File.Exists(text2))
					{
						string text3 = Path.Combine(base.CurrentFolder.ServerPath, text);
						if (!File.Exists(text3))
						{
							response.AddHeader("X-CKFinder-Error", 117.ToString());
							response.StatusCode = 404;
							response.End();
							return;
						}
						ImageTools.ResizeImage(text3, text2, Config.Current.Thumbnails.MaxWidth, Config.Current.Thumbnails.MaxHeight, true, Config.Current.Thumbnails.Quality);
					}
					FileInfo fileInfo = new FileInfo(text2);
					string text4 = fileInfo.LastWriteTime.Ticks.ToString("X") + "-" + fileInfo.Length.ToString("X");
					string text5 = base.Request.ServerVariables["HTTP_IF_NONE_MATCH"];
					if (text5 != null && text5.Length > 0 && text4 == text5)
					{
						flag = true;
					}
					if (!flag)
					{
						string text6 = base.Request.ServerVariables["HTTP_IF_MODIFIED_SINCE"];
						if (text6 != null && text6.Length > 0)
						{
							try
							{
								DateTime t = DateTime.Parse(text6);
								if (t >= fileInfo.LastWriteTime)
								{
									flag = true;
								}
							}
							catch
							{
								flag = false;
							}
						}
					}
					if (flag)
					{
						response.StatusCode = 304;
						response.End();
					}
					else
					{
						string str = Path.GetExtension(text2).TrimStart(new char[]
						{
							'.'
						}).ToLower();
						if (text2 == ".jpg")
						{
							response.ContentType = "image/jpeg";
						}
						else
						{
							response.ContentType = "image/" + str;
						}
						response.Cache.SetETag(text4);
						response.Cache.SetLastModified(fileInfo.LastWriteTime);
						response.Cache.SetCacheability(HttpCacheability.Private);
						response.WriteFile(text2);
					}
				}
			}
		}
	}
}
