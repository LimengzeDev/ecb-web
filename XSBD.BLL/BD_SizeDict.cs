using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000005 RID: 5
	public class BD_SizeDict
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00004158 File Offset: 0x00002358
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_SizeDict");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000041C0 File Offset: 0x000023C0
		public bool Add(BD_SizeDict model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_SizeDict(");
			stringBuilder.Append("ID,Value,Text,OrderId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@Value,@Text,@OrderId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Value", SqlDbType.NVarChar, 50),
				new SqlParameter("@Text", SqlDbType.NVarChar, 255),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Value;
			array[2].Value = model.Text;
			array[3].Value = model.OrderId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004308 File Offset: 0x00002508
		public bool Update(BD_SizeDict model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_SizeDict set ");
			stringBuilder.Append("Value=@Value,");
			stringBuilder.Append("Text=@Text,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Value", SqlDbType.NVarChar, 50),
				new SqlParameter("@Text", SqlDbType.NVarChar, 255),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Value;
			array[1].Value = model.Text;
			array[2].Value = model.OrderId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004478 File Offset: 0x00002678
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_SizeDict ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000044F8 File Offset: 0x000026F8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_SizeDict ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004554 File Offset: 0x00002754
		public BD_SizeDict GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Value,Text,OrderId,ColumnId,ColumnPath from BD_SizeDict ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			BD_SizeDict bd_SizeDict = new BD_SizeDict();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_SizeDict result;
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

		// Token: 0x06000031 RID: 49 RVA: 0x0000460C File Offset: 0x0000280C
		public BD_SizeDict DataRowToModel(DataRow row)
		{
			BD_SizeDict bd_SizeDict = new BD_SizeDict();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					bd_SizeDict.ID = new Guid(row["ID"].ToString());
				}
				if (row["Value"] != null)
				{
					bd_SizeDict.Value = row["Value"].ToString();
				}
				if (row["Text"] != null)
				{
					bd_SizeDict.Text = row["Text"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					bd_SizeDict.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bd_SizeDict.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					bd_SizeDict.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return bd_SizeDict;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000047B0 File Offset: 0x000029B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Value,Text,OrderId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM BD_SizeDict ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004818 File Offset: 0x00002A18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Value,Text,OrderId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM BD_SizeDict ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000048C4 File Offset: 0x00002AC4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_SizeDict ");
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

		// Token: 0x06000035 RID: 53 RVA: 0x00004938 File Offset: 0x00002B38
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BD_SizeDict T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
