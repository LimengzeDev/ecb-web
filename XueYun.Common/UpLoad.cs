using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace XueYun.Common
{
	// Token: 0x02000031 RID: 49
	public class UpLoad : Page
	{
		// Token: 0x0600015C RID: 348 RVA: 0x0000ED58 File Offset: 0x0000CF58
		public string[] UpLoadFile(FileUpload file, string UpLoadName)
		{
			string text = file.PostedFile.FileName.Trim();
			if (text == "")
			{
				throw new Exception("请选择要上传的文件！");
			}
			string configString = ConfigHelper.GetConfigString("FileFolder");
			string configString2 = ConfigHelper.GetConfigString("FileType");
			string text2 = base.Server.MapPath(configString);
			Exception ex = this.InitUploadSaveDirectory(text2);
			if (ex != null)
			{
				throw ex;
			}
			string fileName = Path.GetFileName(text);
			string text3 = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
			int contentLength = file.PostedFile.ContentLength;
			if (configString2.IndexOf("|" + text3 + "|") > -1)
			{
				if (contentLength > 0 && contentLength <= 20480000)
				{
					try
					{
						UpLoadName += DateTime.Now.ToString("yyyyMMddHHmmssff");
						string text4 = Path.Combine(text2, UpLoadName + text3);
						file.PostedFile.SaveAs(text4);
						string text5 = configString + UpLoadName + text3;
						return new string[]
						{
							text5,
							UpLoadName,
							text3,
							text4
						};
					}
					catch (Exception ex2)
					{
						throw ex2;
					}
				}
				throw new Exception("文件大小不能大于20M，不能小于0KB，请重新选择!");
			}
			throw new Exception("文件格式不正确，只能是这几种之一：" + configString2);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000EEF8 File Offset: 0x0000D0F8
		public UpLoad.UploadFileInfo UpLoadFileTemp(FileUpload file, string columnPath, string userName, CodeTable.FileType fileType)
		{
			UpLoad.UploadFileInfo uploadFileInfo = new UpLoad.UploadFileInfo();
			string configString = ConfigHelper.GetConfigString("FileType");
			string path = file.PostedFile.FileName.Trim();
			string fileName = Path.GetFileName(path);
			string text = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
			int contentLength = file.PostedFile.ContentLength;
			string text2 = userName + DateTime.Now.ToString("yyyyMMddHHmmssff") + text;
			string text3 = CodeTable.GetDirectoryTemp(columnPath, userName, fileType);
			if (configString.IndexOf("|" + text + "|") > -1)
			{
				if (contentLength > 0 && contentLength <= 20480000)
				{
					string text4 = base.Server.MapPath(text3);
					Exception ex = this.InitUploadSaveDirectory(text4);
					if (ex != null)
					{
						throw ex;
					}
					text3 += text2;
					text4 += text2;
					file.PostedFile.SaveAs(text4);
					uploadFileInfo.FileName = text2;
					uploadFileInfo.RelativePath = text3;
					uploadFileInfo.AbsolutePath = text4;
				}
			}
			return uploadFileInfo;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000F02C File Offset: 0x0000D22C
		public UpLoad.UploadFileInfo UpLoadFileTemp(HttpPostedFile file, string columnPath, string userName, CodeTable.FileType fileType)
		{
			UpLoad.UploadFileInfo uploadFileInfo = new UpLoad.UploadFileInfo();
			string configString = ConfigHelper.GetConfigString("FileType");
			string path = file.FileName.Trim();
			string fileName = Path.GetFileName(path);
			string text = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
			int contentLength = file.ContentLength;
			string text2 = userName + DateTime.Now.ToString("yyyyMMddHHmmssff") + text;
			string text3 = CodeTable.GetDirectoryTemp(columnPath, userName, fileType);
			if (configString.IndexOf("|" + text + "|") > -1)
			{
				if (contentLength > 0 && contentLength <= 20480000)
				{
					string text4 = base.Server.MapPath(text3);
					Exception ex = this.InitUploadSaveDirectory(text4);
					if (ex != null)
					{
						throw ex;
					}
					text3 += text2;
					text4 += text2;
					file.SaveAs(text4);
					uploadFileInfo.FileName = text2;
					uploadFileInfo.RelativePath = text3;
					uploadFileInfo.AbsolutePath = text4;
				}
			}
			return uploadFileInfo;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000F150 File Offset: 0x0000D350
		public static bool IsAllowedExtension(string filePath, string type)
		{
			FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			string text = "";
			try
			{
				for (int i = 0; i < 2; i++)
				{
					text += binaryReader.ReadByte().ToString();
				}
			}
			catch (Exception)
			{
				throw;
			}
			binaryReader.Close();
			fileStream.Close();
			return text == type;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
		public void DeleteFile(string filePath)
		{
			if (filePath != "")
			{
				filePath = base.Server.MapPath(filePath);
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000F228 File Offset: 0x0000D428
		private Exception InitUploadSaveDirectory(string NewPath)
		{
			if (NewPath == null)
			{
				throw new ArgumentNullException("NewPath不存在！");
			}
			if (!Directory.Exists(NewPath))
			{
				Directory.CreateDirectory(NewPath);
			}
			return null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000F268 File Offset: 0x0000D468
		private bool ThumbnailCallback()
		{
			return false;
		}

		// Token: 0x02000032 RID: 50
		public class UploadFileInfo
		{
			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000164 RID: 356 RVA: 0x0000F284 File Offset: 0x0000D484
			// (set) Token: 0x06000165 RID: 357 RVA: 0x0000F29B File Offset: 0x0000D49B
			public string FileName { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000166 RID: 358 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
			// (set) Token: 0x06000167 RID: 359 RVA: 0x0000F2BB File Offset: 0x0000D4BB
			public string RelativePath { get; set; }

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000168 RID: 360 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
			// (set) Token: 0x06000169 RID: 361 RVA: 0x0000F2DB File Offset: 0x0000D4DB
			public string AbsolutePath { get; set; }
		}
	}
}
