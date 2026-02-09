using System;
using System.IO;
using System.Web;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using YunEdu.Authority;

namespace NXWRZ.Web.nxwrz.ajax
{
	// Token: 0x0200000A RID: 10
	public class UploadDutyImg : IHttpHandler
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00009238 File Offset: 0x00007438
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			string a = context.Request["type"];
			if (a == "del")
			{
				try
				{
					string text = context.Request["picurl"];
					Guid id;
					if (Guid.TryParse(context.Request["pid"], out id))
					{
						NXWRZ.Model.nxwrz_records_img model = this.bllImg.GetModel(id);
						if (model != null)
						{
							this.bllImg.Delete(model.Id);
						}
						File.Delete(context.Server.MapPath(text));
						context.Response.Write(text);
						return;
					}
					context.Response.Write("参数错误");
					return;
				}
				catch (Exception ex)
				{
					context.Response.Write(ex.ToString());
					return;
				}
			}
			Guid classId;
			Guid itemId;
			DateTime dateTime;
			if (!Guid.TryParse(context.Request["classId"], out classId) || !Guid.TryParse(context.Request["tid"], out itemId) || !DateTime.TryParse(context.Request["date"], out dateTime))
			{
				context.Response.Write("error");
			}
			else
			{
				HttpPostedFile httpPostedFile = context.Request.Files["Filedata"];
				string text2 = context.Request["photoName"];
				string text3 = context.Request["folder"].ToString();
				string text4 = HttpContext.Current.Server.MapPath(text3) + "\\";
				if (httpPostedFile != null)
				{
					if (!Directory.Exists(text4))
					{
						Directory.CreateDirectory(text4);
					}
					string text5 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
					string text6;
					if (string.IsNullOrEmpty(text2))
					{
						text6 = string.Concat(new string[]
						{
							dateTime.Year.ToString(),
							dateTime.Month.ToString(),
							dateTime.Day.ToString(),
							dateTime.Minute.ToString(),
							dateTime.Second.ToString(),
							dateTime.Millisecond.ToString()
						});
					}
					else
					{
						text6 = text2;
					}
					string imgUrl = text3 + text6 + "." + text5;
					string text7 = text4 + text6 + "." + text5;
					string str = "";
					if (File.Exists(text7))
					{
						int num = 2;
						while (File.Exists(text7))
						{
							str = string.Concat(new string[]
							{
								num.ToString(),
								"_",
								text6,
								".",
								text5
							});
							text7 = text4 + str;
							num++;
						}
						text7 = text4 + str;
					}
					httpPostedFile.SaveAs(text7);
					string thumbnailPath = text4 + text6 + "_." + text5;
					WhyPicture.MakeThumbnail(text7, thumbnailPath, 520, 0, "W");
					NXWRZ.Model.nxwrz_records_img nxwrz_records_img = this.bllImg.GetModel(dateTime, itemId, classId);
					Guid recordId;
					if (nxwrz_records_img != null)
					{
						recordId = nxwrz_records_img.RecordId;
					}
					else
					{
						NXWRZ.Model.nxwrz_records model2 = this.bllRecord.GetModel(dateTime, itemId, classId);
						if (model2 != null)
						{
							recordId = model2.Id;
						}
						else
						{
							recordId = Guid.NewGuid();
						}
					}
					nxwrz_records_img = new NXWRZ.Model.nxwrz_records_img();
					nxwrz_records_img.RecordId = recordId;
					nxwrz_records_img.Id = Guid.NewGuid();
					nxwrz_records_img.ImgUrl = imgUrl;
					nxwrz_records_img.UploadTime = new DateTime?(dateTime);
					nxwrz_records_img.UserId = new Guid(this.ac.UserId);
					nxwrz_records_img.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					nxwrz_records_img.ColumnPath = this.ac.modelAreaUser.ColumnPath;
					nxwrz_records_img.ClassId = classId;
					nxwrz_records_img.ItemId = itemId;
					this.bllImg.Add(nxwrz_records_img);
					context.Response.Write(string.Concat(new object[]
					{
						"{\"url\":\"",
						text3,
						text6,
						"_.",
						text5,
						"\",\"id\":\"",
						nxwrz_records_img.Id,
						"\"}"
					}));
					return;
				}
				context.Response.Write("");
				return;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000096E4 File Offset: 0x000078E4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000039 RID: 57
		private NXWRZ.BLL.nxwrz_records_img bllImg = new NXWRZ.BLL.nxwrz_records_img();

		// Token: 0x0400003A RID: 58
		private NXWRZ.BLL.nxwrz_records bllRecord = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x0400003B RID: 59
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
