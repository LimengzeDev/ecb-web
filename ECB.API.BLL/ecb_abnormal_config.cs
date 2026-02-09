using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200000E RID: 14
	public class ecb_abnormal_config
	{
		// Token: 0x06000112 RID: 274 RVA: 0x000148EC File Offset: 0x00012AEC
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

		// Token: 0x06000113 RID: 275 RVA: 0x00014954 File Offset: 0x00012B54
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

		// Token: 0x06000114 RID: 276 RVA: 0x00014B10 File Offset: 0x00012D10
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

		// Token: 0x06000115 RID: 277 RVA: 0x00014D18 File Offset: 0x00012F18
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

		// Token: 0x06000116 RID: 278 RVA: 0x00014D98 File Offset: 0x00012F98
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_abnormal_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00014DF4 File Offset: 0x00012FF4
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
			ecb_abnormal_config result;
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

		// Token: 0x06000118 RID: 280 RVA: 0x00014EAC File Offset: 0x000130AC
		public ecb_abnormal_config DataRowToModel(DataRow row)
		{
			ecb_abnormal_config ecb_abnormal_config = new ecb_abnormal_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_abnormal_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null)
				{
					ecb_abnormal_config.ColumnId = row["ColumnId"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					ecb_abnormal_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Leave"] != null && row["Leave"].ToString() != "")
				{
					ecb_abnormal_config.Leave = new decimal?(decimal.Parse(row["Leave"].ToString()));
				}
				if (row["TimeTable"] != null && row["TimeTable"].ToString() != "")
				{
					ecb_abnormal_config.TimeTable = new decimal?(decimal.Parse(row["TimeTable"].ToString()));
				}
				if (row["Device"] != null && row["Device"].ToString() != "")
				{
					ecb_abnormal_config.Device = new decimal?(decimal.Parse(row["Device"].ToString()));
				}
				if (row["Attendance"] != null && row["Attendance"].ToString() != "")
				{
					ecb_abnormal_config.Attendance = new decimal?(decimal.Parse(row["Attendance"].ToString()));
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					ecb_abnormal_config.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					ecb_abnormal_config.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_abnormal_config;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00015174 File Offset: 0x00013374
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_abnormal_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000151DC File Offset: 0x000133DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Leave,TimeTable,Device,Attendance,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_abnormal_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00015288 File Offset: 0x00013488
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_abnormal_config ");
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

		// Token: 0x0600011C RID: 284 RVA: 0x000152FC File Offset: 0x000134FC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_abnormal_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
