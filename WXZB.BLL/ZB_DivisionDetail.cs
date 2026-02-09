using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000008 RID: 8
	public class ZB_DivisionDetail
	{
		// Token: 0x06000064 RID: 100 RVA: 0x000094EC File Offset: 0x000076EC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_DivisionDetail");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00009554 File Offset: 0x00007754
		public bool Add(ZB_DivisionDetail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_DivisionDetail(");
			stringBuilder.Append("Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@GroupId,@TypeId,@ColumnId,@ColumnPath,@UserId,@CreateDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.GroupId;
			array[2].Value = model.TypeId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.UserId;
			array[6].Value = model.CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000096C8 File Offset: 0x000078C8
		public bool Update(ZB_DivisionDetail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DivisionDetail set ");
			stringBuilder.Append("GroupId=@GroupId,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.GroupId;
			array[1].Value = model.TypeId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.UserId;
			array[5].Value = model.CreateDate;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000986C File Offset: 0x00007A6C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionDetail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000098EC File Offset: 0x00007AEC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionDetail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00009948 File Offset: 0x00007B48
		public ZB_DivisionDetail GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate from ZB_DivisionDetail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_DivisionDetail zb_DivisionDetail = new ZB_DivisionDetail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_DivisionDetail result;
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

		// Token: 0x0600006A RID: 106 RVA: 0x00009A00 File Offset: 0x00007C00
		public ZB_DivisionDetail DataRowToModel(DataRow row)
		{
			ZB_DivisionDetail zb_DivisionDetail = new ZB_DivisionDetail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_DivisionDetail.Id = new Guid(row["Id"].ToString());
				}
				if (row["GroupId"] != null && row["GroupId"].ToString() != "")
				{
					zb_DivisionDetail.GroupId = new Guid(row["GroupId"].ToString());
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					zb_DivisionDetail.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_DivisionDetail.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_DivisionDetail.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_DivisionDetail.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_DivisionDetail.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
			}
			return zb_DivisionDetail;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00009C40 File Offset: 0x00007E40
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_DivisionDetail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009CA8 File Offset: 0x00007EA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,GroupId,TypeId,ColumnId,ColumnPath,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_DivisionDetail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00009D54 File Offset: 0x00007F54
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_DivisionDetail ");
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

		// Token: 0x0600006E RID: 110 RVA: 0x00009DC8 File Offset: 0x00007FC8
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
			stringBuilder.Append(")AS Row, T.*  from ZB_DivisionDetail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00009E8C File Offset: 0x0000808C
		public string GetTypeId(Guid userid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("");
			return stringBuilder.ToString();
		}
	}
}
