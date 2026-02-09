using System;
using System.IO;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using CKFinder.Settings;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000015 RID: 21
	internal class FileUploadCommandHandler : CommandHandlerBase
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00004B0C File Offset: 0x00003B0C
		public override void SendResponse(HttpResponse response)
		{
			int num = 0;
			string text = "";
			string text2 = "";
			try
			{
				base.CheckConnector();
				base.CheckRequest();
				if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileUpload))
				{
					ConnectorException.Throw(103);
				}
				HttpPostedFile httpPostedFile = HttpContext.Current.Request.Files[HttpContext.Current.Request.Files.AllKeys[0]];
				if (httpPostedFile != null)
				{
					string fileName = Path.GetFileName(httpPostedFile.FileName);
					text = Regex.Replace(fileName, "[\\:\\*\\?\\|\\/]", "_", RegexOptions.None);
					if (text != fileName)
					{
						num = 207;
					}
					if (Connector.CheckFileName(text) && !Config.Current.CheckIsHiddenFile(text))
					{
						if (Config.Current.ForceSingleExtension)
						{
							text = Regex.Replace(text, "\\.(?![^.]*$)", "_", RegexOptions.None);
						}
						if (!Config.Current.CheckSizeAfterScaling && base.CurrentFolder.ResourceTypeInfo.MaxSize > 0 && httpPostedFile.ContentLength > base.CurrentFolder.ResourceTypeInfo.MaxSize)
						{
							ConnectorException.Throw(203);
						}
						string text3 = Path.GetExtension(httpPostedFile.FileName);
						text3 = text3.TrimStart(new char[]
						{
							'.'
						});
						if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(text3))
						{
							ConnectorException.Throw(105);
						}
						if (Config.Current.CheckIsNonHtmlExtension(text3) && !this.CheckNonHtmlFile(httpPostedFile))
						{
							ConnectorException.Throw(206);
						}
						string serverPath = base.CurrentFolder.ServerPath;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
						int num2 = 0;
						for (;;)
						{
							text2 = Path.Combine(serverPath, text);
							if (!File.Exists(text2))
							{
								break;
							}
							num2++;
							text = string.Concat(new object[]
							{
								fileNameWithoutExtension,
								"(",
								num2,
								")",
								Path.GetExtension(httpPostedFile.FileName)
							});
							num = 201;
						}
						httpPostedFile.SaveAs(text2);
						if (Config.Current.SecureImageUploads && ImageTools.IsImageExtension(text3) && !ImageTools.ValidateImage(text2))
						{
							File.Delete(text2);
							ConnectorException.Throw(204);
						}
						Images images = Config.Current.Images;
						if (images.MaxHeight > 0 && images.MaxWidth > 0)
						{
							ImageTools.ResizeImage(text2, text2, images.MaxWidth, images.MaxHeight, true, images.Quality);
							if (Config.Current.CheckSizeAfterScaling && base.CurrentFolder.ResourceTypeInfo.MaxSize > 0)
							{
								long length = new FileInfo(text2).Length;
								if (length > (long)base.CurrentFolder.ResourceTypeInfo.MaxSize)
								{
									File.Delete(text2);
									ConnectorException.Throw(203);
								}
							}
						}
					}
					else
					{
						ConnectorException.Throw(102);
					}
				}
				else
				{
					ConnectorException.Throw(204);
				}
			}
			catch (ConnectorException ex)
			{
				num = ex.Number;
			}
			catch (SecurityException)
			{
				throw;
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
			catch
			{
				throw;
			}
			if (num == 0 || num == 201 || num == 207)
			{
				response.Clear();
			}
			response.Write("<script type=\"text/javascript\">");
			response.Write(this.GetJavaScriptCode(num, text, base.CurrentFolder.Url + text));
			response.Write("</script>");
			base.Connector.CKFinderEvent.ActivateEvent(CKFinderEvent.Hooks.AfterFileUpload, new object[]
			{
				base.CurrentFolder,
				text2
			});
			response.End();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004F90 File Offset: 0x00003F90
		protected virtual string GetJavaScriptCode(int errorNumber, string fileName, string fileUrl)
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = request.QueryString["CKFinderFuncNum"];
			string text2 = "";
			if (errorNumber > 0)
			{
				text2 = Lang.getErrorMessage(errorNumber).Replace("%1", fileName);
				if (errorNumber != 201 && errorNumber != 207)
				{
					fileName = "";
				}
			}
			string result;
			if (text != null)
			{
				text = Regex.Replace(text, "[^0-9]", "", RegexOptions.None);
				if (errorNumber > 0)
				{
					text2 = Lang.getErrorMessage(errorNumber).Replace("%1", fileName);
					if (errorNumber != 201)
					{
						fileUrl = "";
					}
				}
				result = string.Concat(new string[]
				{
					"window.parent.CKFinder.tools.callFunction(",
					text,
					",'",
					fileUrl.Replace("'", "\\'"),
					"','",
					text2.Replace("'", "\\'"),
					"') ;"
				});
			}
			else
			{
				result = string.Concat(new string[]
				{
					"window.parent.OnUploadCompleted('",
					fileName.Replace("'", "\\'"),
					"','",
					text2.Replace("'", "\\'"),
					"') ;"
				});
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005114 File Offset: 0x00004114
		private bool CheckNonHtmlFile(HttpPostedFile file)
		{
			byte[] array = new byte[1024];
			file.InputStream.Read(array, 0, 1024);
			string @string = Encoding.ASCII.GetString(array);
			return !Regex.IsMatch(@string, "<!DOCTYPE\\W*X?HTML", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "<(?:body|head|html|img|pre|script|table|title)", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "type\\s*=\\s*[\\'\"]?\\s*(?:\\w*/)?(?:ecma|java)", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "(?:href|src|data)\\s*=\\s*[\\'\"]?\\s*(?:ecma|java)script:", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "url\\s*\\(\\s*[\\'\"]?\\s*(?:ecma|java)script:", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		}
	}
}
