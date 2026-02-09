using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000025 RID: 37
	public class ecb_place_category
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x0001C19C File Offset: 0x0001A39C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_place_category");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001C200 File Offset: 0x0001A400
		public bool Add(ecb_place_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_place_category(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CategoryCode,CategoryName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CategoryCode,@CategoryName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CategoryCode;
			array[4].Value = model.CategoryName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001C318 File Offset: 0x0001A518
		public bool Update(ecb_place_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_place_category set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("CategoryName=@CategoryName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CategoryCode;
			array[3].Value = model.CategoryName;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001C44C File Offset: 0x0001A64C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place_category ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001C4C4 File Offset: 0x0001A6C4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place_category ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001C51C File Offset: 0x0001A71C
		public ecb_place_category GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryCode,CategoryName,SortID from ecb_place_category ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_place_category ecb_place_category = new ecb_place_category();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_place_category result;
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

		// Token: 0x060001E6 RID: 486 RVA: 0x0001C5CC File Offset: 0x0001A7CC
		public ecb_place_category DataRowToModel(DataRow row)
		{
			ecb_place_category ecb_place_category = new ecb_place_category();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_place_category.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_place_category.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_place_category.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["CategoryCode"] != null;
				if (flag5)
				{
					ecb_place_category.CategoryCode = row["CategoryCode"].ToString();
				}
				bool flag6 = row["CategoryName"] != null;
				if (flag6)
				{
					ecb_place_category.CategoryName = row["CategoryName"].ToString();
				}
				bool flag7 = row["SortID"] != null && row["SortID"].ToString() != "";
				if (flag7)
				{
					ecb_place_category.SortID = new int?(int.Parse(row["SortID"].ToString()));
				}
			}
			return ecb_place_category;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001C76C File Offset: 0x0001A96C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CategoryCode,CategoryName,SortID ");
			stringBuilder.Append(" FROM ecb_place_category ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001C7D0 File Offset: 0x0001A9D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CategoryCode,CategoryName,SortID ");
			stringBuilder.Append(" FROM ecb_place_category ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001C874 File Offset: 0x0001AA74
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_place_category ");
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

		// Token: 0x060001EA RID: 490 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_place_category T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001C9B0 File Offset: 0x0001ABB0
		public DataSet GetAllList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CategoryCode,CategoryName,SortID ");
			stringBuilder.Append(" FROM ecb_place_category ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
