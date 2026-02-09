using System;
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
	// Token: 0x02000053 RID: 83
	public class student_works : IHttpHandler
	{
		// Token: 0x0600036E RID: 878 RVA: 0x00044B30 File Offset: 0x00042D30
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getList"))
				{
					if (!(text2 == "delete"))
					{
						if (!(text2 == "add"))
						{
							if (!(text2 == "getListByTeacher"))
							{
								if (text2 == "update")
								{
									this.update(context);
								}
							}
							else
							{
								this.GetListByTeacher(context);
							}
						}
						else
						{
							this.AddStudentWork(context);
						}
					}
					else
					{
						this.DeleteStudentWork(context);
					}
				}
				else
				{
					this.GetStudentWorksList(context);
				}
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00044BD0 File Offset: 0x00042DD0
		private void GetStudentWorksList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string str = context.Request.QueryString["studentId"];
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
				string showField = "b.*,a.FileName,FilePath,FileType";
				string text3 = "DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID";
				string strWhere = " StudentId in(" + str + ") ";
				string orderField = "CreateTime DESC ";
				int count = GetRecordByPageOrder.GetCount(text3, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text3, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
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

		// Token: 0x06000370 RID: 880 RVA: 0x00044D64 File Offset: 0x00042F64
		private void DeleteStudentWork(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				if (jc_StudentInfos.DeleteStudentWork(empty))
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
				actionResult.msg = "未获取到作品信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00044E18 File Offset: 0x00043018
		private void AddStudentWork(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.Form["StudentId"];
			string workName = context.Request.Form["WorkName"];
			string text = context.Request.Form["UserId"];
			string description = context.Request.Form["Description"];
			string text2 = context.Request.Form["Id"];
			string text3 = "";
			string[] array = new string[context.Request.Files.Count];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_StudentInfos model2 = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(g));
					if (model2 != null)
					{
						DataTable dataTable = new ECB.API.BLL.JC_ClassInfos().GetClassAndGradeBySchoolId(model.ColumnID.ToString(), 1, " and b.ID='" + model2.ClassID.ToString() + "' ").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							ECB.API.Model.DA_XS_StudentWorks da_XS_StudentWorks = new ECB.API.Model.DA_XS_StudentWorks();
							ECB.API.Model.DA_XS_GrowAttachment da_XS_GrowAttachment = new ECB.API.Model.DA_XS_GrowAttachment();
							if (text2 == "" && text2 == null)
							{
								da_XS_StudentWorks = this.bll_StudentWorks.GetModel(new Guid(text2));
								da_XS_GrowAttachment = this.bll_GrowAttachment.GetModelByRelationId(new Guid(text2));
							}
							da_XS_StudentWorks.SchoolColumnId = new int?(model.ColumnID);
							da_XS_StudentWorks.SchoolColumnPath = model.ColumnPath;
							da_XS_StudentWorks.SchoolYear = dataTable.Rows[0]["schoolyear"].ToString();
							da_XS_StudentWorks.TermId = new Guid(dataTable.Rows[0]["TermId"].ToString());
							da_XS_StudentWorks.GradeId = new Guid(dataTable.Rows[0]["GradeId"].ToString());
							da_XS_StudentWorks.ClassId = new Guid(dataTable.Rows[0]["ClassId"].ToString());
							da_XS_StudentWorks.StudentId = model2.ID;
							da_XS_StudentWorks.StudentName = model2.StudentName;
							da_XS_StudentWorks.WorkName = workName;
							da_XS_StudentWorks.Description = description;
							da_XS_StudentWorks.CreateTime = new DateTime?(DateTime.Now);
							da_XS_StudentWorks.IsShowInClass = false;
							da_XS_GrowAttachment.SchoolColumnId = new int?(model.ColumnID);
							da_XS_GrowAttachment.SchoolColumnPath = model.ColumnPath;
							if (context.Request.Files.Count > 0)
							{
								string text4 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
								{
									CodeTable.FileType.images,
									model.ColumnID,
									model.UserId,
									DateTime.Now.ToString("yyyy"),
									DateTime.Now.ToString("MM")
								});
								string text5 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text4);
								for (int i = 0; i < context.Request.Files.Count; i++)
								{
									HttpPostedFile httpPostedFile = context.Request.Files[i];
									if (httpPostedFile != null)
									{
										if (!Directory.Exists(text5))
										{
											Directory.CreateDirectory(text5);
										}
										array[i] = text3;
										httpPostedFile.SaveAs(text5 + httpPostedFile.FileName);
										text3 = text3 + (text5 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
									}
								}
								text3 = text3.Substring(0, text3.Length - 1);
								da_XS_GrowAttachment.FilePath = text3;
								da_XS_GrowAttachment.FileName = text4;
							}
							da_XS_GrowAttachment.UploadTime = new DateTime?(DateTime.Now);
							da_XS_GrowAttachment.FileType = new int?(1);
							da_XS_GrowAttachment.SchoolYear = da_XS_StudentWorks.SchoolYear;
							da_XS_GrowAttachment.CreatorUserId = da_XS_StudentWorks.StudentId;
							da_XS_GrowAttachment.CreatorName = da_XS_StudentWorks.StudentName;
							if (text2 == "" || text2 == null)
							{
								da_XS_StudentWorks.ID = Guid.NewGuid();
								da_XS_GrowAttachment.RelationId = da_XS_StudentWorks.ID;
								actionResult.code = true;
								if (!this.bll_StudentWorks.Add(da_XS_StudentWorks) || !this.bll_GrowAttachment.Add(da_XS_GrowAttachment))
								{
									actionResult.code = false;
									actionResult.msg = "作品发布失败！";
								}
								else
								{
									actionResult.code = true;
									actionResult.msg = "作品发布成功！";
									ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
									ecb_Active_School.ColumnId = da_XS_StudentWorks.SchoolColumnId;
									ecb_Active_School.ColumnPath = da_XS_StudentWorks.SchoolColumnPath;
									ecb_Active_School.ScoreType = new int?(3);
									ecb_Active_School.Score = new decimal?(1m);
									ecb_Active_School.ContinueDays = new int?(0);
									ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
									ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
									ecb_Active_School2.addActiveScore(ecb_Active_School);
								}
							}
							else
							{
								actionResult.code = true;
								if (!this.bll_StudentWorks.Update(da_XS_StudentWorks) || !this.bll_GrowAttachment.Update(da_XS_GrowAttachment))
								{
									actionResult.code = false;
									actionResult.msg = "作品修改失败！";
								}
								else
								{
									actionResult.code = true;
									actionResult.msg = "作品修改成功！";
								}
							}
						}
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000454A8 File Offset: 0x000436A8
		private void GetListByTeacher(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["classId"];
			string text3 = context.Request.QueryString["isShow"];
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			if (!string.IsNullOrEmpty(text2))
			{
				Guid.TryParse(text2, out empty2);
			}
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty) && !string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
				ECB.API.BLL.JC_Subjects jc_Subjects = new ECB.API.BLL.JC_Subjects();
				ECB.API.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(empty);
				if (modelByUserId != null)
				{
					string teachClassIds = jc_Subjects.GetTeachClassIds(modelByUserId.ColumnId, modelByUserId.UserNo, "");
					string text4;
					if (empty2 != Guid.Empty)
					{
						text4 = " b.ClassId='" + empty2 + "'";
					}
					else if (!string.IsNullOrEmpty(teachClassIds))
					{
						text4 = " b.ClassId in (" + teachClassIds + ")";
					}
					else
					{
						text4 = " 1=2 ";
					}
					if (!string.IsNullOrEmpty(text3))
					{
						text4 = text4 + " and IsShowInClass='" + text3 + "'";
					}
					string text5 = "  DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON b.ClassId=c.ID";
					string orderField = " CreateTime desc";
					DataTable dataTable = GetRecordByPageOrder.GetList(text5, pageSize, pageIndex, "b.*,a.FileName,FilePath,FileType,c.ClassName", text4, orderField, null).Tables[0];
					int count = GetRecordByPageOrder.GetCount(text5, text4, null);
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

		// Token: 0x06000373 RID: 883 RVA: 0x0004570C File Offset: 0x0004390C
		private void update(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["Id"];
			string value = context.Request.QueryString["IsShowInClass"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			ECB.API.Model.DA_XS_StudentWorks model = this.bll_StudentWorks.GetModel(empty);
			if (model != null)
			{
				model.IsShowInClass = Convert.ToBoolean(value);
				if (this.bll_StudentWorks.Update(model))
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000457F8 File Offset: 0x000439F8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000181 RID: 385
		private ECB.API.BLL.DA_XS_StudentWorks bll_StudentWorks = new ECB.API.BLL.DA_XS_StudentWorks();

		// Token: 0x04000182 RID: 386
		private ECB.API.BLL.DA_XS_GrowAttachment bll_GrowAttachment = new ECB.API.BLL.DA_XS_GrowAttachment();
	}
}
