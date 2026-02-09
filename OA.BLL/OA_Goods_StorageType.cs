using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002F RID: 47
	public class OA_Goods_StorageType
	{
		// Token: 0x0600025B RID: 603 RVA: 0x0002CA80 File Offset: 0x0002AC80
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("StorageTypeID", "OA_Goods_StorageType");
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0002CA94 File Offset: 0x0002AC94
		public bool Exists(int StorageTypeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_StorageType");
			stringBuilder.Append(" where StorageTypeID=@StorageTypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageTypeID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageTypeID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0002CAF4 File Offset: 0x0002ACF4
		public int Add(OA_Goods_StorageType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_StorageType(");
			stringBuilder.Append("StorTypeName,StorModule,IsUsed,CreateTime,CreateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@StorTypeName,@StorModule,@IsUsed,@CreateTime,@CreateUser)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorTypeName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StorModule", SqlDbType.VarChar, 50),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StorTypeName;
			array[1].Value = model.StorModule;
			array[2].Value = model.IsUsed;
			array[3].Value = model.CreateTime;
			array[4].Value = model.CreateUser;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002CC0C File Offset: 0x0002AE0C
		public bool Update(OA_Goods_StorageType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_StorageType set ");
			stringBuilder.Append("StorTypeName=@StorTypeName,");
			stringBuilder.Append("StorModule=@StorModule,");
			stringBuilder.Append("IsUsed=@IsUsed,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser");
			stringBuilder.Append(" where StorageTypeID=@StorageTypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorTypeName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StorModule", SqlDbType.VarChar, 50),
				new SqlParameter("@IsUsed", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StorageTypeID", SqlDbType.Int, 4)
			};
			array[0].Value = model.StorTypeName;
			array[1].Value = model.StorModule;
			array[2].Value = model.IsUsed;
			array[3].Value = model.CreateTime;
			array[4].Value = model.CreateUser;
			array[5].Value = model.StorageTypeID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0002CD58 File Offset: 0x0002AF58
		public bool Delete(int StorageTypeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageType ");
			stringBuilder.Append(" where StorageTypeID=@StorageTypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageTypeID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageTypeID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
		public bool DeleteList(string StorageTypeIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageType ");
			stringBuilder.Append(" where StorageTypeID in (" + StorageTypeIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0002CE0C File Offset: 0x0002B00C
		public OA_Goods_StorageType GetModel(int StorageTypeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 StorageTypeID,StorTypeName,StorModule,IsUsed,CreateTime,CreateUser from OA_Goods_StorageType ");
			stringBuilder.Append(" where StorageTypeID=@StorageTypeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageTypeID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageTypeID;
			new OA_Goods_StorageType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0002CEAC File Offset: 0x0002B0AC
		public OA_Goods_StorageType DataRowToModel(DataRow row)
		{
			OA_Goods_StorageType oa_Goods_StorageType = new OA_Goods_StorageType();
			if (row != null)
			{
				if (row["StorageTypeID"] != null && row["StorageTypeID"].ToString() != "")
				{
					oa_Goods_StorageType.StorageTypeID = int.Parse(row["StorageTypeID"].ToString());
				}
				if (row["StorTypeName"] != null)
				{
					oa_Goods_StorageType.StorTypeName = row["StorTypeName"].ToString();
				}
				if (row["StorModule"] != null)
				{
					oa_Goods_StorageType.StorModule = row["StorModule"].ToString();
				}
				if (row["IsUsed"] != null && row["IsUsed"].ToString() != "")
				{
					if (row["IsUsed"].ToString() == "1" || row["IsUsed"].ToString().ToLower() == "true")
					{
						oa_Goods_StorageType.IsUsed = true;
					}
					else
					{
						oa_Goods_StorageType.IsUsed = false;
					}
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_StorageType.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_StorageType.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return oa_Goods_StorageType;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0002D054 File Offset: 0x0002B254
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StorageTypeID,StorTypeName,StorModule,IsUsed,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_Goods_StorageType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0002D0B0 File Offset: 0x0002B2B0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" StorageTypeID,StorTypeName,StorModule,IsUsed,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_Goods_StorageType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0002D148 File Offset: 0x0002B348
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_StorageType ");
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

		// Token: 0x06000266 RID: 614 RVA: 0x0002D1A4 File Offset: 0x0002B3A4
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
				stringBuilder.Append("order by T.StorageTypeID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_StorageType T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0002D258 File Offset: 0x0002B458
		public string GetStorageType(string p)
		{
			if (p != null)
			{
				if (p == "1")
				{
					return "增加";
				}
				if (p == "2")
				{
					return "减少";
				}
			}
			return "";
		}
	}
}
