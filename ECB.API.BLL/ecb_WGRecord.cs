using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000042 RID: 66
	public class ecb_WGRecord
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00041AEC File Offset: 0x0003FCEC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_WGRecord");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00041B54 File Offset: 0x0003FD54
		public bool Add(ecb_WGRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_WGRecord(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,WGSno,CardNo,UserId,Vno,Rssi,SignTime,PlaceId,Status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@WGSno,@CardNo,@UserId,@Vno,@Rssi,@SignTime,@PlaceId,@Status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@WGSno", SqlDbType.NVarChar, 50),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Vno", SqlDbType.NVarChar, 10),
				new SqlParameter("@Rssi", SqlDbType.NVarChar, 10),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Status", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.WGSno;
			array[4].Value = model.CardNo;
			array[5].Value = model.UserId;
			array[6].Value = model.Vno;
			array[7].Value = model.Rssi;
			array[8].Value = model.SignTime;
			array[9].Value = model.PlaceId;
			array[10].Value = model.Status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00041D4C File Offset: 0x0003FF4C
		public bool Update(ecb_WGRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_WGRecord set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("WGSno=@WGSno,");
			stringBuilder.Append("CardNo=@CardNo,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Vno=@Vno,");
			stringBuilder.Append("Rssi=@Rssi,");
			stringBuilder.Append("SignTime=@SignTime,");
			stringBuilder.Append("PlaceId=@PlaceId,");
			stringBuilder.Append("Status=@Status");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@WGSno", SqlDbType.NVarChar, 50),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Vno", SqlDbType.NVarChar, 10),
				new SqlParameter("@Rssi", SqlDbType.NVarChar, 10),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Status", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.WGSno;
			array[3].Value = model.CardNo;
			array[4].Value = model.UserId;
			array[5].Value = model.Vno;
			array[6].Value = model.Rssi;
			array[7].Value = model.SignTime;
			array[8].Value = model.PlaceId;
			array[9].Value = model.Status;
			array[10].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00041FA8 File Offset: 0x000401A8
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_WGRecord ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00042028 File Offset: 0x00040228
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_WGRecord ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00042084 File Offset: 0x00040284
		public ecb_WGRecord GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,WGSno,CardNo,UserId,Vno,Rssi,SignTime,PlaceId,Status from ecb_WGRecord ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_WGRecord ecb_WGRecord = new ecb_WGRecord();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_WGRecord result;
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

		// Token: 0x06000463 RID: 1123 RVA: 0x0004213C File Offset: 0x0004033C
		public ecb_WGRecord DataRowToModel(DataRow row)
		{
			ecb_WGRecord ecb_WGRecord = new ecb_WGRecord();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_WGRecord.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_WGRecord.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_WGRecord.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["WGSno"] != null)
				{
					ecb_WGRecord.WGSno = row["WGSno"].ToString();
				}
				if (row["CardNo"] != null)
				{
					ecb_WGRecord.CardNo = row["CardNo"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_WGRecord.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Vno"] != null)
				{
					ecb_WGRecord.Vno = row["Vno"].ToString();
				}
				if (row["Rssi"] != null)
				{
					ecb_WGRecord.Rssi = row["Rssi"].ToString();
				}
				if (row["SignTime"] != null && row["SignTime"].ToString() != "")
				{
					ecb_WGRecord.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_WGRecord.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["Status"] != null)
				{
					ecb_WGRecord.Status = row["Status"].ToString();
				}
			}
			return ecb_WGRecord;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00042400 File Offset: 0x00040600
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,WGSno,CardNo,UserId,Vno,Rssi,SignTime,PlaceId,Status ");
			stringBuilder.Append(" FROM ecb_WGRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00042468 File Offset: 0x00040668
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,WGSno,CardNo,UserId,Vno,Rssi,SignTime,PlaceId,Status ");
			stringBuilder.Append(" FROM ecb_WGRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00042514 File Offset: 0x00040714
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_WGRecord ");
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

		// Token: 0x06000467 RID: 1127 RVA: 0x00042588 File Offset: 0x00040788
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_WGRecord T ");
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
