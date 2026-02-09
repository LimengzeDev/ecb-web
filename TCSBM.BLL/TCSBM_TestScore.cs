using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000007 RID: 7
	public class TCSBM_TestScore
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00006788 File Offset: 0x00004988
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_TestScore");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000067F0 File Offset: 0x000049F0
		public bool Add(TCSBM_TestScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_TestScore(");
			stringBuilder.Append("Id,StudentId,ItemId,ItemScore)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StudentId,@ItemId,@ItemScore)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.Int, 4),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 5)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.StudentId;
			array[2].Value = model.ItemId;
			array[3].Value = model.ItemScore;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000068F8 File Offset: 0x00004AF8
		public bool Update(TCSBM_TestScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_TestScore set ");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("ItemScore=@ItemScore");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.Int, 4),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 5),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StudentId;
			array[1].Value = model.ItemId;
			array[2].Value = model.ItemScore;
			array[3].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006A10 File Offset: 0x00004C10
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_TestScore ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006A90 File Offset: 0x00004C90
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_TestScore ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006AEC File Offset: 0x00004CEC
		public TCSBM_TestScore GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentId,ItemId,ItemScore from TCSBM_TestScore ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			TCSBM_TestScore tcsbm_TestScore = new TCSBM_TestScore();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_TestScore result;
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

		// Token: 0x0600004B RID: 75 RVA: 0x00006BA4 File Offset: 0x00004DA4
		public TCSBM_TestScore DataRowToModel(DataRow row)
		{
			TCSBM_TestScore tcsbm_TestScore = new TCSBM_TestScore();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_TestScore.Id = new Guid(row["Id"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					tcsbm_TestScore.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					tcsbm_TestScore.ItemId = new int?(int.Parse(row["ItemId"].ToString()));
				}
				if (row["ItemScore"] != null && row["ItemScore"].ToString() != "")
				{
					tcsbm_TestScore.ItemScore = new decimal?(decimal.Parse(row["ItemScore"].ToString()));
				}
			}
			return tcsbm_TestScore;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006D14 File Offset: 0x00004F14
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StudentId,ItemId,ItemScore ");
			stringBuilder.Append(" FROM TCSBM_TestScore  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00006D7C File Offset: 0x00004F7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StudentId,ItemId,ItemScore ");
			stringBuilder.Append(" FROM TCSBM_TestScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006E28 File Offset: 0x00005028
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_TestScore ");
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

		// Token: 0x0600004F RID: 79 RVA: 0x00006E9C File Offset: 0x0000509C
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_TestScore T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006F60 File Offset: 0x00005160
		public DataSet GetScore(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.Name from(select *");
			stringBuilder.Append(" FROM TCSBM_TestScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere + ")a left join TCSBM_TestItem b on a.ItemId=b.Id");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006FCC File Offset: 0x000051CC
		public bool Delete(Guid StudentId, int ItemId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_TestScore ");
			stringBuilder.Append(" where StudentId=@StudentId AND ItemId=@ItemId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.Int, 4)
			};
			array[0].Value = StudentId;
			array[1].Value = ItemId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
