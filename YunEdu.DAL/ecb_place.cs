using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200000B RID: 11
	public class ecb_place
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000D498 File Offset: 0x0000C498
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

		// Token: 0x06000082 RID: 130 RVA: 0x0000D500 File Offset: 0x0000C500
		public int Add(ecb_place model)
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
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Code;
			array[4].Value = model.Name;
			array[5].Value = model.ShortName;
			array[6].Value = model.Location;
			array[7].Value = model.CategoryCode;
			array[8].Value = model.MaxNum;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000083 RID: 131 RVA: 0x0000D6C8 File Offset: 0x0000C6C8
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
			stringBuilder.Append(" where Id=@Id ");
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
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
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
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000D8BC File Offset: 0x0000C8BC
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000D93C File Offset: 0x0000C93C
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

		// Token: 0x06000086 RID: 134 RVA: 0x0000D9BC File Offset: 0x0000C9BC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000DA18 File Offset: 0x0000CA18
		public ecb_place GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID from ecb_place ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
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

		// Token: 0x06000088 RID: 136 RVA: 0x0000DAD0 File Offset: 0x0000CAD0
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

		// Token: 0x06000089 RID: 137 RVA: 0x0000DD44 File Offset: 0x0000CD44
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

		// Token: 0x0600008A RID: 138 RVA: 0x0000DDAC File Offset: 0x0000CDAC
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

		// Token: 0x0600008B RID: 139 RVA: 0x0000DE58 File Offset: 0x0000CE58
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

		// Token: 0x0600008C RID: 140 RVA: 0x0000DECC File Offset: 0x0000CECC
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

		// Token: 0x0600008D RID: 141 RVA: 0x0000DF90 File Offset: 0x0000CF90
		public DataSet GetList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(20) ");
			stringBuilder.Append("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=193 and IsCurrentTerm=1 ");
			stringBuilder.Append("select a.Id id,a.ColumnId,a.ColumnPath,a.Code,a.Name name,a.ShortName,a.Location,a.CategoryCode,a.MaxNum,a.SortID ");
			stringBuilder.Append("FROM ecb_place a left join JC_ClassInfos b on a.id=b.placeId and b.ClassTypeCode=1 and b.SchoolYear=@SchoolYear ");
			stringBuilder.Append("where a.ColumnId=@ColumnId ");
			stringBuilder.Append("order by a.SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000E024 File Offset: 0x0000D024
		public DataSet GetClassPlaceList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID ");
			stringBuilder.Append(" FROM ecb_place a where a.ColumnId=@ColumnId and a.CategoryCode='01' order by a.SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
