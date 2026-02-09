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
	// Token: 0x02000059 RID: 89
	public class teacher_works : IHttpHandler
	{
		// Token: 0x060003BA RID: 954 RVA: 0x0004B078 File Offset: 0x00049278
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			switch (text2)
			{
			case "getList":
				this.GetTeacherHonorsList(context);
				break;
			case "delete":
				this.DeleteTeacherHonors(context);
				break;
			case "add":
				this.AddTeacherHonors(context);
				break;
			case "getListWorks":
				this.GetTeacherWorksList(context);
				break;
			case "deleteWorks":
				this.DeleteTeacherWorks(context);
				break;
			case "addWorks":
				this.AddTeacherWorks(context);
				break;
			case "typeCode":
				this.TypeCode(context);
				break;
			case "leveCode":
				this.LeveCode(context);
				break;
			case "rankCode":
				this.RankCode(context);
				break;
			case "audit":
				this.Audit(context);
				break;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0004B1E4 File Offset: 0x000493E4
		private void GetTeacherHonorsList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["UserId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string a = context.Request.QueryString["isPass"];
			string str = context.Request.QueryString["UserName"];
			string text4 = context.Request.QueryString["ColumnId"];
			string text5 = context.Request.QueryString["honorsId"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
				string text6 = "b.*,c.DictText as TypeName,d.DictText as LeveName,e.DictText as RankName,f.TName,";
				text6 += " STUFF(( SELECT '|' + v.FilePath FROM JC_AwardsAttachment v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.HonorCode) + ',%',',' + replace(b.ID,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') as FilePath, ";
				text6 += " STUFF(( SELECT '|' + CONVERT(varchar(50),v.ID) FROM JC_AwardsAttachment v ";
				text6 += " WHERE  PATINDEX('%,' + RTRIM(v.HonorCode) + ',%',',' + replace(b.ID,'|',',') + ',')>0 ";
				text6 += " FOR XML PATH('') ), 1, 1, '') as FilePathId ";
				string text7 = "JC_TeacherHonors b ";
				text7 += " left join Site_Dictionary c on b.TypeCode=c.DictValue and c.DictTypeId='20' ";
				text7 += " left join Site_Dictionary d on b.LeveCode=d.DictValue and d.DictTypeId='22' ";
				text7 += " left join Site_Dictionary e on b.RankCode=e.DictValue and e.DictTypeId='23' ";
				text7 += " left join UserInfos f on b.TeacherNo=f.UserNo and b.ColumnID=f.ColumnId ";
				string text8 = "";
				if (!string.IsNullOrEmpty(text5))
				{
					text8 = text8 + " b.ID='" + text5 + "'";
				}
				else
				{
					if (!string.IsNullOrEmpty(text4))
					{
						text8 = " b.ColumnID =" + text4;
					}
					else
					{
						text8 = " b.TeacherNo ='" + str + "' ";
					}
					if (a == "1")
					{
						object obj = text8;
						text8 = string.Concat(new object[]
						{
							obj,
							" AND (b.IsPassSchool=1 or (b.IsPassSchool=0 and b.SchoolPassBy!='",
							default(Guid),
							"'))"
						});
					}
					else
					{
						object obj = text8;
						text8 = string.Concat(new object[]
						{
							obj,
							" AND b.IsPassSchool=0 and b.SchoolPassBy='",
							default(Guid),
							"'"
						});
					}
				}
				string orderField = "b.CreateDate desc ";
				int count = GetRecordByPageOrder.GetCount(text7, text8, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text7, num, pageIndex, text6, text8, orderField, null).Tables[0];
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

		// Token: 0x060003BC RID: 956 RVA: 0x0004B550 File Offset: 0x00049750
		private void DeleteTeacherHonors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (new ECB.API.BLL.JC_TeacherHonors().Delete(empty))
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

		// Token: 0x060003BD RID: 957 RVA: 0x0004B5FC File Offset: 0x000497FC
		private void AddTeacherHonors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string awardsName = context.Request.Form["AwardsName"];
			string text = context.Request.Form["UserId"];
			string awardsDesc = context.Request.Form["AwardsDesc"];
			string typeCode = context.Request.Form["TypeCode"];
			string leveCode = context.Request.Form["LeveCode"];
			string rankCode = context.Request.Form["RankCode"];
			string text2 = context.Request.Form["Id"];
			string text3 = context.Request.Form["delFilePath"];
			string toAwardsUnit = context.Request.Form["ToAwardsUnit"];
			string s = context.Request.Form["AwardsDate"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.UserInfos userModel = new ECB.API.BLL.UserInfos().GetUserModel(model.UserId);
					if (userModel != null)
					{
						ECB.API.Model.JC_TeacherHonors jc_TeacherHonors = new ECB.API.Model.JC_TeacherHonors();
						ECB.API.Model.JC_AwardsAttachment jc_AwardsAttachment = new ECB.API.Model.JC_AwardsAttachment();
						if (!string.IsNullOrEmpty(text2))
						{
							jc_TeacherHonors = this.bll_TeacherHonors.GetModel(new Guid(text2));
							if (!string.IsNullOrEmpty(text3))
							{
								string idlist = text3.Substring(0, text3.Length - 1);
								this.bll_AwardsAttachment.DeleteList(idlist);
							}
							jc_AwardsAttachment.HonorCode = jc_TeacherHonors.ID;
						}
						else
						{
							jc_AwardsAttachment.HonorCode = Guid.NewGuid();
						}
						jc_TeacherHonors.TeacherNo = userModel.UserNo;
						jc_TeacherHonors.ColumnID = new int?(userModel.ColumnId);
						jc_TeacherHonors.ColumnPath = userModel.ColumnPath;
						jc_TeacherHonors.AwardsName = awardsName;
						jc_TeacherHonors.TypeCode = typeCode;
						jc_TeacherHonors.LeveCode = leveCode;
						jc_TeacherHonors.RankCode = rankCode;
						jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(s));
						jc_TeacherHonors.AwardsDesc = awardsDesc;
						jc_TeacherHonors.ToAwardsUnit = toAwardsUnit;
						jc_TeacherHonors.SchoolPassTime = null;
						jc_TeacherHonors.SchoolPassBy = default(Guid);
						jc_AwardsAttachment.SchoolColumnID = new int?(userModel.ColumnId);
						jc_AwardsAttachment.SchoolColumnPath = userModel.ColumnPath;
						jc_AwardsAttachment.UploadDate = new DateTime?(DateTime.Now);
						jc_AwardsAttachment.AttachmentType = new int?(1);
						if (context.Request.Files.Count > 0)
						{
							string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								model.ColumnID,
								model.UserId,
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
									string str = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
									string str2 = string.Concat(new string[]
									{
										DateTime.Now.Year.ToString(),
										DateTime.Now.Month.ToString(),
										DateTime.Now.Day.ToString(),
										DateTime.Now.Hour.ToString(),
										DateTime.Now.Minute.ToString(),
										DateTime.Now.Second.ToString(),
										DateTime.Now.Millisecond.ToString()
									});
									httpPostedFile.SaveAs(text4 + str2 + "." + str);
									string filePath = (text4 + str2 + "." + str).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "");
									jc_AwardsAttachment.FilePath = filePath;
									jc_AwardsAttachment.FileSize = new int?(context.Request.Files[i].ContentLength);
									jc_AwardsAttachment.FileFormatCode = context.Request.Files[0].ContentType;
									jc_AwardsAttachment.ID = Guid.NewGuid();
									this.bll_AwardsAttachment.Add(jc_AwardsAttachment);
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
							jc_TeacherHonors.ID = jc_AwardsAttachment.HonorCode;
							if (!this.bll_TeacherHonors.Add(jc_TeacherHonors))
							{
								actionResult.code = false;
								actionResult.msg = "荣誉发布失败！";
							}
							else
							{
								actionResult.code = true;
								actionResult.msg = "荣誉发布成功！";
								ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
								ecb_Active_School.ColumnId = jc_TeacherHonors.ColumnID;
								ecb_Active_School.ColumnPath = jc_TeacherHonors.ColumnPath;
								ecb_Active_School.ScoreType = new int?(2);
								ecb_Active_School.Score = new decimal?(1m);
								ecb_Active_School.ContinueDays = new int?(0);
								ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
								ECB.API.BLL.ecb_Active_School ecb_Active_School2 = new ECB.API.BLL.ecb_Active_School();
								ecb_Active_School2.addActiveScore(ecb_Active_School);
							}
						}
						else
						{
							jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Now);
							jc_TeacherHonors.LastEditBy = userModel.UserID;
							if (!this.bll_TeacherHonors.Update(jc_TeacherHonors))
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
						if (actionResult.code)
						{
							string roleName = CodeTable.AdminRoleLevel.SchoolAdmin.ToString();
							DataTable dataTable = new ECB.API.BLL.aspnet_Roles().GetRoleList(roleName, userModel.ColumnId).Tables[0];
							string msg_content = string.Concat(new object[]
							{
								"{\"content\":\"",
								userModel.TName,
								"教师的荣誉待审核。\",\"url\":\"/htmls/app-list/teacherHonors_audit.html?id=",
								jc_TeacherHonors.ID,
								"\",\"pcUrl\":\"\"}"
							});
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.id = Guid.NewGuid();
							xy_app_msg.cateId = "11";
							xy_app_msg.catePath = "11";
							xy_app_msg.businessId = jc_TeacherHonors.ID.ToString();
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = userModel.UserID;
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.receive_num = new int?(dataTable.Rows.Count);
							xy_app_msg.msg_title = "教师荣誉待审核";
							xy_app_msg.msg_content = msg_content;
							new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
							ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
							xy_app_msg_receive.msgId = xy_app_msg.id;
							xy_app_msg_receive.cateId = xy_app_msg.cateId;
							xy_app_msg_receive.catePath = xy_app_msg.catePath;
							xy_app_msg_receive.msg_title = "教师荣誉待审核";
							xy_app_msg_receive.msg_content = msg_content;
							xy_app_msg_receive.send_time = xy_app_msg.send_time;
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								xy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
								new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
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

		// Token: 0x060003BE RID: 958 RVA: 0x0004BF4C File Offset: 0x0004A14C
		private void GetTeacherWorksList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string str = context.Request.QueryString["UserId"];
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
				string showField = "*";
				string text3 = " ecb_teacher_works ";
				string strWhere = " UserId ='" + str + "' ";
				string orderField = "UploadTime DESC ";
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

		// Token: 0x060003BF RID: 959 RVA: 0x0004C0E0 File Offset: 0x0004A2E0
		private void DeleteTeacherWorks(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (new ECB.API.BLL.ecb_teacher_works().Delete(empty))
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

		// Token: 0x060003C0 RID: 960 RVA: 0x0004C18C File Offset: 0x0004A38C
		private void AddTeacherWorks(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string title = context.Request.Form["Title"];
			string text = context.Request.Form["UserId"];
			string worksDesc = context.Request.Form["WorksDesc"];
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
					ECB.API.Model.UserInfos userModel = new ECB.API.BLL.UserInfos().GetUserModel(model.UserId);
					if (userModel != null)
					{
						ECB.API.Model.ecb_teacher_works ecb_teacher_works = new ECB.API.Model.ecb_teacher_works();
						if (!string.IsNullOrEmpty(text2))
						{
							ecb_teacher_works = this.bll_teacher_works.GetModel(new Guid(text2));
						}
						ecb_teacher_works.UserId = userModel.UserID;
						ecb_teacher_works.ColumnId = new int?(userModel.ColumnId);
						ecb_teacher_works.ColumnPath = userModel.ColumnPath;
						ecb_teacher_works.Title = title;
						ecb_teacher_works.WorksDesc = worksDesc;
						ecb_teacher_works.UploadTime = new DateTime?(DateTime.Now);
						if (context.Request.Files.Count > 0)
						{
							string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								model.ColumnID,
								model.UserId,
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
									array[i] = text3;
									string str = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
									string str2 = string.Concat(new string[]
									{
										DateTime.Now.Year.ToString(),
										DateTime.Now.Month.ToString(),
										DateTime.Now.Day.ToString(),
										DateTime.Now.Hour.ToString(),
										DateTime.Now.Minute.ToString(),
										DateTime.Now.Second.ToString(),
										DateTime.Now.Millisecond.ToString()
									});
									httpPostedFile.SaveAs(text4 + str2 + "." + str);
									text3 = text3 + (text4 + str2 + "." + str).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
								}
							}
							text3 = text3.Substring(0, text3.Length - 1);
							ecb_teacher_works.UploadFilePath = text3;
							ecb_teacher_works.UploadFileName = text4.Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "");
						}
						if (string.IsNullOrEmpty(text2))
						{
							ecb_teacher_works.Id = Guid.NewGuid();
							if (!this.bll_teacher_works.Add(ecb_teacher_works))
							{
								actionResult.code = false;
								actionResult.msg = "作品发布失败！";
							}
							else
							{
								actionResult.code = true;
								actionResult.msg = "作品发布成功！";
								ECB.API.Model.ecb_Active_School ecb_Active_School = new ECB.API.Model.ecb_Active_School();
								ecb_Active_School.ColumnId = ecb_teacher_works.ColumnId;
								ecb_Active_School.ColumnPath = ecb_teacher_works.ColumnPath;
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
							if (!this.bll_teacher_works.Update(ecb_teacher_works))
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

		// Token: 0x060003C1 RID: 961 RVA: 0x0004C708 File Offset: 0x0004A908
		private void TypeCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId='20'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0004C77C File Offset: 0x0004A97C
		private void LeveCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId='22'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0004C7F0 File Offset: 0x0004A9F0
		private void RankCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId='23'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0004C864 File Offset: 0x0004AA64
		private void Audit(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["UserId"];
			string text2 = context.Request.Form["id"];
			string a = context.Request.Form["isPassed"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_TeacherHonors jc_TeacherHonors = new ECB.API.Model.JC_TeacherHonors();
					if (!string.IsNullOrEmpty(text2))
					{
						jc_TeacherHonors = this.bll_TeacherHonors.GetModel(new Guid(text2));
						jc_TeacherHonors.IsPassSchool = (a == "1");
						jc_TeacherHonors.SchoolPassTime = new DateTime?(DateTime.Now);
						jc_TeacherHonors.SchoolPassBy = new Guid(text);
						if (!this.bll_TeacherHonors.Update(jc_TeacherHonors))
						{
							actionResult.code = false;
							actionResult.msg = "荣誉审核失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "荣誉审核成功！";
						}
						if (actionResult.code)
						{
							if (actionResult.code)
							{
								ECB.API.Model.UserInfos modelByUserNo = new ECB.API.BLL.UserInfos().GetModelByUserNo(jc_TeacherHonors.TeacherNo);
								string msg_content;
								if (a == "1")
								{
									msg_content = string.Concat(new object[]
									{
										"{\"content\":\"",
										modelByUserNo.TName,
										"教师的荣誉审核通过。\",\"url\":\"/htmls/app-list/teacherHonors_list.html?id=",
										jc_TeacherHonors.ID,
										"&type=1\",\"pcUrl\":\"\"}"
									});
								}
								else
								{
									msg_content = string.Concat(new object[]
									{
										"{\"content\":\"",
										modelByUserNo.TName,
										"教师的荣誉审核不通过。\",\"url\":\"/htmls/app-list/teacherHonors_list.html?id=",
										jc_TeacherHonors.ID,
										"&type=0\",\"pcUrl\":\"\"}"
									});
								}
								ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
								xy_app_msg.id = Guid.NewGuid();
								xy_app_msg.cateId = "11";
								xy_app_msg.catePath = "11";
								xy_app_msg.businessId = jc_TeacherHonors.ID.ToString();
								xy_app_msg.send_time = new DateTime?(DateTime.Now);
								xy_app_msg.send_userId = model.UserId;
								xy_app_msg.msg_type = new int?(2);
								xy_app_msg.receive_type = new int?(2);
								xy_app_msg.receive_num = new int?(1);
								xy_app_msg.msg_title = "教师荣誉审核结果";
								xy_app_msg.msg_content = msg_content;
								new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
								ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
								xy_app_msg_receive.msgId = xy_app_msg.id;
								xy_app_msg_receive.cateId = xy_app_msg.cateId;
								xy_app_msg_receive.catePath = xy_app_msg.catePath;
								xy_app_msg_receive.msg_title = "教师荣誉审核结果";
								xy_app_msg_receive.msg_content = msg_content;
								xy_app_msg_receive.send_time = xy_app_msg.send_time;
								xy_app_msg_receive.userId = modelByUserNo.UserID;
								new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0004CBE4 File Offset: 0x0004ADE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400019C RID: 412
		private ECB.API.BLL.JC_TeacherHonors bll_TeacherHonors = new ECB.API.BLL.JC_TeacherHonors();

		// Token: 0x0400019D RID: 413
		private ECB.API.BLL.JC_AwardsAttachment bll_AwardsAttachment = new ECB.API.BLL.JC_AwardsAttachment();

		// Token: 0x0400019E RID: 414
		private ECB.API.BLL.ecb_teacher_works bll_teacher_works = new ECB.API.BLL.ecb_teacher_works();
	}
}
