using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000038 RID: 56
	public class ecb_SchoolStarsType
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0003A0CC File Offset: 0x000382CC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolStarsType");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0003A134 File Offset: 0x00038334
		public bool Add(ecb_SchoolStarsType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_SchoolStarsType(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,Name,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@Name,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = (model.ID = Guid.NewGuid());
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0003A268 File Offset: 0x00038468
		public bool Update(ecb_SchoolStarsType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_SchoolStarsType set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.OrderId;
			array[4].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0003A3A8 File Offset: 0x000385A8
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolStarsType ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0003A428 File Offset: 0x00038628
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolStarsType ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0003A484 File Offset: 0x00038684
		public ecb_SchoolStarsType GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,Name,OrderId from ecb_SchoolStarsType ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_SchoolStarsType ecb_SchoolStarsType = new ecb_SchoolStarsType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_SchoolStarsType result;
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

		// Token: 0x060003D0 RID: 976 RVA: 0x0003A53C File Offset: 0x0003873C
		public ecb_SchoolStarsType DataRowToModel(DataRow row)
		{
			ecb_SchoolStarsType ecb_SchoolStarsType = new ecb_SchoolStarsType();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_SchoolStarsType.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_SchoolStarsType.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_SchoolStarsType.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					ecb_SchoolStarsType.Name = row["Name"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					ecb_SchoolStarsType.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return ecb_SchoolStarsType;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0003A6A8 File Offset: 0x000388A8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,Name,OrderId ");
			stringBuilder.Append(" FROM ecb_SchoolStarsType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0003A710 File Offset: 0x00038910
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,Name,OrderId ");
			stringBuilder.Append(" FROM ecb_SchoolStarsType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0003A7BC File Offset: 0x000389BC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolStarsType ");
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

		// Token: 0x060003D4 RID: 980 RVA: 0x0003A830 File Offset: 0x00038A30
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
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolStarsType T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0003A8F4 File Offset: 0x00038AF4
		public bool Exists(int columnId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolStarsType");
			stringBuilder.Append(" where ColumnId=@ColumnId and Name=@Name ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = name;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
