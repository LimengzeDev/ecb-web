using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000040 RID: 64
	public class face_delete_log
	{
		// Token: 0x06000365 RID: 869 RVA: 0x000308A8 File Offset: 0x0002EAA8
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from face_delete_log");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0003090C File Offset: 0x0002EB0C
		public bool Add(int ColumnId, Guid UserId, string Name, int DelType)
		{
			face_delete_log face_delete_log = new face_delete_log();
			face_delete_log.UserId = UserId;
			face_delete_log.ColumnId = ColumnId;
			face_delete_log.CreateTime = new DateTime?(DateTime.Now);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into face_delete_log(");
			stringBuilder.Append("ID,UserId,CreateTime,ColumnId,NAME,DelType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@UserId,@CreateTime,@ColumnId,@NAME,@DelType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@NAME", SqlDbType.NVarChar, 255),
				new SqlParameter("@DelType", SqlDbType.Int)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = face_delete_log.UserId;
			array[2].Value = face_delete_log.CreateTime;
			array[3].Value = face_delete_log.ColumnId;
			array[4].Value = Name;
			array[5].Value = DelType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00030A70 File Offset: 0x0002EC70
		public bool Update(face_delete_log model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update face_delete_log set ");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.CreateTime;
			array[2].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00030B4C File Offset: 0x0002ED4C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_delete_log ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00030BC4 File Offset: 0x0002EDC4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_delete_log ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00030C1C File Offset: 0x0002EE1C
		public face_delete_log GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,UserId,CreateTime,ColumnId from face_delete_log ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			face_delete_log face_delete_log = new face_delete_log();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			face_delete_log result;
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

		// Token: 0x0600036B RID: 875 RVA: 0x00030CCC File Offset: 0x0002EECC
		public face_delete_log DataRowToModel(DataRow row)
		{
			face_delete_log face_delete_log = new face_delete_log();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					face_delete_log.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag3)
				{
					face_delete_log.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag4 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag4)
				{
					face_delete_log.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				bool flag5 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag5)
				{
					face_delete_log.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
			}
			return face_delete_log;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00030E30 File Offset: 0x0002F030
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,UserId,CreateTime ");
			stringBuilder.Append(" FROM face_delete_log ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00030E94 File Offset: 0x0002F094
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,UserId,CreateTime ");
			stringBuilder.Append(" FROM face_delete_log ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00030F38 File Offset: 0x0002F138
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM face_delete_log ");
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

		// Token: 0x0600036F RID: 879 RVA: 0x00030FA8 File Offset: 0x0002F1A8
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from face_delete_log T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
