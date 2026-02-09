using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200002E RID: 46
	public class Ecb_PraiseType
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00032BF8 File Offset: 0x00030DF8
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Ecb_PraiseType");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00032C60 File Offset: 0x00030E60
		public bool Add(Ecb_PraiseType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Ecb_PraiseType(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@ParentId,@Name,@ImgPath,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ParentId;
			array[4].Value = model.Name;
			array[5].Value = model.ImgPath;
			array[6].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00032DD4 File Offset: 0x00030FD4
		public bool Update(Ecb_PraiseType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Ecb_PraiseType set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ImgPath=@ImgPath,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ParentId;
			array[3].Value = model.Name;
			array[4].Value = model.ImgPath;
			array[5].Value = model.OrderId;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00032F78 File Offset: 0x00031178
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Ecb_PraiseType ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00032FF8 File Offset: 0x000311F8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Ecb_PraiseType ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00033054 File Offset: 0x00031254
		public Ecb_PraiseType GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId from Ecb_PraiseType ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			Ecb_PraiseType ecb_PraiseType = new Ecb_PraiseType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Ecb_PraiseType result;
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

		// Token: 0x0600033D RID: 829 RVA: 0x0003310C File Offset: 0x0003130C
		public Ecb_PraiseType DataRowToModel(DataRow row)
		{
			Ecb_PraiseType ecb_PraiseType = new Ecb_PraiseType();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_PraiseType.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_PraiseType.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_PraiseType.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					ecb_PraiseType.ParentId = new Guid(row["ParentId"].ToString());
				}
				if (row["Name"] != null)
				{
					ecb_PraiseType.Name = row["Name"].ToString();
				}
				if (row["ImgPath"] != null)
				{
					ecb_PraiseType.ImgPath = row["ImgPath"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					ecb_PraiseType.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return ecb_PraiseType;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000332F4 File Offset: 0x000314F4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId ");
			stringBuilder.Append(" FROM Ecb_PraiseType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0003335C File Offset: 0x0003155C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId ");
			stringBuilder.Append(" FROM Ecb_PraiseType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00033408 File Offset: 0x00031608
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Ecb_PraiseType ");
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

		// Token: 0x06000341 RID: 833 RVA: 0x0003347C File Offset: 0x0003167C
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
			stringBuilder.Append(")AS Row, T.*  from Ecb_PraiseType T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00033540 File Offset: 0x00031740
		public DataSet GetListbyParentId(int ColumnId, Guid ParentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId ");
			stringBuilder.Append(" FROM Ecb_PraiseType ");
			stringBuilder.Append(" where ColumnId=@ColumnId and ParentId=@ParentId ");
			stringBuilder.Append("ORDER BY OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ColumnId;
			array[1].Value = ParentId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000335DC File Offset: 0x000317DC
		public int GetMaxorder(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT MAX(OrderId) FROM Ecb_PraiseType ");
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

		// Token: 0x06000344 RID: 836 RVA: 0x00033650 File Offset: 0x00031850
		public bool Del(Guid ID)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Ecb_PraiseType ");
			stringBuilder.Append(" where ID=@ID ");
			arrayList.Add(stringBuilder.ToString());
			arrayList.Add("delete from ecb_Praise where TypeId=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x000336F0 File Offset: 0x000318F0
		public bool Existsbyname(int ColoumnId, Guid ID, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Ecb_PraiseType");
			stringBuilder.Append(" where ColumnId =@ColumnId and ID !=@ID  and Name =@Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			array[1].Value = name;
			array[2].Value = ColoumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
