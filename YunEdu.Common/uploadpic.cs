using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x02000038 RID: 56
	public class uploadpic : Page
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x00011F48 File Offset: 0x00010F48
		public string[] UpLoadFile(FileUpload file, string UpLoadName)
		{
			string text = file.PostedFile.FileName.Trim();
			bool flag = text == "";
			if (flag)
			{
				throw new Exception("请选择要上传的文件！");
			}
			string text2 = "/UpLoad/pics/" + UpLoadName + "/";
			string text3 = "|.jpg|";
			string text4 = base.Server.MapPath(text2);
			Exception ex = this.InitUploadSaveDirectory(text4);
			bool flag2 = ex != null;
			if (flag2)
			{
				throw ex;
			}
			string fileName = Path.GetFileName(text);
			string text5 = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
			int contentLength = file.PostedFile.ContentLength;
			bool flag3 = text3.IndexOf("|" + text5 + "|") > -1;
			if (flag3)
			{
				bool flag4 = contentLength > 0 && contentLength <= 20480000;
				if (flag4)
				{
					try
					{
						bool flag5 = UpLoadName == "";
						if (flag5)
						{
							UpLoadName = DateTime.Now.ToString("yyyyMMddHHmmssff");
						}
						string text6 = Path.Combine(text4, UpLoadName + text5);
						file.PostedFile.SaveAs(text6);
						string text7 = text2 + UpLoadName + text5;
						return new string[]
						{
							text7,
							UpLoadName,
							text5,
							text6
						};
					}
					catch (Exception ex2)
					{
						throw ex2;
					}
				}
				throw new Exception("文件大小不能大于20M，不能小于0KB，请重新选择!");
			}
			throw new Exception("文件格式不正确，只能是这几种之一：" + text3);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000120EC File Offset: 0x000110EC
		public void DelFile(string filePath)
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

		// Token: 0x060001D3 RID: 467 RVA: 0x0001212C File Offset: 0x0001112C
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

		// Token: 0x060001D4 RID: 468 RVA: 0x0001216C File Offset: 0x0001116C
		private bool ThumbnailCallback()
		{
			return false;
		}
	}
}
