using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200003A RID: 58
	public class User_Honors
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x00043FD8 File Offset: 0x00042FD8
		public bool Exists(Guid HonorID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HonorID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_Honors_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0004403C File Offset: 0x0004303C
		public void Add(User_Honors model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelName", SqlDbType.NVarChar, 10),
				new SqlParameter("@HonorName", SqlDbType.NVarChar, 100),
				new SqlParameter("@HonorTime", SqlDbType.DateTime),
				new SqlParameter("@ConferDepartment", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.HonorID;
			array[1].Value = model.UserID;
			array[2].Value = model.LevelName;
			array[3].Value = model.HonorName;
			array[4].Value = model.HonorTime;
			array[5].Value = model.ConferDepartment;
			array[6].Value = model.IsDelete;
			array[7].Value = model.LastEditBy;
			array[8].Value = model.LastEditDate;
			int num;
			DbHelperSQL.RunProcedure("User_Honors_ADD", array, out num, null);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0004419C File Offset: 0x0004319C
		public bool Update(User_Honors model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelName", SqlDbType.NVarChar, 10),
				new SqlParameter("@HonorName", SqlDbType.NVarChar, 100),
				new SqlParameter("@HonorTime", SqlDbType.DateTime),
				new SqlParameter("@ConferDepartment", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.HonorID;
			array[1].Value = model.UserID;
			array[2].Value = model.LevelName;
			array[3].Value = model.HonorName;
			array[4].Value = model.HonorTime;
			array[5].Value = model.ConferDepartment;
			array[6].Value = model.IsDelete;
			array[7].Value = model.LastEditBy;
			array[8].Value = model.LastEditDate;
			DbHelperSQL.RunProcedure("User_Honors_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00044318 File Offset: 0x00043318
		public bool Delete(Guid HonorID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HonorID;
			DbHelperSQL.RunProcedure("User_Honors_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00044378 File Offset: 0x00043378
		public bool DeleteList(string HonorIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_Honors ");
			stringBuilder.Append(" where HonorID in (" + HonorIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000443D4 File Offset: 0x000433D4
		public User_Honors GetModel(Guid HonorID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HonorID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HonorID;
			User_Honors user_Honors = new User_Honors();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_Honors_GetModel", array, "ds", null);
			User_Honors result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["HonorID"].ToString() != "")
				{
					user_Honors.HonorID = new Guid(dataSet.Tables[0].Rows[0]["HonorID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					user_Honors.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				user_Honors.LevelName = dataSet.Tables[0].Rows[0]["LevelName"].ToString();
				user_Honors.HonorName = dataSet.Tables[0].Rows[0]["HonorName"].ToString();
				if (dataSet.Tables[0].Rows[0]["HonorTime"].ToString() != "")
				{
					user_Honors.HonorTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["HonorTime"].ToString());
				}
				user_Honors.ConferDepartment = dataSet.Tables[0].Rows[0]["ConferDepartment"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						user_Honors.IsDelete = true;
					}
					else
					{
						user_Honors.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					user_Honors.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					user_Honors.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				result = user_Honors;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x000447C8 File Offset: 0x000437C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select HonorID,UserID,LevelName,HonorName,HonorTime,ConferDepartment,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_Honors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00044830 File Offset: 0x00043830
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" HonorID,UserID,LevelName,HonorName,HonorTime,ConferDepartment,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_Honors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
