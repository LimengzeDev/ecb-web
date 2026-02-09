using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000C RID: 12
	public class ZB_MaintainRecord
	{
		// Token: 0x0600009F RID: 159 RVA: 0x0000C6BC File Offset: 0x0000A8BC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintainRecord");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000C724 File Offset: 0x0000A924
		public bool Add(ZB_MaintainRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_MaintainRecord(");
			stringBuilder.Append("Id,MaintainId,DeviceState,Summary,ColumnPath,ColumnId,UserId,Time)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MaintainId,@DeviceState,@Summary,@ColumnPath,@ColumnId,@UserId,@Time)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@Summary", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Time", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.MaintainId;
			array[2].Value = model.DeviceState;
			array[3].Value = model.Summary;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ColumnId;
			array[6].Value = model.UserId;
			array[7].Value = model.Time;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000C8B8 File Offset: 0x0000AAB8
		public bool Update(ZB_MaintainRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_MaintainRecord set ");
			stringBuilder.Append("MaintainId=@MaintainId,");
			stringBuilder.Append("DeviceState=@DeviceState,");
			stringBuilder.Append("Summary=@Summary,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Time=@Time");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@Summary", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Time", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MaintainId;
			array[1].Value = model.DeviceState;
			array[2].Value = model.Summary;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.ColumnId;
			array[5].Value = model.UserId;
			array[6].Value = model.Time;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000CA88 File Offset: 0x0000AC88
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainRecord ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000CB08 File Offset: 0x0000AD08
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainRecord ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000CB64 File Offset: 0x0000AD64
		public ZB_MaintainRecord GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MaintainId,DeviceState,Summary,ColumnPath,ColumnId,UserId,Time from ZB_MaintainRecord ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_MaintainRecord zb_MaintainRecord = new ZB_MaintainRecord();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_MaintainRecord result;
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

		// Token: 0x060000A5 RID: 165 RVA: 0x0000CC1C File Offset: 0x0000AE1C
		public ZB_MaintainRecord DataRowToModel(DataRow row)
		{
			ZB_MaintainRecord zb_MaintainRecord = new ZB_MaintainRecord();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_MaintainRecord.Id = new Guid(row["Id"].ToString());
				}
				if (row["MaintainId"] != null && row["MaintainId"].ToString() != "")
				{
					zb_MaintainRecord.MaintainId = new Guid(row["MaintainId"].ToString());
				}
				if (row["DeviceState"] != null && row["DeviceState"].ToString() != "")
				{
					zb_MaintainRecord.DeviceState = new int?(int.Parse(row["DeviceState"].ToString()));
				}
				if (row["Summary"] != null)
				{
					zb_MaintainRecord.Summary = row["Summary"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					zb_MaintainRecord.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_MaintainRecord.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_MaintainRecord.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Time"] != null && row["Time"].ToString() != "")
				{
					zb_MaintainRecord.Time = new DateTime?(DateTime.Parse(row["Time"].ToString()));
				}
			}
			return zb_MaintainRecord;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000CE88 File Offset: 0x0000B088
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MaintainId,DeviceState,Summary,ColumnPath,ColumnId,UserId,Time ");
			stringBuilder.Append(" FROM ZB_MaintainRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MaintainId,DeviceState,Summary,ColumnPath,ColumnId,UserId,Time ");
			stringBuilder.Append(" FROM ZB_MaintainRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000CF9C File Offset: 0x0000B19C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_MaintainRecord ");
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

		// Token: 0x060000A9 RID: 169 RVA: 0x0000D010 File Offset: 0x0000B210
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
			stringBuilder.Append(")AS Row, T.*  from ZB_MaintainRecord T ");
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
