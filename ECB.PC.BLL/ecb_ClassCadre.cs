using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000B RID: 11
	public class ecb_ClassCadre
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00009A88 File Offset: 0x00007C88
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassCadre");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00009AEC File Offset: 0x00007CEC
		public int GetMaxOrderId(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MAX(OrderId) from ecb_ClassCadre");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			bool flag = single == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00009B68 File Offset: 0x00007D68
		public bool Add(ecb_ClassCadre model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ClassCadre(");
			stringBuilder.Append("ID,CadreName,Remark,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath,ClassId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@CadreName,@Remark,@OrderId,@CreateDate,@CreateUserId,@ColumnId,@ColumnPath,@ClassId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CadreName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CadreName;
			array[2].Value = model.Remark;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00009D10 File Offset: 0x00007F10
		public bool Update(ecb_ClassCadre model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ClassCadre set ");
			stringBuilder.Append("CadreName=@CadreName,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CadreName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CadreName;
			array[1].Value = model.Remark;
			array[2].Value = model.OrderId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ClassId;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00009F04 File Offset: 0x00008104
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadre ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00009F7C File Offset: 0x0000817C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadre ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00009FD4 File Offset: 0x000081D4
		public ecb_ClassCadre GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,CadreName,Remark,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath,ClassId from ecb_ClassCadre ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ClassCadre ecb_ClassCadre = new ecb_ClassCadre();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassCadre result;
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

		// Token: 0x06000082 RID: 130 RVA: 0x0000A084 File Offset: 0x00008284
		public ecb_ClassCadre DataRowToModel(DataRow row)
		{
			ecb_ClassCadre ecb_ClassCadre = new ecb_ClassCadre();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ClassCadre.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["CadreName"] != null;
				if (flag3)
				{
					ecb_ClassCadre.CadreName = row["CadreName"].ToString();
				}
				bool flag4 = row["Remark"] != null;
				if (flag4)
				{
					ecb_ClassCadre.Remark = row["Remark"].ToString();
				}
				bool flag5 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag5)
				{
					ecb_ClassCadre.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag6 = row["OrderId"] != null && row["OrderId"].ToString() != "";
				if (flag6)
				{
					ecb_ClassCadre.OrderId = int.Parse(row["OrderId"].ToString());
				}
				bool flag7 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag7)
				{
					ecb_ClassCadre.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag8 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag8)
				{
					ecb_ClassCadre.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag9 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag9)
				{
					ecb_ClassCadre.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag10 = row["ColumnPath"] != null;
				if (flag10)
				{
					ecb_ClassCadre.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassCadre;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000A304 File Offset: 0x00008504
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,CadreName,Remark,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath,ClassId ");
			stringBuilder.Append(" FROM ecb_ClassCadre ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000A368 File Offset: 0x00008568
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,CadreName,Remark,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath,ClassId ");
			stringBuilder.Append(" FROM ecb_ClassCadre ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000A40C File Offset: 0x0000860C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassCadre ");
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

		// Token: 0x06000086 RID: 134 RVA: 0x0000A47C File Offset: 0x0000867C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassCadre T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000A548 File Offset: 0x00008748
		public bool ExistsByClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassCadre");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000A5AC File Offset: 0x000087AC
		public bool ExistsByName(string CadreName, int ColumnId, Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassCadre");
			stringBuilder.Append(" where CadreName=@CadreName and ColumnId=@ColumnId and ID!=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CadreName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CadreName;
			array[1].Value = ColumnId;
			array[2].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000A64C File Offset: 0x0000884C
		public bool DeleteCadre(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassCadre ");
			stringBuilder.Append(" where ID=@ID ");
			stringBuilder.Append(" delete from ecb_ClassCadreConfig ");
			stringBuilder.Append("  where cadreId=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
