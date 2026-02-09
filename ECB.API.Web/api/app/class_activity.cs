using System;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000004 RID: 4
	public class class_activity : IHttpHandler
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00003030 File Offset: 0x00001230
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			if (type != null)
			{
				if (!(type == "Getactiveitylist"))
				{
					if (!(type == "Delactivity"))
					{
						if (type == "Save")
						{
							this.Save(context);
						}
					}
					else
					{
						this.Delactivity(context);
					}
				}
				else
				{
					this.Getactiveitylist(context);
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000030C0 File Offset: 0x000012C0
		private void Save(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["ColumnId"];
			string text2 = context.Request.QueryString["filelist"];
			string text3 = context.Request.Form["UserId"];
			string text4 = context.Request.Form["Id"];
			string g = context.Request.Form["ClassId"];
			string name = context.Request.Form["title"];
			string description = context.Request.Form["desc"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(text));
			if (this.modelTerm != null)
			{
				this.model_active.SchoolColumnId = new int?(int.Parse(text));
				this.model_active.SchoolColumnPath = this.modelTerm.SchoolColumnPath;
				this.model_active.SchoolYear = this.modelTerm.SchoolYear;
				ECB.API.Model.JC_ClassInfos model = new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(g));
				if (model != null)
				{
					this.model_active.GradeId = model.GradeId;
				}
				this.model_active.ClassId = new Guid(g);
				this.model_active.CreateTime = new DateTime?(DateTime.Now);
				this.model_active.CreatorUserId = new Guid(text3);
				this.model_active.Description = description;
				ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text3));
				if (model2 != null)
				{
					this.model_active.CreatorName = model2.CName;
				}
				this.model_active.Name = name;
				this.model_active.TermId = this.modelTerm.ID;
				if (!string.IsNullOrEmpty(text4))
				{
					this.model_active.ID = new Guid(text4);
					if (this.bll_active.Update(this.model_active))
					{
						this.bll_attachment.DeletebyRelationId(new Guid(text4));
						this.model_attachment.CreatorName = this.model_active.CreatorName;
						this.model_attachment.CreatorUserId = this.model_active.CreatorUserId;
						this.model_attachment.RelationId = new Guid(text4);
						this.model_attachment.SchoolColumnId = this.model_active.SchoolColumnId;
						this.model_attachment.SchoolColumnPath = this.model_attachment.SchoolColumnPath;
						this.model_attachment.SchoolYear = this.model_active.SchoolYear;
						this.model_attachment.UploadTime = new DateTime?(DateTime.Now);
						this.model_attachment.FileType = new int?(1);
						if (context.Request.Files.Count > 0)
						{
							string text5 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								text,
								text3,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
							string text6 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text5);
							for (int i = 0; i < context.Request.Files.Count; i++)
							{
								HttpPostedFile httpPostedFile = context.Request.Files[i];
								if (httpPostedFile != null)
								{
									if (!Directory.Exists(text6))
									{
										Directory.CreateDirectory(text6);
									}
									string str = "jpg";
									string text7 = string.Concat(new string[]
									{
										DateTime.Now.Year.ToString(),
										DateTime.Now.Month.ToString(),
										DateTime.Now.Day.ToString(),
										DateTime.Now.Hour.ToString(),
										DateTime.Now.Minute.ToString(),
										DateTime.Now.Second.ToString(),
										DateTime.Now.Millisecond.ToString()
									});
									string filePath = text5 + text7 + "." + str;
									httpPostedFile.SaveAs(text6 + text7 + "." + str);
									this.model_attachment.FileName = text7;
									this.model_attachment.FilePath = filePath;
									this.bll_attachment.Add(this.model_attachment);
								}
							}
						}
						if (text2 != "")
						{
							JArray jarray = (JArray)JsonConvert.DeserializeObject(text2);
							for (int i = 0; i < jarray.Count; i++)
							{
								JObject jobject = (JObject)jarray[i];
								this.model_attachment.FileName = jobject["name"].ToString();
								this.model_attachment.FilePath = jobject["path"].ToString();
								this.bll_attachment.Add(this.model_attachment);
							}
						}
						actionResult.code = true;
						actionResult.msg = "保存成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "保存失败";
					}
				}
				else
				{
					this.model_active.ID = Guid.NewGuid();
					if (this.bll_active.Add(this.model_active))
					{
						this.model_attachment.CreatorName = this.model_active.CreatorName;
						this.model_attachment.CreatorUserId = this.model_active.CreatorUserId;
						this.model_attachment.RelationId = this.model_active.ID;
						this.model_attachment.SchoolColumnId = this.model_active.SchoolColumnId;
						this.model_attachment.SchoolColumnPath = this.model_attachment.SchoolColumnPath;
						this.model_attachment.SchoolYear = this.model_active.SchoolYear;
						this.model_attachment.UploadTime = new DateTime?(DateTime.Now);
						this.model_attachment.FileType = new int?(1);
						if (context.Request.Files.Count > 0)
						{
							string text5 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								text,
								text3,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
							string text6 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text5);
							for (int i = 0; i < context.Request.Files.Count; i++)
							{
								HttpPostedFile httpPostedFile = context.Request.Files[i];
								if (httpPostedFile != null)
								{
									if (!Directory.Exists(text6))
									{
										Directory.CreateDirectory(text6);
									}
									string str = "jpg";
									string text7 = string.Concat(new string[]
									{
										DateTime.Now.Year.ToString(),
										DateTime.Now.Month.ToString(),
										DateTime.Now.Day.ToString(),
										DateTime.Now.Hour.ToString(),
										DateTime.Now.Minute.ToString(),
										DateTime.Now.Second.ToString(),
										DateTime.Now.Millisecond.ToString()
									});
									string filePath = text5 + text7 + "." + str;
									httpPostedFile.SaveAs(text6 + text7 + "." + str);
									this.model_attachment.FileName = text7;
									this.model_attachment.FilePath = filePath;
									this.bll_attachment.Add(this.model_attachment);
								}
							}
						}
						actionResult.code = true;
						actionResult.msg = "保存成功";
						ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
						ecb_Active_School.ColumnId = this.model_active.SchoolColumnId;
						ecb_Active_School.ColumnPath = this.model_active.SchoolColumnPath;
						ecb_Active_School.ScoreType = new int?(1);
						ecb_Active_School.Score = new decimal?(1m);
						ecb_Active_School.ContinueDays = new int?(0);
						ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
						ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
						ecb_Active_School2.addActiveScore(ecb_Active_School);
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "保存失败";
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003AA8 File Offset: 0x00001CA8
		private void Delactivity(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				if (this.bll_active.Deleteall(new Guid(text)))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003B50 File Offset: 0x00001D50
		private void Getactiveitylist(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["ColumnId"];
			if (!string.IsNullOrEmpty(text))
			{
				string orderField = "CreateTime DESC ";
				int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
				int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
				DataTable dataTable = GetRecordByPageOrder.GetList("DA_XS_FeaturedActivities", pageSize, pageIndex, "*", string.Concat(new string[]
				{
					"SchoolColumnId = ",
					text2,
					" AND ClassId='",
					text,
					"'"
				}), orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("files");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text3 = string.Empty;
						DataTable dataTable2 = this.bll_attachment.GetList("RelationId='" + dataRow["ID"].ToString() + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							text3 = "[";
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								text3 += "{";
								text3 = text3 + "\"name\":\"" + dataRow2["FileName"].ToString() + "\",";
								text3 = text3 + "\"path\":\"" + dataRow2["FilePath"].ToString() + "\"";
								text3 += "},";
							}
							text3 = text3.Substring(0, text3.Length - 1);
							text3 += "]";
							dataRow["files"] = text3;
						}
					}
					actionResult.code = true;
					actionResult.data = dataTable;
					actionResult.maxLenght = GetRecordByPageOrder.GetCount("DA_XS_FeaturedActivities", string.Concat(new string[]
					{
						"SchoolColumnId = ",
						text2,
						" AND ClassId='",
						text,
						"'"
					}), null);
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd "
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00003EE0 File Offset: 0x000020E0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400000B RID: 11
		private string _type = "";

		// Token: 0x0400000C RID: 12
		private ECB.API.Model.DA_XS_FeaturedActivities model_active = new ECB.API.Model.DA_XS_FeaturedActivities();

		// Token: 0x0400000D RID: 13
		private ECB.API.BLL.DA_XS_FeaturedActivities bll_active = new ECB.API.BLL.DA_XS_FeaturedActivities();

		// Token: 0x0400000E RID: 14
		private ECB.API.Model.DA_XS_GrowAttachment model_attachment = new ECB.API.Model.DA_XS_GrowAttachment();

		// Token: 0x0400000F RID: 15
		private ECB.API.BLL.DA_XS_GrowAttachment bll_attachment = new ECB.API.BLL.DA_XS_GrowAttachment();

		// Token: 0x04000010 RID: 16
		private ECB.API.Model.JC_TermInfos modelTerm = new ECB.API.Model.JC_TermInfos();

		// Token: 0x04000011 RID: 17
		private ECB.API.BLL.JC_TermInfos bllTerm = new ECB.API.BLL.JC_TermInfos();

		// Token: 0x02000005 RID: 5
		private class File
		{
			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600001A RID: 26 RVA: 0x00003F58 File Offset: 0x00002158
			// (set) Token: 0x0600001B RID: 27 RVA: 0x00003F6F File Offset: 0x0000216F
			public string name { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600001C RID: 28 RVA: 0x00003F78 File Offset: 0x00002178
			// (set) Token: 0x0600001D RID: 29 RVA: 0x00003F8F File Offset: 0x0000218F
			public string path { get; set; }
		}
	}
}
