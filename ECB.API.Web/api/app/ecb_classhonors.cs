using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000014 RID: 20
	public class ecb_classhonors : IHttpHandler
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00014B2C File Offset: 0x00012D2C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			switch (text2)
			{
			case "getList":
				this.getHonorsList(context);
				break;
			case "getHonersImg":
				this.getHonersImg(context);
				break;
			case "delete":
				this.deleteHonors(context);
				break;
			case "add":
				this.addHonors(context);
				break;
			case "update":
				this.updateHonors(context);
				break;
			case "getClassList":
				this.GetClassList(context);
				break;
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00014C28 File Offset: 0x00012E28
		private void getHonorsList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["isShow"];
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			string showField = "a.ID,a.ClassId,e.ClassName,a.AwardsName,a.AwardsDesc,CONVERT(varchar(100),a.AwardsDate,23) AwardsDate,a.is_show,b.DictText AS TypeName,b.DictValue AS TypeCode,c.DictText AS LeveName,c.DictValue AS LeveCode,d.DictText AS RankName,d.DictValue AS RankCode,(SELECT TOP 1 b.FilePath FROM dbo.ecb_class_honor_attachement b WHERE a.ID=b.HonorCode ORDER BY b.UploadDate) FilePath";
			string text3 = "dbo.ecb_class_honor a LEFT JOIN Site_Dictionary b ON a.TypeCode=b.DictValue AND b.DictTypeId=20 LEFT JOIN Site_Dictionary c ON a.LeveCode=c.DictValue AND c.DictTypeId=22 LEFT JOIN Site_Dictionary d ON a.RankCode=d.DictValue AND d.DictTypeId=23 LEFT JOIN dbo.JC_ClassInfos e ON a.ClassId=e.ID ";
			string text4 = " ClassId ='" + empty + "'";
			if (!string.IsNullOrEmpty(text2))
			{
				text4 = text4 + " and is_show='" + text2 + "'";
			}
			string orderField = "CreatDate DESC ";
			DataTable dataTable = GetRecordByPageOrder.GetList(text3, pageSize, pageIndex, showField, text4, orderField, null).Tables[0];
			int count = GetRecordByPageOrder.GetCount(text3, text4, null);
			if (dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.obj = count;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00014DB4 File Offset: 0x00012FB4
		private void getHonersImg(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["HonordId"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelhonor = this.bllhonor.GetModel(new Guid(text));
				if (this.modelhonor != null)
				{
					DataTable dataTable = this.bllachhonor.GetList(" HonorCode='" + text + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
				IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
				{
					DateTimeFormat = "yyyy-MM-dd HH:mm"
				};
				context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00014EB0 File Offset: 0x000130B0
		private void deleteHonors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.Form["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				this.modelhonor = this.bllhonor.GetModel(empty);
				if (this.modelhonor != null)
				{
					if (this.bllhonor.Delete(empty) && this.bllachhonor.Delete(this.modelhonor.ID))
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
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到荣誉信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00014F9C File Offset: 0x0001319C
		private void addHonors(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string awardsName = context.Request.Form["AwardsName"];
			string text = context.Request.Form["ClassId"];
			string awardsDesc = context.Request.Form["AwardsDesc"];
			string typeCode = context.Request.Form["TypeCode"];
			string leveCode = context.Request.Form["LeveCode"];
			string rankCode = context.Request.Form["RankCode"];
			string text2 = context.Request.Form["Id"];
			string text3 = context.Request.Form["delFilePath"];
			string s = context.Request.Form["AwardsDate"];
			string s2 = context.Request.Form["IsShow"];
			string g = context.Request.Form["UserId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(g));
				if (model != null)
				{
					ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
					ECB.API.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(empty);
					if (model2 != null)
					{
						ECB.API.Model.ecb_class_honor ecb_class_honor = new ECB.API.Model.ecb_class_honor();
						ECB.API.Model.ecb_class_honor_attachement ecb_class_honor_attachement = new ECB.API.Model.ecb_class_honor_attachement();
						if (!string.IsNullOrEmpty(text2))
						{
							ecb_class_honor = this.bllhonor.GetModel(new Guid(text2));
							if (!string.IsNullOrEmpty(text3))
							{
								string idlist = text3.Substring(0, text3.Length - 1);
								this.bllachhonor.DeleteList(idlist);
							}
						}
						else
						{
							ecb_class_honor.ID = Guid.NewGuid();
						}
						ecb_class_honor.ClassId = model2.ID;
						ecb_class_honor.ColumnID = new int?(int.Parse(model2.SchoolId));
						ecb_class_honor.ColumnPath = model2.SchoolColumnPath;
						ecb_class_honor.AwardsName = awardsName;
						ecb_class_honor.TypeCode = typeCode;
						ecb_class_honor.LeveCode = leveCode;
						ecb_class_honor.RankCode = rankCode;
						ecb_class_honor.AwardsDate = new DateTime?(DateTime.Parse(s));
						ecb_class_honor.AwardsDesc = awardsDesc;
						ecb_class_honor.is_show = new int?(int.Parse(s2));
						ecb_class_honor.LastEditDate = new DateTime?(DateTime.Now);
						ecb_class_honor.LastEditBy = model.UserId;
						if (context.Request.Files.Count > 0)
						{
							string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								model2.SchoolId,
								model2.ID,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
							string text4 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
							for (int i = 0; i < context.Request.Files.Count; i++)
							{
								HttpPostedFile httpPostedFile = context.Request.Files[i];
								if (httpPostedFile != null)
								{
									if (!Directory.Exists(text4))
									{
										Directory.CreateDirectory(text4);
									}
									httpPostedFile.SaveAs(text4 + httpPostedFile.FileName);
									string filePath = (text4 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "");
									ecb_class_honor_attachement.HonorCode = ecb_class_honor.ID;
									ecb_class_honor_attachement.FileName = httpPostedFile.FileName;
									ecb_class_honor_attachement.FilePath = filePath;
									ecb_class_honor_attachement.UploadDate = new DateTime?(DateTime.Now);
									ecb_class_honor_attachement.SchoolColumnID = ecb_class_honor.ColumnID;
									ecb_class_honor_attachement.SchoolColumnPath = ecb_class_honor.ColumnPath;
									ecb_class_honor_attachement.ID = Guid.NewGuid();
									this.bllachhonor.Add(ecb_class_honor_attachement);
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							ecb_class_honor.CreatDate = new DateTime?(DateTime.Now);
							if (!this.bllhonor.Add(ecb_class_honor))
							{
								actionResult.code = false;
								actionResult.msg = "荣誉发布失败！";
							}
							else
							{
								actionResult.code = true;
								actionResult.msg = "荣誉发布成功！";
								ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
								ecb_Active_School.ColumnId = ecb_class_honor.ColumnID;
								ecb_Active_School.ColumnPath = ecb_class_honor.ColumnPath;
								ecb_Active_School.ScoreType = new int?(2);
								ecb_Active_School.Score = new decimal?(1m);
								ecb_Active_School.ContinueDays = new int?(0);
								ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
								ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
								ecb_Active_School2.addActiveScore(ecb_Active_School);
							}
						}
						else if (!this.bllhonor.Update(ecb_class_honor))
						{
							actionResult.code = false;
							actionResult.msg = "荣誉修改失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "荣誉修改成功！";
						}
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00015564 File Offset: 0x00013764
		private void updateHonors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["IsShowInClass"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			this.modelhonor = this.bllhonor.GetModel(empty);
			if (this.modelhonor != null && !string.IsNullOrEmpty(text2))
			{
				this.modelhonor.is_show = new int?(int.Parse(text2));
				if (this.bllhonor.Update(this.modelhonor))
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00015670 File Offset: 0x00013870
		private void GetClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.JC_GradeInfos jc_GradeInfos = new ECB.API.BLL.JC_GradeInfos();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			int schoolId = 0;
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["isHeadTeacher"];
			string text3 = DataSecurity.FilteSQLStrAll(context.Request.QueryString["userName"]);
			actionResult.code = false;
			actionResult.msg = "未获取到请假信息";
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolId))
			{
				if (text2.ToLower() == "true")
				{
					List<ecb_classhonors.CollapseEntity> list = new List<ecb_classhonors.CollapseEntity>();
					DataSet gradeByHeadTeacher = jc_GradeInfos.GetGradeByHeadTeacher(schoolId, text3);
					if (gradeByHeadTeacher != null && gradeByHeadTeacher.Tables.Count > 0 && gradeByHeadTeacher.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in gradeByHeadTeacher.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataSet list2 = jc_ClassInfos.GetList(string.Concat(new string[]
							{
								"GradeId='",
								dataRow["ID"].ToString(),
								"' and TeacherNo='",
								text3,
								"'"
							}));
							if (list2.Tables[0].Rows.Count > 0)
							{
								ecb_classhonors.CollapseEntity collapseEntity = new ecb_classhonors.CollapseEntity
								{
									id = dataRow["ID"].ToString(),
									name = dataRow["GradeName"].ToString(),
									parentId = text.ToString()
								};
								if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
								{
									foreach (object obj2 in list2.Tables[0].Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										ecb_classhonors.CollapseEntity item = new ecb_classhonors.CollapseEntity
										{
											id = dataRow2["ID"].ToString(),
											name = dataRow2["ClassName"].ToString(),
											parentId = collapseEntity.id
										};
										collapseEntity.childs.Add(item);
									}
								}
								list.Add(collapseEntity);
							}
						}
					}
					if (list.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = list;
					}
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00015A50 File Offset: 0x00013C50
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000063 RID: 99
		private ECB.API.Model.ecb_class_honor modelhonor = new ECB.API.Model.ecb_class_honor();

		// Token: 0x04000064 RID: 100
		private ECB.API.BLL.ecb_class_honor bllhonor = new ECB.API.BLL.ecb_class_honor();

		// Token: 0x04000065 RID: 101
		private ECB.API.BLL.ecb_class_honor_attachement bllachhonor = new ECB.API.BLL.ecb_class_honor_attachement();

		// Token: 0x02000015 RID: 21
		private class CollapseEntity
		{
			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000F8 RID: 248 RVA: 0x00015A90 File Offset: 0x00013C90
			// (set) Token: 0x060000F9 RID: 249 RVA: 0x00015AA7 File Offset: 0x00013CA7
			public string name { get; set; }

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000FA RID: 250 RVA: 0x00015AB0 File Offset: 0x00013CB0
			// (set) Token: 0x060000FB RID: 251 RVA: 0x00015AC7 File Offset: 0x00013CC7
			public string id { get; set; }

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000FC RID: 252 RVA: 0x00015AD0 File Offset: 0x00013CD0
			// (set) Token: 0x060000FD RID: 253 RVA: 0x00015AE7 File Offset: 0x00013CE7
			public string photo { get; set; }

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000FE RID: 254 RVA: 0x00015AF0 File Offset: 0x00013CF0
			// (set) Token: 0x060000FF RID: 255 RVA: 0x00015B07 File Offset: 0x00013D07
			public string path { get; set; }

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000100 RID: 256 RVA: 0x00015B10 File Offset: 0x00013D10
			// (set) Token: 0x06000101 RID: 257 RVA: 0x00015B27 File Offset: 0x00013D27
			public string parentId { get; set; }

			// Token: 0x04000066 RID: 102
			public List<ecb_classhonors.CollapseEntity> childs = new List<ecb_classhonors.CollapseEntity>();
		}
	}
}
