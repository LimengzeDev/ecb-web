using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x02000037 RID: 55
	public class UpLoad : Page
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x00011A30 File Offset: 0x00010A30
		public string[] UpLoadFile(FileUpload file, string UpLoadName)
		{
			string text = file.PostedFile.FileName.Trim();
			bool flag = text == "";
			if (flag)
			{
				throw new Exception("请选择要上传的文件！");
			}
			string configString = ConfigHelper.GetConfigString("FileFolder");
			string configString2 = ConfigHelper.GetConfigString("FileType");
			string text2 = base.Server.MapPath(configString);
			Exception ex = this.InitUploadSaveDirectory(text2);
			bool flag2 = ex != null;
			if (flag2)
			{
				throw ex;
			}
			string fileName = Path.GetFileName(text);
			string text3 = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
			int contentLength = file.PostedFile.ContentLength;
			bool flag3 = configString2.IndexOf("|" + text3 + "|") > -1;
			if (flag3)
			{
				bool flag4 = contentLength > 0 && contentLength <= 20480000;
				if (flag4)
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

		// Token: 0x060001CA RID: 458 RVA: 0x00011BC4 File Offset: 0x00010BC4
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
			bool flag = configString.IndexOf("|" + text + "|") > -1;
			if (flag)
			{
				bool flag2 = contentLength > 0 && contentLength <= 20480000;
				if (flag2)
				{
					string text4 = base.Server.MapPath(text3);
					Exception ex = this.InitUploadSaveDirectory(text4);
					bool flag3 = ex != null;
					if (flag3)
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

		// Token: 0x060001CB RID: 459 RVA: 0x00011CF8 File Offset: 0x00010CF8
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
			bool flag = configString.IndexOf("|" + text + "|") > -1;
			if (flag)
			{
				bool flag2 = contentLength > 0 && contentLength <= 20480000;
				if (flag2)
				{
					string text4 = base.Server.MapPath(text3);
					Exception ex = this.InitUploadSaveDirectory(text4);
					bool flag3 = ex != null;
					if (flag3)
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

		// Token: 0x060001CC RID: 460 RVA: 0x00011E1C File Offset: 0x00010E1C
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

		// Token: 0x060001CD RID: 461 RVA: 0x00011EAC File Offset: 0x00010EAC
		public void DeleteFile(string filePath)
		{
			bool flag = filePath != "";
			if (flag)
			{
				filePath = base.Server.MapPath(filePath);
				bool flag2 = File.Exists(filePath);
				if (flag2)
				{
					File.Delete(filePath);
				}
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00011EEC File Offset: 0x00010EEC
		private Exception InitUploadSaveDirectory(string NewPath)
		{
			bool flag = NewPath == null;
			if (flag)
			{
				throw new ArgumentNullException("NewPath不存在！");
			}
			bool flag2 = !Directory.Exists(NewPath);
			if (flag2)
			{
				Directory.CreateDirectory(NewPath);
			}
			return null;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00011F2C File Offset: 0x00010F2C
		private bool ThumbnailCallback()
		{
			return false;
		}

		// Token: 0x0200006A RID: 106
		public class UploadFileInfo
		{
			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060002E5 RID: 741 RVA: 0x0001B80F File Offset: 0x0001A80F
			// (set) Token: 0x060002E6 RID: 742 RVA: 0x0001B817 File Offset: 0x0001A817
			public string FileName { get; set; }

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x0001B820 File Offset: 0x0001A820
			// (set) Token: 0x060002E8 RID: 744 RVA: 0x0001B828 File Offset: 0x0001A828
			public string RelativePath { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060002E9 RID: 745 RVA: 0x0001B831 File Offset: 0x0001A831
			// (set) Token: 0x060002EA RID: 746 RVA: 0x0001B839 File Offset: 0x0001A839
			public string AbsolutePath { get; set; }
		}
	}
}
