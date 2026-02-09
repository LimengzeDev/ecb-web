using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x02000007 RID: 7
	public class xwrz_items
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00003C87 File Offset: 0x00001E87
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "xwrz_items");
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_items");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003CF8 File Offset: 0x00001EF8
		public int Add(xwrz_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_items(");
			stringBuilder.Append("ColumnId,ColumnPath,Description,MaxScore,[Rule],OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@Description,@MaxScore,@Rule,@OrderId)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Description", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxScore", SqlDbType.Int, 4),
				new SqlParameter("@Rule", SqlDbType.NVarChar, 250),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Description;
			array[3].Value = model.MaxScore;
			array[4].Value = model.Rule;
			array[5].Value = model.OrderId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003E30 File Offset: 0x00002030
		public bool Update(xwrz_items model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_items set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("MaxScore=@MaxScore,");
			stringBuilder.Append("[Rule]=@Rule,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Description", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxScore", SqlDbType.Int, 4),
				new SqlParameter("@Rule", SqlDbType.NVarChar, 250),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Description;
			array[3].Value = model.MaxScore;
			array[4].Value = model.Rule;
			array[5].Value = model.OrderId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003FAC File Offset: 0x000021AC
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_items ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004014 File Offset: 0x00002214
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_items ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004060 File Offset: 0x00002260
		public xwrz_items GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 Id,ColumnId,ColumnPath,Description,MaxScore,[Rule],OrderId from xwrz_items ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new xwrz_items();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004100 File Offset: 0x00002300
		public xwrz_items DataRowToModel(DataRow row)
		{
			xwrz_items xwrz_items = new xwrz_items();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_items.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xwrz_items.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					xwrz_items.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Description"] != null)
				{
					xwrz_items.Description = row["Description"].ToString();
				}
				if (row["MaxScore"] != null && row["MaxScore"].ToString() != "")
				{
					xwrz_items.MaxScore = int.Parse(row["MaxScore"].ToString());
				}
				if (row["Rule"] != null)
				{
					xwrz_items.Rule = row["Rule"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					xwrz_items.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return xwrz_items;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004294 File Offset: 0x00002494
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Description,MaxScore,[Rule],OrderId ");
			stringBuilder.Append(" FROM xwrz_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000042F0 File Offset: 0x000024F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Description,MaxScore,[Rule],OrderId ");
			stringBuilder.Append(" FROM xwrz_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004388 File Offset: 0x00002588
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000043E4 File Offset: 0x000025E4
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_items T ");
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
