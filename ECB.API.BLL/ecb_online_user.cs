using System;
using System.Data;
using System.IO;
using System.Web.Security;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200002A RID: 42
	public class ecb_online_user
	{
		// Token: 0x06000301 RID: 769 RVA: 0x0002F724 File Offset: 0x0002D924
		public OnlineUserInfo GetUserInfo(Guid userId, string clientId = "", string appVersion = "")
		{
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			aspnet_Membership model = aspnet_Membership.GetModel(userId);
			return this.GetUserInfo(model, clientId, appVersion);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0002F750 File Offset: 0x0002D950
		public OnlineUserInfo GetUserInfo(aspnet_Membership model, string clientId = "", string appVersion = "")
		{
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			JC_Config jc_Config = new JC_Config();
			OnlineUserInfo onlineUserInfo = new OnlineUserInfo();
			if (model != null)
			{
				bool flag = false;
				if (!string.IsNullOrEmpty(clientId) && clientId != "null")
				{
					model.ClientId = clientId;
					flag = true;
				}
				if (!string.IsNullOrEmpty(appVersion) && appVersion != "null")
				{
					model.AppVersion = appVersion;
					flag = true;
				}
				if (flag)
				{
					aspnet_Membership.Update(model);
				}
				BM_Areas bm_Areas = new BM_Areas();
				BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
				onlineUserInfo.AreaName = model2.AreaName;
				onlineUserInfo.ColumnId = model2.ColumnID;
				onlineUserInfo.ColumnPath = model2.ColumnPath;
				onlineUserInfo.CName = model.CName;
				onlineUserInfo.UserName = model.UserName;
				onlineUserInfo.UserId = model.UserId.ToString();
				onlineUserInfo.ClientId = model.ClientId;
				string configString = ConfigHelper.GetConfigString("UPLOADROOT");
				string photo = "";
				if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(configString + model.Photo))
				{
					photo = model.Photo;
				}
				onlineUserInfo.Photo = photo;
				onlineUserInfo.IsFace = (model.IsFace == 1);
				JC_Config model3 = jc_Config.GetModel(model.ColumnPath);
				if (model3 != null)
				{
					onlineUserInfo.FaceGroupId = model3.AreaId.ToString();
					onlineUserInfo.FaceModule = model3.FaceModule;
				}
				aspnet_RolesAuthority aspnet_RolesAuthority = new aspnet_RolesAuthority();
				aspnet_Welcome aspnet_Welcome = new aspnet_Welcome();
				string strWhere = string.Format("IsShow=1 and IsButton=0 and ModuleType={0} and ModuleDepth=1 and columnId=0", 4);
				onlineUserInfo.AppList = aspnet_Welcome.GetList(strWhere).Tables[0];
				onlineUserInfo.Authority = aspnet_RolesAuthority.GetRoleWellcomeByUser(model.UserId, model.ColumnPath, CodeTable.ModuleType.MobileAppMenu);
				ecb_User_AppMenus ecb_User_AppMenus = new ecb_User_AppMenus();
				ecb_User_AppMenus modelByUserId = ecb_User_AppMenus.GetModelByUserId(model.UserId);
				if (modelByUserId != null)
				{
					onlineUserInfo.MyAppList = modelByUserId.AppIds;
				}
				string[] rolesForUser = Roles.GetRolesForUser(model.UserName);
				if (rolesForUser == null || rolesForUser.Length == 0)
				{
					throw new Exception("当前用户没有配置角色！");
				}
				onlineUserInfo.RolesName = string.Join(",", rolesForUser);
				aspnet_Roles aspnet_Roles = new aspnet_Roles();
				string roleDesciption = aspnet_Roles.GetRoleDesciption(model.UserId);
				if (string.IsNullOrEmpty(roleDesciption))
				{
					throw new Exception("当前用户没有配置角色！");
				}
				onlineUserInfo.RolesDescription = roleDesciption;
				string text = "";
				text = aspnet_Roles.GetRoleLevel(model.UserId);
				if (text == null)
				{
					text = "";
				}
				onlineUserInfo.RoleLevel = text;
				if (text.Contains(8.ToString()))
				{
					onlineUserInfo.IsParent = true;
					JC_StudentFamily jc_StudentFamily = new JC_StudentFamily();
					DataSet childsList = jc_StudentFamily.GetChildsList(model.UserId);
					if (childsList != null && childsList.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in childsList.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							Children children = new Children();
							children.CName = dataRow["StudentName"].ToString();
							children.UserId = dataRow["StudentId"].ToString();
							string photo2 = "";
							if (dataRow["Photo"] != null && !string.IsNullOrEmpty(dataRow["Photo"].ToString()) && File.Exists(configString + dataRow["Photo"].ToString()))
							{
								photo2 = dataRow["Photo"].ToString();
							}
							children.Photo = photo2;
							children.ClassId = dataRow["ClassID"].ToString();
							children.ClassName = dataRow["ClassName"].ToString();
							children.EduStageCode = dataRow["EduStageCode"].ToString();
							children.RelationCode = dataRow["RelationCode"].ToString();
							children.RelationName = dataRow["RelationName"].ToString();
							children.UserName = DESEncrypt.Encrypt(dataRow["UserName"].ToString(), "Xue@Yun%66");
							children.DPassword = dataRow["DPassword"].ToString();
							children.IDCardNo = dataRow["IDCardNo"].ToString();
							onlineUserInfo.Childs.Add(children);
						}
						if (onlineUserInfo.Childs.Count > 0)
						{
							onlineUserInfo.StudentId = onlineUserInfo.Childs[0].UserId;
						}
					}
				}
				else
				{
					onlineUserInfo.IsParent = false;
				}
				if (text.Contains(6.ToString()))
				{
					onlineUserInfo.IsTeacher = true;
					UserInfos userInfos = new UserInfos();
					UserInfos modelByUserId2 = userInfos.GetModelByUserId(new Guid(onlineUserInfo.UserId));
					if (modelByUserId2 != null)
					{
						onlineUserInfo.Duty = modelByUserId2.UserTypeName;
					}
					JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
					int recordCount = jc_ClassInfos.GetRecordCount(string.Concat(new object[]
					{
						"TeacherNo = '",
						model.UserName,
						"' AND SchoolYear in (SELECT JC_TermInfos.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1 and  SchoolColumnId=",
						model.ColumnID,
						" )"
					}));
					if (recordCount > 0)
					{
						onlineUserInfo.IsHeadTeacher = true;
					}
					else
					{
						onlineUserInfo.IsHeadTeacher = false;
					}
					JC_Subjects jc_Subjects = new JC_Subjects();
					DataSet teachClass = jc_Subjects.GetTeachClass(onlineUserInfo.ColumnId, onlineUserInfo.UserName, "");
					if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
					{
						foreach (object obj2 in teachClass.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (dataRow["ID"] != null)
							{
								onlineUserInfo.TeachClassList.Add(new ClassInfos
								{
									Id = dataRow["ID"].ToString(),
									className = dataRow["ClassName"].ToString(),
									headTeacherNo = dataRow["TeacherNo"].ToString()
								});
							}
						}
					}
					DataSet teachSubjects = jc_Subjects.GetTeachSubjects(onlineUserInfo.ColumnId, onlineUserInfo.UserName, "");
					if (teachSubjects != null && teachSubjects.Tables.Count > 0 && teachSubjects.Tables[0].Rows.Count > 0)
					{
						foreach (object obj3 in teachSubjects.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							if (dataRow["SubjectCode"] != null)
							{
								onlineUserInfo.TeachSubject.Add(new Subject
								{
									Code = dataRow["SubjectCode"].ToString(),
									Name = dataRow["SubjectName"].ToString()
								});
							}
						}
					}
				}
				else
				{
					onlineUserInfo.IsTeacher = false;
				}
				if (text.Contains(4.ToString()))
				{
					onlineUserInfo.IsSchoolAdmin = true;
				}
				else
				{
					onlineUserInfo.IsSchoolAdmin = false;
				}
				if (text.Contains(7.ToString()))
				{
					onlineUserInfo.IsStudent = true;
				}
				else
				{
					onlineUserInfo.IsStudent = false;
				}
				if (text.Contains(1.ToString()))
				{
					onlineUserInfo.IsProvinceAdmin = true;
				}
				else
				{
					onlineUserInfo.IsProvinceAdmin = false;
				}
				xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
				onlineUserInfo.NoReadMsgCount = xy_app_msg_receive.GetNoReadCount(model.UserId);
				ecb_config model4 = new ecb_config().GetModel(model.ColumnID);
				if (model4 != null)
				{
					onlineUserInfo.QiniuDomain = model4.QiniuDomain;
				}
				onlineUserInfo.IsActivated = (model.IsActivated == 1);
				UserMapping userMapping = new UserMapping();
				int recordCount2 = new OA_Goods_UserConfig().GetRecordCount(string.Concat(new object[]
				{
					" ColumnID='",
					model.ColumnID,
					"' and UserId='",
					model.UserId,
					"' and ([Type]=22 or [Type]=12)"
				}));
				if (recordCount2 > 0)
				{
					onlineUserInfo.IsMaintenanceChecker = true;
				}
				else
				{
					onlineUserInfo.IsMaintenanceChecker = false;
				}
				if (new OA_Goods_UserConfig().GetRecordCount(string.Concat(new object[]
				{
					"  ColumnID=",
					model.ColumnID,
					" and Type in ('",
					21,
					"','",
					11,
					"') and UserId='",
					model.UserId,
					"'"
				})) > 0)
				{
					onlineUserInfo.IsMaintenance = true;
				}
				else
				{
					onlineUserInfo.IsMaintenance = false;
				}
			}
			else
			{
				onlineUserInfo = null;
			}
			return onlineUserInfo;
		}
	}
}
