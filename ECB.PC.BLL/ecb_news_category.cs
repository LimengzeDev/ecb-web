using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000022 RID: 34
	public class ecb_news_category
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00019DC8 File Offset: 0x00017FC8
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

		// Token: 0x060001B5 RID: 437 RVA: 0x00019E2C File Offset: 0x0001802C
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
			string storedProcName = "UP_ecb_news_category_ADD";
			IDataParameter[] parameters = array;
			object obj = DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00019F1C File Offset: 0x0001811C
		public bool Update(ecb_news_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_news_category set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("CategoryPath=@CategoryPath,");
			stringBuilder.Append("Depth=@Depth,");
			stringBuilder.Append("SortId=@SortId");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@CategoryPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.ParentId;
			array[4].Value = model.CategoryPath;
			array[5].Value = model.Depth;
			array[6].Value = model.SortId;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001A0E0 File Offset: 0x000182E0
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

		// Token: 0x060001B8 RID: 440 RVA: 0x0001A158 File Offset: 0x00018358
		public bool DeleteList(string SortIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news_category ");
			stringBuilder.Append(" where SortId in (" + SortIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001A1B0 File Offset: 0x000183B0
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_news_category result;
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

		// Token: 0x060001BA RID: 442 RVA: 0x0001A260 File Offset: 0x00018460
		public ecb_news_category DataRowToModel(DataRow row)
		{
			ecb_news_category ecb_news_category = new ecb_news_category();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_news_category.Id = new int?(int.Parse(row["Id"].ToString()));
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_news_category.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_news_category.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["Name"] != null;
				if (flag5)
				{
					ecb_news_category.Name = row["Name"].ToString();
				}
				bool flag6 = row["ParentId"] != null && row["ParentId"].ToString() != "";
				if (flag6)
				{
					ecb_news_category.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				bool flag7 = row["CategoryPath"] != null;
				if (flag7)
				{
					ecb_news_category.CategoryPath = row["CategoryPath"].ToString();
				}
				bool flag8 = row["Depth"] != null && row["Depth"].ToString() != "";
				if (flag8)
				{
					ecb_news_category.Depth = new int?(int.Parse(row["Depth"].ToString()));
				}
				bool flag9 = row["SortId"] != null && row["SortId"].ToString() != "";
				if (flag9)
				{
					ecb_news_category.SortId = int.Parse(row["SortId"].ToString());
				}
			}
			return ecb_news_category;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001A4A8 File Offset: 0x000186A8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Name,ParentId,CategoryPath,Depth,SortId ");
			stringBuilder.Append(" FROM ecb_news_category ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001A50C File Offset: 0x0001870C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Name,ParentId,CategoryPath,Depth,SortId ");
			stringBuilder.Append(" FROM ecb_news_category ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001A5B0 File Offset: 0x000187B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_news_category ");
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

		// Token: 0x060001BE RID: 446 RVA: 0x0001A620 File Offset: 0x00018820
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
				stringBuilder.Append("order by T.SortId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_news_category T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001A6EC File Offset: 0x000188EC
		public object MoveUp(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_ecb_news_category_moveup";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001A728 File Offset: 0x00018928
		public object MoveDown(int Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_ecb_news_category_movedown";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001A764 File Offset: 0x00018964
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

		// Token: 0x060001C2 RID: 450 RVA: 0x0001A7D8 File Offset: 0x000189D8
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
