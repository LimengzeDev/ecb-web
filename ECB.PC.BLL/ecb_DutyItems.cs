using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000016 RID: 22
	public class ecb_DutyItems
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00011D30 File Offset: 0x0000FF30
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_DutyItems");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00011D94 File Offset: 0x0000FF94
		public bool Add(ecb_DutyItems model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_DutyItems(");
			stringBuilder.Append("id,ColumnID,ColumnPath,ClassId,ItemName,Num,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@ColumnID,@ColumnPath,@ClassId,@ItemName,@Num,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassId;
			array[4].Value = model.ItemName;
			array[5].Value = model.Num;
			array[6].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00011EFC File Offset: 0x000100FC
		public bool Update(ecb_DutyItems model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_DutyItems set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ItemName=@ItemName,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ClassId;
			array[3].Value = model.ItemName;
			array[4].Value = model.Num;
			array[5].Value = model.OrderId;
			array[6].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00012094 File Offset: 0x00010294
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_DutyItems ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0001210C File Offset: 0x0001030C
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_DutyItems ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00012164 File Offset: 0x00010364
		public ecb_DutyItems GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,ColumnID,ColumnPath,ClassId,ItemName,Num,OrderId from ecb_DutyItems ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			ecb_DutyItems ecb_DutyItems = new ecb_DutyItems();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_DutyItems result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00012214 File Offset: 0x00010414
		public ecb_DutyItems DataRowToModel(DataRow row)
		{
			ecb_DutyItems ecb_DutyItems = new ecb_DutyItems();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null && row["id"].ToString() != "";
				if (flag2)
				{
					ecb_DutyItems.id = new Guid(row["id"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					ecb_DutyItems.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_DutyItems.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag5)
				{
					ecb_DutyItems.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag6 = row["ItemName"] != null;
				if (flag6)
				{
					ecb_DutyItems.ItemName = row["ItemName"].ToString();
				}
				bool flag7 = row["Num"] != null && row["Num"].ToString() != "";
				if (flag7)
				{
					ecb_DutyItems.Num = new int?(int.Parse(row["Num"].ToString()));
				}
				bool flag8 = row["OrderId"] != null && row["OrderId"].ToString() != "";
				if (flag8)
				{
					ecb_DutyItems.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
			}
			return ecb_DutyItems;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00012428 File Offset: 0x00010628
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ColumnID,ColumnPath,ClassId,ItemName,Num,OrderId ");
			stringBuilder.Append(" FROM ecb_DutyItems ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001248C File Offset: 0x0001068C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ColumnID,ColumnPath,ClassId,ItemName,Num,OrderId ");
			stringBuilder.Append(" FROM ecb_DutyItems ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00012530 File Offset: 0x00010730
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_DutyItems ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000125A0 File Offset: 0x000107A0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_DutyItems T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0001266C File Offset: 0x0001086C
		public bool DeleteByClassId(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_DutyItems ");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
