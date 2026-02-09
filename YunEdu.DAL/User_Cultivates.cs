using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000039 RID: 57
	public class User_Cultivates
	{
		// Token: 0x060002DB RID: 731 RVA: 0x000435B0 File Offset: 0x000425B0
		public bool Exists(Guid CultivateID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CultivateID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CultivateID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_Cultivates_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00043614 File Offset: 0x00042614
		public void Add(User_Cultivates model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CultivateID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CultivateClasses", SqlDbType.NVarChar, 10),
				new SqlParameter("@CultivateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassHour", SqlDbType.Int, 4),
				new SqlParameter("@CultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@Remark", SqlDbType.Text),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = model.LevelName;
			array[3].Value = model.CultivateClasses;
			array[4].Value = model.CultivateTime;
			array[5].Value = model.ClassHour;
			array[6].Value = model.CultivateCollege;
			array[7].Value = model.Remark;
			array[8].Value = model.IsDelete;
			array[9].Value = Guid.NewGuid();
			array[10].Value = model.LastEditDate;
			int num;
			DbHelperSQL.RunProcedure("User_Cultivates_ADD", array, out num, null);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000437B4 File Offset: 0x000427B4
		public bool Update(User_Cultivates model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CultivateID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LevelName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CultivateClasses", SqlDbType.NVarChar, 10),
				new SqlParameter("@CultivateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassHour", SqlDbType.Int, 4),
				new SqlParameter("@CultivateCollege", SqlDbType.NVarChar, 20),
				new SqlParameter("@Remark", SqlDbType.Text),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.CultivateID;
			array[1].Value = model.UserID;
			array[2].Value = model.LevelName;
			array[3].Value = model.CultivateClasses;
			array[4].Value = model.CultivateTime;
			array[5].Value = model.ClassHour;
			array[6].Value = model.CultivateCollege;
			array[7].Value = model.Remark;
			array[8].Value = model.IsDelete;
			array[9].Value = model.LastEditBy;
			array[10].Value = model.LastEditDate;
			DbHelperSQL.RunProcedure("User_Cultivates_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00043970 File Offset: 0x00042970
		public bool Delete(Guid CultivateID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CultivateID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CultivateID;
			DbHelperSQL.RunProcedure("User_Cultivates_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000439D0 File Offset: 0x000429D0
		public bool DeleteList(string CultivateIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_Cultivates ");
			stringBuilder.Append(" where CultivateID in (" + CultivateIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00043A2C File Offset: 0x00042A2C
		public User_Cultivates GetModel(Guid CultivateID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CultivateID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CultivateID;
			User_Cultivates user_Cultivates = new User_Cultivates();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_Cultivates_GetModel", array, "ds", null);
			User_Cultivates result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["CultivateID"].ToString() != "")
				{
					user_Cultivates.CultivateID = new Guid(dataSet.Tables[0].Rows[0]["CultivateID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					user_Cultivates.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				user_Cultivates.LevelName = dataSet.Tables[0].Rows[0]["LevelName"].ToString();
				user_Cultivates.CultivateClasses = dataSet.Tables[0].Rows[0]["CultivateClasses"].ToString();
				if (dataSet.Tables[0].Rows[0]["CultivateTime"].ToString() != "")
				{
					user_Cultivates.CultivateTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CultivateTime"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ClassHour"].ToString() != "")
				{
					user_Cultivates.ClassHour = int.Parse(dataSet.Tables[0].Rows[0]["ClassHour"].ToString());
				}
				user_Cultivates.CultivateCollege = dataSet.Tables[0].Rows[0]["CultivateCollege"].ToString();
				user_Cultivates.Remark = dataSet.Tables[0].Rows[0]["Remark"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						user_Cultivates.IsDelete = true;
					}
					else
					{
						user_Cultivates.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					user_Cultivates.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					user_Cultivates.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				result = user_Cultivates;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00043EB8 File Offset: 0x00042EB8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CultivateID,UserID,LevelName,CultivateClasses,CultivateTime,ClassHour,CultivateCollege,Remark,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_Cultivates ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00043F20 File Offset: 0x00042F20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CultivateID,UserID,LevelName,CultivateClasses,CultivateTime,ClassHour,CultivateCollege,Remark,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_Cultivates ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
