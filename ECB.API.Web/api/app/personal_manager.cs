using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000036 RID: 54
	public class personal_manager : IHttpHandler
	{
		// Token: 0x06000273 RID: 627 RVA: 0x000326CC File Offset: 0x000308CC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "getPersonalManager")
					{
						this.getPersonalManager(context);
					}
				}
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0003271C File Offset: 0x0003091C
		private void getPersonalManager(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["userId"];
			string a = context.Request.QueryString["isTer"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(schoolColumnId);
				personal_manager personal_manager = new personal_manager();
				if (a == "0")
				{
					this.modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(text2));
					if (this.modelUserInfo != null)
					{
						ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(Convert.ToInt32(this.modelUserInfo.ColumnId));
						if (model != null)
						{
							personal_manager.AreaName = model.AreaName;
						}
						personal_manager.ID = this.modelUserInfo.UserID;
						personal_manager.Name = this.modelUserInfo.TName;
						personal_manager.UserQQ = this.modelUserInfo.UserQQ;
						this.model_Membership = this.bll_Membership.GetModel(this.modelUserInfo.UserID);
						if (this.model_Membership != null)
						{
							personal_manager.UserPhoto = this.model_Membership.Photo;
							if (!string.IsNullOrEmpty(this.model_Membership.MobilePhone))
							{
								personal_manager.MobilePhone = DESEncrypt.Decrypt(this.model_Membership.MobilePhone);
							}
						}
						DataTable dataTable = this.bllUserInfo.GetListByDept(" UserID='" + this.modelUserInfo.UserID + "'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							personal_manager.DeptName = dataTable.Rows[0]["DeptName"].ToString();
						}
						personal_manager.UserTypeName = this.modelUserInfo.UserTypeName;
						string text3 = "";
						DataTable dataTable2 = this.bllInterface.GetList("distinct CAST( SubjectCode AS int ) _order,d.DictText,d.DictValue", "dbo.JC_Subjects s LEFT JOIN dbo.Site_Dictionary d ON d.DictValue=s.SubjectCode AND d.DictTypeId=28", string.Concat(new object[]
						{
							"TeacherNo='",
							this.modelUserInfo.UserNo,
							"' AND TermID='",
							curTerm.ID,
							"'   and  s.StatusCode=1"
						}), "_order").Tables[0];
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text3 = text3 + dataRow["DictText"].ToString() + "，";
						}
						if (!string.IsNullOrEmpty(text3))
						{
							personal_manager.SubjectName = text3.Substring(0, text3.Length - 1);
						}
						string text4 = "";
						DataTable dataTable3 = this.bllInterface.GetList("DISTINCT(ClassID),b.ClassName,OrderId", "dbo.JC_Subjects a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassID=b.ID", string.Concat(new object[]
						{
							"TermID='",
							curTerm.ID,
							"' AND a.TeacherNo='",
							this.modelUserInfo.UserNo,
							"' and StatusCode='1' ORDER BY b.OrderId"
						})).Tables[0];
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							string text5 = dataRow2["ClassName"].ToString();
							if (!string.IsNullOrEmpty(text5))
							{
								text4 = text4 + text5 + "，";
							}
						}
						if (!string.IsNullOrEmpty(text4))
						{
							personal_manager.ClassName = text4.Substring(0, text4.Length - 1);
						}
						if (!string.IsNullOrEmpty(this.modelUserInfo.Birthday))
						{
							personal_manager.Birthday = Convert.ToDateTime(this.modelUserInfo.Birthday).ToString("MM-dd");
						}
						List<string> list = new List<string>();
						DataTable dataTable4 = this.bllInterface.GetList(4, "UploadFilePath FilePath", "(SELECT Id,Title,UploadFilePath,UploadTime,UserId FROM ecb_teacher_works WHERE ISNULL(UploadFileName,'')<>'' UNION SELECT  a.Id,a.AwardsName AS Title,b.FilePath AS UploadFilePath,a.CreateDate AS UploadTime,c.UserID FROM JC_TeacherHonors a LEFT JOIN JC_AwardsAttachment b ON a.ID=b.HonorCode LEFT JOIN userinfos c ON a.TeacherNo=c.UserNo WHERE a.IsPassSchool=1 AND ISNULL(FilePath,'')<>'')x", "UserId='" + text2 + "'", "UploadTime DESC").Tables[0];
						int num = 1;
						foreach (object obj3 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string[] array = dataRow3["FilePath"].ToString().Split(new char[]
							{
								'|'
							});
							foreach (string text6 in array)
							{
								if (!string.IsNullOrEmpty(text6) && num <= 4)
								{
									list.Add(text6);
									num++;
								}
							}
						}
						personal_manager.Activity = list;
						ECB.API.Model.UserInfos_Summarys model2 = new ECB.API.BLL.UserInfos_Summarys().GetModel(this.modelUserInfo.UserID);
						if (model2 != null)
						{
							personal_manager.UserSummary = model2.UserSummary;
						}
					}
				}
				else
				{
					this.modelStudentInfo = this.bllStudentInfo.GetModel(new Guid(text2));
					if (this.modelStudentInfo != null)
					{
						personal_manager.ID = this.modelStudentInfo.ID;
						personal_manager.Name = this.modelStudentInfo.StudentName;
						personal_manager.UserPhoto = this.modelStudentInfo.Photo;
						this.model_ClassInfos = this.bll_ClassInfos.GetModel(this.modelStudentInfo.ClassID);
						if (this.model_ClassInfos != null)
						{
							personal_manager.ClassName = this.model_ClassInfos.ClassName;
							personal_manager.ClassID = this.model_ClassInfos.ID;
						}
						List<string> list = new List<string>();
						DataTable dataTable4 = new ECB.API.BLL.DA_XS_GrowAttachment().GetWorkList(" StudentId='" + text2 + "'").Tables[0];
						int num = 1;
						foreach (object obj4 in dataTable4.Rows)
						{
							DataRow dataRow3 = (DataRow)obj4;
							string[] array = dataRow3["FilePath"].ToString().Split(new char[]
							{
								'|'
							});
							foreach (string text6 in array)
							{
								if (!string.IsNullOrEmpty(text6) && num <= 4)
								{
									list.Add(text6);
									num++;
								}
							}
						}
						personal_manager.Activity = list;
						DataTable dataTable5 = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(new Guid(text2)).Tables[0];
						if (dataTable5.Rows.Count > 0)
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							foreach (object obj5 in dataTable5.Rows)
							{
								DataRow dataRow4 = (DataRow)obj5;
								dictionary.Add(dataRow4["TelPhone"].ToString(), dataRow4["DictText"].ToString());
							}
							personal_manager.FamilyInfos = dictionary;
						}
						personal_manager.UserSummary = this.modelStudentInfo.SelfIntroduction;
					}
				}
				actionResult.data = personal_manager;
				actionResult.code = true;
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00033020 File Offset: 0x00031220
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000119 RID: 281
		private Interface bllInterface = new Interface();

		// Token: 0x0400011A RID: 282
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x0400011B RID: 283
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x0400011C RID: 284
		private ECB.API.Model.UserInfos modelUserInfo = new ECB.API.Model.UserInfos();

		// Token: 0x0400011D RID: 285
		private ECB.API.BLL.UserInfos bllUserInfo = new ECB.API.BLL.UserInfos();

		// Token: 0x0400011E RID: 286
		private ECB.API.Model.JC_StudentInfos modelStudentInfo = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x0400011F RID: 287
		private ECB.API.BLL.JC_StudentInfos bllStudentInfo = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000120 RID: 288
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000121 RID: 289
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();
	}
}
