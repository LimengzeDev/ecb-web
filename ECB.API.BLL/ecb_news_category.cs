using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000029 RID: 41
	public class ecb_news_category
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0002EC48 File Offset: 0x0002CE48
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

		// Token: 0x060002F3 RID: 755 RVA: 0x0002ECAC File Offset: 0x0002CEAC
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

		// Token: 0x060002F4 RID: 756 RVA: 0x0002EDA4 File Offset: 0x0002CFA4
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

		// Token: 0x060002F5 RID: 757 RVA: 0x0002EF6C File Offset: 0x0002D16C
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

		// Token: 0x060002F6 RID: 758 RVA: 0x0002EFE8 File Offset: 0x0002D1E8
		public bool DeleteList(string SortIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news_category ");
			stringBuilder.Append(" where SortId in (" + SortIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0002F044 File Offset: 0x0002D244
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

		// Token: 0x060002F8 RID: 760 RVA: 0x0002F0FC File Offset: 0x0002D2FC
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

		// Token: 0x060002F9 RID: 761 RVA: 0x0002F348 File Offset: 0x0002D548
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

		// Token: 0x060002FA RID: 762 RVA: 0x0002F3B0 File Offset: 0x0002D5B0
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

		// Token: 0x060002FB RID: 763 RVA: 0x0002F45C File Offset: 0x0002D65C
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

		// Token: 0x060002FC RID: 764 RVA: 0x0002F4D0 File Offset: 0x0002D6D0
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

		// Token: 0x060002FD RID: 765 RVA: 0x0002F594 File Offset: 0x0002D794
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ecb_news_category_moveup", parameters, null);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ecb_news_category_movedown", parameters, null);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0002F60C File Offset: 0x0002D80C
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

		// Token: 0x06000300 RID: 768 RVA: 0x0002F684 File Offset: 0x0002D884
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
