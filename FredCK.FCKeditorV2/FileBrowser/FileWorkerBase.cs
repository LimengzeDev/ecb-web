using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x02000004 RID: 4
	public abstract class FileWorkerBase : Page
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002940 File Offset: 0x00001940
		protected void FileUpload(string resourceType, string currentFolder, bool isQuickUpload)
		{
			HttpPostedFile httpPostedFile = base.Request.Files["NewFile"];
			if (httpPostedFile == null)
			{
				this.SendFileUploadResponse(202, isQuickUpload);
				return;
			}
			string path = this.ServerMapFolder(resourceType, currentFolder, isQuickUpload);
			string text = Path.GetFileName(httpPostedFile.FileName);
			text = this.SanitizeFileName(text);
			string text2 = Path.GetExtension(httpPostedFile.FileName);
			text2 = text2.TrimStart(new char[]
			{
				'.'
			});
			if (!this.Config.TypeConfig[resourceType].CheckIsAllowedExtension(text2))
			{
				this.SendFileUploadResponse(202, isQuickUpload);
				return;
			}
			if (this.Config.CheckIsNonHtmlExtension(text2) && !this.CheckNonHtmlFile(httpPostedFile))
			{
				this.SendFileUploadResponse(202, isQuickUpload);
				return;
			}
			int errorNumber = 0;
			int num = 0;
			string text3;
			for (;;)
			{
				text3 = Path.Combine(path, text);
				if (!File.Exists(text3))
				{
					break;
				}
				num++;
				text = string.Concat(new object[]
				{
					Path.GetFileNameWithoutExtension(httpPostedFile.FileName),
					"(",
					num,
					").",
					text2
				});
				errorNumber = 201;
			}
			httpPostedFile.SaveAs(text3);
			TypeConfig typeConfig = this.Config.TypeConfig[resourceType];
			string text4 = isQuickUpload ? typeConfig.GetQuickUploadPath() : typeConfig.GetFilesPath();
			text4 += text;
			this.SendFileUploadResponse(errorNumber, isQuickUpload, text4, text);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002AB2 File Offset: 0x00001AB2
		private void SendFileUploadResponse(int errorNumber, bool isQuickUpload)
		{
			this.SendFileUploadResponse(errorNumber, isQuickUpload, "", "", "");
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002ACB File Offset: 0x00001ACB
		private void SendFileUploadResponse(int errorNumber, bool isQuickUpload, string fileUrl, string fileName)
		{
			this.SendFileUploadResponse(errorNumber, isQuickUpload, fileUrl, fileName, "");
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002AE0 File Offset: 0x00001AE0
		protected void SendFileUploadResponse(int errorNumber, bool isQuickUpload, string fileUrl, string fileName, string customMsg)
		{
			base.Response.Clear();
			base.Response.Write("<script type=\"text/javascript\">");
			base.Response.Write("(function(){var d=document.domain;while (true){try{var A=window.top.opener.document.domain;break;}catch(e) {};d=d.replace(/.*?(?:\\.|$)/,'');if (d.length==0) break;try{document.domain=d;}catch (e){break;}}})();");
			if (isQuickUpload)
			{
				base.Response.Write(string.Concat(new object[]
				{
					"window.parent.OnUploadCompleted(",
					errorNumber,
					",'",
					fileUrl.Replace("'", "\\'"),
					"','",
					fileName.Replace("'", "\\'"),
					"','",
					customMsg.Replace("'", "\\'"),
					"') ;"
				}));
			}
			else
			{
				base.Response.Write(string.Concat(new object[]
				{
					"window.parent.frames['frmUpload'].OnUploadCompleted(",
					errorNumber,
					",'",
					fileName.Replace("'", "\\'"),
					"') ;"
				}));
			}
			base.Response.Write("</script>");
			base.Response.End();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002C10 File Offset: 0x00001C10
		protected string ServerMapFolder(string resourceType, string folderPath, bool isQuickUpload)
		{
			TypeConfig typeConfig = this.Config.TypeConfig[resourceType];
			string text = isQuickUpload ? typeConfig.GetQuickUploadDirectory() : typeConfig.GetFilesDirectory();
			Util.CreateDirectory(text);
			return Path.Combine(text, folderPath.TrimStart(new char[]
			{
				'/'
			}));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002C61 File Offset: 0x00001C61
		protected string SanitizeFolderName(string folderName)
		{
			return Regex.Replace(folderName, "[.\\\\/|:?*\"<>\\p{C}]", "_", RegexOptions.None);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002C74 File Offset: 0x00001C74
		private string SanitizeFileName(string fileName)
		{
			if (this.Config.ForceSingleExtension)
			{
				fileName = Regex.Replace(fileName, "\\.(?![^.]*$)", "_", RegexOptions.None);
			}
			return Regex.Replace(fileName, "[\\\\/|:?*\"<>\\p{C}]", "_", RegexOptions.None);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002CA8 File Offset: 0x00001CA8
		private bool CheckNonHtmlFile(HttpPostedFile file)
		{
			byte[] array = new byte[1024];
			file.InputStream.Read(array, 0, 1024);
			string @string = Encoding.ASCII.GetString(array);
			return !Regex.IsMatch(@string, "<!DOCTYPE\\W*X?HTML", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "<(?:body|head|html|img|pre|script|table|title)", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "type\\s*=\\s*[\\'\"]?\\s*(?:\\w*/)?(?:ecma|java)", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "(?:href|src|data)\\s*=\\s*[\\'\"]?\\s*(?:ecma|java)script:", RegexOptions.IgnoreCase | RegexOptions.Singleline) && !Regex.IsMatch(@string, "url\\s*\\(\\s*[\\'\"]?\\s*(?:ecma|java)script:", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		}

		// Token: 0x0400000C RID: 12
		public Config Config;
	}
}
