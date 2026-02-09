using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000063 RID: 99
	public class ClassInfo
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x0005CC74 File Offset: 0x0005AE74
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getClassInfo":
				this.getClassInfo(context);
				break;
			case "getPlaceInfo":
				this.getPlaceInfo(context);
				break;
			case "getClassListByColumnId":
				this.getClassListByColumnId(context);
				break;
			case "getCLassHonors":
				this.getClassHonors(context);
				break;
			case "getFeaturedActivities":
				this.getFeaturedActivities(context);
				break;
			case "getFeaturedActivitiesByPage":
				this.getFeaturedActivitiesByPage(context);
				break;
			case "getFeaturedActivitiesInfo":
				this.getFeaturedActivitiesInfo(context);
				break;
			case "getToDayHistory":
				this.getToDayHistory(context);
				break;
			case "getClassAndGradeInfoByColumnId":
				this.getClassAndGradeInfoByColumnId(context);
				break;
			case "getFunctionRoomInfoByColumnId":
				this.getFunctionRoomInfoByColumnId(context);
				break;
			case "getFunctionRoomInfo":
				this.getFunctionRoomInfo(context);
				break;
			case "getFunctionRoomUsageStatistics":
				this.getFunctionRoomUsageStatistics(context);
				break;
			case "getFunctionSubjectInfoPage":
				this.getFunctionSubjectInfoPage(context);
				break;
			case "getSchoolFunctionRoomUsageStatistics":
				this.getSchoolFunctionRoomUsageStatistics(context);
				break;
			case "getClassUseHeat":
				this.getClassUseHeat(context);
				break;
			case "getClassContentRank":
				this.getClassContentRank(context);
				break;
			case "getClassContentCount":
				this.getClassContentCount(context);
				break;
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0005CEA8 File Offset: 0x0005B0A8
		private void getClassInfo(HttpContext context)
		{
			ClassInfos classInfos = new ClassInfos();
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			List<string> list = new List<string>();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					DataTable dataTable = this.bllInterface.GetList(" a.ID, b.AreaName,AliasName,ClassName,HeadTeacherName,a.TeacherNo,c.UserId,c.Photo,UserSummary,(select COUNT(1) from JC_StudentInfos where ClassID=a.ID) _count,ClassMotto,ClassDesc,g.StudentName", "  JC_ClassInfos a  left join BM_Areas b on a.SchoolId=b.ColumnID left join aspnet_Membership c on a.TeacherNo=c.UserName left join UserInfos_Summarys d on c.UserId=d.UserId left join ecb_ClassCadre e on a.ID=e.ClassId and CadreName='班长' left join ecb_ClasscadreConfig f on e.ID=f.cadreId left join JC_StudentInfos g on f.StudentId=g.ID", " a.ID='" + this.model_ClassInfos.ID + "'", "").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						classInfos.schoolName = dataTable.Rows[0]["AreaName"].ToString();
						classInfos.className = dataTable.Rows[0]["ClassName"].ToString();
						classInfos.aliasName = dataTable.Rows[0]["AliasName"].ToString();
						classInfos.headTeacherName = dataTable.Rows[0]["HeadTeacherName"].ToString();
						classInfos.headTeacherNo = dataTable.Rows[0]["TeacherNo"].ToString();
						if (!string.IsNullOrEmpty(dataTable.Rows[0]["UserId"].ToString()))
						{
							classInfos.headTeacherId = new Guid(dataTable.Rows[0]["UserId"].ToString());
						}
						classInfos.headTeacherPhoto = dataTable.Rows[0]["Photo"].ToString();
						classInfos.UserSummary = dataTable.Rows[0]["UserSummary"].ToString();
						if (!string.IsNullOrEmpty(dataTable.Rows[0]["_count"].ToString()))
						{
							classInfos.classCount = Convert.ToInt32(dataTable.Rows[0]["_count"].ToString());
						}
						classInfos.classDeclaration = dataTable.Rows[0]["ClassMotto"].ToString();
						classInfos.classDescription = dataTable.Rows[0]["ClassDesc"].ToString();
						classInfos.UserSummary = dataTable.Rows[0]["UserSummary"].ToString();
						classInfos.classMonitor = dataTable.Rows[0]["StudentName"].ToString();
					}
					DataTable dataTable2 = this.bllInterface.GetList("a.*,s.StudentName", "ecb_duty a LEFT JOIN  dbo.JC_StudentInfos s ON a.StudentId=s.ID", string.Concat(new string[]
					{
						" a.ClassId='",
						text,
						"' AND DutyTime='",
						DateTime.Now.ToString("yyyy-MM-dd"),
						"'"
					}), "StudentName").Tables[0];
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(dataRow["StudentName"].ToString());
					}
					classInfos.toBeOnDutyList = list;
					actionResult.data = classInfos;
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0005D2B8 File Offset: 0x0005B4B8
		private void getPlaceInfo(HttpContext context)
		{
			ECB.API.Model.ecb_place ecb_place = new ECB.API.Model.ecb_place();
			ActionResult actionResult = new ActionResult();
			List<ECB.API.Model.JC_StudentInfos> list = new List<ECB.API.Model.JC_StudentInfos>();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ecb_place = new ECB.API.BLL.ecb_place().GetModel(id);
				if (ecb_place != null)
				{
					actionResult.data = ecb_place;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0005D358 File Offset: 0x0005B558
		private void getClassListByColumnId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnID));
					if (curTerm != null)
					{
						string schoolYear = curTerm.SchoolYear;
						DataTable data = this.bllInterface.GetList("a.Id as PlaceId,a.Name,b.*", "[ecb_place] a left join JC_ClassInfos b on a.id=b.placeId and b.SchoolYear='" + schoolYear + "' and B.ClassTypeCode<>4 ", " a.ColumnId=" + curTerm.SchoolColumnId + "and CategoryCode='01' ", "a.Name,ClassName").Tables[0];
						actionResult.data = data;
						DataTable obj = this.bllInterface.GetList("a.Name,a.ID", "[ecb_place] a left join ecb_loupai_info b on a.id=b.placeId ", "b.ID is not null and a.ColumnId=" + curTerm.SchoolColumnId, "a.SortID").Tables[0];
						actionResult.obj = obj;
						DataTable obj2 = this.bllInterface.GetList("a.Name,a.ID", "[ecb_place] a left join ecb_FunctionRoom b on a.id=b.placeId ", "b.ID is not null and a.ColumnId=" + curTerm.SchoolColumnId, "a.SortID").Tables[0];
						actionResult.obj1 = obj2;
						actionResult.code = true;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0005D4EC File Offset: 0x0005B6EC
		private void getClassHonors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<Timetable> list = new List<Timetable>();
			int pageSize = 3;
			int pageIndex = 1;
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
				DataTable dataTable = GetRecordByPageOrder.GetList("dbo.ecb_class_honor a LEFT JOIN  dbo.ecb_class_honor_attachement b ON a.ID=b.HonorCode", pageSize, pageIndex, " a.*,b.FilePath ", "CLassId='" + text + "'", "LastEditDate DESC", null).Tables[0];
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

		// Token: 0x06000426 RID: 1062 RVA: 0x0005D64C File Offset: 0x0005B84C
		private void getFeaturedActivities(HttpContext context)
		{
			int top = 0;
			Dictionary<string, List<Activities>> dictionary = new Dictionary<string, List<Activities>>();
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
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					DataTable dataTable = this.bllInterface.GetList(top, " b.ID,b.Name,a.FileName,FilePath,FileType,UploadTime", "DA_XS_GrowAttachment a LEFT JOIN DA_XS_FeaturedActivities b  ON a.RelationId=b.ID", "ClassID='" + text + "'", " UploadTime DESC").Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						List<Activities> list = new List<Activities>();
						string text3 = Convert.ToDateTime(dataTable.Rows[0]["UploadTime"].ToString()).ToString("yyyy-MM");
						int num = 1;
						DataRow dataRow = dataTable.NewRow();
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (text3 == Convert.ToDateTime(dataRow2["UploadTime"].ToString()).ToString("yyyy-MM"))
							{
								list.Add(new Activities
								{
									Id = new Guid(dataRow2["ID"].ToString()),
									Name = dataRow2["Name"].ToString(),
									FileName = dataRow2["FileName"].ToString(),
									FilePath = dataRow2["FilePath"].ToString(),
									FileType = dataRow2["FileType"].ToString(),
									UploadTime = Convert.ToDateTime(dataRow2["UploadTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss")
								});
								if (num == dataTable.Rows.Count)
								{
									dictionary.Add(text3, list);
								}
							}
							else
							{
								dictionary.Add(text3, list);
								list = new List<Activities>();
								text3 = Convert.ToDateTime(dataRow2["UploadTime"].ToString()).ToString("yyyy-MM");
								list.Add(new Activities
								{
									Id = new Guid(dataRow2["ID"].ToString()),
									Name = dataRow2["Name"].ToString(),
									FileName = dataRow2["FileName"].ToString(),
									FilePath = dataRow2["FilePath"].ToString(),
									FileType = dataRow2["FileType"].ToString(),
									UploadTime = Convert.ToDateTime(dataRow2["UploadTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss")
								});
							}
							num++;
						}
					}
					if (dictionary != null && dictionary.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = dictionary;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0005DA8C File Offset: 0x0005BC8C
		private void getFeaturedActivitiesByPage(HttpContext context)
		{
			int num = 10;
			int value = 1;
			List<Activities> list = new List<Activities>();
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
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
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					DataTable dataTable = this.bllInterface.GetListByPage(" b.ID,a.Name ,FileName,FilePath,FileType,UploadTime", "DA_XS_GrowAttachment  b  LEFT JOIN DA_XS_FeaturedActivities a  ON a.ID=b.RelationId", "ClassID='" + text + "'", " CreateTime DESC, UploadTime DESC ", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(new Activities
							{
								Id = new Guid(dataRow["ID"].ToString()),
								Name = dataRow["Name"].ToString(),
								FileName = dataRow["FileName"].ToString(),
								FilePath = dataRow["FilePath"].ToString(),
								FileType = dataRow["FileType"].ToString(),
								UploadTime = Convert.ToDateTime(dataRow["UploadTime"].ToString()).ToString("yyyy-MM-dd")
							});
						}
					}
					if (list != null && list.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = list;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0005DD7C File Offset: 0x0005BF7C
		private void getFeaturedActivitiesInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bllInterface.GetList("ID, Name,Description,'' FilePath ", "DA_XS_FeaturedActivities", "ID='" + text + "'", " Name").Tables[0];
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
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0005DFC4 File Offset: 0x0005C1C4
		private void getToDayHistory(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.Model.ecb_ToDayInHistory todayModel = new ECB.API.BLL.ecb_ToDayInHistory().GetTodayModel();
			if (todayModel != null)
			{
				actionResult.code = true;
				actionResult.obj = todayModel;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0005E010 File Offset: 0x0005C210
		private void getClassAndGradeInfoByColumnId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.ecb_FunctionSubject ecb_FunctionSubject = new ECB.API.BLL.ecb_FunctionSubject();
			string text = context.Request.QueryString["columnId"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataSet gradeInfo = ecb_FunctionSubject.getGradeInfo("", schoolColumnId);
				if (gradeInfo != null && gradeInfo.Tables.Count > 0 && gradeInfo.Tables[0].Rows.Count > 0)
				{
					List<CollapseEntity> list = new List<CollapseEntity>();
					foreach (object obj in gradeInfo.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						CollapseEntity collapseEntity = new CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = text.ToString()
						};
						DataSet classInfo = ecb_FunctionSubject.getClassInfo("", schoolColumnId, collapseEntity.id);
						if (classInfo != null && classInfo.Tables.Count > 0 && classInfo.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in classInfo.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								CollapseEntity item = new CollapseEntity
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
					actionResult.code = true;
					actionResult.obj = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到年级信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0005E2E4 File Offset: 0x0005C4E4
		private void getFunctionRoomInfoByColumnId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataTable dataTable = new ECB.API.BLL.ecb_FunctionRoom().GetList(0, "ColumnId=" + num, "RoomName").Tables[0];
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

		// Token: 0x0600042C RID: 1068 RVA: 0x0005E3A0 File Offset: 0x0005C5A0
		private void getFunctionRoomInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.ecb_FunctionRoom modelByPlace = this.bll_FunctionRoom.GetModelByPlace(model.Id);
					if (modelByPlace != null)
					{
						actionResult.data = modelByPlace;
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

		// Token: 0x0600042D RID: 1069 RVA: 0x0005E450 File Offset: 0x0005C650
		private void getFunctionRoomUsageStatistics(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bll_kq_class_teacher.GetList(0, "PlaceId='" + guid.ToString() + "' AND ClassNum!=0", "SignTime DESC").Tables[0];
				DataTable dataTable2 = this.bll_kq_class_student.GetList(0, "PlaceId='" + guid.ToString() + "' AND ClassNum!=0 ", "SignTime DESC").Tables[0];
				if (dataTable.Rows.Count > 0 || dataTable2.Rows.Count > 0)
				{
					DateTime now = DateTime.Now;
					DateTime dateTime = DateTime.Parse(now.AddDays((double)(1 - Convert.ToInt32(now.DayOfWeek.ToString("d")))).ToString("yyyy-MM-dd"));
					DateTime dateTime2 = dateTime.AddDays(7.0).AddSeconds(-1.0);
					DateTime dateTime3 = now.AddMonths(-1).Date.AddDays((double)(1 - now.Day)).AddMonths(1);
					DateTime dateTime4 = dateTime3.AddMonths(1).AddSeconds(-1.0);
					actionResult.code = true;
					actionResult.maxLenght = dataTable.Rows.Count;
					actionResult.obj = dataTable.Rows.Count + dataTable2.Rows.Count;
					actionResult.obj1 = dataTable.Select(string.Concat(new object[]
					{
						"SignTime>='",
						dateTime3,
						"' AND SignTime<='",
						dateTime4,
						"'"
					})).Count<DataRow>();
					actionResult.obj2 = dataTable.Select(string.Concat(new object[]
					{
						"SignTime>='",
						dateTime,
						"' AND SignTime<='",
						dateTime2,
						"'"
					})).Count<DataRow>();
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0005E6FC File Offset: 0x0005C8FC
		private void getFunctionSubjectInfoPage(HttpContext context)
		{
			int num = 15;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string showField = "a.*,b.ClassName,c.CName";
				string text4 = "ecb_kq_class_teacher a ";
				text4 += "left join JC_ClassInfos b on a.ClassId=b.ID ";
				text4 += "left join aspnet_Membership c on a.UserId=c.UserId ";
				string strWhere = "a.PlaceId='" + guid.ToString() + "' AND ClassNum!=0 ";
				string orderField = "SignTime DESC";
				int count = GetRecordByPageOrder.GetCount(text4, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0005E8B0 File Offset: 0x0005CAB0
		private void getSchoolFunctionRoomUsageStatistics(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["ColumnId"];
			string text = context.Request.QueryString["webUrl"];
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			int num = 0;
			decimal num2 = 0m;
			string text8 = "";
			string text9 = "";
			string str = "";
			int num3 = 0;
			int areaId;
			if (int.TryParse(s, out areaId) && !string.IsNullOrEmpty(text))
			{
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(areaId, domainName);
				string text10 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str2 in array)
					{
						text10 = text10 + "'" + str2 + "',";
					}
					if (text10 != "")
					{
						text10 = text10.Substring(0, text10.Length - 1);
					}
					DataTable dataTable = this.bllInterface.GetList("ISNULL((SELECT SUM(_count) FROM (select count(1) _count from (SELECT COUNT(1) _count FROM dbo.ecb_kq_class_student WHERE ColumnId=a.ColumnId AND PlaceId IN (SELECT ID FROM ecb_FunctionRoom WHERE ColumnId=A.ColumnId)AND SignTime<= GETDATE() AND SignTime>=(SELECT TOP 1 BeginDate FROM dbo.JC_TermInfos WHERE SchoolColumnId=a.ColumnId AND IsCurrentTerm=1) GROUP by PlaceId,ClassNum, CONVERT(varchar(100), SignTime, 111)) stuCount ) shiyongcishu),0) _count,a.ColumnID ", "dbo.ecb_FunctionRoom a ", "a.ColumnID IN (" + text10 + ") GROUP BY a.ColumnID ORDER BY _count DESC, a.ColumnId").Tables[0];
					int num4 = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num5 = 0;
						int num6 = 0;
						int num7 = (int)dataRow["ColumnId"];
						ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num7);
						ECB.API.Model.BM_Areas model2 = new ECB.API.BLL.BM_Areas().GetModel(num7);
						if (curTerm != null && model2 != null)
						{
							Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
							DataTable dataTable2 = new ECB.API.BLL.ecb_FunctionRoom().GetList("ColumnId='" + num7 + "'").Tables[0];
							DataTable dataTable3 = this.bllInterface.GetList("PlaceId,Weekday", "ecb_TimeTable ", string.Concat(new object[]
							{
								"PlaceId !='",
								Guid.Empty,
								"' AND TermID='",
								curTerm.ID,
								"' AND ColumnId='",
								num7,
								"' GROUP BY PlaceId,Weekday,Number"
							})).Tables[0];
							DataTable dataTable4 = this.bllInterface.GetList("PlaceId, COUNT(1) _count", string.Concat(new object[]
							{
								"( SELECT PlaceId FROM dbo.ecb_TimeTable WHERE  PlaceId !='",
								Guid.Empty,
								"' AND TermID='",
								curTerm.ID,
								"' GROUP BY PlaceId,Weekday,Number) a "
							}), "1=1 GROUP BY a.PlaceId").Tables[0];
							DateTime dateTime = curTerm.BeginDate;
							DateTime dateTime2 = DateTime.Now;
							if (DateTime.Now >= curTerm.EndDate)
							{
								dateTime2 = curTerm.EndDate;
							}
							int num8 = Convert.ToInt32(curTerm.BeginDate.DayOfWeek);
							if (num8 == 0)
							{
								num8 = 7;
							}
							if (num8 != 1)
							{
								dateTime = dateTime.AddDays((double)(7 - num8 + 1));
							}
							int num9 = Convert.ToInt32(dateTime2.DayOfWeek);
							if (num9 == 0)
							{
								num9 = 7;
							}
							if (num9 != 7)
							{
								dateTime2 = dateTime2.AddDays((double)(-(double)num9));
							}
							TimeSpan timeSpan = new TimeSpan(dateTime.Ticks);
							TimeSpan ts = new TimeSpan(dateTime2.Ticks);
							int num10 = timeSpan.Subtract(ts).Duration().Days / 7;
							int num11 = 0;
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								if (num8 != 1)
								{
									for (int j = num8; j <= 7; j++)
									{
										if (!dictionary.ContainsKey(new Guid(dataRow2["ID"].ToString())))
										{
											dictionary.Add(new Guid(dataRow2["ID"].ToString()), dataTable3.Select("Weekday='" + j + "'").Length);
										}
										else
										{
											Dictionary<Guid, int> dictionary2;
											Guid key;
											(dictionary2 = dictionary)[key = new Guid(dataRow2["ID"].ToString())] = dictionary2[key] + dataTable3.Select("Weekday='" + j + "'").Length;
										}
									}
								}
								if (num9 != 7)
								{
									for (int j = num9; j >= 1; j--)
									{
										if (!dictionary.ContainsKey(new Guid(dataRow2["ID"].ToString())))
										{
											dictionary.Add(new Guid(dataRow2["ID"].ToString()), dataTable3.Select("Weekday='" + j + "'").Length);
										}
										else
										{
											Dictionary<Guid, int> dictionary2;
											Guid key;
											(dictionary2 = dictionary)[key = new Guid(dataRow2["ID"].ToString())] = dictionary2[key] + dataTable3.Select("Weekday='" + j + "'").Length;
										}
									}
								}
								if (!dictionary.ContainsKey(new Guid(dataRow2["ID"].ToString())))
								{
									if (dataTable4.Select("PlaceId='" + dataRow2["ID"].ToString() + "'").Length > 0)
									{
										dictionary.Add(new Guid(dataRow2["ID"].ToString()), Convert.ToInt32(dataTable4.Select("PlaceId='" + dataRow2["ID"].ToString() + "'")[0]["_count"].ToString()) * num10);
									}
									else
									{
										dictionary.Add(new Guid(dataRow2["ID"].ToString()), 0);
									}
								}
								else if (dataTable4.Select("PlaceId='" + dataRow2["ID"].ToString() + "'").Length > 0)
								{
									Dictionary<Guid, int> dictionary2;
									Guid key;
									(dictionary2 = dictionary)[key = new Guid(dataRow2["ID"].ToString())] = dictionary2[key] + Convert.ToInt32(dataTable4.Select("PlaceId='" + dataRow2["ID"].ToString() + "'")[0]["_count"].ToString()) * num10;
								}
								num11++;
							}
							DataTable dataTable5 = this.bllInterface.GetList(string.Concat(new object[]
							{
								"ISNULL((SELECT SUM(_count) FROM (select count(1) _count from (SELECT COUNT(1) _count,PlaceId FROM dbo.ecb_kq_class_student WHERE PlaceId=a.ID AND SignTime<='",
								DateTime.Now,
								"' AND SignTime>='",
								curTerm.BeginDate,
								"' GROUP by ClassNum, PlaceId,CONVERT(varchar(100), SignTime, 111)) stuCount ) shiyongcishu),0) _count,ID,RoomName "
							}), "dbo.ecb_FunctionRoom a ", "a.ColumnId='" + num7 + "'").Tables[0];
							text6 = "";
							text7 = "";
							int num12 = 0;
							decimal num13 = 0m;
							object obj4;
							foreach (object obj3 in dataTable5.Rows)
							{
								DataRow dataRow2 = (DataRow)obj3;
								obj4 = text6;
								text6 = string.Concat(new object[]
								{
									obj4,
									"{\"name\":\"",
									dataRow2["RoomName"].ToString(),
									"\",\"y\":",
									(int)dataRow2["_count"],
									"},"
								});
								num5 += Convert.ToInt32(dataRow2["_count"].ToString());
								if (dictionary.ContainsKey(new Guid(dataRow2["ID"].ToString())))
								{
									if (Convert.ToInt32(dictionary[new Guid(dataRow2["ID"].ToString())]) != 0)
									{
										decimal num14 = Math.Round(Convert.ToDecimal(dataRow2["_count"].ToString()) * 100m / Convert.ToInt32(dictionary[new Guid(dataRow2["ID"].ToString())]), 2);
										obj4 = text7;
										text7 = string.Concat(new object[]
										{
											obj4,
											"{\"name\":\"",
											dataRow2["RoomName"].ToString(),
											"\",\"y\":",
											num14,
											"},"
										});
										num12 = (((int)dataRow2["_count"] > num12) ? ((int)dataRow2["_count"]) : num12);
										num13 = ((num14 > num13) ? num14 : num13);
									}
									else
									{
										text7 = text7 + "{\"name\":\"" + dataRow2["RoomName"].ToString() + "\",\"y\":0},";
									}
									num6 += Convert.ToInt32(dictionary[new Guid(dataRow2["ID"].ToString())]);
								}
								else
								{
									text7 = text7 + "{\"name\":\"" + dataRow2["RoomName"].ToString() + "\",\"y\":0},";
								}
							}
							text8 = text8 + (num12 + 10) + ",";
							num13 = ((num13 > 95m) ? num13 : (num13 + 2m));
							text9 = text9 + num13 + ",";
							num3 += num5;
							obj4 = text3;
							text3 = string.Concat(new object[]
							{
								obj4,
								"{\"",
								num4,
								"\":[{\"type\":\"column\",\"name\":\"开课次数\",\"data\":[",
								this.Substring(text6),
								"]},{\"type\":\"spline\",\"color\":\"#DA3E63\",\"name\":\"开课率\",\"yAxis\":1,\"data\":[",
								this.Substring(text7),
								"],\"tooltip\":{\"valueSuffix\":\"%\"},\"marker\":{\"symbol\":\"circle\"}}]},"
							});
							obj4 = text4;
							text4 = string.Concat(new object[]
							{
								obj4,
								"{\"id\":\"",
								num4,
								"\",\"name\":\"",
								model2.AreaName,
								"\",\"y\":",
								num5,
								",\"drilldown\":true},"
							});
							if (num5 != 0 && num6 != 0)
							{
								decimal num14 = Math.Round(Convert.ToDecimal(num5 * 100) / num6, 2);
								obj4 = text5;
								text5 = string.Concat(new object[]
								{
									obj4,
									"{\"name\":\"",
									model2.AreaName,
									"\",\"y\":",
									num14,
									"},"
								});
								num = ((num5 > num) ? num5 : num);
								num2 = ((num14 > num2) ? num14 : num2);
							}
							else
							{
								obj4 = text5;
								text5 = string.Concat(new object[]
								{
									obj4,
									"{\"name\":\"",
									model2.AreaName,
									"\",\"y\":",
									0.0,
									"},"
								});
							}
							num4++;
						}
					}
					if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text7) && !string.IsNullOrEmpty(text7))
					{
						num2 = ((num2 > 95m) ? num2 : (num2 + 2m));
						text2 = text2 + "{\"type\":\"column\",\"name\":\"开课次数\",\"data\":[" + this.Substring(text4) + "]},";
						text2 = text2 + "{\"type\":\"spline\",\"name\":\"开课率\",\"yAxis\":1,\"data\":[" + this.Substring(text5) + "],\"tooltip\":{\"valueSuffix\":\"%\"},\"marker\":{\"symbol\":\"circle\"}}";
						stringBuilder.Append(string.Concat(new object[]
						{
							"{\"seriesdata\":[",
							text2,
							"],\"drilldowndata\":[",
							this.Substring(text3),
							"],\"code\":1,\"CountySum\":\"",
							num3.ToString("###,###"),
							"\",\"seriesmaxshiyongcishu\":",
							num + 10,
							",\"seriesmaxshiyonglv\":",
							num2,
							",\"drilldownmaxshiyongcishu\":[",
							this.Substring(text8),
							"],\"drilldownmaxshiyonglv\":[",
							this.Substring(text9),
							"]}"
						}));
					}
					else
					{
						stringBuilder.Append("{\"xdata\":[],\"ydata\":[],\"code\":\"" + str + "\"}");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0005F804 File Offset: 0x0005DA04
		private void getClassContentRank(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string columnId = context.Request.QueryString["columnId"];
			DataTable dataTable = this.bll_activeclass.getcontentRank(columnId).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.code = true;
				DataTable dataTable2 = dataTable.Copy();
				dataTable2.Columns["total"].ColumnName = "y";
				dataTable2.Columns["ClassName"].ColumnName = "name";
				dataTable2.Columns["ClassId"].ColumnName = "drilldown";
				actionResult.obj = dataTable2;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0005F8F0 File Offset: 0x0005DAF0
		private void getClassUseHeat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			int num;
			if (int.TryParse(s, out num))
			{
				DataTable dataTable = this.bll_activeclass.getactiveRank("DATEDIFF(month,a.RecordDate,GETDATE())=0  AND a.ColumnId ='" + num + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("compare");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable2 = this.bll_activeclass.getactiveRank("DATEDIFF(month,a.RecordDate,GETDATE())=0 AND Datediff(day,a.RecordDate,GETDATE())>0  AND a.ColumnId ='" + num + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							DataRow[] array = dataTable2.Select("ClassName =" + dataRow["ClassName"].ToString());
							if (array.Length > 0)
							{
								dataRow["compare"] = int.Parse(dataRow["sort"].ToString()) - int.Parse(array[0]["sort"].ToString());
							}
						}
					}
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0005FAD8 File Offset: 0x0005DCD8
		private void getClassContentCount(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string columnId = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			DataTable dataTable = this.bll_activeclass.getschoolcontent(columnId).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				List<ActiveCollapseEntity> list = new List<ActiveCollapseEntity>();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					ArrayList arrayList = new ArrayList();
					DataRow[] array = dataTable.Select("ColumnId=" + dataRow["ColumnId"].ToString());
					if (array.Length > 0)
					{
						object[] value = new object[]
						{
							"风采",
							int.Parse(array[0]["风采"].ToString())
						};
						object[] value2 = new object[]
						{
							"荣誉",
							int.Parse(array[0]["荣誉"].ToString())
						};
						object[] value3 = new object[]
						{
							"作品",
							int.Parse(array[0]["作品"].ToString())
						};
						object[] value4 = new object[]
						{
							"表扬",
							int.Parse(array[0]["表扬"].ToString())
						};
						arrayList.Add(value);
						arrayList.Add(value2);
						arrayList.Add(value3);
						arrayList.Add(value4);
					}
					ActiveCollapseEntity item = new ActiveCollapseEntity
					{
						id = dataRow["ClassId"].ToString(),
						name = dataRow["ClassName"].ToString(),
						data = arrayList.ToArray()
					};
					list.Add(item);
				}
				actionResult.data = list;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0005FD88 File Offset: 0x0005DF88
		public string Substring(string _text)
		{
			string text = _text;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x040001C5 RID: 453
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040001C6 RID: 454
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x040001C7 RID: 455
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x040001C8 RID: 456
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x040001C9 RID: 457
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001CA RID: 458
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x040001CB RID: 459
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x040001CC RID: 460
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x040001CD RID: 461
		private ECB.API.BLL.ecb_FunctionRoom bll_FunctionRoom = new ECB.API.BLL.ecb_FunctionRoom();

		// Token: 0x040001CE RID: 462
		private ECB.API.BLL.ecb_kq_class_teacher bll_kq_class_teacher = new ECB.API.BLL.ecb_kq_class_teacher();

		// Token: 0x040001CF RID: 463
		private ECB.API.BLL.ecb_kq_class_student bll_kq_class_student = new ECB.API.BLL.ecb_kq_class_student();

		// Token: 0x040001D0 RID: 464
		private ECB.API.BLL.ecb_Active_Class bll_activeclass = new ECB.API.BLL.ecb_Active_Class();

		// Token: 0x040001D1 RID: 465
		private Interface bllInterface = new Interface();
	}
}
