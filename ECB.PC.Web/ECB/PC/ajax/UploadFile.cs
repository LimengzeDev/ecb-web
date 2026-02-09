using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using ECB.PC.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A9 RID: 169
	public class UploadFile : IHttpHandler
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x00064D28 File Offset: 0x00062F28
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			string a = context.Request["type"];
			string a2 = context.Request["photoType"];
			bool flag = a == "del";
			if (flag)
			{
				string text = context.Request["picurl"];
				try
				{
					File.Delete(context.Server.MapPath(text));
					context.Response.Write(text);
				}
				catch
				{
					context.Response.Write("error");
				}
			}
			else
			{
				HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
				string text2 = context.Request["photoName"];
				bool flag2 = httpPostedFile != null;
				if (flag2)
				{
					Guid empty = Guid.Empty;
					Guid.TryParse(httpPostedFile.FileName.Split(new char[]
					{
						'.'
					})[0], out empty);
					bool flag3 = empty != Guid.Empty;
					string text3;
					if (flag3)
					{
						string str = "ID = '";
						Guid guid = empty;
						text3 = str + guid.ToString() + "'";
					}
					else
					{
						text3 = string.Concat(new string[]
						{
							"(StudentName = '",
							httpPostedFile.FileName.Split(new char[]
							{
								'.'
							})[0],
							"' OR StudentCode = '",
							httpPostedFile.FileName.Split(new char[]
							{
								' '
							})[0],
							"')"
						});
					}
					Guid guid2;
					bool flag4 = Guid.TryParse(context.Request["classId"], out guid2);
					if (flag4)
					{
						string str2 = text3;
						string str3 = " and ClassId='";
						Guid guid = guid2;
						text3 = str2 + str3 + guid.ToString() + "'";
					}
					DataTable dataTable = new JC_StudentInfos().GetList("ColumnId='" + this._ac.modelAreaUser.ColumnID.ToString() + "' AND " + text3).Tables[0];
					DataTable dataTable2 = new UserInfos().GetList(string.Concat(new string[]
					{
						"ColumnID='",
						this._ac.modelAreaUser.ColumnID.ToString(),
						"' AND (TName='",
						httpPostedFile.FileName.Split(new char[]
						{
							'.'
						})[0],
						"' OR IdCard='",
						DESEncrypt.Encrypt(httpPostedFile.FileName.Split(new char[]
						{
							'.'
						})[0], "taozhi"),
						"') "
					})).Tables[0];
					string text4 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
					bool flag5 = text4 == "png" || text4 == "jpg" || text4 == "jpeg" || text4 == "gif";
					string path;
					if (flag5)
					{
						path = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.images,
							this._ac.modelAreaUser.ColumnID,
							this._ac.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
					}
					else
					{
						bool flag6 = text4 == "mp4" || text4 == "flv";
						if (flag6)
						{
							path = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.videos,
								this._ac.modelAreaUser.ColumnID,
								this._ac.UserId,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
						}
						else
						{
							path = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.files,
								this._ac.modelAreaUser.ColumnID,
								this._ac.UserId,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
						}
					}
					bool flag7 = a == "face";
					if (flag7)
					{
					}
					bool flag8 = a == "facelib";
					if (flag8)
					{
						text4 = "png";
						bool flag9 = context.Request["action"].ToString() == "add";
						if (flag9)
						{
							bool flag10 = a2 == "stu";
							if (flag10)
							{
								bool flag11 = dataTable.Rows.Count == 0;
								if (flag11)
								{
									this._msg = this._msg + "<li>不存在学生：【" + httpPostedFile.FileName.Split(new char[]
									{
										'.'
									})[0] + "】</li>";
								}
								else
								{
									bool flag12 = dataTable.Rows.Count > 1;
									if (flag12)
									{
										this._msg = string.Concat(new string[]
										{
											this._msg,
											"<li>学生【",
											httpPostedFile.FileName.Split(new char[]
											{
												'.'
											})[0],
											"】存在 ",
											dataTable.Rows.Count.ToString(),
											" 个,无法识别</li>"
										});
									}
									else
									{
										face_lib face_lib = this.bll_face_lib;
										string str4 = "UserId='";
										object obj = dataTable.Rows[0]["ID"];
										bool flag13 = face_lib.GetRecordCount(str4 + ((obj != null) ? obj.ToString() : null) + "'") > 0;
										if (flag13)
										{
											this._msg = this._msg + "<li>学生【" + httpPostedFile.FileName.Split(new char[]
											{
												'.'
											})[0] + "】存在人脸信息</li>";
										}
										else
										{
											path = this.bll_face_lib.GetImgPath(this._ac.modelAreaUser.ColumnID.ToString(), "", "");
										}
									}
								}
							}
							else
							{
								bool flag14 = a2 == "tea";
								if (flag14)
								{
									bool flag15 = dataTable2.Rows.Count == 0;
									if (flag15)
									{
										this._msg = this._msg + "<li>不存教师：【" + httpPostedFile.FileName.Split(new char[]
										{
											'.'
										})[0] + "】</li>";
									}
									else
									{
										bool flag16 = dataTable2.Rows.Count > 1;
										if (flag16)
										{
											this._msg = string.Concat(new string[]
											{
												this._msg,
												"<li>教师【",
												httpPostedFile.FileName.Split(new char[]
												{
													'.'
												})[0],
												"】存在 ",
												dataTable2.Rows.Count.ToString(),
												" 个,无法识别</li>"
											});
										}
										else
										{
											face_lib face_lib2 = this.bll_face_lib;
											string str5 = "UserId='";
											object obj2 = dataTable2.Rows[0]["UserID"];
											bool flag17 = face_lib2.GetRecordCount(str5 + ((obj2 != null) ? obj2.ToString() : null) + "'") > 0;
											if (flag17)
											{
												this._msg = this._msg + "<li>教师【" + httpPostedFile.FileName.Split(new char[]
												{
													'.'
												})[0] + "】存在人脸信息</li>";
											}
											else
											{
												path = this.bll_face_lib.GetImgPath(this._ac.modelAreaUser.ColumnID.ToString(), "", "");
											}
										}
									}
								}
							}
						}
						else
						{
							bool flag18 = !string.IsNullOrEmpty(context.Request["userId"]);
							if (flag18)
							{
								path = this.bll_face_lib.GetImgPath(this._ac.modelAreaUser.ColumnID.ToString(), "", "");
							}
						}
						bool flag19 = !string.IsNullOrEmpty(this._msg);
						if (flag19)
						{
							context.Response.Write("|" + this._msg);
							return;
						}
					}
					else
					{
						bool flag20 = a == "face-search";
						if (flag20)
						{
							path = string.Format("/userfiles/{0}/{1}/search/", CodeTable.FileType.images, this._ac.modelAreaUser.ColumnID.ToString());
						}
					}
					string text5 = HttpContext.Current.Server.MapPath(path) + "\\";
					bool flag21 = !Directory.Exists(text5);
					if (flag21)
					{
						Directory.CreateDirectory(text5);
					}
					string text6 = "";
					bool flag22 = string.IsNullOrEmpty(text2);
					if (flag22)
					{
						bool flag23 = a == "face" || a == "facelib";
						if (flag23)
						{
							string a3 = context.Request["action"];
							bool flag24 = a3 == "add";
							if (flag24)
							{
								bool flag25 = a2 == "stu" && dataTable.Rows.Count == 1;
								if (flag25)
								{
									text6 = dataTable.Rows[0]["ID"].ToString().ToLower();
								}
								else
								{
									bool flag26 = a2 == "tea" && dataTable2.Rows.Count == 1;
									if (flag26)
									{
										text6 = dataTable2.Rows[0]["UserID"].ToString().ToLower();
									}
								}
							}
							else
							{
								bool flag27 = a3 == "check";
								if (flag27)
								{
									text6 = string.Concat(new string[]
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
									string text7 = context.Request["userId"];
									text6 = text7.ToString().ToLower();
								}
							}
						}
						else
						{
							text6 = string.Concat(new string[]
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
					}
					else
					{
						text6 = text2;
					}
					string text8 = text5 + text6 + "." + text4;
					string text9 = "";
					bool flag28 = File.Exists(text8);
					if (flag28)
					{
						bool flag29 = a == "face" || a == "facelib";
						if (flag29)
						{
							bool flag30 = File.Exists(text8);
							if (flag30)
							{
								File.Delete(text8);
							}
						}
						else
						{
							int num = 2;
							while (File.Exists(text8))
							{
								text9 = string.Concat(new string[]
								{
									num.ToString(),
									"_",
									text6,
									".",
									text4
								});
								text8 = text5 + text9;
								num++;
							}
							text8 = text5 + text9;
						}
					}
					bool flag31 = a == "face" || a == "facelib";
					if (flag31)
					{
						string text10 = text8.Replace(Path.GetExtension(text8), "copy" + Path.GetExtension(text8));
						string newFileName = text8.Replace(Path.GetFileName(text8), "thumb_" + Path.GetFileName(text8));
						httpPostedFile.SaveAs(text10);
						this.GetPicThumbnail(text10, text8, 300, 300, 100);
						Thumbnail.MakeThumbnailImage(text8, newFileName, 150, 150, "Cut");
						bool flag32 = File.Exists(text10);
						if (flag32)
						{
							File.Delete(text10);
						}
					}
					else
					{
						bool flag33 = httpPostedFile.ContentLength > 524288 && (text4 == "png" || text4 == "jpg" || text4 == "jpeg" || text4 == "gif");
						if (flag33)
						{
							string text11 = text8.Replace(Path.GetExtension(text8), "copy" + Path.GetExtension(text8));
							httpPostedFile.SaveAs(text11);
							this.GetPicThumbnail(text11, text8, 1920, 1080, 40);
							bool flag34 = File.Exists(text11);
							if (flag34)
							{
								File.Delete(text11);
							}
						}
						else
						{
							httpPostedFile.SaveAs(text8);
						}
						bool flag35 = a == "Publicity";
						if (flag35)
						{
							Image image = Image.FromFile(text8);
							int width = image.Width;
							int height = image.Height;
							bool flag36 = false;
							image.Dispose();
							int n = this.getN(width, height);
							bool flag37 = width > height;
							if (flag37)
							{
								double num2 = Math.Round(Convert.ToDouble(width / n) / Convert.ToDouble(height / n), 2);
								bool flag38 = 1.7 < num2 && num2 < 1.8;
								if (flag38)
								{
									text6 += "-H";
								}
								else
								{
									flag36 = true;
								}
							}
							else
							{
								double num3 = Math.Round(Convert.ToDouble(height / n) / Convert.ToDouble(width / n), 2);
								bool flag39 = 1.7 < num3 && num3 < 1.8;
								if (flag39)
								{
									text6 += "-V";
								}
								else
								{
									flag36 = true;
								}
							}
							bool flag40 = flag36;
							if (flag40)
							{
								context.Response.Write(httpPostedFile.FileName + "图片尺寸不符合要求,请重新上传！");
								bool flag41 = File.Exists(text8);
								if (flag41)
								{
									File.Delete(text8);
									return;
								}
							}
						}
					}
					bool flag42 = text9.Equals("");
					if (flag42)
					{
						string text12 = text5 + text6 + "." + text4;
						string text13 = "";
						bool flag43 = text12.ToLower().LastIndexOf("\\userfiles") >= 0;
						if (flag43)
						{
							text13 = text12.Substring(text12.ToLower().LastIndexOf("\\userfiles"));
						}
						else
						{
							bool flag44 = text12.ToLower().LastIndexOf("\\temp") >= 0;
							if (flag44)
							{
								text13 = text12.Substring(text12.ToLower().LastIndexOf("\\temp"));
							}
							else
							{
								bool flag45 = text12.ToLower().LastIndexOf("\\upload") >= 0;
								if (flag45)
								{
									text13 = text12.Substring(text12.ToLower().LastIndexOf("\\upload"));
								}
							}
						}
						string text14 = text13.Replace("\\", "/");
						bool flag46 = a == "face" || a == "facelib";
						if (flag46)
						{
							text14 = text14 + "|" + this._msg;
						}
						context.Response.Write(text14);
					}
					else
					{
						string text12 = text5 + text9;
						string text15 = "";
						bool flag47 = text12.ToLower().LastIndexOf("\\userfiles") >= 0;
						if (flag47)
						{
							text15 = text12.Substring(text12.ToLower().LastIndexOf("\\userfiles"));
						}
						else
						{
							bool flag48 = text12.ToLower().LastIndexOf("\\temp") >= 0;
							if (flag48)
							{
								text15 = text12.Substring(text12.ToLower().LastIndexOf("\\temp"));
							}
							else
							{
								bool flag49 = text12.ToLower().LastIndexOf("\\upload") >= 0;
								if (flag49)
								{
									text15 = text12.Substring(text12.ToLower().LastIndexOf("\\upload"));
								}
							}
						}
						string text14 = text15.Replace("\\", "/");
						bool flag50 = a == "face" || a == "facelib";
						if (flag50)
						{
							text14 = text14 + "|" + this._msg;
						}
						context.Response.Write(text14);
					}
				}
				else
				{
					context.Response.Write("");
				}
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00065F58 File Offset: 0x00064158
		public int getN(int w, int h)
		{
			bool flag = w % h != 0;
			int result;
			if (flag)
			{
				result = this.getN(h, w % h);
			}
			else
			{
				result = h;
			}
			return result;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00065F84 File Offset: 0x00064184
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00065F98 File Offset: 0x00064198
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

		// Token: 0x04000967 RID: 2407
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000968 RID: 2408
		private face_lib bll_face_lib = new face_lib();

		// Token: 0x04000969 RID: 2409
		private string _msg = "";
	}
}
