using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000020 RID: 32
	public class JC_NotePopRead : IJC_NotePopRead
	{
		// Token: 0x060001BD RID: 445 RVA: 0x0001BBC0 File Offset: 0x00019DC0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_NotePopRead");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0001BC28 File Offset: 0x00019E28
		public bool Add(JC_NotePopRead model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_NotePopRead(");
			stringBuilder.Append("Id,NotePopId,ReadTime,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@NotePopId,@ReadTime,@UserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NotePopId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.NotePopId;
			array[2].Value = model.ReadTime;
			array[3].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001BD34 File Offset: 0x00019F34
		public bool Update(JC_NotePopRead model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_NotePopRead set ");
			stringBuilder.Append("NotePopId=@NotePopId,");
			stringBuilder.Append("ReadTime=@ReadTime,");
			stringBuilder.Append("UserId=@UserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NotePopId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.NotePopId;
			array[1].Value = model.ReadTime;
			array[2].Value = model.UserId;
			array[3].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001BE4C File Offset: 0x0001A04C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_NotePopRead ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001BECC File Offset: 0x0001A0CC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_NotePopRead ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001BF28 File Offset: 0x0001A128
		public JC_NotePopRead GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,NotePopId,ReadTime,UserId from JC_NotePopRead ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_NotePopRead jc_NotePopRead = new JC_NotePopRead();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_NotePopRead result;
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

		// Token: 0x060001C3 RID: 451 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		public JC_NotePopRead DataRowToModel(DataRow row)
		{
			JC_NotePopRead jc_NotePopRead = new JC_NotePopRead();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_NotePopRead.Id = new Guid(row["Id"].ToString());
				}
				if (row["NotePopId"] != null && row["NotePopId"].ToString() != "")
				{
					jc_NotePopRead.NotePopId = new Guid(row["NotePopId"].ToString());
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					jc_NotePopRead.ReadTime = DateTime.Parse(row["ReadTime"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_NotePopRead.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return jc_NotePopRead;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0001C148 File Offset: 0x0001A348
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,NotePopId,ReadTime,UserId ");
			stringBuilder.Append(" FROM JC_NotePopRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0001C1B0 File Offset: 0x0001A3B0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,NotePopId,ReadTime,UserId ");
			stringBuilder.Append(" FROM JC_NotePopRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0001C25C File Offset: 0x0001A45C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_NotePopRead ");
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

		// Token: 0x060001C7 RID: 455 RVA: 0x0001C2D0 File Offset: 0x0001A4D0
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
			stringBuilder.Append(")AS Row, T.*  from JC_NotePopRead T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0001C394 File Offset: 0x0001A594
		public bool IsReaded(Guid userId, Guid notePopId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,NotePopId,ReadTime,UserId from JC_NotePopRead ");
			stringBuilder.Append(" where UserId=@UserId and NotePopId=@NotePopId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NotePopId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			array[1].Value = notePopId;
			JC_NotePopRead jc_NotePopRead = new JC_NotePopRead();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			return dataSet.Tables[0].Rows.Count > 0;
		}
	}
}
