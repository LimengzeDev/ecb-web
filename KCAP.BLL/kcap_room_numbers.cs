using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using KCAP.Model;
using YunEdu.DBUtility;

namespace KCAP.BLL
{
	// Token: 0x02000006 RID: 6
	public class kcap_room_numbers
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00005050 File Offset: 0x00003250
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_room_numbers");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000050B8 File Offset: 0x000032B8
		public bool Add(kcap_room_numbers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into kcap_room_numbers(");
			stringBuilder.Append("Id,ColumnId,Columnpath,RoomId,Number,ExamId,Sort)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@Columnpath,@RoomId,@Number,@ExamId,@Sort)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Number", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sort", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.Columnpath;
			array[3].Value = model.RoomId;
			array[4].Value = model.Number;
			array[5].Value = model.ExamId;
			array[6].Value = model.Sort;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005228 File Offset: 0x00003428
		public bool Update(kcap_room_numbers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update kcap_room_numbers set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Columnpath=@Columnpath,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("Number=@Number,");
			stringBuilder.Append("ExamId=@ExamId,");
			stringBuilder.Append("Sort=@Sort");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Number", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.Columnpath;
			array[2].Value = model.RoomId;
			array[3].Value = model.Number;
			array[4].Value = model.ExamId;
			array[5].Value = model.Sort;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000053CC File Offset: 0x000035CC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_room_numbers ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000544C File Offset: 0x0000364C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_room_numbers ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000054A8 File Offset: 0x000036A8
		public kcap_room_numbers GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from kcap_room_numbers ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			kcap_room_numbers kcap_room_numbers = new kcap_room_numbers();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_room_numbers result;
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

		// Token: 0x06000047 RID: 71 RVA: 0x00005560 File Offset: 0x00003760
		public kcap_room_numbers DataRowToModel(DataRow row)
		{
			kcap_room_numbers kcap_room_numbers = new kcap_room_numbers();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					kcap_room_numbers.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kcap_room_numbers.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					kcap_room_numbers.Columnpath = row["Columnpath"].ToString();
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					kcap_room_numbers.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["Number"] != null)
				{
					kcap_room_numbers.Number = row["Number"].ToString();
				}
				if (row["ExamId"] != null && row["ExamId"].ToString() != "")
				{
					kcap_room_numbers.ExamId = new Guid(row["ExamId"].ToString());
				}
				if (row["Sort"] != null && row["Sort"].ToString() != "")
				{
					kcap_room_numbers.Sort = new int?(int.Parse(row["Sort"].ToString()));
				}
			}
			return kcap_room_numbers;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005778 File Offset: 0x00003978
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM kcap_room_numbers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000057E0 File Offset: 0x000039E0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM kcap_room_numbers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000588C File Offset: 0x00003A8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM kcap_room_numbers ");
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

		// Token: 0x0600004B RID: 75 RVA: 0x00005900 File Offset: 0x00003B00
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
			stringBuilder.Append(")AS Row, T.*  from kcap_room_numbers T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000059C4 File Offset: 0x00003BC4
		public kcap_room_numbers GetModelByExamId(Guid ExamId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from kcap_room_numbers ");
			stringBuilder.Append(" where ExamId=@ExamId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExamId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExamId;
			kcap_room_numbers kcap_room_numbers = new kcap_room_numbers();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_room_numbers result;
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

		// Token: 0x0600004D RID: 77 RVA: 0x00005A7C File Offset: 0x00003C7C
		public bool ExistsByRoomId(Guid RoomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_room_numbers");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoomId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005AE4 File Offset: 0x00003CE4
		public bool DeleteByRoomId(Guid RoomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_room_numbers ");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoomId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005B64 File Offset: 0x00003D64
		public kcap_room_numbers GetModel(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from kcap_room_numbers ");
			stringBuilder.Append(" where " + strWhere);
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			kcap_room_numbers result;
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
