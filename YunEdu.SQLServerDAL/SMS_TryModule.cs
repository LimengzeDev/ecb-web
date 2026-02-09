using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200005F RID: 95
	public class SMS_TryModule : ISMS_TryModule
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x0005A6C0 File Offset: 0x000588C0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_TryModule_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0005A724 File Offset: 0x00058924
		public bool Add(SMS_TryModule model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryUsedTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryStartTime", SqlDbType.DateTime),
				new SqlParameter("@TryEndTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.ModuleId;
			array[5].Value = model.TryTimes;
			array[6].Value = model.TryUsedTimes;
			array[7].Value = model.TryStartTime;
			array[8].Value = model.TryEndTime;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_TryModule_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0005A8A0 File Offset: 0x00058AA0
		public bool Update(SMS_TryModule model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryUsedTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryStartTime", SqlDbType.DateTime),
				new SqlParameter("@TryEndTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.ModuleId;
			array[5].Value = model.TryTimes;
			array[6].Value = model.TryUsedTimes;
			array[7].Value = model.TryStartTime;
			array[8].Value = model.TryEndTime;
			DbHelperSQL.RunProcedure("UP_SMS_TryModule_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0005AA20 File Offset: 0x00058C20
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_TryModule_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0005AA80 File Offset: 0x00058C80
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_TryModule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0005AADC File Offset: 0x00058CDC
		public SMS_TryModule GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_TryModule sms_TryModule = new SMS_TryModule();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_TryModule_GetModel", array, "ds", null);
			SMS_TryModule result;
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

		// Token: 0x0600052E RID: 1326 RVA: 0x0005AB78 File Offset: 0x00058D78
		public SMS_TryModule DataRowToModel(DataRow row)
		{
			SMS_TryModule sms_TryModule = new SMS_TryModule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_TryModule.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_TryModule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					sms_TryModule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sms_TryModule.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ModuleId"] != null && row["ModuleId"].ToString() != "")
				{
					sms_TryModule.ModuleId = new Guid(row["ModuleId"].ToString());
				}
				if (row["TryTimes"] != null && row["TryTimes"].ToString() != "")
				{
					sms_TryModule.TryTimes = new int?(int.Parse(row["TryTimes"].ToString()));
				}
				if (row["TryUsedTimes"] != null && row["TryUsedTimes"].ToString() != "")
				{
					sms_TryModule.TryUsedTimes = new int?(int.Parse(row["TryUsedTimes"].ToString()));
				}
				if (row["TryStartTime"] != null && row["TryStartTime"].ToString() != "")
				{
					sms_TryModule.TryStartTime = new DateTime?(DateTime.Parse(row["TryStartTime"].ToString()));
				}
				if (row["TryEndTime"] != null && row["TryEndTime"].ToString() != "")
				{
					sms_TryModule.TryEndTime = new DateTime?(DateTime.Parse(row["TryEndTime"].ToString()));
				}
			}
			return sms_TryModule;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0005AE64 File Offset: 0x00059064
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,ModuleId,TryTimes,TryUsedTimes,TryStartTime,TryEndTime ");
			stringBuilder.Append(" FROM SMS_TryModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0005AECC File Offset: 0x000590CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,ModuleId,TryTimes,TryUsedTimes,TryStartTime,TryEndTime ");
			stringBuilder.Append(" FROM SMS_TryModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0005AF78 File Offset: 0x00059178
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_TryModule ");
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

		// Token: 0x06000532 RID: 1330 RVA: 0x0005AFEC File Offset: 0x000591EC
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
			stringBuilder.Append(")AS Row, T.*  from SMS_TryModule T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0005B0B0 File Offset: 0x000592B0
		public SMS_TryModule GetModel(Guid moduleId, Guid userId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@moduleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = moduleId;
			array[1].Value = userId;
			string sqlstring = "select * from SMS_TryModule where moduleId=@moduleId and userId=@userId";
			SMS_TryModule sms_TryModule = new SMS_TryModule();
			DataSet dataSet = DbHelperSQL.QueryNolog(sqlstring, array, null);
			SMS_TryModule result;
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
