using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000005 RID: 5
	public class pk_place
	{
		// Token: 0x06000034 RID: 52 RVA: 0x0000437C File Offset: 0x0000257C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_place");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000043E4 File Offset: 0x000025E4
		public bool Add(pk_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_place(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,No,Name,ShortName,Location,CategoryCode,MaxNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@No,@Name,@ShortName,@Location,@CategoryCode,@MaxNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@No", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.No;
			array[4].Value = model.Name;
			array[5].Value = model.ShortName;
			array[6].Value = model.Location;
			array[7].Value = model.CategoryCode;
			array[8].Value = model.MaxNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000458C File Offset: 0x0000278C
		public bool Update(pk_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_place set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("No=@No,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ShortName=@ShortName,");
			stringBuilder.Append("Location=@Location,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("MaxNum=@MaxNum");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@No", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.No;
			array[3].Value = model.Name;
			array[4].Value = model.ShortName;
			array[5].Value = model.Location;
			array[6].Value = model.CategoryCode;
			array[7].Value = model.MaxNum;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004780 File Offset: 0x00002980
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_place ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004800 File Offset: 0x00002A00
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_place ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000485C File Offset: 0x00002A5C
		public pk_place GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,No,Name,ShortName,Location,CategoryCode,MaxNum from pk_place ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			pk_place pk_place = new pk_place();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_place result;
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

		// Token: 0x0600003A RID: 58 RVA: 0x00004914 File Offset: 0x00002B14
		public pk_place DataRowToModel(DataRow row)
		{
			pk_place pk_place = new pk_place();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					pk_place.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_place.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					pk_place.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["No"] != null)
				{
					pk_place.No = row["No"].ToString();
				}
				if (row["Name"] != null)
				{
					pk_place.Name = row["Name"].ToString();
				}
				if (row["ShortName"] != null)
				{
					pk_place.ShortName = row["ShortName"].ToString();
				}
				if (row["Location"] != null)
				{
					pk_place.Location = row["Location"].ToString();
				}
				if (row["CategoryCode"] != null)
				{
					pk_place.CategoryCode = row["CategoryCode"].ToString();
				}
				if (row["MaxNum"] != null && row["MaxNum"].ToString() != "")
				{
					pk_place.MaxNum = int.Parse(row["MaxNum"].ToString());
				}
			}
			return pk_place;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004B2C File Offset: 0x00002D2C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,No,Name,ShortName,Location,CategoryCode,MaxNum ");
			stringBuilder.Append(" FROM pk_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004B94 File Offset: 0x00002D94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,No,Name,ShortName,Location,CategoryCode,MaxNum ");
			stringBuilder.Append(" FROM pk_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004C40 File Offset: 0x00002E40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_place ");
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

		// Token: 0x0600003E RID: 62 RVA: 0x00004CB4 File Offset: 0x00002EB4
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
			stringBuilder.Append(")AS Row, T.*  from pk_place T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004D78 File Offset: 0x00002F78
		public bool DeleteListByCategoryCode(string CategoryCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_place ");
			stringBuilder.Append(" where CategoryCode = '" + CategoryCode + "'  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public bool Exists(Guid Id, string CategoryCode, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_place");
			stringBuilder.Append(" where Id!=@Id and CategoryCode=@CategoryCode and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 32)
			};
			array[0].Value = Id;
			array[1].Value = CategoryCode;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
