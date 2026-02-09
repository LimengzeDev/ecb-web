using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200006B RID: 107
	public class OA_Goods_UserConfig
	{
		// Token: 0x06000729 RID: 1833 RVA: 0x0006C4B8 File Offset: 0x0006A6B8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_UserConfig");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0006C520 File Offset: 0x0006A720
		public bool Add(OA_Goods_UserConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_UserConfig(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,Type,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@Type,@UserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Type", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Type;
			array[4].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0006C648 File Offset: 0x0006A848
		public bool Update(OA_Goods_UserConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_UserConfig set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("UserId=@UserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Type", SqlDbType.NVarChar, 2),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Type;
			array[3].Value = model.UserId;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0006C788 File Offset: 0x0006A988
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_UserConfig ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0006C808 File Offset: 0x0006AA08
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_UserConfig ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0006C864 File Offset: 0x0006AA64
		public OA_Goods_UserConfig GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,Type,UserId from OA_Goods_UserConfig ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			OA_Goods_UserConfig oa_Goods_UserConfig = new OA_Goods_UserConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_Goods_UserConfig result;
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

		// Token: 0x0600072F RID: 1839 RVA: 0x0006C91C File Offset: 0x0006AB1C
		public OA_Goods_UserConfig DataRowToModel(DataRow row)
		{
			OA_Goods_UserConfig oa_Goods_UserConfig = new OA_Goods_UserConfig();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Goods_UserConfig.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_Goods_UserConfig.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_Goods_UserConfig.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Type"] != null)
				{
					oa_Goods_UserConfig.Type = row["Type"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					oa_Goods_UserConfig.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return oa_Goods_UserConfig;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0006CA88 File Offset: 0x0006AC88
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,Type,UserId ");
			stringBuilder.Append(" FROM OA_Goods_UserConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0006CAF0 File Offset: 0x0006ACF0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,Type,UserId ");
			stringBuilder.Append(" FROM OA_Goods_UserConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0006CB9C File Offset: 0x0006AD9C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_UserConfig ");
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

		// Token: 0x06000733 RID: 1843 RVA: 0x0006CC10 File Offset: 0x0006AE10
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
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_UserConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0006CCD4 File Offset: 0x0006AED4
		public bool ExistsByTypeUser(Guid Id, Guid UserId, string Type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_UserConfig");
			stringBuilder.Append(" where Id!=@Id and UserId=@UserId and Type=@Type ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.NVarChar, 2)
			};
			array[0].Value = Id;
			array[1].Value = UserId;
			array[2].Value = Type;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0006CD74 File Offset: 0x0006AF74
		public DataSet GetListByUser(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT O.UserId,U.UserName FROM dbo.OA_Goods_UserConfig O LEFT JOIN dbo.aspnet_Users U ON O.UserId=U.UserId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0006CDD0 File Offset: 0x0006AFD0
		public DataSet GetListWithUser(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.UserId,b.CName from OA_Goods_UserConfig a left join aspnet_Membership b on a.UserId = b.UserId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
