using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000027 RID: 39
	public class ecb_MoveRecord
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x0002D3E0 File Offset: 0x0002B5E0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("ecb_MoveRecord_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0002D444 File Offset: 0x0002B644
		public bool Add(ecb_MoveRecord model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.ClassId;
			array[2].Value = model.PlaceId;
			array[3].Value = model.ColumnId;
			int num;
			DbHelperSQL.RunProcedure("ecb_MoveRecord_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0002D504 File Offset: 0x0002B704
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("ecb_MoveRecord_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0002D564 File Offset: 0x0002B764
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_MoveRecord ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0002D5C0 File Offset: 0x0002B7C0
		public ecb_MoveRecord GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_MoveRecord ecb_MoveRecord = new ecb_MoveRecord();
			DataSet dataSet = DbHelperSQL.RunProcedure("ecb_MoveRecord_GetModel", array, "ds", null);
			ecb_MoveRecord result;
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

		// Token: 0x060002DD RID: 733 RVA: 0x0002D65C File Offset: 0x0002B85C
		public ecb_MoveRecord DataRowToModel(DataRow row)
		{
			ecb_MoveRecord ecb_MoveRecord = new ecb_MoveRecord();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_MoveRecord.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_MoveRecord.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_MoveRecord.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_MoveRecord.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					ecb_MoveRecord.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					ecb_MoveRecord.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_MoveRecord.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
			}
			return ecb_MoveRecord;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0002D8BC File Offset: 0x0002BABC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserId,ClassId,PlaceId,BeginTime,EndTime,ColumnId ");
			stringBuilder.Append(" FROM ecb_MoveRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0002D924 File Offset: 0x0002BB24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserId,ClassId,PlaceId,BeginTime,EndTime,ColumnId ");
			stringBuilder.Append(" FROM ecb_MoveRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0002D9D0 File Offset: 0x0002BBD0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_MoveRecord ");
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

		// Token: 0x060002E1 RID: 737 RVA: 0x0002DA44 File Offset: 0x0002BC44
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
			stringBuilder.Append(")AS Row, T.*  from ecb_MoveRecord T ");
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
