using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.SessionState;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000AB RID: 171
	public class upload_file : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x0600049A RID: 1178 RVA: 0x00067704 File Offset: 0x00065904
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString.Get("action");
			string text2 = text;
			string a = text2;
			if (a == "UpLoadFile")
			{
				this.UpLoadFile(context);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00067748 File Offset: 0x00065948
		private void UpLoadFile(HttpContext context)
		{
			bool flag = this._ac.modelAreaUser != null;
			if (flag)
			{
				string text = context.Request.QueryString.Get("DelFilePath");
				string fileType = context.Request.QueryString.Get("fileType");
				string id = context.Request.QueryString.Get("Id");
				string type = context.Request.QueryString.Get("type");
				HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
				bool isWater = false;
				bool isThumbnail = false;
				bool flag2 = context.Request.QueryString.Get("IsWater") == "1";
				if (flag2)
				{
					isWater = true;
				}
				bool flag3 = context.Request.QueryString.Get("IsThumbnail") == "1";
				if (flag3)
				{
					isThumbnail = true;
				}
				bool flag4 = httpPostedFile == null;
				if (!flag4)
				{
					string s = this.fileSaveAs(httpPostedFile, isThumbnail, isWater, fileType, id, type);
					bool flag5 = !string.IsNullOrEmpty(text) && text.IndexOf("../") == -1;
					if (flag5)
					{
						this.DeleteFile(text);
					}
					context.Response.Write(s);
					context.Response.End();
					return;
				}
				context.Response.Write("{\"status\":0,\"msg\":\"请选择要上传的文件！\"}");
			}
			context.Response.Write("{\"status\":0,\"msg\":\"参数传输错误！\"}");
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000678C0 File Offset: 0x00065AC0
		public string fileSaveAs(HttpPostedFile postedFile, bool isThumbnail, bool isWater, string fileType, string Id, string _type)
		{
			string result;
			try
			{
				CodeTable.FileType fileType2 = CodeTable.FileType.others;
				bool flag = fileType == CodeTable.FileType.images.ToString();
				if (flag)
				{
					fileType2 = CodeTable.FileType.images;
				}
				else
				{
					bool flag2 = fileType == CodeTable.FileType.audios.ToString();
					if (flag2)
					{
						fileType2 = CodeTable.FileType.audios;
					}
					else
					{
						bool flag3 = fileType == CodeTable.FileType.videos.ToString();
						if (flag3)
						{
							fileType2 = CodeTable.FileType.videos;
						}
						else
						{
							bool flag4 = fileType == CodeTable.FileType.files.ToString();
							if (flag4)
							{
								fileType2 = CodeTable.FileType.files;
							}
							else
							{
								bool flag5 = fileType == CodeTable.FileType.flashs.ToString();
								if (flag5)
								{
									fileType2 = CodeTable.FileType.flashs;
								}
							}
						}
					}
				}
				string fileExt = this.GetFileExt(postedFile.FileName);
				int contentLength = postedFile.ContentLength;
				string text = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf("\\") + 1);
				string str = this.GetRamCode() + "." + fileExt;
				string str2 = "thumb_" + str;
				string text2 = CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, fileType2);
				bool flag6 = _type == "program" && fileType == CodeTable.FileType.videos.ToString();
				if (flag6)
				{
					text2 = string.Format("/Program/{0}/{1}/", Id, "video");
				}
				string mapPath = this.GetMapPath(text2);
				string text3 = text2 + str;
				string text4 = text2 + str2;
				string text5 = mapPath + str;
				bool flag7 = !this.CheckFileExt(fileExt);
				if (flag7)
				{
					result = "{\"status\": 0, \"msg\": \"不允许上传" + fileExt + "类型的文件！\"}";
				}
				else
				{
					bool flag8 = !Directory.Exists(mapPath);
					if (flag8)
					{
						Directory.CreateDirectory(mapPath);
					}
					bool flag9 = postedFile.ContentLength > 524288 && (fileExt == "png" || fileExt == "jpg" || fileExt == "jpeg" || fileExt == "gif");
					if (flag9)
					{
						string text6 = text5.Replace(Path.GetExtension(text5), "copy" + Path.GetExtension(text5));
						postedFile.SaveAs(text6);
						this.GetPicThumbnail(text6, text5, 1920, 1080, 40);
						bool flag10 = File.Exists(text6);
						if (flag10)
						{
							File.Delete(text6);
						}
					}
					else
					{
						postedFile.SaveAs(mapPath + str);
					}
					bool flag11 = this.IsImage(fileExt) && isThumbnail;
					if (flag11)
					{
						Image image = Image.FromFile(mapPath + str);
						int width = image.Width;
						int height = image.Height;
						int num = 300;
						int num2 = 300;
						bool flag12 = image.Width > num || image.Height > num2;
						if (flag12)
						{
							double num3 = 0.0;
							bool flag13 = Convert.ToDouble((double)num / (double)image.Width) > num3;
							if (flag13)
							{
								num3 = Convert.ToDouble((double)num / (double)image.Width);
							}
							bool flag14 = Convert.ToDouble((double)num2 / (double)image.Height) > num3;
							if (flag14)
							{
								num3 = Convert.ToDouble((double)num2 / (double)image.Height);
							}
							num = Convert.ToInt32((double)image.Width * num3);
							num2 = Convert.ToInt32((double)image.Height * num3);
						}
						else
						{
							num = image.Width;
							num2 = image.Height;
						}
						Thumbnail.MakeThumbnailImage(mapPath + str, mapPath + str2, num, num2, "Cut");
					}
					else
					{
						text4 = text3;
					}
					object[] args = new object[]
					{
						string.Concat(new string[]
						{
							"{\"status\": 1, \"msg\": \"上传文件成功！\", \"name\": \"",
							text,
							"\", \"path\": \"",
							text3,
							"\", \"thumb\": \"",
							text4,
							"\", \"size\": ",
							contentLength.ToString(),
							", \"ext\": \"",
							fileExt,
							"\"}"
						})
					};
					result = string.Concat(args);
				}
			}
			catch
			{
				result = "{\"status\": 0, \"msg\": \"上传过程中发生意外错误！\"}";
			}
			return result;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00067D30 File Offset: 0x00065F30
		private bool CheckFileExt(string _fileExt)
		{
			string[] array = new string[]
			{
				"asp",
				"aspx",
				"ashx",
				"asa",
				"asmx",
				"asax",
				"php",
				"jsp",
				"htm",
				"html",
				"exe",
				"jsp"
			};
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = array[i].ToLower() == _fileExt.ToLower();
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00067DE0 File Offset: 0x00065FE0
		private bool IsImage(string _fileExt)
		{
			ArrayList arrayList = new ArrayList
			{
				"bmp",
				"jpeg",
				"jpg",
				"gif",
				"png"
			};
			return arrayList.Contains(_fileExt.ToLower());
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00067E40 File Offset: 0x00066040
		public string GetFileExt(string _filepath)
		{
			bool flag = string.IsNullOrEmpty(_filepath);
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				bool flag2 = _filepath.LastIndexOf(".") > 0;
				if (flag2)
				{
					result = _filepath.Substring(_filepath.LastIndexOf(".") + 1);
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00067E94 File Offset: 0x00066094
		public string GetRamCode()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmssffff");
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00067EB8 File Offset: 0x000660B8
		public string GetMapPath(string strPath)
		{
			bool flag = strPath.ToLower().StartsWith("http://");
			string result;
			if (flag)
			{
				result = strPath;
			}
			else
			{
				bool flag2 = HttpContext.Current != null;
				if (flag2)
				{
					result = HttpContext.Current.Server.MapPath(strPath);
				}
				else
				{
					strPath = strPath.Replace("/", "\\");
					bool flag3 = strPath.StartsWith("\\");
					if (flag3)
					{
						strPath = strPath.Substring(strPath.IndexOf('\\', 1)).TrimStart(new char[]
						{
							'\\'
						});
					}
					result = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, strPath);
				}
			}
			return result;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00067F58 File Offset: 0x00066158
		public bool DeleteFile(string _filepath)
		{
			bool flag = string.IsNullOrEmpty(_filepath);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				string mapPath = this.GetMapPath(_filepath);
				bool flag2 = File.Exists(mapPath);
				if (flag2)
				{
					File.Delete(mapPath);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00067F98 File Offset: 0x00066198
		public bool GetPicThumbnail(string sFile, string dFile, int dWidth, int dHeight, int flag)
		{
			Image image = Image.FromFile(sFile);
			ImageFormat rawFormat = image.RawFormat;
			int num = image.Width;
			int num2 = image.Height;
			bool flag2 = image.Width > dWidth || image.Height > dHeight;
			if (flag2)
			{
				double num3 = 0.0;
				bool flag3 = Convert.ToDouble((double)dWidth / (double)image.Width) > num3;
				if (flag3)
				{
					num3 = Convert.ToDouble((double)dWidth / (double)image.Width);
				}
				bool flag4 = Convert.ToDouble((double)dHeight / (double)image.Height) > num3;
				if (flag4)
				{
					num3 = Convert.ToDouble((double)dHeight / (double)image.Height);
				}
				dWidth = Convert.ToInt32((double)image.Width * num3);
				dHeight = Convert.ToInt32((double)image.Height * num3);
			}
			else
			{
				dWidth = image.Width;
				dHeight = image.Height;
			}
			Size size = new Size(image.Width, image.Height);
			bool flag5 = size.Height > dHeight || size.Width > dWidth;
			if (flag5)
			{
				bool flag6 = size.Width * dHeight > size.Height * dWidth;
				if (flag6)
				{
					num = dWidth;
					num2 = dWidth * size.Height / size.Width;
				}
				else
				{
					num2 = dHeight;
					num = size.Width * dHeight / size.Height;
				}
			}
			else
			{
				num = size.Width;
				num2 = size.Height;
			}
			Bitmap bitmap = new Bitmap(dWidth, dHeight);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.White);
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, new Rectangle((dWidth - num) / 2, (dHeight - num2) / 2, num, num2), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
			graphics.Dispose();
			EncoderParameters encoderParameters = new EncoderParameters();
			long[] value = new long[]
			{
				(long)flag
			};
			EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, value);
			encoderParameters.Param[0] = encoderParameter;
			bool result;
			try
			{
				ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
				ImageCodecInfo imageCodecInfo = null;
				for (int i = 0; i < imageEncoders.Length; i++)
				{
					bool flag7 = imageEncoders[i].FormatDescription.Equals("JPEG");
					if (flag7)
					{
						imageCodecInfo = imageEncoders[i];
						break;
					}
				}
				bool flag8 = imageCodecInfo != null;
				if (flag8)
				{
					bitmap.Save(dFile, imageCodecInfo, encoderParameters);
				}
				else
				{
					bitmap.Save(dFile, rawFormat);
				}
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
			return result;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0006825C File Offset: 0x0006645C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400096C RID: 2412
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
