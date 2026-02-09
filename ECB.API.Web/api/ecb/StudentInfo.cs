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

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000078 RID: 120
	public class StudentInfo
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0006EE7C File Offset: 0x0006D07C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getStudentInfoByClassId":
				this.getStudentInfoByClassId(context);
				break;
			case "getNormalStudentInfoByClassId":
				this.getNormalStudentInfoByClassId(context);
				break;
			case "getClassLeaderByClassId":
				this.getClassLeaderByClassId(context);
				break;
			case "getStudentInfo":
				this.getStudentInfo(context);
				break;
			case "getDutyStudent":
				this.getDutyStudent(context);
				break;
			case "getStudentHonors":
				this.getStudentHonors(context);
				break;
			case "getStudentHonorsInfo":
				this.getStudentHonorsInfo(context);
				break;
			case "getStudentWorks":
				this.getStudentWorks(context);
				break;
			case "getStudentWorksByClass":
				this.getStudentWorksByClass(context);
				break;
			case "getStudentWorksInfo":
				this.getStudentWorksInfo(context);
				break;
			case "getStudentFenCai":
				this.getStudentFenCai(context);
				break;
			case "getParentTeacher":
				this.getParentTeacher(context);
				break;
			case "getPraiseStudent":
				this.getPraiseStudent(context);
				break;
			case "getPraiseClassWeek":
				this.getPraiseList(context, 1);
				break;
			case "getPraiseClassAll":
				this.getPraiseList(context, 2);
				break;
			case "getPraiseGrade":
				this.getPraiseList(context, 3);
				break;
			case "getPraiseSchool":
				this.getPraiseList(context, 4);
				break;
			case "getStudentAttendByClassId":
				this.getStudentAttendByClassId(context);
				break;
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0006F0D4 File Offset: 0x0006D2D4
		private void getStudentInfoByClassId(HttpContext context)
		{
			int num = 7;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bllStudent.GetListByPage("ClassId='" + text + "'", " StudentName ", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0006F244 File Offset: 0x0006D444
		private void getNormalStudentInfoByClassId(HttpContext context)
		{
			int pageSize = 7;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageSize);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentInfos a left join aspnet_Membership b on a.ID=b.UserId ", pageSize, pageIndex, "ID,StudentName,b.Photo,Sex", string.Format("ClassID='{0}' AND \r\n                a.id NOT in(SELECT StudentId FROM ecb_ClassGroupConfig WHERE ClassId='{0}' and Type=1  UNION \r\n                SELECT StudentId FROM ecb_classSubjectRepresent WHERE ClassId='{0}' UNION\r\n                SELECT StudentId FROM [ecb_ClasscadreConfig] WHERE ClassID='{0}') ", guid), " StudentName ", null).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0006F398 File Offset: 0x0006D598
		private void getClassLeaderByClassId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid classId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out classId))
			{
				DataTable classLeader = this.bllStudent.GetClassLeader(classId);
				actionResult.data = classLeader;
				if (classLeader.Rows.Count > 0)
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

		// Token: 0x060004C6 RID: 1222 RVA: 0x0006F438 File Offset: 0x0006D638
		private void getStudentInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.modelStudent != null)
				{
					Students students = new Students();
					students.studentId = this.modelStudent.ID;
					students.userName = this.modelStudent.UserName;
					students.studentCode = this.modelStudent.StudentCode;
					students.columnId = this.modelStudent.ColumnId.Value;
					students.columnPath = this.modelStudent.ColumnPath;
					ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(Convert.ToInt32(this.modelStudent.ColumnId));
					if (model != null)
					{
						students.schoolName = model.AreaName;
					}
					students.studentName = this.modelStudent.StudentName;
					if (this.modelStudent.Sex == "1")
					{
						students.sex = "男";
					}
					else if (this.modelStudent.Sex == "2")
					{
						students.sex = "女";
					}
					else if (!string.IsNullOrEmpty(this.modelStudent.Sex))
					{
						students.sex = "未知";
					}
					if (!string.IsNullOrEmpty(this.modelStudent.BirthDay.ToString()))
					{
						students.birthDay = string.Format("{0:yyyy-MM-dd}", this.modelStudent.BirthDay.Value);
						DateTime today = DateTime.Today;
						int num = today.Year - this.modelStudent.BirthDay.Value.Year;
						if (this.modelStudent.BirthDay.Value > today.AddYears(-num))
						{
							num--;
						}
						students.age = num;
					}
					if (!string.IsNullOrEmpty(this.modelStudent.AreaCode))
					{
						DataTable dataTable = new ECB.API.BLL.BM_Areas().GetList(1, "AreaCode='" + this.modelStudent.AreaCode + "'", "ColumnOrder").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							students.areaCode = dataTable.Rows[0]["AreaName"].ToString();
						}
					}
					students.native = this.modelStudent.Native;
					if (!string.IsNullOrEmpty(this.modelStudent.NationCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=1 AND DictValue='" + this.modelStudent.NationCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.nationalCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.NationalityCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=45 AND DictValue='" + this.modelStudent.NationalityCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.nationalityCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.CardTypeCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=31 AND DictValue='" + this.modelStudent.CardTypeCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.cardTypeCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					students.IdCardNo = this.modelStudent.IdCardNo;
					if (!string.IsNullOrEmpty(this.modelStudent.GATQW.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=49 AND DictValue='" + this.modelStudent.GATQW + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.GATQW = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.PoliticsCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=49 AND DictValue='" + this.modelStudent.PoliticsCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.politicalName = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.HealthStatusCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=35 AND DictValue='" + this.modelStudent.HealthStatusCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.healthStatusCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.BloodTypeCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=36 AND DictValue='" + this.modelStudent.BloodTypeCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.bloodTypeCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					students.photo = this.modelStudent.Photo;
					students.stuAssistNo = this.modelStudent.StuAssistNo;
					students.schoolNo = "";
					students.stuInClassNo = this.modelStudent.StuInClassNo;
					students.gradeId = this.modelStudent.GradeID;
					ECB.API.Model.JC_GradeInfos model2 = new ECB.API.BLL.JC_GradeInfos().GetModel(this.modelStudent.GradeID);
					if (model2 != null)
					{
						students.gradeName = model2.GradeName;
					}
					students.classId = this.modelStudent.ClassID;
					this.model_ClassInfos = this.bll_ClassInfos.GetModel(this.modelStudent.ClassID);
					if (this.model_ClassInfos != null)
					{
						students.className = this.model_ClassInfos.ClassName;
					}
					if (!string.IsNullOrEmpty(this.modelStudent.ToSchoolYear.ToString()))
					{
						students.toSchoolYear = this.modelStudent.ToSchoolYear.Value;
					}
					if (!string.IsNullOrEmpty(this.modelStudent.ToSchoolCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=42 AND DictValue='" + this.modelStudent.ToSchoolCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.toSchoolCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.AttendSchoolCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=62 AND DictValue='" + this.modelStudent.AttendSchoolCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.attendSchoolCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					if (!string.IsNullOrEmpty(this.modelStudent.StudentSourceCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=43 AND DictValue='" + this.modelStudent.StudentSourceCode + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							students.studentSourceCode = dataTable2.Rows[0]["DictText"].ToString();
						}
					}
					students.currentAddress = this.modelStudent.CurrentAddress;
					students.communicateAddress = this.modelStudent.CommunicateAddress;
					students.homeAddress = this.modelStudent.HomeAddress;
					students.telPhone = this.modelStudent.TelPhone;
					students.postalCode = this.modelStudent.PostalCode;
					students.email = this.modelStudent.Email;
					students.homePage = this.modelStudent.HomePage;
					DataTable dataTable3 = new ECB.API.BLL.ecb_SchoolStars().GetList(1, "StudentId='" + this.modelStudent.ID + "'", "CreateTime desc").Tables[0];
					if (string.IsNullOrEmpty(this.modelStudent.SelfIntroduction) && dataTable3.Rows.Count > 0)
					{
						students.SelfIntroduction = dataTable3.Rows[0]["PraiseDesc"].ToString();
					}
					else
					{
						students.SelfIntroduction = this.modelStudent.SelfIntroduction;
					}
					students.Hobby = this.modelStudent.Hobby;
					students.Motto = this.modelStudent.Motto;
					students.ClassLeader = this.bllStudent.GetSelfClassLeader(students.studentId);
					actionResult.data = students;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0006FF70 File Offset: 0x0006E170
		private void getDutyStudent(HttpContext context)
		{
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["datetime"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out now);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				List<string> list = new List<string>();
				DataTable dataTable = this.bllInterface.GetList("a.*,s.StudentName,s.Sex", "ecb_duty a LEFT JOIN  dbo.JC_StudentInfos s ON a.StudentId=s.ID", string.Concat(new object[]
				{
					" a.ClassId='",
					guid,
					"' AND DutyTime='",
					now.ToString("yyyy-MM-dd"),
					"'"
				}), "StudentName").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["StudentName"].ToString());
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00070120 File Offset: 0x0006E320
		private void getStudentHonors(HttpContext context)
		{
			int top = 10;
			ActionResult actionResult = new ActionResult();
			List<Timetable> list = new List<Timetable>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["Top"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out top);
			}
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.model_Membership != null)
				{
					DataTable dataTable = this.bllInterface.GetList(top, "a.FilePath,b.*  ", "JC_AwardsAttachment a LEFT JOIN JC_StudentHonors b ON b.ID=a.HonorCode", "UserID='" + this.modelStudent.ID + "' AND  AttachmentType =4 AND FileFormatCode IN ('.jpg','.gif','.png')", "LastEditDate DESC").Tables[0];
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

		// Token: 0x060004C9 RID: 1225 RVA: 0x00070274 File Offset: 0x0006E474
		private void getStudentHonorsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Honors honors = new Honors();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.JC_StudentHonors model = new ECB.API.BLL.JC_StudentHonors().GetModel(id);
				if (model != null)
				{
					honors.modelStudentHonors = model;
					if (!string.IsNullOrEmpty(model.Tutor.ToString()) && model.Tutor != Guid.Empty)
					{
						this.model_User = this.bll_User.GetModelByUserId(model.Tutor);
						if (this.model_User != null)
						{
							honors.Tutor = this.model_User.TName;
						}
					}
					DataTable dataTable = new ECB.API.BLL.JC_AwardsAttachment().GetList("HonorCode='" + model.ID + "' and AttachmentType='4'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						honors.filePath = dataTable.Rows[0]["FilePath"].ToString();
						honors.FileFormatCode = dataTable.Rows[0]["FileFormatCode"].ToString();
					}
					this.modelStudent = this.bllStudent.GetModel(model.UserID);
					if (this.modelStudent != null)
					{
						honors.userName = this.modelStudent.StudentName;
					}
					if (!string.IsNullOrEmpty(model.TypeCode.ToString()))
					{
						DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=65 AND DictValue='" + model.TypeCode + "'").Tables[0];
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

		// Token: 0x060004CA RID: 1226 RVA: 0x000705E0 File Offset: 0x0006E7E0
		private void getStudentWorks(HttpContext context)
		{
			int top = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["top"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out top);
			}
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						Guid id2 = curTerm.ID;
						DataTable dataTable = this.bllInterface.GetList(top, "b.ID, b.WorkName,a.FileName,FilePath,FileType", "DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID", "StudentId='" + this.modelStudent.ID + "' AND IsShowInClass=1", " UploadTime DESC").Tables[0];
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
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0007076C File Offset: 0x0006E96C
		private void getStudentWorksByClass(HttpContext context)
		{
			int pageSize = 3;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageSize);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = GetRecordByPageOrder.GetList("DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID", pageSize, pageIndex, "b.ID, b.WorkName,StudentName,a.FileName,FilePath,FileType", "ClassId='" + guid + "' AND IsShowInClass=1", " UploadTime DESC", null).Tables[0];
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

		// Token: 0x060004CC RID: 1228 RVA: 0x000708CC File Offset: 0x0006EACC
		private void getStudentFenCai(HttpContext context)
		{
			int pageSize = 7;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageSize);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = GetRecordByPageOrder.GetList(string.Format("(SELECT a.FilePath,b.WorkName Title,b.CreateTime \r\n\t                                FROM DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID WHERE StudentId='{0}' AND b.IsShowInClass=1\r\n\t                                UNION  SELECT b.FilePath,a.AwardsName Title,a.LastEditDate CreateTime\r\n\t                                FROM JC_StudentHonors a LEFT JOIN JC_AwardsAttachment b ON a.ID=b.HonorCode WHERE a.UserID='{0}' AND a.IsShowInClass=1 AND a.IsPassTeacher=1)a", text), pageSize, pageIndex, "*", "", " a.CreateTime DESC ", null).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00070A1C File Offset: 0x0006EC1C
		private void getStudentWorksInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bllInterface.GetList("ID, StudentName,WorkName, Description, '' FilePath,CreateTime", "DA_XS_StudentWorks ", "ID='" + text + "'", "ID").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text2 = "";
					DataTable dataTable2 = this.bllInterface.GetList("FilePath", "DA_XS_GrowAttachment", "RelationId='" + dataRow["ID"] + "'", "FilePath").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						text2 = text2 + dataRow2["FilePath"].ToString() + "|";
					}
					if (text2 != "")
					{
						text2 = text2.Substring(0, text2.Length - 1);
						dataRow["FilePath"] = text2;
					}
				}
				actionResult.data = dataTable;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00070C58 File Offset: 0x0006EE58
		private void getParentTeacher(HttpContext context)
		{
			ECB.API.BLL.JC_FamilyInfos jc_FamilyInfos = new ECB.API.BLL.JC_FamilyInfos();
			ECB.API.BLL.Site_Dictionary site_Dictionary = new ECB.API.BLL.Site_Dictionary();
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				this.modelStudent = this.bllStudent.GetModel(guid);
				if (this.modelStudent == null)
				{
					actionResult.msg = "只有学生才能使用留言板功能";
					context.Response.Write(JsonConvert.SerializeObject(actionResult));
				}
				else
				{
					DataTable data = jc_FamilyInfos.GetListByStudentId(guid).Tables[0];
					actionResult.data = data;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(this.modelStudent.ColumnId.Value);
					if (curTerm != null)
					{
						DataTable obj = this.bllInterface.GetList("CAST( SubjectCode AS int ) _order,b.CName TName ,Photo,DictText,b.UserId", "ecb_TimeTable a LEFT JOIN dbo.aspnet_Membership b ON a.TeacherId=b.UserId LEFT JOIN dbo.Site_Dictionary c ON c.DictValue=a.SubjectCode AND c.DictTypeId=28 ", string.Concat(new object[]
						{
							" a.TermID='",
							curTerm.ID,
							"' AND a.ClassID='",
							this.modelStudent.ClassID,
							"' and UserId is not null group by b.CName ,Photo,DictText,b.UserId,SubjectCode"
						}), "_order").Tables[0];
						actionResult.obj = obj;
					}
					actionResult.code = true;
					context.Response.Write(JsonConvert.SerializeObject(actionResult));
				}
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00070DE0 File Offset: 0x0006EFE0
		private void getPraiseStudent(HttpContext context)
		{
			int pageSize = 3;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageSize);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = GetRecordByPageOrder.GetList("[ecb_Praise] a LEFT JOIN aspnet_Membership b ON a.StudentId=b.UserId LEFT JOIN Ecb_PraiseType c ON a.TypeId=c.ID", pageSize, pageIndex, "a.*,b.Photo,c.Name,b.CName", "ClassId='" + guid + "'", " a.CreateTime DESC ", null).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00070F38 File Offset: 0x0006F138
		private void getPraiseList(HttpContext context, int Type)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			string where = "1=2";
			DateTime today = DateTime.Today;
			int num = Convert.ToInt32(today.DayOfWeek.ToString("d"));
			num = ((num == 0) ? 7 : num);
			int top = 0;
			Guid id;
			if (Guid.TryParse(input, out id))
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(id);
				if (model != null)
				{
					switch (Type)
					{
					case 1:
						where = string.Format("ClassId='{0}' AND CreateTime>'{1}'", model.ID, today.AddDays((double)(1 - num)));
						break;
					case 2:
						where = string.Format("ClassId='{0}' ", model.ID);
						break;
					case 3:
						where = string.Format("GradeId='{0}' AND CreateTime>'{1}'", model.GradeId, today.AddDays((double)(1 - num)));
						top = 4;
						break;
					case 4:
						where = string.Format("ColumnId='{0}' AND CreateTime>'{1}'", model.SchoolId, today.AddDays((double)(1 - num)));
						top = 4;
						break;
					}
					DataTable praiseStudent = this.bllPraise.GetPraiseStudent(where, top);
					actionResult.code = true;
					actionResult.data = praiseStudent;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000710BC File Offset: 0x0006F2BC
		private void getStudentAttendByClassId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["placeId"];
			string text3 = context.Request.QueryString["columnId"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					actionResult.obj1 = this.model_ClassInfos.ClassTypeCode;
				}
			}
			Guid guid;
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out guid) && !string.IsNullOrEmpty(text3) && int.TryParse(text3, out schoolColumnId))
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				int num = (int)DateTime.Now.DayOfWeek;
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(schoolColumnId);
				if (curTerm != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId =(select TOP 1 ID from ecb_Record where TermId='",
						curTerm.ID,
						"') AND StaDate='",
						DateTime.Now.ToString("yyyy-MM-dd"),
						"' and EndDate is not null and Type=2"
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						num = (int)Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek;
					}
					if (num == 0)
					{
						num = 7;
					}
					DataTable dataTable2 = new ECB.API.BLL.JC_TimetableConfig().GetList(string.Concat(new object[]
					{
						"TermID='",
						curTerm.ID,
						"' and Weekday=",
						num,
						" and ((CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,GETDATE()),23)+' '+CONVERT(nvarchar(100),StartTime,24)),120)<GETDATE()  and CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), EndTime, 24)), 120) > GETDATE()) or CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), StartTime, 24)), 120)>GETDATE())   ORDER BY Number"
					})).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						DateTime dateTime3 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["StartTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
						DateTime dateTime4 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["EndTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
						dateTime = dateTime3;
						dateTime2 = dateTime4;
						int num2 = Convert.ToInt32(dataTable2.Rows[0]["Number"].ToString());
						DataTable dataTable3 = new Interface().GetList("d.CardNo, a.ID,StudentName,mem.Photo,ISNULL(c.IsPass,0) as leave,case when ISNULL(b.Status,0)=0 then 3 else b.Status end as attendStatus", string.Concat(new object[]
						{
							" (select StudentId from ecb_TimeTable_stu where  PlaceId='",
							guid,
							"' and Weekday='",
							num,
							"' and  Number='",
							num2,
							"')T  left join JC_StudentInfos a on a.ID=t.StudentId  left join ecb_kq_class_student b on a.ID=b.UserId   AND ClassNum='",
							num2,
							"'  and datediff(day,'",
							dateTime.ToString("yyyyMMdd"),
							"',b.SignTime)=0 and Status<>3 left join JC_Leaves c on a.ID=c.UserID and IsPass=1 and  BeginTime<='",
							dateTime,
							"' and EndTime>='",
							dateTime2,
							"' left join ecb_iccard_bind d on a.ID=d.UserId   left join aspnet_Membership mem on a.ID=mem.UserId "
						}), " 1=1 ", " StudentName").Tables[0];
						actionResult.data = dataTable3;
						actionResult.obj = dateTime2;
						DataTable dataTable4 = new Interface().GetList(" top 1 b.ClassTypeCode,ClassName,c.StartTime,c.EndTime,a.Number", "ecb_TimeTable a left join JC_ClassInfos b on a.ClassId=b.ID  LEFT  JOIN JC_TimetableConfig c ON a.TermID=c.TermID and a.Weekday=c.Weekday and a.Number=c.Number", string.Concat(new object[]
						{
							" a.PlaceId='",
							guid,
							"' and a.Weekday='",
							num,
							"' and  a.Number>='",
							num2,
							"'"
						}), "a.Number").Tables[0];
						if (dataTable4.Rows.Count > 0)
						{
							actionResult.obj1 = dataTable4.Rows[0]["ClassTypeCode"];
							actionResult.obj2 = dataTable4.Rows[0]["ClassName"];
							dateTime = Convert.ToDateTime(Convert.ToDateTime(dataTable4.Rows[0]["StartTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
							dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataTable4.Rows[0]["EndTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
							num2 = Convert.ToInt32(dataTable4.Rows[0]["Number"].ToString());
						}
						if (!string.IsNullOrEmpty(context.Request.QueryString["mode"]))
						{
							string text4 = "{";
							DataTable dataTable5 = new Interface().GetList(" CName,DictText,Photo,Number,ClassTypeCode,c.UserId ", "ecb_TimeTable a left join JC_Subjects b on a.SubjectCode=b.SubjectCode and StatusCode=1 and a.ClassId=b.ClassID left join aspnet_Membership c on b.TeacherNo=c.UserName left join Site_Dictionary d on b.SubjectCode=d.DictValue and DictTypeId=28 left join JC_ClassInfos e on a.ClassId=e.ID ", string.Concat(new object[]
							{
								" a.PlaceId='",
								guid,
								"' and Weekday=",
								num,
								" and ( Number=",
								num2,
								" OR Number=",
								num2 + 1,
								")"
							}), "Number").Tables[0];
							if (dataTable5.Rows.Count > 0 && dataTable5.Select("Number=" + num2).Length > 0)
							{
								string configString = ConfigHelper.GetConfigString("UPLOADROOT");
								string text5 = "";
								if (!string.IsNullOrWhiteSpace(dataTable5.Select("Number=" + num2)[0]["Photo"].ToString()) && File.Exists(configString + dataTable5.Select("Number=" + num2)[0]["Photo"].ToString()))
								{
									text5 = dataTable5.Select("Number=" + num2)[0]["Photo"].ToString();
								}
								string text6 = "1";
								TimeSpan timeSpan = default(TimeSpan);
								if (dateTime <= DateTime.Now && DateTime.Now <= dateTime2)
								{
									text6 = "2";
									timeSpan = dateTime2.Subtract(DateTime.Now);
								}
								else
								{
									timeSpan = dateTime.Subtract(DateTime.Now);
								}
								ECB.API.Model.UserInfos_Summarys model = new ECB.API.BLL.UserInfos_Summarys().GetModel(new Guid(dataTable5.Select("Number=" + num2)[0]["UserId"].ToString()));
								if (model != null)
								{
									actionResult.msg = model.UserSummary;
								}
								string text7 = dateTime.ToString("HH:mm") + "-" + dateTime2.ToString("HH:mm");
								object obj = text4;
								text4 = string.Concat(new object[]
								{
									obj,
									"\"teaPhoto\":\"",
									text5,
									"\",\"subName\":\"",
									dataTable5.Select("Number=" + num2)[0]["DictText"].ToString(),
									"\",\"teaName\":\"",
									dataTable5.Select("Number=" + num2)[0]["CName"].ToString(),
									"\",\"endTime\":\"",
									Math.Floor(timeSpan.TotalSeconds),
									"\",\"numType\":\"",
									text6,
									"\",\"inClassTime\":\"",
									text7,
									"\","
								});
							}
							if (dataTable5.Rows.Count > 1 && dataTable2.Rows.Count > 1 && dataTable5.Select("Number=" + (num2 + 1)).Length > 0)
							{
								string text8 = string.Concat(new string[]
								{
									DateTime.Now.ToString("M月d日"),
									" ",
									Convert.ToDateTime(dataTable2.Rows[1]["StartTime"].ToString()).ToString("HH:mm"),
									"-",
									Convert.ToDateTime(dataTable2.Rows[1]["EndTime"].ToString()).ToString("HH:mm")
								});
								TimeSpan timeSpan2 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[1]["StartTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm")).Subtract(DateTime.Now);
								object obj = text4;
								text4 = string.Concat(new object[]
								{
									obj,
									"\"nextSubName\":\"",
									dataTable5.Select("Number=" + (num2 + 1))[0]["DictText"].ToString(),
									"\",\"nextTeaName\":\"",
									dataTable5.Select("Number=" + (num2 + 1))[0]["CName"].ToString(),
									"\",\"ClassTime\":\"",
									text8,
									"\",\"nextClassType\":\"",
									dataTable5.Select("Number=" + (num2 + 1))[0]["ClassTypeCode"].ToString(),
									"\",\"nextendTime\":\"",
									Math.Floor(timeSpan2.TotalSeconds),
									"\","
								});
							}
							if (text4 != "{")
							{
								text4 = text4.Substring(0, text4.Length - 1) + "}";
							}
							else
							{
								text4 = "";
							}
							actionResult.obj3 = text4;
						}
						if (dataTable3.Rows.Count > 0)
						{
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter();
			isoDateTimeConverter.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x04000245 RID: 581
		private Interface bllInterface = new Interface();

		// Token: 0x04000246 RID: 582
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000247 RID: 583
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000248 RID: 584
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000249 RID: 585
		private ECB.API.Model.JC_GradeInfos model_GradeInfos = new ECB.API.Model.JC_GradeInfos();

		// Token: 0x0400024A RID: 586
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x0400024B RID: 587
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x0400024C RID: 588
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x0400024D RID: 589
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x0400024E RID: 590
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x0400024F RID: 591
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000250 RID: 592
		private ECB.API.BLL.ecb_Praise bllPraise = new ECB.API.BLL.ecb_Praise();

		// Token: 0x04000251 RID: 593
		private ECB.API.BLL.Site_Dictionary bll_Dictionary = new ECB.API.BLL.Site_Dictionary();
	}
}
