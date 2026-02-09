using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200003B RID: 59
	public class User_ProivnceCheck
	{
		// Token: 0x060002ED RID: 749 RVA: 0x000448E8 File Offset: 0x000438E8
		public bool Exists(int CheckID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_ProivnceCheck_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00044948 File Offset: 0x00043948
		public int Add(User_ProivnceCheck model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CheckType", SqlDbType.Int, 4),
				new SqlParameter("@CheckLevel", SqlDbType.Int, 4),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.UserName;
			array[2].Value = model.CreateTime;
			array[3].Value = model.CheckType;
			array[4].Value = model.CheckLevel;
			array[5].Value = model.IsOver;
			int num;
			DbHelperSQL.RunProcedure("User_ProivnceCheck_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00044A44 File Offset: 0x00043A44
		public bool Update(User_ProivnceCheck model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CheckType", SqlDbType.Int, 4),
				new SqlParameter("@CheckLevel", SqlDbType.Int, 4),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1)
			};
			array[0].Value = model.CheckID;
			array[1].Value = model.UserName;
			array[2].Value = model.CreateTime;
			array[3].Value = model.CheckType;
			array[4].Value = model.CheckLevel;
			array[5].Value = model.IsOver;
			DbHelperSQL.RunProcedure("User_ProivnceCheck_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00044B54 File Offset: 0x00043B54
		public bool Delete(int CheckID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			DbHelperSQL.RunProcedure("User_ProivnceCheck_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00044BB4 File Offset: 0x00043BB4
		public bool DeleteList(string CheckIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_ProivnceCheck ");
			stringBuilder.Append(" where CheckID in (" + CheckIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00044C10 File Offset: 0x00043C10
		public bool DeleteAll()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_ProivnceCheck ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00044C54 File Offset: 0x00043C54
		public User_ProivnceCheck GetModel(int CheckID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckID", SqlDbType.Int, 4)
			};
			array[0].Value = CheckID;
			User_ProivnceCheck user_ProivnceCheck = new User_ProivnceCheck();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_ProivnceCheck_GetModel", array, "ds", null);
			User_ProivnceCheck result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["CheckID"].ToString() != "")
				{
					user_ProivnceCheck.CheckID = int.Parse(dataSet.Tables[0].Rows[0]["CheckID"].ToString());
				}
				user_ProivnceCheck.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				if (dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					user_ProivnceCheck.CreateTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CheckType"].ToString() != "")
				{
					user_ProivnceCheck.CheckType = int.Parse(dataSet.Tables[0].Rows[0]["CheckType"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CheckLevel"].ToString() != "")
				{
					user_ProivnceCheck.CheckLevel = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CheckLevel"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsOver"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOver"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOver"].ToString().ToLower() == "true")
					{
						user_ProivnceCheck.IsOver = true;
					}
					else
					{
						user_ProivnceCheck.IsOver = false;
					}
				}
				result = user_ProivnceCheck;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00044F84 File Offset: 0x00043F84
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CheckID,UserName,CreateTime,CheckType,CheckLevel,IsOver ");
			stringBuilder.Append(" FROM User_ProivnceCheck ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00044FEC File Offset: 0x00043FEC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CheckID,UserName,CreateTime,CheckType,CheckLevel,IsOver ");
			stringBuilder.Append(" FROM User_ProivnceCheck ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
