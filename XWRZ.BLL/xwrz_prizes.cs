using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x02000008 RID: 8
	public class xwrz_prizes
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000044A0 File Offset: 0x000026A0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "xwrz_prizes");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000044B4 File Offset: 0x000026B4
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_prizes");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004514 File Offset: 0x00002714
		public int Add(xwrz_prizes model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_prizes(");
			stringBuilder.Append("ColumnId,ColumnPath,name,Category,IsShowWinner,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@name,@Category,@IsShowWinner,@OrderId)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsShowWinner", SqlDbType.Bit, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.name;
			array[3].Value = model.Category;
			array[4].Value = model.IsShowWinner;
			array[5].Value = model.OrderId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004648 File Offset: 0x00002848
		public bool Update(xwrz_prizes model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_prizes set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("name=@name,");
			stringBuilder.Append("Category=@Category,");
			stringBuilder.Append("IsShowWinner=@IsShowWinner,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsShowWinner", SqlDbType.Bit, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.name;
			array[3].Value = model.Category;
			array[4].Value = model.IsShowWinner;
			array[5].Value = model.OrderId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000047C0 File Offset: 0x000029C0
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_prizes ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004828 File Offset: 0x00002A28
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_prizes ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004874 File Offset: 0x00002A74
		public xwrz_prizes GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,name,Category,IsShowWinner,OrderId from xwrz_prizes ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new xwrz_prizes();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004914 File Offset: 0x00002B14
		public xwrz_prizes DataRowToModel(DataRow row)
		{
			xwrz_prizes xwrz_prizes = new xwrz_prizes();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_prizes.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xwrz_prizes.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					xwrz_prizes.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["name"] != null)
				{
					xwrz_prizes.name = row["name"].ToString();
				}
				if (row["Category"] != null)
				{
					xwrz_prizes.Category = row["Category"].ToString();
				}
				if (row["IsShowWinner"] != null && row["IsShowWinner"].ToString() != "")
				{
					if (row["IsShowWinner"].ToString() == "1" || row["IsShowWinner"].ToString().ToLower() == "true")
					{
						xwrz_prizes.IsShowWinner = true;
					}
					else
					{
						xwrz_prizes.IsShowWinner = false;
					}
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					xwrz_prizes.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return xwrz_prizes;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004ADC File Offset: 0x00002CDC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,name,Category,IsShowWinner,OrderId ");
			stringBuilder.Append(" FROM xwrz_prizes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004B38 File Offset: 0x00002D38
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,name,Category,IsShowWinner,OrderId ");
			stringBuilder.Append(" FROM xwrz_prizes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004BD0 File Offset: 0x00002DD0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_prizes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004C2C File Offset: 0x00002E2C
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_prizes T ");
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
