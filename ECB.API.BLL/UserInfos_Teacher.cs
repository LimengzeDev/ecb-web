using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000078 RID: 120
	public class UserInfos_Teacher
	{
		// Token: 0x060007EA RID: 2026 RVA: 0x00085E30 File Offset: 0x00084030
		public bool Exists(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_Teacher_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00085E94 File Offset: 0x00084094
		public void Add(UserInfos_Teacher model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@PinJobTtileId", SqlDbType.Int, 16),
				new SqlParameter("@PinJobTitleTime", SqlDbType.DateTime),
				new SqlParameter("@JobTitleTime", SqlDbType.DateTime)
			};
			array[0].Value = model.UserID;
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
			array[18].Value = model.PinJobTitleTime;
			array[19].Value = model.JobTitleTime;
			int num;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_ADD", array, out num, null);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00086180 File Offset: 0x00084380
		public bool Update(UserInfos_Teacher model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@PinJobTtileId", SqlDbType.Int, 16),
				new SqlParameter("@PinJobTitleTime", SqlDbType.DateTime),
				new SqlParameter("@JobTitleTime", SqlDbType.DateTime)
			};
			array[0].Value = model.UserID;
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
			array[18].Value = model.PinJobTitleTime;
			array[19].Value = model.JobTitleTime;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00086484 File Offset: 0x00084684
		public bool Delete(Guid UserID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			DbHelperSQL.RunProcedure("UserInfos_Teacher_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000864E4 File Offset: 0x000846E4
		public bool DeleteList(string UserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos_Teacher ");
			stringBuilder.Append(" where UserID in (" + UserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00086540 File Offset: 0x00084740
		public UserInfos_Teacher GetModel(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			UserInfos_Teacher userInfos_Teacher = new UserInfos_Teacher();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_Teacher_GetModel", array, "ds", null);
			UserInfos_Teacher result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					userInfos_Teacher.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsGetZGZ"].ToString().ToLower() == "true")
					{
						userInfos_Teacher.IsGetZGZ = true;
					}
					else
					{
						userInfos_Teacher.IsGetZGZ = false;
					}
				}
				userInfos_Teacher.GetZGZTime = dataSet.Tables[0].Rows[0]["GetZGZTime"].ToString();
				userInfos_Teacher.ZGZNo = dataSet.Tables[0].Rows[0]["ZGZNo"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsHeadteacher"].ToString().ToLower() == "true")
					{
						userInfos_Teacher.IsHeadteacher = true;
					}
					else
					{
						userInfos_Teacher.IsHeadteacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AsHeadteacherTime"].ToString() != "")
				{
					userInfos_Teacher.AsHeadteacherTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsHeadteacherTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSuperTeacher"].ToString().ToLower() == "true")
					{
						userInfos_Teacher.IsSuperTeacher = true;
					}
					else
					{
						userInfos_Teacher.IsSuperTeacher = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AsSuperTeacherTime"].ToString() != "")
				{
					userInfos_Teacher.AsSuperTeacherTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["AsSuperTeacherTime"].ToString()));
				}
				userInfos_Teacher.CurrentTeachingPeriod = dataSet.Tables[0].Rows[0]["CurrentTeachingPeriod"].ToString();
				userInfos_Teacher.MainTeachingSubject = dataSet.Tables[0].Rows[0]["MainTeachingSubject"].ToString();
				userInfos_Teacher.OtherTeachingSubject = dataSet.Tables[0].Rows[0]["OtherTeachingSubject"].ToString();
				if (dataSet.Tables[0].Rows[0]["JobTitleID"].ToString() != "")
				{
					userInfos_Teacher.JobTitleID = int.Parse(dataSet.Tables[0].Rows[0]["JobTitleID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["JobEmployTime"].ToString() != "")
				{
					userInfos_Teacher.JobEmployTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["JobEmployTime"].ToString()));
				}
				userInfos_Teacher.ComputerRank = dataSet.Tables[0].Rows[0]["ComputerRank"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						userInfos_Teacher.IsDelete = true;
					}
					else
					{
						userInfos_Teacher.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					userInfos_Teacher.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					userInfos_Teacher.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PinJobTtileId"].ToString() != "")
				{
					userInfos_Teacher.PinJobTtileId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PinJobTtileId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PinJobTitleTime"].ToString() != "")
				{
					userInfos_Teacher.PinJobTitleTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PinJobTitleTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["JobTitleTime"].ToString() != "")
				{
					userInfos_Teacher.JobTitleTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["JobTitleTime"].ToString()));
				}
				result = userInfos_Teacher;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00086E50 File Offset: 0x00085050
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM UserInfos_Teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00086EB8 File Offset: 0x000850B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserID,IsGetZGZ,GetZGZTime,ZGZNo,IsHeadteacher,AsHeadteacherTime,IsSuperTeacher,AsSuperTeacherTime,CurrentTeachingPeriod,MainTeachingSubject,OtherTeachingSubject,JobTitleID,JobEmployTime,ComputerRank,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM UserInfos_Teacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
