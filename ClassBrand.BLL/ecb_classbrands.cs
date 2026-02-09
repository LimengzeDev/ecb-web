using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000005 RID: 5
	public class ecb_classbrands
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020BC File Offset: 0x000002BC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002124 File Offset: 0x00000324
		public bool Add(ecb_classbrands model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_classbrands(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@SeriaNo,@ClassId,@Name)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SeriaNo;
			array[4].Value = model.ClassId;
			array[5].Value = model.Name;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002274 File Offset: 0x00000474
		public bool Update(ecb_classbrands model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_classbrands set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SeriaNo=@SeriaNo,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Name=@Name");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SeriaNo;
			array[3].Value = model.ClassId;
			array[4].Value = model.Name;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000023EC File Offset: 0x000005EC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classbrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000246C File Offset: 0x0000066C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_classbrands ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000024C8 File Offset: 0x000006C8
		public ecb_classbrands GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name from ecb_classbrands ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classbrands result;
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002580 File Offset: 0x00000780
		public ecb_classbrands DataRowToModel(DataRow row)
		{
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_classbrands.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_classbrands.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_classbrands.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SeriaNo"] != null)
				{
					ecb_classbrands.SeriaNo = row["SeriaNo"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_classbrands.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Name"] != null)
				{
					ecb_classbrands.Name = row["Name"].ToString();
				}
			}
			return ecb_classbrands;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000271C File Offset: 0x0000091C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002784 File Offset: 0x00000984
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name ");
			stringBuilder.Append(" FROM ecb_classbrands ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002830 File Offset: 0x00000A30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_classbrands ");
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

		// Token: 0x0600000E RID: 14 RVA: 0x000028A4 File Offset: 0x00000AA4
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
			stringBuilder.Append(")AS Row, T.*  from ecb_classbrands T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002968 File Offset: 0x00000B68
		public DataSet GetGradeList(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_GradeInfos ");
			if (SchoolColumnPath.Trim() != "")
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" where SchoolYear='",
					ecb_classbrands.getNowYear(SchoolColumnPath),
					"' AND SchoolColumnPath='",
					SchoolColumnPath,
					"'"
				}));
			}
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002A10 File Offset: 0x00000C10
		public DataSet GetClassList(string SchoolColumnPath, Guid GradeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM dbo.JC_ClassInfos ");
			bool flag = 1 == 0;
			stringBuilder.Append(string.Concat(new object[]
			{
				" where  SchoolColumnPath='",
				SchoolColumnPath,
				"' AND SchoolYear='",
				ecb_classbrands.getNowYear(SchoolColumnPath),
				"' AND GradeId='",
				GradeID,
				"'"
			}));
			stringBuilder.Append(" order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public ecb_classbrands GetModel(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,ClassId,Name from ecb_classbrands ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			ecb_classbrands ecb_classbrands = new ecb_classbrands();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_classbrands result;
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

		// Token: 0x06000012 RID: 18 RVA: 0x00002B70 File Offset: 0x00000D70
		public bool Exists(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SeriaNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public bool ExistsClass(string ClassName, string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_ClassInfos");
			stringBuilder.Append(" where ClassName=@ClassName and SchoolColumnPath=@SchoolColumnPath and SchoolYear='" + ecb_classbrands.getNowYear(SchoolColumnPath) + "' ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ClassName;
			array[1].Value = SchoolColumnPath;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C64 File Offset: 0x00000E64
		public static string getNowYear(string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result = "";
			stringBuilder.Append("select ");
			stringBuilder.Append(" * ");
			stringBuilder.Append(" dbo.JC_TermInfos ");
			if (SchoolColumnPath != null)
			{
				stringBuilder.Append(" where  SchoolColumnPath='" + SchoolColumnPath + "' AND IsCurrentTerm=1 ");
			}
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					result = dataRow["SchoolYear"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002D6C File Offset: 0x00000F6C
		public bool IsExistsClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public bool IsExistsSerialNo(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_classbrands");
			stringBuilder.Append(" where SeriaNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = SerialNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
