using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Security;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.SSO
{
	// Token: 0x0200002F RID: 47
	public class LoginApp
	{
		// Token: 0x0600010D RID: 269 RVA: 0x0000364C File Offset: 0x0000184C
		internal static WebLogin Login(LoginModel l, HttpContext hc)
		{
			string text = "";
			WebLogin webLogin = new WebLogin();
			webLogin.Token = "";
			string text2 = l.Account;
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			MembershipUser user = Membership.GetUser(text2);
			if (user == null)
			{
				string text3 = aspnet_Users.GetUserNameByAliasAccount(text2);
				if (!string.IsNullOrEmpty(text3))
				{
					text2 = text3;
					user = Membership.GetUser(text2);
				}
			}
			if (user == null)
			{
				string text3 = aspnet_Users.GetUserNameByIdCardNo(text2);
				if (!string.IsNullOrEmpty(text3))
				{
					text2 = text3;
					user = Membership.GetUser(text2);
				}
			}
			if (text2 == "" || l.Password == "")
			{
				webLogin.IsValidate = false;
				webLogin.resultStr = "用户名和密码不能为空！";
			}
			else if (user == null)
			{
				webLogin.IsValidate = false;
				webLogin.resultStr = "无效的用户名！";
			}
			else if (user.IsLockedOut)
			{
				webLogin.IsValidate = false;
				webLogin.resultStr = "此用户已被系统锁定！";
			}
			else if (!YunEdu.BLL.OAuth_WebSites.ValidateAppKey(l.AppKey, l.AppSecret, out text))
			{
				webLogin.IsValidate = false;
				webLogin.resultStr = "无效的AppKey或AppSecret！";
			}
			else if (Membership.ValidateUser(text2, l.Password))
			{
				webLogin.IsValidate = true;
				webLogin.Token = AppConstants.GetGuidHash();
				webLogin.resultStr = "正常";
				DateTime expires = default(DateTime);
				if (l.IsRemeber)
				{
					expires = DateTime.Now.AddDays(14.0);
				}
				else
				{
					expires = DateTime.Now.AddHours(5.0);
				}
				FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text2, DateTime.Now, expires.AddMinutes(-10.0), true, new IPHelper().GetLocalIPAddress(hc), FormsAuthentication.FormsCookiePath);
				string value = FormsAuthentication.Encrypt(ticket);
				HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
				httpCookie.HttpOnly = true;
				httpCookie.Path = FormsAuthentication.FormsCookiePath;
				httpCookie.Expires = expires;
				hc.Response.Cookies.Add(httpCookie);
				HttpCookie httpCookie2 = new HttpCookie("tokenCookie", webLogin.Token);
				httpCookie2.HttpOnly = true;
				httpCookie2.Expires = expires;
				hc.Response.Cookies.Add(httpCookie2);
				string[] rolesForUser = Roles.GetRolesForUser(text2);
				string role = "";
				if (rolesForUser.Length > 0)
				{
					role = rolesForUser[0].ToString();
				}
				DataSet areaInfo = new YunEdu.BLL.BM_Areas().GetAreaInfo(new Guid(user.ProviderUserKey.ToString()));
				int columnId = 0;
				string columnPath = "";
				if (areaInfo != null && areaInfo.Tables[0].Rows.Count > 0)
				{
					columnId = Convert.ToInt32(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString());
					columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				LoginApp.SetUserOnline(user.ProviderUserKey.ToString(), text2, webLogin.Token, "/", role, user.Email, columnId, columnPath, hc, "1");
			}
			else
			{
				webLogin.IsValidate = false;
				webLogin.resultStr = "用户名或密码错误！";
			}
			return webLogin;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00003A1C File Offset: 0x00001C1C
		public static AuthResult GetUserByToken(string appKey, string appSecret, string Token)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			AuthResult authResult = new AuthResult
			{
				ErrorMsg = "未知问题"
			};
			string errorMsg = "";
			if (YunEdu.BLL.OAuth_WebSites.ValidateAppKey(appKey, appSecret, out errorMsg))
			{
				webLoginUser = webLoginUser.GetByToken(Token);
				if (webLoginUser != null)
				{
					authResult.User = webLoginUser;
					authResult.ErrorMsg = string.Empty;
					YunEdu.BLL.OAuth_UserLogon.SetLogon(Token, appKey);
				}
				else
				{
					authResult.User = null;
					authResult.ErrorMsg = "用户信息已失效，请重新登录！";
				}
			}
			else
			{
				authResult.ErrorMsg = errorMsg;
			}
			return authResult;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00003AB8 File Offset: 0x00001CB8
		public static string ValidateToken(string appKey, string appSecret, string Token)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			string text = "";
			string result;
			if (YunEdu.BLL.OAuth_WebSites.ValidateAppKey(appKey, appSecret, out text))
			{
				webLoginUser = webLoginUser.GetByToken(Token);
				if (webLoginUser != null)
				{
					result = "";
					YunEdu.BLL.OAuth_UserLogon.SetLogon(Token, appKey);
				}
				else
				{
					result = "用户信息已失效，请重新登录！";
				}
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00003B24 File Offset: 0x00001D24
		public static string MappingUser(string appKey, string appSecret, string Token, string strMapUserId, string strMapUserName)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			string text = "";
			string result;
			if (YunEdu.BLL.OAuth_WebSites.ValidateAppKey(appKey, appSecret, out text))
			{
				webLoginUser = webLoginUser.GetByToken(Token);
				Guid guid;
				if (webLoginUser != null && Guid.TryParse(strMapUserId, out guid))
				{
					result = string.Empty;
					YunEdu.BLL.OAuth_UserLogon.SetLogon(Token, appKey);
					YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
					YunEdu.Model.UserMapping userMapping2 = new YunEdu.Model.UserMapping();
					int webSiteID = new YunEdu.BLL.OAuth_WebSites().GetModelByAppKey(appKey).WebSiteID;
					if (userMapping.GetRecordCount(string.Concat(new object[]
					{
						" MapUserId='",
						guid,
						"' and WebSiteID=",
						webSiteID
					})) == 0)
					{
						userMapping2.UserId = webLoginUser.UserID;
						userMapping2.MapUserId = guid.ToString();
						userMapping2.MapUserName = strMapUserName;
						userMapping2.WebSiteID = webSiteID;
						userMapping2.MapPassword = "";
						userMapping2.CreateTime = new DateTime?(DateTime.Now);
						userMapping.Add(userMapping2);
					}
				}
				else
				{
					result = "用户信息已失效，请重新登录！";
				}
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00003C6C File Offset: 0x00001E6C
		public static bool RefreshTokenTime(string appKey, string appSecret, string Token)
		{
			string text = "";
			bool result;
			if (YunEdu.BLL.OAuth_WebSites.ValidateAppKey(appKey, appSecret, out text))
			{
				WebLoginUser webLoginUser = new WebLoginUser();
				result = webLoginUser.RefreshTokenTime(Token, appKey);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00003CA8 File Offset: 0x00001EA8
		public static bool RefreshTokenTime(string Token)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			return webLoginUser.RefreshTokenTime(Token, "");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00003CCC File Offset: 0x00001ECC
		public static string GetUserFrom(string backurl)
		{
			string result = "/";
			try
			{
				if (!string.IsNullOrEmpty(backurl))
				{
					foreach (object obj in new YunEdu.BLL.OAuth_WebSites().GetAllList().Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["SiteDomain"].ToString().Contains(backurl))
						{
							result = new YunEdu.BLL.aspnet_Applications().GetModel(new Guid(dataRow["ApplicationID"].ToString())).ApplicationName;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return result;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00003DB8 File Offset: 0x00001FB8
		public static WebLoginUser SetUserOnline(string userId, string name, string ticket, string userfrom, string role, string email, int columnId, string columnPath, HttpContext content, string server)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			webLoginUser.UserID = new Guid(userId);
			webLoginUser.UserName = name;
			webLoginUser.Ticket = ticket;
			webLoginUser.RoleName = role;
			webLoginUser.Email = email;
			webLoginUser.LoginTime = new DateTime?(DateTime.Now);
			webLoginUser.RefreshTime = new DateTime?(DateTime.Now);
			webLoginUser.LoginIP = new IPHelper().GetLocalIPAddress(content);
			webLoginUser.IsValidate = true;
			webLoginUser.ColumnID = columnId;
			webLoginUser.ColumnPath = columnPath;
			webLoginUser.UserFrom = "/";
			webLoginUser.ServerType = server;
			webLoginUser.TName = new YunEdu.BLL.aspnet_Users().GetCName(webLoginUser.UserID);
			webLoginUser.Add();
			return webLoginUser;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00003E84 File Offset: 0x00002084
		public static void SignOut(string token)
		{
			WebLoginUser webLoginUser = new WebLoginUser();
			webLoginUser.SignOut(token);
			string s = ConfigurationManager.AppSettings["NoActiveTime"];
			webLoginUser.RemoveNoActiveUser(int.Parse(s));
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00003EC0 File Offset: 0x000020C0
		public static CheckResult CheckUser(string username, string password)
		{
			CheckResult checkResult = new CheckResult();
			if (username == "" || password == "")
			{
				checkResult.message = "用户名和密码不能为空";
				checkResult.status = false;
			}
			else
			{
				MembershipUser user = Membership.GetUser(username);
				if (user == null)
				{
					checkResult.message = "无效的用户名或用户不存在";
					checkResult.status = false;
				}
				else if (Membership.ValidateUser(username, password))
				{
					checkResult.message = "认证成功";
					checkResult.status = true;
				}
				else
				{
					checkResult.message = "登录验证失败，请确定用户名和密码是否正确";
					checkResult.status = false;
				}
			}
			return checkResult;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00003F7C File Offset: 0x0000217C
		public static ReturnChild GetChildByUserID(string appKey, string appSecret, string strUserId)
		{
			ReturnChild returnChild = new ReturnChild();
			List<StudentInfo> list = new List<StudentInfo>();
			Guid guid;
			ReturnChild result;
			if (!Guid.TryParse(strUserId, out guid))
			{
				returnChild.code = "2";
				returnChild.msg = "UserID参数错误";
				result = returnChild;
			}
			else
			{
				DataTable studentByParent = YunData.GetStudentByParent(guid.ToString());
				if (studentByParent != null && studentByParent.Rows.Count > 0)
				{
					foreach (object obj in studentByParent.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new StudentInfo
						{
							Name = dataRow["StudentName"].ToString(),
							UserName = dataRow["UserName"].ToString(),
							UserId = dataRow["ID"].ToString(),
							ClassId = dataRow["ClassID"].ToString(),
							ClassName = dataRow["ClassName"].ToString(),
							GradeId = dataRow["GradeId"].ToString(),
							GradeName = dataRow["GradeName"].ToString(),
							GradeCode = dataRow["GradeCode"].ToString(),
							ToSchoolYear = dataRow["ToSchoolYear"].ToString()
						});
					}
					returnChild.code = "0";
					returnChild.msg = "正常";
					returnChild.data = list;
					result = returnChild;
				}
				else
				{
					returnChild.code = "3";
					returnChild.msg = "此用户没有学生数据";
					result = returnChild;
				}
			}
			return result;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000041A0 File Offset: 0x000023A0
		public static ClassStudent GetClassStudent(string appKey, string appSecret, string ClassId)
		{
			ClassStudent classStudent = new ClassStudent();
			List<StudentInfo> list = new List<StudentInfo>();
			classStudent.data = list;
			classStudent.totalRecord = 0;
			DataTable studentByClass = YunData.GetStudentByClass(ClassId);
			ClassStudent result;
			if (studentByClass != null && studentByClass.Rows.Count > 0)
			{
				foreach (object obj in studentByClass.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(new StudentInfo
					{
						Name = dataRow["StudentName"].ToString(),
						UserId = dataRow["ID"].ToString(),
						UserName = dataRow["UserName"].ToString(),
						GradeCode = dataRow["GradeCode"].ToString(),
						ToSchoolYear = dataRow["ToSchoolYear"].ToString(),
						Sex = dataRow["Sex"].ToString(),
						AttendSchoolCode = dataRow["AttendSchoolCode"].ToString(),
						StudentCode = dataRow["StudentCode"].ToString()
					});
				}
				classStudent.totalRecord = studentByClass.Rows.Count;
				classStudent.code = "0";
				classStudent.msg = "正常";
				result = classStudent;
			}
			else
			{
				classStudent.code = "3";
				classStudent.msg = "此班级没有学生数据";
				result = classStudent;
			}
			return result;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004374 File Offset: 0x00002574
		public static TeachClassInfo GetTeachClass(string appKey, string appSecret, string strUserId)
		{
			TeachClassInfo teachClassInfo = new TeachClassInfo();
			List<TeachInfo> list = new List<TeachInfo>();
			teachClassInfo.data = list;
			Guid userID;
			TeachClassInfo result;
			if (!Guid.TryParse(strUserId, out userID))
			{
				teachClassInfo.code = "2";
				teachClassInfo.msg = "UserID参数错误";
				result = teachClassInfo;
			}
			else
			{
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(userID);
				if (modelByUserId != null)
				{
					DataTable teachClassInfo2 = YunData.GetTeachClassInfo(modelByUserId.UserNo);
					if (teachClassInfo2 != null && teachClassInfo2.Rows.Count > 0)
					{
						foreach (object obj in teachClassInfo2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(new TeachInfo
							{
								ClassID = dataRow["ClassID"].ToString(),
								ClassName = dataRow["ClassName"].ToString(),
								GradeID = dataRow["GradeID"].ToString(),
								GradeName = dataRow["GradeName"].ToString(),
								SubjectCode = dataRow["SubjectCode"].ToString(),
								SubjectName = dataRow["SubjectName"].ToString(),
								GradeCode = dataRow["GradeCode"].ToString(),
								IsLeader = ((dataRow["Leader"].ToString() == modelByUserId.UserNo) ? "1" : "0")
							});
						}
						teachClassInfo.code = "0";
						teachClassInfo.msg = "正常";
						return teachClassInfo;
					}
				}
				teachClassInfo.code = "3";
				teachClassInfo.msg = "没有相关数据";
				result = teachClassInfo;
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000045B0 File Offset: 0x000027B0
		public static AreaInfo GetAreaInfo(string appKey, string appSecret, string ColumnId)
		{
			AreaInfo areaInfo = new AreaInfo();
			int columnID = 0;
			AreaInfo result;
			if (!int.TryParse(ColumnId, out columnID))
			{
				areaInfo.msg = "学校ID错误";
				areaInfo.code = "2";
				result = areaInfo;
			}
			else
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					areaInfo.AreaName = model.AreaName;
					areaInfo.ColumnId = model.ColumnID.ToString();
					string text = "";
					string[] array = model.ColumnPath.Split(new char[]
					{
						'|'
					});
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (array[i] != "")
						{
							text += new YunEdu.BLL.BM_Areas().GetModel(int.Parse(array[i])).AreaName;
						}
					}
					areaInfo.AreaPathName = text;
					if (model.PropeCode.ToString().Length < 2)
					{
						areaInfo.PropeCode = model.PropeCode.ToString();
					}
					else
					{
						areaInfo.PropeCode = model.PropeCode.ToString().Substring(0, 2);
					}
					areaInfo.SchoolPeriod = model.SchoolPeriod;
					if (model.ColumnDepth > 3)
					{
						int columnID2 = int.Parse(model.ColumnPath.Split(new char[]
						{
							'|'
						})[2]);
						areaInfo.AreaCode = new YunEdu.BLL.BM_Areas().GetModel(columnID2).AreaCode;
					}
					else
					{
						areaInfo.AreaCode = model.AreaCode;
					}
					areaInfo.msg = "正常";
					areaInfo.code = "0";
					result = areaInfo;
				}
				else
				{
					areaInfo.msg = "无相关信息";
					areaInfo.code = "3";
					result = areaInfo;
				}
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000047B8 File Offset: 0x000029B8
		public static AreaList GetAreaList(string appKey, string appSecret, string ColumnId)
		{
			AreaList areaList = new AreaList();
			int columnID = 0;
			AreaList result;
			if (!int.TryParse(ColumnId, out columnID))
			{
				areaList.msg = "学校ID错误";
				areaList.code = "2";
				result = areaList;
			}
			else
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					DataTable dt = new YunEdu.BLL.BM_Areas().GetList(string.Format("IsSchool=1 AND ColumnPath LIKE '{0}|%'", model.ColumnPath)).Tables[0];
					List<YunEdu.Model.BM_Areas> list = new YunEdu.BLL.BM_Areas().DataTableToList(dt);
					if (list.Count > 0)
					{
						List<AreaInfo> list2 = new List<AreaInfo>();
						foreach (YunEdu.Model.BM_Areas bm_Areas in list)
						{
							AreaInfo areaInfo = new AreaInfo();
							areaInfo.AreaName = bm_Areas.AreaName;
							areaInfo.ColumnId = bm_Areas.ColumnID.ToString();
							string text = "";
							string[] array = bm_Areas.ColumnPath.Split(new char[]
							{
								'|'
							});
							for (int i = 0; i < array.Length - 1; i++)
							{
								if (array[i] != "")
								{
									text += new YunEdu.BLL.BM_Areas().GetModel(int.Parse(array[i])).AreaName;
								}
							}
							areaInfo.AreaPathName = text;
							if (bm_Areas.PropeCode.ToString().Length < 2)
							{
								areaInfo.PropeCode = bm_Areas.PropeCode.ToString();
							}
							else
							{
								areaInfo.PropeCode = bm_Areas.PropeCode.ToString().Substring(0, 2);
							}
							areaInfo.SchoolPeriod = bm_Areas.SchoolPeriod;
							if (bm_Areas.ColumnDepth > 3)
							{
								int columnID2 = int.Parse(bm_Areas.ColumnPath.Split(new char[]
								{
									'|'
								})[2]);
								areaInfo.AreaCode = new YunEdu.BLL.BM_Areas().GetModel(columnID2).AreaCode;
							}
							else
							{
								areaInfo.AreaCode = bm_Areas.AreaCode;
							}
							list2.Add(areaInfo);
						}
						areaList.data = list2;
						areaList.msg = "正常";
						areaList.code = "0";
						return areaList;
					}
				}
				areaList.msg = "无相关信息";
				areaList.code = "3";
				result = areaList;
			}
			return result;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004A9C File Offset: 0x00002C9C
		public static UserInfo GetUserInfo(string appKey, string appSecret, string strUserId, HttpContext context)
		{
			UserInfo userInfo = new UserInfo();
			Guid guid;
			UserInfo result;
			if (!Guid.TryParse(strUserId, out guid))
			{
				userInfo.code = "2";
				userInfo.msg = "UserID参数错误";
				result = userInfo;
			}
			else
			{
				userInfo.CName = new YunEdu.BLL.aspnet_Users().GetCName(guid);
				DataTable userInfo2 = YunData.GetUserInfo(guid);
				if (userInfo2.Rows.Count > 0)
				{
					userInfo.UserName = userInfo2.Rows[0]["UserName"].ToString();
					userInfo.ColumnId = userInfo2.Rows[0]["ColumnId"].ToString();
					userInfo.AreaName = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(userInfo.ColumnId)).AreaName;
				}
				YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
				Guid applicationId = aspnet_Applications.GetApplicationId();
				DataTable roles = YunData.GetRoles(guid);
				if (roles.Rows.Count > 0)
				{
					foreach (object obj in roles.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						UserInfo userInfo3 = userInfo;
						userInfo3.RoleNames = userInfo3.RoleNames + dataRow["RoleName"] + ",";
					}
					userInfo.RoleNames = userInfo.RoleNames.Substring(0, userInfo.RoleNames.Length - 1);
				}
				else
				{
					userInfo.RoleNames = "";
				}
				userInfo.RoleLevels = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(guid);
				DataTable photo = YunData.GetPhoto(guid);
				userInfo.Photo = "";
				if (photo.Rows.Count > 0)
				{
					userInfo.Photo = ImgHelper.ImgToBase64String(context.Server.MapPath(photo.Rows[0]["UserPhoto"].ToString()));
				}
				userInfo.code = "0";
				userInfo.msg = "正常";
				result = userInfo;
			}
			return result;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00004CEC File Offset: 0x00002EEC
		public static ClassList GetClass(string appKey, string appSecret, string ColumnId)
		{
			ClassList classList = new ClassList();
			List<ClassInfo> list = new List<ClassInfo>();
			int columnID;
			ClassList result;
			if (!int.TryParse(ColumnId, out columnID))
			{
				classList.code = "2";
				classList.msg = "ColumnId参数错误";
				result = classList;
			}
			else
			{
				DataTable @class = YunData.GetClass(columnID);
				foreach (object obj in @class.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(new ClassInfo
					{
						ClassId = dataRow["ClassId"].ToString(),
						GradeId = dataRow["GradeId"].ToString(),
						GradeName = dataRow["GradeName"].ToString(),
						ClassName = dataRow["ClassName"].ToString(),
						GradeCode = dataRow["GradeCode"].ToString(),
						EnterSchoolYear = dataRow["EnterSchoolYear"].ToString(),
						OrderId = (int)((dataRow["OrderId"].ToString() == "") ? 99 : Convert.ToInt16(dataRow["OrderId"].ToString()))
					});
				}
				classList.data = list;
				classList.code = "0";
				classList.msg = "正常";
				result = classList;
			}
			return result;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00004EB8 File Offset: 0x000030B8
		public static TeacherList GetTeacher(string appKey, string appSecret, string ColumnId, string CurrentPage, string PageSize)
		{
			TeacherList teacherList = new TeacherList();
			List<TeacherInfo> list = new List<TeacherInfo>();
			int num;
			TeacherList result;
			if (!int.TryParse(ColumnId, out num))
			{
				teacherList.code = "2";
				teacherList.msg = "ColumnId参数错误";
				result = teacherList;
			}
			else
			{
				int pageIndex;
				if (!int.TryParse(CurrentPage, out pageIndex))
				{
					pageIndex = 1;
				}
				int pageSize;
				if (!int.TryParse(PageSize, out pageSize))
				{
					pageSize = 10;
				}
				DataTable dataTable = GetRecordByPageOrder.GetList("UserInfos", pageSize, pageIndex, "*", "IsDeleted=0 and ColumnId=" + num, "TName", null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					TeacherInfo teacherInfo = new TeacherInfo();
					teacherInfo.UserId = dataRow["UserID"].ToString();
					teacherInfo.Name = dataRow["TName"].ToString();
					teacherInfo.Photo = dataRow["UserPhoto"].ToString();
					teacherInfo.UserName = dataRow["UserNo"].ToString();
					DataTable teachClassInfo = YunData.GetTeachClassInfo(teacherInfo.UserName);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj2 in teachClassInfo.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder.Append(dataRow2["ClassID"].ToString());
						stringBuilder.Append("|");
						stringBuilder.Append(dataRow2["SubjectCode"].ToString());
						stringBuilder.Append("|");
						stringBuilder.Append((dataRow2["Leader"].ToString() == teacherInfo.UserName) ? "1" : "0");
						stringBuilder.Append(",");
					}
					teacherInfo.TeachClass = ((stringBuilder.ToString().Length > 0) ? stringBuilder.ToString().Substring(0, stringBuilder.Length - 1) : "");
					list.Add(teacherInfo);
				}
				teacherList.data = list;
				teacherList.code = "0";
				teacherList.msg = "正常";
				result = teacherList;
			}
			return result;
		}
	}
}
