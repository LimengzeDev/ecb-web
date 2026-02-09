using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000005 RID: 5
	public class ecb_abnormal_config
	{
		// Token: 0x06000026 RID: 38 RVA: 0x000050B0 File Offset: 0x000032B0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_abnormal_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00005114 File Offset: 0x00003314
		public bool Add(ecb_abnormal_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_abnormal_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Leave,@TimeTable,@Device,@Attendance,@LastEditTime,@LastEditor)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.NVarChar, 255),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Leave", SqlDbType.Decimal, 5),
				new SqlParameter("@TimeTable", SqlDbType.Decimal, 5),
				new SqlParameter("@Device", SqlDbType.Decimal, 5),
				new SqlParameter("@Attendance", SqlDbType.Decimal, 5),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Leave;
			array[4].Value = model.TimeTable;
			array[5].Value = model.Device;
			array[6].Value = model.Attendance;
			array[7].Value = model.LastEditTime;
			array[8].Value = model.LastEditor;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000052C4 File Offset: 0x000034C4
		public bool Update(ecb_abnormal_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_abnormal_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Leave=@Leave,");
			stringBuilder.Append("TimeTable=@TimeTable,");
			stringBuilder.Append("Device=@Device,");
			stringBuilder.Append("Attendance=@Attendance,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("LastEditor=@LastEditor");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.NVarChar, 255),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Leave", SqlDbType.Decimal, 5),
				new SqlParameter("@TimeTable", SqlDbType.Decimal, 5),
				new SqlParameter("@Device", SqlDbType.Decimal, 5),
				new SqlParameter("@Attendance", SqlDbType.Decimal, 5),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Leave;
			array[3].Value = model.TimeTable;
			array[4].Value = model.Device;
			array[5].Value = model.Attendance;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.LastEditor;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000054BC File Offset: 0x000036BC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_abnormal_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005534 File Offset: 0x00003734
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_abnormal_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000558C File Offset: 0x0000378C
		public ecb_abnormal_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor from ecb_abnormal_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_abnormal_config ecb_abnormal_config = new ecb_abnormal_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_abnormal_config result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000563C File Offset: 0x0000383C
		public ecb_abnormal_config DataRowToModel(DataRow row)
		{
			ecb_abnormal_config ecb_abnormal_config = new ecb_abnormal_config();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_abnormal_config.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null;
				if (flag3)
				{
					ecb_abnormal_config.ColumnId = row["ColumnId"].ToString();
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_abnormal_config.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["Leave"] != null && row["Leave"].ToString() != "";
				if (flag5)
				{
					ecb_abnormal_config.Leave = new decimal?(decimal.Parse(row["Leave"].ToString()));
				}
				bool flag6 = row["TimeTable"] != null && row["TimeTable"].ToString() != "";
				if (flag6)
				{
					ecb_abnormal_config.TimeTable = new decimal?(decimal.Parse(row["TimeTable"].ToString()));
				}
				bool flag7 = row["Device"] != null && row["Device"].ToString() != "";
				if (flag7)
				{
					ecb_abnormal_config.Device = new decimal?(decimal.Parse(row["Device"].ToString()));
				}
				bool flag8 = row["Attendance"] != null && row["Attendance"].ToString() != "";
				if (flag8)
				{
					ecb_abnormal_config.Attendance = new decimal?(decimal.Parse(row["Attendance"].ToString()));
				}
				bool flag9 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag9)
				{
					ecb_abnormal_config.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				bool flag10 = row["LastEditor"] != null && row["LastEditor"].ToString() != "";
				if (flag10)
				{
					ecb_abnormal_config.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_abnormal_config;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000058F8 File Offset: 0x00003AF8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_abnormal_config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000595C File Offset: 0x00003B5C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_abnormal_config ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005A00 File Offset: 0x00003C00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_abnormal_config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005A70 File Offset: 0x00003C70
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_abnormal_config T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00005B3C File Offset: 0x00003D3C
		public ecb_abnormal_config GetModel(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor from ecb_abnormal_config ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			ecb_abnormal_config ecb_abnormal_config = new ecb_abnormal_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_abnormal_config result;
			if (flag)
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
