using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000027 RID: 39
	public class Ecb_PraiseType
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0001D978 File Offset: 0x0001BB78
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

		// Token: 0x060001FE RID: 510 RVA: 0x0001D9DC File Offset: 0x0001BBDC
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

		// Token: 0x060001FF RID: 511 RVA: 0x0001DB40 File Offset: 0x0001BD40
		public bool UP_Add(Ecb_PraiseType model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@row", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.Name;
			array[2].Value = model.ParentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ImgPath;
			array[6].Value = ParameterDirection.Output;
			string storedProcName = "UP_Ecb_PraiseType_ADD";
			IDataParameter[] parameters = array;
			object obj = DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001DC78 File Offset: 0x0001BE78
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

		// Token: 0x06000201 RID: 513 RVA: 0x0001DE10 File Offset: 0x0001C010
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

		// Token: 0x06000202 RID: 514 RVA: 0x0001DE88 File Offset: 0x0001C088
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Ecb_PraiseType ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001DEE0 File Offset: 0x0001C0E0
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			Ecb_PraiseType result;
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

		// Token: 0x06000204 RID: 516 RVA: 0x0001DF90 File Offset: 0x0001C190
		public Ecb_PraiseType DataRowToModel(DataRow row)
		{
			Ecb_PraiseType ecb_PraiseType = new Ecb_PraiseType();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_PraiseType.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_PraiseType.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_PraiseType.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ParentId"] != null && row["ParentId"].ToString() != "";
				if (flag5)
				{
					ecb_PraiseType.ParentId = new Guid(row["ParentId"].ToString());
				}
				bool flag6 = row["Name"] != null;
				if (flag6)
				{
					ecb_PraiseType.Name = row["Name"].ToString();
				}
				bool flag7 = row["ImgPath"] != null;
				if (flag7)
				{
					ecb_PraiseType.ImgPath = row["ImgPath"].ToString();
				}
				bool flag8 = row["OrderId"] != null && row["OrderId"].ToString() != "";
				if (flag8)
				{
					ecb_PraiseType.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return ecb_PraiseType;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0001E174 File Offset: 0x0001C374
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId ");
			stringBuilder.Append(" FROM Ecb_PraiseType ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId ");
			stringBuilder.Append(" FROM Ecb_PraiseType ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0001E27C File Offset: 0x0001C47C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Ecb_PraiseType ");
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

		// Token: 0x06000208 RID: 520 RVA: 0x0001E2EC File Offset: 0x0001C4EC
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
			stringBuilder.Append(")AS Row, T.*  from Ecb_PraiseType T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0001E3B8 File Offset: 0x0001C5B8
		public Ecb_PraiseType GetParentModel(Guid ParentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,ParentId,Name,ImgPath,OrderId from Ecb_PraiseType ");
			stringBuilder.Append(" where ParentId=@ParentId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ParentId;
			Ecb_PraiseType ecb_PraiseType = new Ecb_PraiseType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			Ecb_PraiseType result;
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

		// Token: 0x0600020A RID: 522 RVA: 0x0001E468 File Offset: 0x0001C668
		public bool ExistsbyBname(int columnId, string Name, Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Ecb_PraiseType");
			stringBuilder.Append(" where ColumnId=@ColumnId and Name=@Name and Id!=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = columnId;
			array[1].Value = Name;
			array[2].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0001E508 File Offset: 0x0001C708
		public object MoveUp(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_Ecb_PraiseType_moveup";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0001E544 File Offset: 0x0001C744
		public object MoveDown(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_Ecb_PraiseType_movedown";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}
	}
}
