using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000079 RID: 121
	public class TeacherInfo
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x00071D64 File Offset: 0x0006FF64
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getUserInfo":
				this.getUserInfo(context);
				break;
			case "getTeacherInfoByClassId":
				this.getTeacherInfoByClassId(context);
				break;
			case "getTeacherDept":
				this.getTeacherDept(context);
				break;
			case "getTeacherHonors":
				this.getTeacherHonors(context);
				break;
			case "getTeacherHonorsInfo":
				this.getTeacherHonorsInfo(context);
				break;
			case "getTeacherWork":
				this.getTeacherWork(context);
				break;
			case "getTeacherWorkInfo":
				this.getTeacherWorkInfo(context);
				break;
			case "getProminentTeaInfo":
				this.getProminentTeaInfo(context);
				break;
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00071E90 File Offset: 0x00070090
		private void getUserInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Teachers teachers = new Teachers();
			string text = context.Request.QueryString["id"];
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					ECB.API.Model.UserInfos modelByUserId = new ECB.API.BLL.UserInfos().GetModelByUserId(this.model_Membership.UserId);
					if (modelByUserId != null)
					{
						ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(modelByUserId.ColumnId));
						if (curTerm != null)
						{
							Guid id = curTerm.ID;
							List<ClassInfos> list = new List<ClassInfos>();
							teachers.teacherUserNo = this.model_Membership.TeacherNo.ToString();
							teachers.teacherUserId = new Guid(this.model_Membership.UserId.ToString());
							teachers.teacherName = this.model_Membership.CName.ToString();
							if (modelByUserId.Sex.ToString() == "1" || modelByUserId.Sex.ToString() == "男")
							{
								teachers.sex = "男";
							}
							else if (modelByUserId.Sex.ToString() == "2" || modelByUserId.Sex.ToString() == "女")
							{
								teachers.sex = "女";
							}
							else
							{
								teachers.sex = "未知";
							}
							if (!string.IsNullOrEmpty(modelByUserId.Birthday.ToString()))
							{
								teachers.birthDay = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(modelByUserId.Birthday.ToString()));
								DateTime today = DateTime.Today;
								int num = today.Year - Convert.ToDateTime(modelByUserId.Birthday.ToString()).Year;
								if (Convert.ToDateTime(modelByUserId.Birthday.ToString()) > today.AddYears(-num))
								{
									num--;
								}
								teachers.age = num;
							}
							teachers.IdCardNo = this.model_Membership.IDCardNo.ToString();
							if (!string.IsNullOrEmpty(this.model_Membership.MobilePhone))
							{
								teachers.phone = DESEncrypt.Decrypt(this.model_Membership.MobilePhone);
							}
							teachers.photo = this.model_Membership.Photo.ToString();
							teachers.cengYongMing = modelByUserId.CengYongMing;
							teachers.nameQuanPin = modelByUserId.NameQuanPin;
							teachers.NativeName = modelByUserId.NativeID;
							if (!string.IsNullOrEmpty(modelByUserId.NationalID.ToString()))
							{
								DataTable dataTable = this.bll_Dictionary.GetList("DictTypeId=1 AND DictValue='" + modelByUserId.NationalID + "'").Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									teachers.nationalName = dataTable.Rows[0]["DictText"].ToString();
								}
							}
							if (!string.IsNullOrEmpty(modelByUserId.PoliticalID.ToString()))
							{
								DataTable dataTable = this.bll_Dictionary.GetList("DictTypeId=2 AND DictValue='" + modelByUserId.PoliticalID + "'").Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									teachers.politicalName = dataTable.Rows[0]["DictText"].ToString();
								}
							}
							teachers.introduce = "";
							DataTable dataTable2 = this.bllInterface.GetList("distinct CAST( SubjectCode AS int ) _order,d.DictText,d.DictValue", "dbo.JC_Subjects s LEFT JOIN dbo.Site_Dictionary d ON d.DictValue=s.SubjectCode AND d.DictTypeId=28", string.Concat(new object[]
							{
								"TeacherNo='",
								this.model_Membership.TeacherNo.ToString(),
								"' AND TermID='",
								id,
								"'   and  s.StatusCode=1"
							}), "_order").Tables[0];
							List<string> list2 = new List<string>();
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list2.Add(dataRow["DictText"].ToString());
								dictionary.Add(dataRow["DictValue"].ToString(), dataRow["DictText"].ToString());
							}
							teachers.subjectName = string.Join(",", list2.ToArray());
							teachers.subjects = dictionary;
							if (this.model_ClassInfos.TeacherNo == this.model_Membership.TeacherNo.ToString())
							{
								teachers.isHeadmaster = true;
							}
							else
							{
								teachers.isHeadmaster = false;
							}
							DataTable dataTable3 = this.bllInterface.GetList("DISTINCT(ClassID)", "dbo.JC_Subjects", string.Concat(new object[]
							{
								"TermID='",
								id,
								"' AND TeacherNo='",
								this.model_Membership.TeacherNo.ToString(),
								"' and StatusCode='1'"
							})).Tables[0];
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								this.model_ClassInfos = this.bll_ClassInfos.GetModel(new Guid(dataRow2["ClassID"].ToString()));
								if (this.model_ClassInfos != null)
								{
									list.Add(new ClassInfos
									{
										className = this.model_ClassInfos.ClassName,
										classLogo = "",
										headTeacherName = this.model_ClassInfos.HeadTeacherName,
										headTeacherNo = this.model_ClassInfos.TeacherNo,
										headTeacherId = new Guid(this.model_Membership.UserId.ToString()),
										classCount = this.bllStudent.GetRecordCount("ClassId='" + this.model_ClassInfos.ID + "'"),
										classDeclaration = ""
									});
								}
							}
							ECB.API.Model.UserInfos_Summarys model = new ECB.API.BLL.UserInfos_Summarys().GetModel(modelByUserId.UserID);
							if (model != null)
							{
								teachers.UserSummary = model.UserSummary;
							}
							ECB.API.Model.UserInfos_Teacher model2 = new ECB.API.BLL.UserInfos_Teacher().GetModel(modelByUserId.UserID);
							if (model2 != null)
							{
								DataTable dataTable4 = this.bllInterface.GetList("*", "Site_Dictionary", "DictTypeId=9 and DictValue ='" + model2.PinJobTtileId + "'").Tables[0];
								if (dataTable4 != null && dataTable4.Rows.Count > 0)
								{
									teachers.PinJobTtile = dataTable4.Rows[0]["DictText"].ToString();
								}
							}
							teachers.UserTypeName = modelByUserId.UserTypeName;
							teachers.classList = list;
							actionResult.data = teachers;
							actionResult.code = true;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00072704 File Offset: 0x00070904
		private void getTeacherInfoByClassId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<Teachers> list = new List<Teachers>();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
					if (curTerm != null)
					{
						Guid id2 = curTerm.ID;
						this.model_User = this.bll_User.GetModelByUserNo(this.model_ClassInfos.TeacherNo);
						if (this.model_User != null)
						{
							this.model_Membership = this.bll_Membership.GetModel(this.model_User.UserID);
							if (this.model_Membership != null)
							{
								List<ClassInfos> list2 = new List<ClassInfos>();
								Teachers teachers = new Teachers();
								ECB.API.Model.UserInfos modelByUserId = new ECB.API.BLL.UserInfos().GetModelByUserId(this.model_Membership.UserId);
								if (modelByUserId != null)
								{
									teachers.teacherName = this.model_User.TName;
									teachers.photo = this.model_Membership.Photo;
									teachers.teacherUserId = this.model_Membership.UserId;
									teachers.subjectName = "班主任";
								}
								list.Add(teachers);
							}
						}
						DataTable dataTable = this.bllInterface.GetList("CAST( SubjectCode AS int ) _order,b.UserName ,b.CName ,Photo,DictText,b.UserId", "ecb_TimeTable a LEFT JOIN dbo.aspnet_Membership b ON a.TeacherId=b.UserId LEFT JOIN dbo.Site_Dictionary c ON c.DictValue=a.SubjectCode AND c.DictTypeId=28 ", string.Concat(new object[]
						{
							" a.TermID='",
							curTerm.ID,
							"' AND a.ClassID='",
							text,
							"' and UserId is not null  group by b.UserName ,b.CName ,Photo,DictText,b.UserId,SubjectCode "
						}), "_order").Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(new Teachers
							{
								teacherUserId = new Guid(dataRow["UserId"].ToString()),
								teacherName = dataRow["CName"].ToString(),
								photo = dataRow["Photo"].ToString(),
								subjectName = dataRow["DictText"].ToString()
							});
						}
					}
					actionResult.data = list;
					if (list.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00072A0C File Offset: 0x00070C0C
		private void getTeacherDept(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bllInterface.GetList("DeptId,UserID,UserNo,TName,DeptName,c.DeptDesc,DeptPhone", "dbo.UserInfos a  LEFT JOIN dbo.JC_TeacherDept b ON a.UserNo=b.TeacherNo LEFT JOIN dbo.JC_Department c ON c.ID=b.DeptId AND c.DeptPath=b.DeptPath", "UserID = '" + text + "'", " c.Id,c.DeptPath ").Tables[0];
				actionResult.data = dataTable;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00072ADC File Offset: 0x00070CDC
		private void getTeacherHonors(HttpContext context)
		{
			int top = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["Top"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out top);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					DataTable dataTable = this.bllInterface.GetList(top, "a.FilePath,b.* ", "JC_AwardsAttachment a LEFT JOIN JC_TeacherHonors b ON b.ID=a.HonorCode", "TeacherNo='" + this.model_Membership.TeacherNo + "' AND  AttachmentType =1 AND FileFormatCode IN ('.jpg','.gif','.png')", "LastEditDate DESC").Tables[0];
					actionResult.data = dataTable;
					if (dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00072C1C File Offset: 0x00070E1C
		private void getTeacherHonorsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Honors honors = new Honors();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.JC_TeacherHonors model = new ECB.API.BLL.JC_TeacherHonors().GetModel(id);
				if (model != null)
				{
					honors.modelTeacherHonors = model;
					DataTable dataTable = new ECB.API.BLL.JC_AwardsAttachment().GetList("HonorCode='" + model.ID + "' and AttachmentType='1'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						honors.filePath = dataTable.Rows[0]["FilePath"].ToString();
						honors.FileFormatCode = dataTable.Rows[0]["FileFormatCode"].ToString();
					}
					this.model_User = this.bll_User.GetModelByUserNo(model.TeacherNo);
					if (this.model_User != null)
					{
						honors.userName = this.model_User.TName;
					}
					if (!string.IsNullOrEmpty(model.TypeCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=20 AND DictValue='" + model.TypeCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							honors.typeName = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(model.LeveCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=22 AND DictValue='" + model.LeveCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							honors.levelName = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(model.RankCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=23 AND DictValue='" + model.RankCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							honors.rankName = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					actionResult.data = honors;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00072F14 File Offset: 0x00071114
		private void getTeacherWork(HttpContext context)
		{
			int top = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["top"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out top);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				this.model_Membership = this.bll_Membership.GetModel(guid);
				if (this.model_Membership != null)
				{
					DataTable dataTable = this.bllInterface.GetList(top, "Id,Title,UploadFilePath", "(SELECT Id,Title,UploadFilePath,UploadTime,UserId FROM ecb_teacher_works WHERE ISNULL(UploadFileName,'')<>'' UNION\r\n                    SELECT  a.Id,a.AwardsName AS Title,b.FilePath AS UploadFilePath,a.CreateDate AS UploadTime,c.UserID\r\n                     FROM JC_TeacherHonors a LEFT JOIN JC_AwardsAttachment b ON a.ID=b.HonorCode LEFT JOIN userinfos c ON a.TeacherNo=c.UserNo WHERE a.IsPassSchool=1 AND ISNULL(FilePath,'')<>'')x", "UserId='" + guid + "'", "UploadTime DESC").Tables[0];
					actionResult.data = dataTable;
					if (dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00073050 File Offset: 0x00071250
		private void getTeacherWorkInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.ecb_teacher_works model = new ECB.API.BLL.ecb_teacher_works().GetModel(id);
				if (model != null)
				{
					actionResult.data = model;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000730E0 File Offset: 0x000712E0
		private void getProminentTeaInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnid"];
			int columnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataTable dataTable = new ECB.API.BLL.ecb_ProminentTeacher().GetProminentTeacherList(columnId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x04000252 RID: 594
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x04000253 RID: 595
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x04000254 RID: 596
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000255 RID: 597
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000256 RID: 598
		private ECB.API.BLL.Site_Dictionary bll_Dictionary = new ECB.API.BLL.Site_Dictionary();

		// Token: 0x04000257 RID: 599
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000258 RID: 600
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000259 RID: 601
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x0400025A RID: 602
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x0400025B RID: 603
		private Interface bllInterface = new Interface();
	}
}
