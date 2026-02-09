using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.webservice
{
	// Token: 0x02000313 RID: 787
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	[WebService(Namespace = "http://www.jxteacher.com/")]
	public class ws_Calculation : WebService
	{
		// Token: 0x0600164F RID: 5711 RVA: 0x0015F33C File Offset: 0x0015D53C
		[WebMethod(Description = "获取变更json")]
		public string GetUserTransfer(string columnpath)
		{
			string result;
			try
			{
				columnpath = StringPlus.Filter(columnpath, "sql");
				DataSet list = this.blltransfer.GetList("NewColumnPath like '" + columnpath + "|%' and IsSubmit=1 and IsPassed=1 and IsCountyConfirm=0");
				StringBuilder stringBuilder = new StringBuilder("{\"transfer\":[{");
				int num = 0;
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modeluifo = this.blluifo.GetModelList("UserId='" + dataRow["UserID"].ToString() + "'")[0];
					stringBuilder.Append("\"tranUserId\":\"" + dataRow["UserID"].ToString() + "\",");
					stringBuilder.Append("\"tranOldpath\":\"" + dataRow["OldColumnPath"].ToString() + "\",");
					stringBuilder.Append("\"tranNewpath\":\"" + dataRow["NewColumnPath"].ToString() + "\",");
					stringBuilder.Append("\"tranConfirm\":\"" + dataRow["IsCountyConfirm"].ToString() + "\",");
					stringBuilder.Append("\"tranConfirmTime\":\"" + dataRow["CountyConfirmTime"].ToString() + "\",");
					stringBuilder.Append("\"tranUserName\":\"" + this.modeluifo.TName + "\",");
					stringBuilder.Append("\"tranUserNo\":\"" + this.modeluifo.UserNo + "\",");
					stringBuilder.Append("\"tranUserSex\":\"" + this.modeluifo.Sex + "\",");
					stringBuilder.Append("\"tranUserTypeName\":\"" + this.modeluifo.UserTypeName + "\"");
					num++;
					if (list.Tables[0].Rows.Count != num)
					{
						stringBuilder.Append("},{");
					}
				}
				stringBuilder.Append("}]}");
				result = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x0015F5C8 File Offset: 0x0015D7C8
		[WebMethod(Description = "获取用户基本信息")]
		public DataSet GetUserInfomation(string userId)
		{
			DataSet result;
			try
			{
				DataSet list = this.blluifo.GetList("UserId='" + userId + "'");
				result = list;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0015F60C File Offset: 0x0015D80C
		[WebMethod(Description = "获取用户拓展信息")]
		public DataSet GetTeacherInfomation(string userId)
		{
			DataSet result;
			try
			{
				DataSet list = this.blltea.GetList("UserId='" + userId + "'");
				result = list;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x0015F650 File Offset: 0x0015D850
		[WebMethod(Description = "删除用户信息并加入到历史表")]
		public void DelUserInfoAndAddToHistory(string userId)
		{
			this.modeluifo = this.blluifo.GetModelList("UserId='" + userId + "'")[0];
			this.modeltea = this.blltea.GetModelList("UserId='" + userId + "'")[0];
			IList<YunEdu.Model.UserInfos_History> modelList = this.bllhistory.GetModelList("UserId='" + userId + "'");
			if (modelList.Count > 0)
			{
				this.modelhistory = modelList[0];
				this.bllhistory.Delete(this.modelhistory.HistoryID);
				this.blltea_history.Delete(this.modelhistory.UserID);
			}
			this.modelhistory.HistoryID = Guid.NewGuid();
			this.modelhistory.UpdateTime = new DateTime?(DateTime.Now);
			this.modelhistory.UpdateType = "调动";
			this.modelhistory.UpdateOver = new bool?(true);
			this.modelhistory.UserID = this.modeluifo.UserID;
			this.modelhistory.UserNo = this.modeluifo.UserNo;
			this.modelhistory.ColumnPath = this.modeluifo.ColumnPath;
			this.modelhistory.TName = this.modeluifo.TName;
			this.modelhistory.CengYongMing = this.modeluifo.CengYongMing;
			this.modelhistory.NameQuanPin = this.modeluifo.NameQuanPin;
			this.modelhistory.Sex = this.modeluifo.Sex;
			this.modelhistory.Birthday = this.modeluifo.Birthday;
			this.modelhistory.NationalID = new int?(this.modeluifo.NationalID);
			this.modelhistory.PoliticalID = new int?(this.modeluifo.PoliticalID);
			this.modelhistory.NativeID = this.modeluifo.NativeID;
			this.modelhistory.UserPhoto = this.modeluifo.UserPhoto;
			this.modelhistory.IdCard = this.modeluifo.IdCard;
			this.modelhistory.Telephone = this.modeluifo.Telephone;
			this.modelhistory.Email = this.modeluifo.Email;
			this.modelhistory.WorkingTime = this.modeluifo.WorkingTime;
			this.modelhistory.QualificationID = new int?(this.modeluifo.QualificationID);
			this.modelhistory.GraduateSchool = this.modeluifo.GraduateSchool;
			this.modelhistory.GraduateTime = this.modeluifo.GraduateTime;
			this.modelhistory.MajorName = this.modeluifo.MajorName;
			this.modelhistory.OtherQualificationID = this.modeluifo.OtherQualificationID;
			this.modelhistory.OtherQualificationGetWay = this.modeluifo.OtherQualificationGetWay;
			this.modelhistory.DegreeID = new int?(this.modeluifo.DegreeID);
			this.modelhistory.UserTypeID = new int?(this.modeluifo.UserTypeID);
			this.modelhistory.UserTypeName = this.modeluifo.UserTypeName;
			this.modelhistory.AsCurrentJobTime = this.modeluifo.AsCurrentJobTime;
			this.modelhistory.IsGetHeadmasterZGZ = this.modeluifo.IsGetHeadmasterZGZ;
			this.modelhistory.GetHeadmasterZGZTime = this.modeluifo.GetHeadmasterZGZTime;
			this.modelhistory.HeadmasterCultivateCollege = this.modeluifo.HeadmasterCultivateCollege;
			this.modelhistory.IsGetHeadmasterAdvanceCultivateHGZ = this.modeluifo.IsGetHeadmasterAdvanceCultivateHGZ;
			this.modelhistory.GetHeadmasterAdvanceCultivateHGZTime = this.modeluifo.GetHeadmasterAdvanceCultivateHGZTime;
			this.modelhistory.HeadmasterAdvanceCultivateCollege = this.modeluifo.HeadmasterAdvanceCultivateCollege;
			this.modelhistory.IsPassSchool = new bool?(this.modeluifo.IsPassSchool);
			this.modelhistory.SchoolPassBy = this.modeluifo.SchoolPassBy;
			this.modelhistory.SchoolPassTime = this.modeluifo.SchoolPassTime;
			this.modelhistory.SchoolPassComments = this.modeluifo.SchoolPassComments;
			this.modelhistory.IsPassCounty = new bool?(this.modeluifo.IsPassCounty);
			this.modelhistory.CountyPassBy = this.modeluifo.CountyPassBy;
			this.modelhistory.CountyPassTime = this.modeluifo.CountyPassTime;
			this.modelhistory.CountyPassComments = this.modeluifo.CountyPassComments;
			this.modelhistory.IsPassCity = new bool?(this.modeluifo.IsPassCity);
			this.modelhistory.CityPassBy = this.modeluifo.CityPassBy;
			this.modelhistory.CitylPassTime = this.modeluifo.CitylPassTime;
			this.modelhistory.CityPassComments = this.modeluifo.CityPassComments;
			this.modelhistory.IsPassProvince = new bool?(this.modeluifo.IsPassProvince);
			this.modelhistory.ProvincePassBy = this.modeluifo.ProvincePassBy;
			this.modelhistory.ProvincePassTime = this.modeluifo.ProvincePassTime;
			this.modelhistory.ProvincePassComments = this.modeluifo.ProvincePassComments;
			this.modelhistory.IsDelete = new bool?(this.modeluifo.IsDelete);
			this.modelhistory.LastEditBy = this.modeluifo.LastEditBy;
			this.modelhistory.LastEditDate = new DateTime?(this.modeluifo.LastEditDate);
			this.modelhistory.UserPwd = this.modeluifo.UserPwd;
			this.modelhistory.MobilePhone = this.modeluifo.MobilePhone;
			this.modelhistory.StudyDegreeID = this.modeluifo.StudyDegreeID;
			this.modelhistory.StudyQualificationID = this.modeluifo.StudyQualificationID;
			this.modelhistory.TeachingSubject = this.modeluifo.TeachingSubject;
			this.modelhistory.SubjectHeader = this.modeluifo.SubjectHeader;
			this.modelhistory.EliteTeacher = this.modeluifo.EliteTeacher;
			this.modelhistory.GPNCTeacher = new bool?(this.modeluifo.GPNCTeacher);
			this.modelhistory.MBZZTeacher = new bool?(this.modeluifo.MBZZTeacher);
			this.modelhistory.TGTeacher = new bool?(this.modeluifo.TGTeacher);
			this.modelhistory.IsEnabledEdit = this.modeluifo.IsEnabledEdit;
			this.modelhistory.LastGraduateSchool = this.modeluifo.LastGraduateSchool;
			this.modelhistory.LastGraduateTime = this.modeluifo.LastGraduateTime;
			this.modelhistory.LastMajorName = this.modeluifo.LastMajorName;
			this.modelhistory.ZGZType = this.modeluifo.ZGZType;
			this.modelhistory.FirstDegreeID = this.modeluifo.FirstDegreeID;
			this.modelhistory.UserStatus = this.modeluifo.UserStatus;
			this.modeltea_history.HistoryUserID = this.modeluifo.UserID;
			this.modeltea_history.IsGetZGZ = this.modeltea.IsGetZGZ;
			this.modeltea_history.GetZGZTime = this.modeltea.GetZGZTime;
			this.modeltea_history.ZGZNo = this.modeltea.ZGZNo;
			this.modeltea_history.IsHeadteacher = this.modeltea.IsHeadteacher;
			this.modeltea_history.AsHeadteacherTime = this.modeltea.AsHeadteacherTime;
			this.modeltea_history.IsSuperTeacher = this.modeltea.IsSuperTeacher;
			this.modeltea_history.AsSuperTeacherTime = this.modeltea.AsSuperTeacherTime;
			this.modeltea_history.CurrentTeachingPeriod = this.modeltea.CurrentTeachingPeriod;
			this.modeltea_history.MainTeachingSubject = this.modeltea.MainTeachingSubject;
			this.modeltea_history.OtherTeachingSubject = this.modeltea.OtherTeachingSubject;
			this.modeltea_history.JobTitleID = this.modeltea.JobTitleID;
			this.modeltea_history.JobEmployTime = this.modeltea.JobEmployTime.Value;
			this.modeltea_history.ComputerRank = this.modeltea.ComputerRank;
			this.modeltea_history.IsDelete = this.modeltea.IsDelete;
			this.modeltea_history.LastEditBy = this.modeltea.LastEditBy;
			this.modeltea_history.LastEditDate = this.modeltea.LastEditDate;
			this.modeltea_history.PinJobTtileId = this.modeltea.PinJobTtileId;
			this.modeltea_history.JobTitleTime = this.modeltea.JobTitleTime;
			this.modeltea_history.PinJobTitleTime = this.modeltea.PinJobTitleTime;
			this.bllhistory.Add(this.modelhistory);
			this.blltea_history.Add(this.modeltea_history);
			Membership.DeleteUser(this.modeluifo.UserNo);
			this.blluifo.DeleteByUserId(new Guid(userId), HttpContext.Current.Request.UserHostAddress);
			this.blltea.Delete(new Guid(userId));
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = new Guid(userId);
			GetRecordByPageOrder.ExecuteProcedure("Delete_teacher", array, null);
			this.modeltransfer = this.blltransfer.GetModelList("UserId='" + userId + "'")[0];
			this.modeltransfer.IsCountyConfirm = new bool?(true);
			this.modeltransfer.CountyConfirmBy = new Guid(userId);
			this.modeltransfer.CountyConfirmTime = new DateTime?(DateTime.Now);
			this.blltransfer.Update(this.modeltransfer);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00160040 File Offset: 0x0015E240
		[WebMethod(Description = "获取县区json")]
		public string GetCountryCounty(string columnpath)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			DataSet list = this.bllarea.GetList("ColumnPath like '" + columnpath + "|%' and ColumnDepth=3 and IsDelete=0");
			StringBuilder stringBuilder = new StringBuilder("{\"County\":[{");
			int num = 0;
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("\"CountyName\":\"" + dataRow["AreaName"].ToString() + "\",");
				stringBuilder.Append("\"CountyID\":\"" + dataRow["AreaId"].ToString() + "\",");
				stringBuilder.Append("\"CountyPath\":\"" + dataRow["ColumnPath"].ToString() + "\"");
				num++;
				if (list.Tables[0].Rows.Count != num)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			return stringBuilder.ToString();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00160190 File Offset: 0x0015E390
		[WebMethod(Description = "获取栏目dataset")]
		public DataSet GetData(string viewName, string key, int pageSize, int pageIndex, string where, string order)
		{
			DataSet result;
			try
			{
				where = DESEncrypt.Decrypt(where);
				DataSet list = GetRecordByPageOrder.GetList(viewName, key, pageSize, pageIndex, "*", where, order, null);
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x001601D4 File Offset: 0x0015E3D4
		[WebMethod(Description = "获取栏目dataset数量")]
		public int GetDataCount(string viewName, string where)
		{
			int result;
			try
			{
				where = DESEncrypt.Decrypt(where);
				int count = GetRecordByPageOrder.GetCount(viewName, where, null);
				result = count;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0016020C File Offset: 0x0015E40C
		[WebMethod(Description = "获取用户状态")]
		public string GetUserStatus(string _userId)
		{
			string result = "在职";
			YunEdu.BLL.User_Transfer user_Transfer = new YunEdu.BLL.User_Transfer();
			YunEdu.Model.User_Transfer user_Transfer2 = new YunEdu.Model.User_Transfer();
			IList<YunEdu.Model.User_Transfer> modelList = user_Transfer.GetModelList("UserId='" + _userId + "'");
			if (modelList.Count > 0)
			{
				user_Transfer2 = modelList[0];
				if (!user_Transfer2.IsCountyConfirm.Value)
				{
					result = "<label style='color:red'>调动中</label>";
				}
			}
			else
			{
				YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
				YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
				IList<YunEdu.Model.UserInfos_History> modelList2 = userInfos_History.GetModelList("UserID='" + _userId + "' and UpdateOver=0");
				if (modelList2.Count > 0)
				{
					userInfos_History2 = modelList2[0];
					if (!userInfos_History2.IsPassProvince.Value && !userInfos_History2.UpdateOver.Value)
					{
						result = "<label style='color:red'>变更中</label>";
					}
				}
				else
				{
					YunEdu.Model.UserInfos userInfos = this.blluifo.GetModelList("UserId='" + _userId + "'")[0];
					int valueOrDefault = userInfos.UserStatus.GetValueOrDefault();
					int? num;
					if (num != null)
					{
						switch (valueOrDefault)
						{
						case 0:
							result = "在职";
							break;
						case 1:
							result = "离职";
							break;
						case 2:
							result = "退休";
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00160348 File Offset: 0x0015E548
		[WebMethod(Description = "获取县区返回的字符串")]
		public string GetUserColumnToStr(string columnpath)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string text = "";
			string[] array = columnpath.Split(new char[]
			{
				'|'
			});
			if (array.Length == 4)
			{
				text = this.bllarea.GetModel(int.Parse(array[1].ToString())).AreaName;
				text = text + "-" + this.bllarea.GetModel(int.Parse(array[2].ToString())).AreaName;
				text = text + "-" + this.bllarea.GetModel(int.Parse(array[3].ToString())).AreaName;
			}
			return text;
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x001603F4 File Offset: 0x0015E5F4
		[WebMethod(Description = "获取学校json")]
		public string GetSchoolCount(string columnpath, int top, string py)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string strWhere = "ColumnPath like '" + columnpath + "|%' and ColumnDepth=4 and IsDelete=0";
			DataSet dataSet = this.bllarea.SearchByPinYin(top, strWhere, py, "ColumnID");
			StringBuilder stringBuilder = new StringBuilder("{\"School\":[{");
			int num = 0;
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("\"SchoolName\":\"" + dataRow["AreaName"].ToString() + "\",");
				stringBuilder.Append("\"SchoolID\":\"" + dataRow["AreaId"].ToString() + "\",");
				stringBuilder.Append("\"SchoolPath\":\"" + dataRow["ColumnPath"].ToString() + "\"");
				num++;
				if (dataSet.Tables[0].Rows.Count != num)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			return stringBuilder.ToString();
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00160550 File Offset: 0x0015E750
		[WebMethod(Description = "报名数量统计")]
		public string GetUserCount(string columnpath)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				result = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0 ").ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x001605AC File Offset: 0x0015E7AC
		[WebMethod(Description = "审核统计0不通过1通过")]
		public string GetAuditCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				if (key != null)
				{
					if (!(key == "1"))
					{
						if (key == "0")
						{
							num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool = 0 and isdelete=0 ");
						}
					}
					else
					{
						num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool = 1 and isdelete=0 ");
					}
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00160648 File Offset: 0x0015E848
		[WebMethod(Description = "信息录入0未填写1已填写")]
		public string GetAddInfomationCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				if (key != null)
				{
					if (!(key == "1"))
					{
						if (key == "0")
						{
							num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and isdelete=0  and IdCard = ''");
						}
					}
					else
					{
						num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and isdelete=0  and IdCard <> ''");
					}
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x001606E4 File Offset: 0x0015E8E4
		[WebMethod(Description = "男女比例0女1男2未填")]
		public string GetSexCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				if (key != null)
				{
					if (!(key == "1"))
					{
						if (!(key == "0"))
						{
							if (key == "2")
							{
								num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and Sex='' and isdelete=0 ");
							}
						}
						else
						{
							num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and Sex='女' and isdelete=0 ");
						}
					}
					else
					{
						num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%'  and IsPassSchool=1 and Sex='男' and isdelete=0 ");
					}
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x001607B0 File Offset: 0x0015E9B0
		[WebMethod(Description = "年龄段统计")]
		public string GetAgeCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				switch (key)
				{
				case "0":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday > '",
						DateTime.Now.AddYears(-20).ToShortDateString(),
						"' and Birthday<>''"
					}));
					break;
				case "1":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday between '",
						DateTime.Now.AddYears(-30).ToShortDateString(),
						"' and '",
						DateTime.Now.AddYears(-20).ToShortDateString(),
						"'"
					}));
					break;
				case "2":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday between '",
						DateTime.Now.AddYears(-40).ToShortDateString(),
						"' and '",
						DateTime.Now.AddYears(-30).ToShortDateString(),
						"'"
					}));
					break;
				case "3":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday between '",
						DateTime.Now.AddYears(-50).ToShortDateString(),
						"' and '",
						DateTime.Now.AddYears(-40).ToShortDateString(),
						"'"
					}));
					break;
				case "4":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday between '",
						DateTime.Now.AddYears(-60).ToShortDateString(),
						"' and '",
						DateTime.Now.AddYears(-50).ToShortDateString(),
						"'"
					}));
					break;
				case "5":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday between '",
						DateTime.Now.AddYears(-70).ToShortDateString(),
						"' and '",
						DateTime.Now.AddYears(-60).ToShortDateString(),
						"'"
					}));
					break;
				case "6":
					num = this.blluifo.GetCountByStr(string.Concat(new string[]
					{
						"ColumnPath like '",
						columnpath,
						"|%' and IsPassSchool=1 and isdelete=0  and Birthday < '",
						DateTime.Now.AddYears(-70).ToShortDateString(),
						"' and Birthday<>''"
					}));
					break;
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00160BEC File Offset: 0x0015EDEC
		[WebMethod(Description = "学科带头人统计0非1省2市3县4校")]
		public string GetSubjectCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				if (key != null)
				{
					if (!(key == "0"))
					{
						if (!(key == "1"))
						{
							if (!(key == "2"))
							{
								if (!(key == "3"))
								{
									if (key == "4")
									{
										num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and SubjectHeader like '%5%'");
									}
								}
								else
								{
									num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and SubjectHeader like '%4%'");
								}
							}
							else
							{
								num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and SubjectHeader like '%3%'");
							}
						}
						else
						{
							num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and SubjectHeader like '%2%'");
						}
					}
					else
					{
						num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and SubjectHeader like '%1%'");
					}
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00160D10 File Offset: 0x0015EF10
		[WebMethod(Description = "骨干教师统计0非1省2市3县4校")]
		public string GetEliteTeaCount(string columnpath, string key)
		{
			columnpath = StringPlus.Filter(columnpath, "sql");
			string result;
			try
			{
				int num = 0;
				if (key != null)
				{
					if (!(key == "0"))
					{
						if (!(key == "1"))
						{
							if (!(key == "2"))
							{
								if (!(key == "3"))
								{
									if (key == "4")
									{
										num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and EliteTeacher like '%5%'");
									}
								}
								else
								{
									num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and EliteTeacher like '%4%'");
								}
							}
							else
							{
								num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and EliteTeacher like '%3%'");
							}
						}
						else
						{
							num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and EliteTeacher like '%2%'");
						}
					}
					else
					{
						num = this.blluifo.GetCountByStr("ColumnPath like '" + columnpath + "|%' and IsPassSchool=1 and isdelete=0  and EliteTeacher like '%1%'");
					}
				}
				result = num.ToString();
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00160E34 File Offset: 0x0015F034
		[WebMethod(Description = "判断教师编号和密码是否正确")]
		public int CheckTeacher(string userName, string password)
		{
			userName = StringPlus.Filter(userName, "sql");
			password = StringPlus.Filter(password, "sql");
			MembershipUser user = Membership.GetUser(userName);
			if (user == null)
			{
				return -1;
			}
			if (!Membership.ValidateUser(userName, password))
			{
				return -1;
			}
			string[] rolesForUser = Roles.GetRolesForUser(userName);
			string text = "";
			foreach (string str in rolesForUser)
			{
				text = text + str + ",";
			}
			if (!text.Contains("Teacher"))
			{
				return -1;
			}
			this.modeluifo = this.blluifo.GetModelList("UserId='" + user.ProviderUserKey.ToString() + "'")[0];
			this.modeltea = this.blltea.GetModel(new Guid(user.ProviderUserKey.ToString()));
			if (this.modeltea.IsSuperTeacher)
			{
				return 1;
			}
			if (this.modeluifo.SubjectHeader.Contains("2"))
			{
				return 2;
			}
			if (this.modeluifo.EliteTeacher.Contains("2"))
			{
				return 3;
			}
			if (this.modeluifo.SubjectHeader.Contains("3"))
			{
				return 4;
			}
			if (this.modeluifo.EliteTeacher.Contains("3"))
			{
				return 5;
			}
			if (this.modeluifo.SubjectHeader.Contains("4"))
			{
				return 6;
			}
			if (this.modeluifo.EliteTeacher.Contains("4"))
			{
				return 7;
			}
			if (this.modeluifo.SubjectHeader.Contains("5"))
			{
				return 8;
			}
			if (this.modeluifo.EliteTeacher.Contains("5"))
			{
				return 9;
			}
			return 0;
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00160FEC File Offset: 0x0015F1EC
		[WebMethod(Description = "判断身份证号是否存在数据库中")]
		public bool CheckIdCard(string idcard)
		{
			idcard = StringPlus.Filter(idcard, "sql");
			return this.blluifo.GetList("IdCard='" + DESEncrypt.Encrypt(idcard) + "'").Tables[0].Rows.Count != 0;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00161044 File Offset: 0x0015F244
		[WebMethod(Description = "获取统计")]
		public DataSet GetStatistics(string viewName, string columnPath)
		{
			columnPath = StringPlus.Filter(columnPath, "sql");
			string storedProcName = DESEncrypt.Decrypt(viewName);
			return DbHelperSQL.RunProcedure(storedProcName, new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", columnPath)
			}, "ds", null);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0016108C File Offset: 0x0015F28C
		[WebMethod(Description = "获取dataset")]
		public DataSet GetDataSet(string tableName, string where, string order)
		{
			string strWhere = DESEncrypt.Decrypt(where);
			string vwName = DESEncrypt.Decrypt(tableName);
			return GetRecordByPageOrder.GetListByVW(vwName, 0, "*", strWhere, order, null);
		}

		// Token: 0x040021E0 RID: 8672
		private YunEdu.BLL.UserInfos blluifo = new YunEdu.BLL.UserInfos();

		// Token: 0x040021E1 RID: 8673
		private YunEdu.Model.UserInfos modeluifo = new YunEdu.Model.UserInfos();

		// Token: 0x040021E2 RID: 8674
		private YunEdu.BLL.UserInfos_Teacher blltea = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x040021E3 RID: 8675
		private YunEdu.Model.UserInfos_Teacher modeltea = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x040021E4 RID: 8676
		private YunEdu.BLL.BM_Areas bllarea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040021E5 RID: 8677
		private YunEdu.Model.BM_Areas modelarea = new YunEdu.Model.BM_Areas();

		// Token: 0x040021E6 RID: 8678
		private YunEdu.BLL.User_Transfer blltransfer = new YunEdu.BLL.User_Transfer();

		// Token: 0x040021E7 RID: 8679
		private YunEdu.Model.User_Transfer modeltransfer = new YunEdu.Model.User_Transfer();

		// Token: 0x040021E8 RID: 8680
		private YunEdu.BLL.UserInfos_History bllhistory = new YunEdu.BLL.UserInfos_History();

		// Token: 0x040021E9 RID: 8681
		private YunEdu.Model.UserInfos_History modelhistory = new YunEdu.Model.UserInfos_History();

		// Token: 0x040021EA RID: 8682
		private YunEdu.BLL.UserInfos_Teacher_History blltea_history = new YunEdu.BLL.UserInfos_Teacher_History();

		// Token: 0x040021EB RID: 8683
		private YunEdu.Model.UserInfos_Teacher_History modeltea_history = new YunEdu.Model.UserInfos_Teacher_History();
	}
}
