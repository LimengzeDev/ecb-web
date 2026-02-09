using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000082 RID: 130
	public class wpsl_check_records
	{
		// Token: 0x06000876 RID: 2166 RVA: 0x0008F420 File Offset: 0x0008D620
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_check_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0008F488 File Offset: 0x0008D688
		public bool Add(wpsl_check_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_check_records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,MapNo,FlowId,FlowCode,CheckResult,Reason,Checker,CheckTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@MapNo,@FlowId,@FlowCode,@CheckResult,@Reason,@Checker,@CheckTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MapNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CheckResult", SqlDbType.Int, 4),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
				new SqlParameter("@Checker", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.MapNo;
			array[4].Value = model.FlowId;
			array[5].Value = model.FlowCode;
			array[6].Value = model.CheckResult;
			array[7].Value = model.Reason;
			array[8].Value = model.Checker;
			array[9].Value = model.CheckTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0008F674 File Offset: 0x0008D874
		public bool Update(wpsl_check_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_check_records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("MapNo=@MapNo,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("CheckResult=@CheckResult,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("Checker=@Checker,");
			stringBuilder.Append("CheckTime=@CheckTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MapNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CheckResult", SqlDbType.Int, 4),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 2000),
				new SqlParameter("@Checker", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.MapNo;
			array[3].Value = model.FlowId;
			array[4].Value = model.FlowCode;
			array[5].Value = model.CheckResult;
			array[6].Value = model.Reason;
			array[7].Value = model.Checker;
			array[8].Value = model.CheckTime;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0008F8A8 File Offset: 0x0008DAA8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_check_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0008F928 File Offset: 0x0008DB28
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_check_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0008F984 File Offset: 0x0008DB84
		public wpsl_check_records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,MapNo,FlowId,FlowCode,CheckResult,Reason,Checker,CheckTime from wpsl_check_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			wpsl_check_records wpsl_check_records = new wpsl_check_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_check_records result;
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

		// Token: 0x0600087C RID: 2172 RVA: 0x0008FA3C File Offset: 0x0008DC3C
		public wpsl_check_records DataRowToModel(DataRow row)
		{
			wpsl_check_records wpsl_check_records = new wpsl_check_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_check_records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_check_records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_check_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["MapNo"] != null)
				{
					wpsl_check_records.MapNo = row["MapNo"].ToString();
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_check_records.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_check_records.FlowCode = row["FlowCode"].ToString();
				}
				if (row["CheckResult"] != null && row["CheckResult"].ToString() != "")
				{
					wpsl_check_records.CheckResult = new int?(int.Parse(row["CheckResult"].ToString()));
				}
				if (row["Reason"] != null)
				{
					wpsl_check_records.Reason = row["Reason"].ToString();
				}
				if (row["Checker"] != null && row["Checker"].ToString() != "")
				{
					wpsl_check_records.Checker = new Guid(row["Checker"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					wpsl_check_records.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
			}
			return wpsl_check_records;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0008FCF8 File Offset: 0x0008DEF8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,MapNo,FlowId,FlowCode,CheckResult,Reason,Checker,CheckTime ");
			stringBuilder.Append(" FROM wpsl_check_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0008FD60 File Offset: 0x0008DF60
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,MapNo,FlowId,FlowCode,CheckResult,Reason,Checker,CheckTime ");
			stringBuilder.Append(" FROM wpsl_check_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0008FE0C File Offset: 0x0008E00C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_check_records ");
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

		// Token: 0x06000880 RID: 2176 RVA: 0x0008FE80 File Offset: 0x0008E080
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_check_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0008FF44 File Offset: 0x0008E144
		public wpsl_check_records GetModelBmfc(string MapNo, Guid FlowId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,MapNo,FlowId,FlowCode,CheckResult,Reason,Checker,CheckTime from wpsl_check_records ");
			stringBuilder.Append(" where MapNo=@MapNo and FlowId=@FlowId and FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MapNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = MapNo;
			array[1].Value = FlowId;
			array[2].Value = FlowCode;
			wpsl_check_records wpsl_check_records = new wpsl_check_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_check_records result;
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

		// Token: 0x06000882 RID: 2178 RVA: 0x00090034 File Offset: 0x0008E234
		public bool ExitsRecord(int columnId, string mapNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_check_records ");
			stringBuilder.Append(" where ColumnId=@ColumnId and MapNo=@MapNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@MapNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = mapNo;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			return single != null && Convert.ToInt32(single) > 0;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000900D4 File Offset: 0x0008E2D4
		public bool HasChecked(int columnId, string mapNo, Guid flowId, string flowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_check_records ");
			stringBuilder.Append(" where ColumnId=@ColumnId and MapNo=@MapNo and FlowId=@FlowId and FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@MapNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = columnId;
			array[1].Value = mapNo;
			array[2].Value = flowId;
			array[3].Value = flowCode;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			return single != null && Convert.ToInt32(single) > 0;
		}
	}
}
