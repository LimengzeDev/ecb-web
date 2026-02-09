using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000035 RID: 53
	public class UserInfos_Teacher_History
	{
		// Token: 0x060002AF RID: 687 RVA: 0x00040200 File Offset: 0x0003F200
		public bool Exists(Guid HistoryUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryUserID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_Teacher_History_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00040264 File Offset: 0x0003F264
		public void Add(UserInfos_Teacher_History model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsGetZGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetZGZTime", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZGZNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsHeadteacher", SqlDbType.Bit, 1),
				new SqlParameter("@AsHeadteacherTime", SqlDbType.DateTime),
				new SqlParameter("@IsSuperTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@AsSuperTeacherTime", SqlDbType.DateTime),
				new SqlParameter("@CurrentTeachingPeriod", SqlDbType.NVarChar, 5),
				new SqlParameter("@MainTeachingSubject", SqlDbType.NVarChar, 50),
				new SqlParameter("@OtherTeachingSubject", SqlDbType.NVarChar, 50),
				new SqlParameter("@JobTitleID", SqlDbType.Int, 4),
				new SqlParameter("@JobEmployTime", SqlDbType.DateTime),
				new SqlParameter("@ComputerRank", SqlDbType.NVarChar, 5),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@PinJobTtileId", SqlDbType.Int, 4),
				new SqlParameter("@JobTitleTime", SqlDbType.DateTime),
				new SqlParameter("@PinJobTitleTime", SqlDbType.DateTime)
			};
			array[0].Value = model.HistoryUserID;
			array[1].Value = model.IsGetZGZ;
			array[2].Value = model.GetZGZTime;
			array[3].Value = model.ZGZNo;
			array[4].Value = model.IsHeadteacher;
			array[5].Value = model.AsHeadteacherTime;
			array[6].Value = model.IsSuperTeacher;
			array[7].Value = model.AsSuperTeacherTime;
			array[8].Value = model.CurrentTeachingPeriod;
			array[9].Value = model.MainTeachingSubject;
			array[10].Value = model.OtherTeachingSubject;
			array[11].Value = model.JobTitleID;
			array[12].Value = model.JobEmployTime;
			array[13].Value = model.ComputerRank;
			array[14].Value = model.IsDelete;
			array[15].Value = Guid.NewGuid();
			array[16].Value = model.LastEditDate;
			array[17].Value = model.PinJobTtileId;
			array[18].Value = model.JobTitleTime;
			array[19].Value = model.PinJobTitleTime;
			int num;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_History_ADD", array, out num, null);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0004054C File Offset: 0x0003F54C
		public bool Update(UserInfos_Teacher_History model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsGetZGZ", SqlDbType.Bit, 1),
				new SqlParameter("@GetZGZTime", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZGZNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsHeadteacher", SqlDbType.Bit, 1),
				new SqlParameter("@AsHeadteacherTime", SqlDbType.DateTime),
				new SqlParameter("@IsSuperTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@AsSuperTeacherTime", SqlDbType.DateTime),
				new SqlParameter("@CurrentTeachingPeriod", SqlDbType.NVarChar, 5),
				new SqlParameter("@MainTeachingSubject", SqlDbType.NVarChar, 50),
				new SqlParameter("@OtherTeachingSubject", SqlDbType.NVarChar, 50),
				new SqlParameter("@JobTitleID", SqlDbType.Int, 4),
				new SqlParameter("@JobEmployTime", SqlDbType.DateTime),
				new SqlParameter("@ComputerRank", SqlDbType.NVarChar, 5),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@PinJobTtileId", SqlDbType.Int, 4),
				new SqlParameter("@JobTitleTime", SqlDbType.DateTime),
				new SqlParameter("@PinJobTitleTime", SqlDbType.DateTime)
			};
			array[0].Value = model.HistoryUserID;
			array[1].Value = model.IsGetZGZ;
			array[2].Value = model.GetZGZTime;
			array[3].Value = model.ZGZNo;
			array[4].Value = model.IsHeadteacher;
			array[5].Value = model.AsHeadteacherTime;
			array[6].Value = model.IsSuperTeacher;
			array[7].Value = model.AsSuperTeacherTime;
			array[8].Value = model.CurrentTeachingPeriod;
			array[9].Value = model.MainTeachingSubject;
			array[10].Value = model.OtherTeachingSubject;
			array[11].Value = model.JobTitleID;
			array[12].Value = model.JobEmployTime;
			array[13].Value = model.ComputerRank;
			array[14].Value = model.IsDelete;
			array[15].Value = model.LastEditBy;
			array[16].Value = model.LastEditDate;
			array[17].Value = model.PinJobTtileId;
			array[18].Value = model.JobTitleTime;
			array[19].Value = model.PinJobTitleTime;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_History_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00040850 File Offset: 0x0003F850
		public bool Delete(Guid HistoryUserID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryUserID;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_History_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000408B0 File Offset: 0x0003F8B0
		public bool DeleteList(string HistoryUserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos_Teacher_History ");
			stringBuilder.Append(" where HistoryUserID in (" + HistoryUserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0004090C File Offset: 0x0003F90C
		public UserInfos_Teacher_History GetModel(Guid HistoryUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HistoryUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HistoryUserID;
			UserInfos_Teacher_History userInfos_Teacher_History = new UserInfos_Teacher_History();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_Teacher_History_GetModel", array, "ds", null);
			UserInfos_Teacher_History result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["HistoryUserID"].ToString() != "")
				{
					userInfos_Teacher_History.HistoryUserID = new Guid(dataSet.Tables[0].Rows[0]["HistoryUserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString().ToLower() == "true")
					{
						userInfos_Teacher_History.IsGetZGZ = true;
					}
					else
					{
						userInfos_Teacher_History.IsGetZGZ = false;
					}
				}
				userInfos_Teacher_History.GetZGZTime = dataSet.Tables[0].Rows[0]["GetZGZTime"].ToString();
				userInfos_Teacher_History.ZGZNo = dataSet.Tables[0].Rows[0]["ZGZNo"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString().ToLower() == "true")
					{
						userInfos_Teacher_History.IsHeadteacher = true;
					}
					else
					{
						userInfos_Teacher_History.IsHeadteacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AsHeadteacherTime"].ToString() != "")
				{
					userInfos_Teacher_History.AsHeadteacherTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsHeadteacherTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString().ToLower() == "true")
					{
						userInfos_Teacher_History.IsSuperTeacher = true;
					}
					else
					{
						userInfos_Teacher_History.IsSuperTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AsSuperTeacherTime"].ToString() != "")
				{
					userInfos_Teacher_History.AsSuperTeacherTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsSuperTeacherTime"].ToString()));
				}
				userInfos_Teacher_History.CurrentTeachingPeriod = dataSet.Tables[0].Rows[0]["CurrentTeachingPeriod"].ToString();
				userInfos_Teacher_History.MainTeachingSubject = dataSet.Tables[0].Rows[0]["MainTeachingSubject"].ToString();
				userInfos_Teacher_History.OtherTeachingSubject = dataSet.Tables[0].Rows[0]["OtherTeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["JobTitleID"].ToString() != "")
				{
					userInfos_Teacher_History.JobTitleID = int.Parse(dataSet.Tables[0].Rows[0]["JobTitleID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["JobEmployTime"].ToString() != "")
				{
					userInfos_Teacher_History.JobEmployTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["JobEmployTime"].ToString());
				}
				userInfos_Teacher_History.ComputerRank = dataSet.Tables[0].Rows[0]["ComputerRank"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos_Teacher_History.IsDelete = true;
					}
					else
					{
						userInfos_Teacher_History.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos_Teacher_History.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos_Teacher_History.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PinJobTtileId"].ToString() != "")
				{
					userInfos_Teacher_History.PinJobTtileId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PinJobTtileId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["JobTitleTime"].ToString() != "")
				{
					userInfos_Teacher_History.JobTitleTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["JobTitleTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PinJobTitleTime"].ToString() != "")
				{
					userInfos_Teacher_History.PinJobTitleTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PinJobTitleTime"].ToString()));
				}
				result = userInfos_Teacher_History;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00041218 File Offset: 0x00040218
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select HistoryUserID,IsGetZGZ,GetZGZTime,ZGZNo,IsHeadteacher,AsHeadteacherTime,IsSuperTeacher,AsSuperTeacherTime,CurrentTeachingPeriod,MainTeachingSubject,OtherTeachingSubject,JobTitleID,JobEmployTime,ComputerRank,IsDelete,LastEditBy,LastEditDate,PinJobTtileId,JobTitleTime,PinJobTitleTime ");
			stringBuilder.Append(" FROM UserInfos_Teacher_History ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00041280 File Offset: 0x00040280
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" HistoryUserID,IsGetZGZ,GetZGZTime,ZGZNo,IsHeadteacher,AsHeadteacherTime,IsSuperTeacher,AsSuperTeacherTime,CurrentTeachingPeriod,MainTeachingSubject,OtherTeachingSubject,JobTitleID,JobEmployTime,ComputerRank,IsDelete,LastEditBy,LastEditDate,PinJobTtileId,JobTitleTime,PinJobTitleTime ");
			stringBuilder.Append(" FROM UserInfos_Teacher_History ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
