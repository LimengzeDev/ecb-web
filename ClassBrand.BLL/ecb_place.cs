using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x0200000E RID: 14
	public class ecb_place
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000847C File Offset: 0x0000667C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_place");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000084E4 File Offset: 0x000066E4
		public bool Add(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_place(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Code,@Name,@ShortName,@Location,@CategoryCode,@MaxNum)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Code;
			array[4].Value = model.Name;
			array[5].Value = model.ShortName;
			array[6].Value = model.Location;
			array[7].Value = model.CategoryCode;
			array[8].Value = model.MaxNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000869C File Offset: 0x0000689C
		public bool Update(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_place set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Code=@Code,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ShortName=@ShortName,");
			stringBuilder.Append("Location=@Location,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("MaxNum=@MaxNum");
			stringBuilder.Append(" where SortID=@SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SortID", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Code;
			array[3].Value = model.Name;
			array[4].Value = model.ShortName;
			array[5].Value = model.Location;
			array[6].Value = model.CategoryCode;
			array[7].Value = model.MaxNum;
			array[8].Value = model.Id;
			array[9].Value = model.SortID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000088B8 File Offset: 0x00006AB8
		public bool Delete(string Code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Code=@Code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Code", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Code;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00008934 File Offset: 0x00006B34
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000089B4 File Offset: 0x00006BB4
		public bool DeleteList(string SortIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where SortID in (" + SortIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00008A10 File Offset: 0x00006C10
		public ecb_place GetModel(string Code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID from ecb_place ");
			stringBuilder.Append(" where Code=@Code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Code", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Code;
			ecb_place ecb_place = new ecb_place();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_place result;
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

		// Token: 0x0600008A RID: 138 RVA: 0x00008AC4 File Offset: 0x00006CC4
		public ecb_place DataRowToModel(DataRow row)
		{
			ecb_place ecb_place = new ecb_place();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_place.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_place.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_place.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Code"] != null)
				{
					ecb_place.Code = row["Code"].ToString();
				}
				if (row["Name"] != null)
				{
					ecb_place.Name = row["Name"].ToString();
				}
				if (row["ShortName"] != null)
				{
					ecb_place.ShortName = row["ShortName"].ToString();
				}
				if (row["Location"] != null)
				{
					ecb_place.Location = row["Location"].ToString();
				}
				if (row["CategoryCode"] != null)
				{
					ecb_place.CategoryCode = row["CategoryCode"].ToString();
				}
				if (row["MaxNum"] != null && row["MaxNum"].ToString() != "")
				{
					ecb_place.MaxNum = new int?(int.Parse(row["MaxNum"].ToString()));
				}
				if (row["SortID"] != null && row["SortID"].ToString() != "")
				{
					ecb_place.SortID = int.Parse(row["SortID"].ToString());
				}
			}
			return ecb_place;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00008D38 File Offset: 0x00006F38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID ");
			stringBuilder.Append(" FROM ecb_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008DA0 File Offset: 0x00006FA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID ");
			stringBuilder.Append(" FROM ecb_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00008E4C File Offset: 0x0000704C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_place ");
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

		// Token: 0x0600008E RID: 142 RVA: 0x00008EC0 File Offset: 0x000070C0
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
				stringBuilder.Append("order by T.SortID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_place T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00008F84 File Offset: 0x00007184
		public DataSet GetAllList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID ");
			stringBuilder.Append(" FROM ecb_place ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
