using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000060 RID: 96
	public class SMS_User_Config : ISMS_User_Config
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x0005B178 File Offset: 0x00059378
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_User_Config_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0005B1DC File Offset: 0x000593DC
		public bool Add(SMS_User_Config model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxCount", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.Name;
			array[5].Value = model.MaxCount;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.UserName;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_User_Config_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0005B354 File Offset: 0x00059554
		public bool Update(SMS_User_Config model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxCount", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.Name;
			array[5].Value = model.MaxCount;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.UserName;
			DbHelperSQL.RunProcedure("UP_SMS_User_Config_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0005B4D0 File Offset: 0x000596D0
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_User_Config_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0005B530 File Offset: 0x00059730
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_User_Config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0005B58C File Offset: 0x0005978C
		public SMS_User_Config GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_User_Config sms_User_Config = new SMS_User_Config();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_User_Config_GetModel", array, "ds", null);
			SMS_User_Config result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0005B628 File Offset: 0x00059828
		public SMS_User_Config DataRowToModel(DataRow row)
		{
			SMS_User_Config sms_User_Config = new SMS_User_Config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_User_Config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_User_Config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sms_User_Config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sms_User_Config.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Name"] != null)
				{
					sms_User_Config.Name = row["Name"].ToString();
				}
				if (row["MaxCount"] != null && row["MaxCount"].ToString() != "")
				{
					sms_User_Config.MaxCount = new int?(int.Parse(row["MaxCount"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					sms_User_Config.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					sms_User_Config.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["UserName"] != null)
				{
					sms_User_Config.UserName = row["UserName"].ToString();
				}
			}
			return sms_User_Config;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0005B8BC File Offset: 0x00059ABC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,Name,MaxCount,CreatorUserId,CreateTime,UserName ");
			stringBuilder.Append(" FROM SMS_User_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0005B924 File Offset: 0x00059B24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,Name,MaxCount,CreatorUserId,CreateTime,UserName ");
			stringBuilder.Append(" FROM SMS_User_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0005B9D0 File Offset: 0x00059BD0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_User_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0005BA44 File Offset: 0x00059C44
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from SMS_User_Config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0005BB08 File Offset: 0x00059D08
		public SMS_User_Config GetModel(int columnId, Guid userId)
		{
			string sqlstring = "select * from SMS_User_Config where ColumnId=@ColumnId and UserId=@UserId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			SMS_User_Config sms_User_Config = new SMS_User_Config();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			SMS_User_Config result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
