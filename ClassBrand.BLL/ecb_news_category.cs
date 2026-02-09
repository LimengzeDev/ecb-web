using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x0200000D RID: 13
	public class ecb_news_category
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00007994 File Offset: 0x00005B94
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_news_category");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000079F8 File Offset: 0x00005BF8
		public bool Add(ecb_news_category model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@TypeName", SqlDbType.NVarChar, 150),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ParameterDirection.Output;
			array[1].Value = model.Name;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			object obj = DbHelperSQL.RunProcedure("UP_ecb_news_category_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007AF0 File Offset: 0x00005CF0
		public bool Update(ecb_news_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_news_category set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("CategoryPath=@CategoryPath,");
			stringBuilder.Append("Depth=@Depth");
			stringBuilder.Append(" where SortId=@SortId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@CategoryPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.ParentId;
			array[4].Value = model.CategoryPath;
			array[5].Value = model.Depth;
			array[6].Value = model.Id;
			array[7].Value = model.SortId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news_category ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007D34 File Offset: 0x00005F34
		public bool DeleteList(string SortIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news_category ");
			stringBuilder.Append(" where SortId in (" + SortIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007D90 File Offset: 0x00005F90
		public ecb_news_category GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Name,ParentId,CategoryPath,Depth,SortId from ecb_news_category ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			ecb_news_category ecb_news_category = new ecb_news_category();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_news_category result;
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

		// Token: 0x06000079 RID: 121 RVA: 0x00007E48 File Offset: 0x00006048
		public ecb_news_category DataRowToModel(DataRow row)
		{
			ecb_news_category ecb_news_category = new ecb_news_category();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_news_category.Id = new int?(int.Parse(row["Id"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_news_category.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_news_category.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					ecb_news_category.Name = row["Name"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					ecb_news_category.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["CategoryPath"] != null)
				{
					ecb_news_category.CategoryPath = row["CategoryPath"].ToString();
				}
				if (row["Depth"] != null && row["Depth"].ToString() != "")
				{
					ecb_news_category.Depth = new int?(int.Parse(row["Depth"].ToString()));
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					ecb_news_category.SortId = int.Parse(row["SortId"].ToString());
				}
			}
			return ecb_news_category;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00008094 File Offset: 0x00006294
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Name,ParentId,CategoryPath,Depth,SortId ");
			stringBuilder.Append(" FROM ecb_news_category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000080FC File Offset: 0x000062FC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Name,ParentId,CategoryPath,Depth,SortId ");
			stringBuilder.Append(" FROM ecb_news_category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000081A8 File Offset: 0x000063A8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_news_category ");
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

		// Token: 0x0600007D RID: 125 RVA: 0x0000821C File Offset: 0x0000641C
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
				stringBuilder.Append("order by T.SortId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_news_category T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000082E0 File Offset: 0x000064E0
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ecb_news_category_moveup", parameters, null);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000831C File Offset: 0x0000651C
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ecb_news_category_movedown", parameters, null);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00008358 File Offset: 0x00006558
		public DataSet GetTypesByDepth(int columnId, int Depth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CategoryPath,Name FROM ecb_news_category where ColumnId=@ColumnId and Depth=@Depth");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Depth", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = Depth;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000083D0 File Offset: 0x000065D0
		public bool ExistsbyBname(int columnId, string Name, int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_news_category");
			stringBuilder.Append(" where ColumnId=@ColumnId and Name=@Name and Id!=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = Name;
			array[2].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
