using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003B RID: 59
	public class OA_Goods_UserConfig
	{
		// Token: 0x0600031A RID: 794 RVA: 0x000366C8 File Offset: 0x000348C8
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

		// Token: 0x0600031B RID: 795 RVA: 0x00036728 File Offset: 0x00034928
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

		// Token: 0x0600031C RID: 796 RVA: 0x00036830 File Offset: 0x00034A30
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

		// Token: 0x0600031D RID: 797 RVA: 0x00036950 File Offset: 0x00034B50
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

		// Token: 0x0600031E RID: 798 RVA: 0x000369B8 File Offset: 0x00034BB8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_UserConfig ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00036A04 File Offset: 0x00034C04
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
			new OA_Goods_UserConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00036AA4 File Offset: 0x00034CA4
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

		// Token: 0x06000321 RID: 801 RVA: 0x00036BD0 File Offset: 0x00034DD0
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

		// Token: 0x06000322 RID: 802 RVA: 0x00036C2C File Offset: 0x00034E2C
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

		// Token: 0x06000323 RID: 803 RVA: 0x00036CC4 File Offset: 0x00034EC4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_UserConfig ");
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

		// Token: 0x06000324 RID: 804 RVA: 0x00036D20 File Offset: 0x00034F20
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

		// Token: 0x06000325 RID: 805 RVA: 0x00036DD4 File Offset: 0x00034FD4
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

		// Token: 0x06000326 RID: 806 RVA: 0x00036E6C File Offset: 0x0003506C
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
	}
}
