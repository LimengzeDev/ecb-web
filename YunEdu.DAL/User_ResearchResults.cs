using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200003C RID: 60
	public class User_ResearchResults
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x000450A4 File Offset: 0x000440A4
		public bool Exists(Guid ResearchID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ResearchID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ResearchID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_ResearchResults_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00045108 File Offset: 0x00044108
		public void Add(User_ResearchResults model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ResearchID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Time", SqlDbType.DateTime),
				new SqlParameter("@Subject", SqlDbType.NVarChar, 200),
				new SqlParameter("@NewspapersORpress", SqlDbType.NVarChar, 100),
				new SqlParameter("@Ranking", SqlDbType.Int, 4),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.ResearchID;
			array[1].Value = model.UserID;
			array[2].Value = model.Time;
			array[3].Value = model.Subject;
			array[4].Value = model.NewspapersORpress;
			array[5].Value = model.Ranking;
			array[6].Value = model.IsDelete;
			array[7].Value = model.LastEditBy;
			array[8].Value = model.LastEditDate;
			int num;
			DbHelperSQL.RunProcedure("User_ResearchResults_ADD", array, out num, null);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0004526C File Offset: 0x0004426C
		public bool Update(User_ResearchResults model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ResearchID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Time", SqlDbType.DateTime),
				new SqlParameter("@Subject", SqlDbType.NVarChar, 200),
				new SqlParameter("@NewspapersORpress", SqlDbType.NVarChar, 100),
				new SqlParameter("@Ranking", SqlDbType.Int, 4),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.ResearchID;
			array[1].Value = model.UserID;
			array[2].Value = model.Time;
			array[3].Value = model.Subject;
			array[4].Value = model.NewspapersORpress;
			array[5].Value = model.Ranking;
			array[6].Value = model.IsDelete;
			array[7].Value = model.LastEditBy;
			array[8].Value = model.LastEditDate;
			DbHelperSQL.RunProcedure("User_ResearchResults_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000453EC File Offset: 0x000443EC
		public bool Delete(Guid ResearchID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ResearchID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ResearchID;
			DbHelperSQL.RunProcedure("User_ResearchResults_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0004544C File Offset: 0x0004444C
		public bool DeleteList(string ResearchIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_ResearchResults ");
			stringBuilder.Append(" where ResearchID in (" + ResearchIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000454A8 File Offset: 0x000444A8
		public User_ResearchResults GetModel(Guid ResearchID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ResearchID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ResearchID;
			User_ResearchResults user_ResearchResults = new User_ResearchResults();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_ResearchResults_GetModel", array, "ds", null);
			User_ResearchResults result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ResearchID"].ToString() != "")
				{
					user_ResearchResults.ResearchID = new Guid(dataSet.Tables[0].Rows[0]["ResearchID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					user_ResearchResults.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["Time"].ToString() != "")
				{
					user_ResearchResults.Time = DateTime.Parse(dataSet.Tables[0].Rows[0]["Time"].ToString());
				}
				user_ResearchResults.Subject = dataSet.Tables[0].Rows[0]["Subject"].ToString();
				user_ResearchResults.NewspapersORpress = dataSet.Tables[0].Rows[0]["NewspapersORpress"].ToString();
				if (dataSet.Tables[0].Rows[0]["Ranking"].ToString() != "")
				{
					user_ResearchResults.Ranking = int.Parse(dataSet.Tables[0].Rows[0]["Ranking"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						user_ResearchResults.IsDelete = true;
					}
					else
					{
						user_ResearchResults.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					user_ResearchResults.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					user_ResearchResults.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				result = user_ResearchResults;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000458DC File Offset: 0x000448DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ResearchID,UserID,Time,Subject,NewspapersORpress,Ranking,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_ResearchResults ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00045944 File Offset: 0x00044944
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ResearchID,UserID,Time,Subject,NewspapersORpress,Ranking,IsDelete,LastEditBy,LastEditDate ");
			stringBuilder.Append(" FROM User_ResearchResults ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
