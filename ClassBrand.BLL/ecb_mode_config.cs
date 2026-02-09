using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x0200000B RID: 11
	public class ecb_mode_config
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00005FF8 File Offset: 0x000041F8
		public bool Exists(Guid ClassBrandId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_mode_config");
			stringBuilder.Append(" where ClassBrandId=@ClassBrandId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassBrandId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassBrandId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006060 File Offset: 0x00004260
		public bool Add(ecb_mode_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_mode_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Mode,ClassBrandId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Mode,@ClassBrandId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Mode", SqlDbType.NVarChar, 1),
				new SqlParameter("@ClassBrandId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Mode;
			array[4].Value = model.ClassBrandId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006188 File Offset: 0x00004388
		public bool Update(ecb_mode_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_mode_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Mode=@Mode,");
			stringBuilder.Append("ClassBrandId=@ClassBrandId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Mode", SqlDbType.NVarChar, 1),
				new SqlParameter("@ClassBrandId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Mode;
			array[3].Value = model.ClassBrandId;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000062CC File Offset: 0x000044CC
		public bool Delete(Guid ClassBrandId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_mode_config ");
			stringBuilder.Append(" where ClassBrandId=@ClassBrandId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassBrandId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassBrandId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000634C File Offset: 0x0000454C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_mode_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000063A8 File Offset: 0x000045A8
		public ecb_mode_config GetModel(Guid ClassBrandId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Mode,ClassBrandId from ecb_mode_config ");
			stringBuilder.Append(" where ClassBrandId=@ClassBrandId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassBrandId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassBrandId;
			ecb_mode_config ecb_mode_config = new ecb_mode_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_mode_config result;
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

		// Token: 0x0600005B RID: 91 RVA: 0x00006460 File Offset: 0x00004660
		public ecb_mode_config DataRowToModel(DataRow row)
		{
			ecb_mode_config ecb_mode_config = new ecb_mode_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_mode_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_mode_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_mode_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Mode"] != null)
				{
					ecb_mode_config.Mode = row["Mode"].ToString();
				}
				if (row["ClassBrandId"] != null && row["ClassBrandId"].ToString() != "")
				{
					ecb_mode_config.ClassBrandId = new Guid(row["ClassBrandId"].ToString());
				}
			}
			return ecb_mode_config;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000065D4 File Offset: 0x000047D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Mode,ClassBrandId ");
			stringBuilder.Append(" FROM ecb_mode_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000663C File Offset: 0x0000483C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Mode,ClassBrandId ");
			stringBuilder.Append(" FROM ecb_mode_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000066E8 File Offset: 0x000048E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_mode_config ");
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

		// Token: 0x0600005F RID: 95 RVA: 0x0000675C File Offset: 0x0000495C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_mode_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006820 File Offset: 0x00004A20
		public DataSet GetModeList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM Site_Dictionary WHERE DictTypeId=93");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006850 File Offset: 0x00004A50
		public bool UpdateAll(ecb_mode_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_mode_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Mode=@Mode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Mode", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Mode;
			array[3].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006954 File Offset: 0x00004B54
		public bool ExistsSerialNo(string SerialNo, string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_mode_config");
			stringBuilder.Append(" where SerialNo=@SerialNo and ColumnPath=@ColumnPath");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = SerialNo;
			array[0].Value = ColumnPath;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000069D8 File Offset: 0x00004BD8
		public bool ExistsClass(string ClassName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_mode_config a left join  dbo.ecb_classbrands b on (a.ClassBrandId=b.Id)");
			stringBuilder.Append(" where Name=@ClassName ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ClassName;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006A3C File Offset: 0x00004C3C
		public DataSet isBrands()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM dbo.ecb_classbrands");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006A6C File Offset: 0x00004C6C
		public DataSet isModes()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ecb_mode_config");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
