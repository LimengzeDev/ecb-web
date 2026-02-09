using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200005B RID: 91
	public class SMS_BuyModule : ISMS_BuyModule
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x000575F8 File Offset: 0x000557F8
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_BuyModule_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0005765C File Offset: 0x0005585C
		public bool Add(SMS_BuyModule model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EffectiveStartTime", SqlDbType.DateTime),
				new SqlParameter("@EffectiveEndTime", SqlDbType.DateTime),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.ModuleId;
			array[5].Value = model.EffectiveStartTime;
			array[6].Value = model.EffectiveEndTime;
			array[7].Value = model.Phone;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_BuyModule_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000577B0 File Offset: 0x000559B0
		public bool Update(SMS_BuyModule model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EffectiveStartTime", SqlDbType.DateTime),
				new SqlParameter("@EffectiveEndTime", SqlDbType.DateTime),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.ModuleId;
			array[5].Value = model.EffectiveStartTime;
			array[6].Value = model.EffectiveEndTime;
			array[7].Value = model.Phone;
			DbHelperSQL.RunProcedure("UP_SMS_BuyModule_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00057908 File Offset: 0x00055B08
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_BuyModule_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00057968 File Offset: 0x00055B68
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_BuyModule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000579C4 File Offset: 0x00055BC4
		public SMS_BuyModule GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_BuyModule sms_BuyModule = new SMS_BuyModule();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_BuyModule_GetModel", array, "ds", null);
			SMS_BuyModule result;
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

		// Token: 0x060004F8 RID: 1272 RVA: 0x00057A60 File Offset: 0x00055C60
		public SMS_BuyModule DataRowToModel(DataRow row)
		{
			SMS_BuyModule sms_BuyModule = new SMS_BuyModule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_BuyModule.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_BuyModule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					sms_BuyModule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sms_BuyModule.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ModuleId"] != null && row["ModuleId"].ToString() != "")
				{
					sms_BuyModule.ModuleId = new Guid(row["ModuleId"].ToString());
				}
				if (row["EffectiveStartTime"] != null && row["EffectiveStartTime"].ToString() != "")
				{
					sms_BuyModule.EffectiveStartTime = new DateTime?(DateTime.Parse(row["EffectiveStartTime"].ToString()));
				}
				if (row["EffectiveEndTime"] != null && row["EffectiveEndTime"].ToString() != "")
				{
					sms_BuyModule.EffectiveEndTime = new DateTime?(DateTime.Parse(row["EffectiveEndTime"].ToString()));
				}
				if (row["Phone"] != null)
				{
					sms_BuyModule.Phone = row["Phone"].ToString();
				}
			}
			return sms_BuyModule;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00057CCC File Offset: 0x00055ECC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,ModuleId,EffectiveStartTime,EffectiveEndTime,Phone ");
			stringBuilder.Append(" FROM SMS_BuyModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00057D34 File Offset: 0x00055F34
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,ModuleId,EffectiveStartTime,EffectiveEndTime,Phone ");
			stringBuilder.Append(" FROM SMS_BuyModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00057DE0 File Offset: 0x00055FE0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_BuyModule ");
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

		// Token: 0x060004FC RID: 1276 RVA: 0x00057E54 File Offset: 0x00056054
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
			stringBuilder.Append(")AS Row, T.*  from SMS_BuyModule T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00057F18 File Offset: 0x00056118
		public SMS_BuyModule GetModel(Guid moduleId, Guid userId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@moduleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = moduleId;
			array[1].Value = userId;
			string sqlstring = "select * from SMS_BuyModule where moduleId=@moduleId and userId=@userId";
			SMS_BuyModule sms_BuyModule = new SMS_BuyModule();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			SMS_BuyModule result;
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
