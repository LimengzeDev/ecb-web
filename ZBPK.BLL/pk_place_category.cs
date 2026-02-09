using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x0200000B RID: 11
	public class pk_place_category
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00008798 File Offset: 0x00006998
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_place_category");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008800 File Offset: 0x00006A00
		public bool Add(pk_place_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_place_category(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CategoryCode,CategoryName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CategoryCode,@CategoryName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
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

		// Token: 0x0600008D RID: 141 RVA: 0x00008920 File Offset: 0x00006B20
		public bool Update(pk_place_category model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_place_category set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("CategoryName=@CategoryName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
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

		// Token: 0x0600008E RID: 142 RVA: 0x00008A5C File Offset: 0x00006C5C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_place_category ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00008ADC File Offset: 0x00006CDC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_place_category ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00008B38 File Offset: 0x00006D38
		public pk_place_category GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryCode,CategoryName from pk_place_category ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			pk_place_category pk_place_category = new pk_place_category();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_place_category result;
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

		// Token: 0x06000091 RID: 145 RVA: 0x00008BF0 File Offset: 0x00006DF0
		public pk_place_category DataRowToModel(DataRow row)
		{
			pk_place_category pk_place_category = new pk_place_category();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					pk_place_category.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_place_category.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					pk_place_category.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CategoryCode"] != null)
				{
					pk_place_category.CategoryCode = row["CategoryCode"].ToString();
				}
				if (row["CategoryName"] != null)
				{
					pk_place_category.CategoryName = row["CategoryName"].ToString();
				}
			}
			return pk_place_category;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00008D3C File Offset: 0x00006F3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CategoryCode,CategoryName ");
			stringBuilder.Append(" FROM pk_place_category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00008DA4 File Offset: 0x00006FA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CategoryCode,CategoryName ");
			stringBuilder.Append(" FROM pk_place_category ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00008E50 File Offset: 0x00007050
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_place_category ");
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

		// Token: 0x06000095 RID: 149 RVA: 0x00008EC4 File Offset: 0x000070C4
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
			stringBuilder.Append(")AS Row, T.*  from pk_place_category T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00008F88 File Offset: 0x00007188
		public bool ExistsByNameCode(Guid Id, string CategoryCode, string CategoryName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_place_category");
			stringBuilder.Append(" where Id !=@Id and (CategoryCode=@CategoryCode or CategoryName=@CategoryName)  and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CategoryCode;
			array[1].Value = CategoryName;
			array[2].Value = ColumnId;
			array[3].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00009044 File Offset: 0x00007244
		public pk_place_category GetModel(string CategoryCode, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryCode,CategoryName from pk_place_category ");
			stringBuilder.Append(" where CategoryCode=@CategoryCode and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = CategoryCode;
			array[1].Value = ColumnId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_place_category result;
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

		// Token: 0x06000098 RID: 152 RVA: 0x0000910C File Offset: 0x0000730C
		public pk_place_category GetModelByName(string CategoryName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryCode,CategoryName from pk_place_category ");
			stringBuilder.Append(" where CategoryName=@CategoryName and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = CategoryName;
			array[1].Value = ColumnId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_place_category result;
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
