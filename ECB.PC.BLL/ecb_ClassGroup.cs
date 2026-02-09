using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200000D RID: 13
	public class ecb_ClassGroup
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassGroup");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000B234 File Offset: 0x00009434
		public bool Add(ecb_ClassGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ClassGroup(");
			stringBuilder.Append("ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@GroupName,@ClassId,@OrderId,@CreateDate,@CreateUserId,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.GroupName;
			array[2].Value = model.ClassId;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000B3BC File Offset: 0x000095BC
		public bool Update(ecb_ClassGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ClassGroup set ");
			stringBuilder.Append("GroupName=@GroupName,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.GroupName;
			array[1].Value = model.ClassId;
			array[2].Value = model.OrderId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000B584 File Offset: 0x00009784
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroup ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000B5FC File Offset: 0x000097FC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroup ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000B654 File Offset: 0x00009854
		public ecb_ClassGroup GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath from ecb_ClassGroup ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ClassGroup ecb_ClassGroup = new ecb_ClassGroup();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ClassGroup result;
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

		// Token: 0x0600009F RID: 159 RVA: 0x0000B704 File Offset: 0x00009904
		public ecb_ClassGroup DataRowToModel(DataRow row)
		{
			ecb_ClassGroup ecb_ClassGroup = new ecb_ClassGroup();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ClassGroup.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["GroupName"] != null;
				if (flag3)
				{
					ecb_ClassGroup.GroupName = row["GroupName"].ToString();
				}
				bool flag4 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag4)
				{
					ecb_ClassGroup.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag5 = row["OrderId"] != null && row["OrderId"].ToString() != "";
				if (flag5)
				{
					ecb_ClassGroup.OrderId = int.Parse(row["OrderId"].ToString());
				}
				bool flag6 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag6)
				{
					ecb_ClassGroup.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag7 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag7)
				{
					ecb_ClassGroup.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag8 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag8)
				{
					ecb_ClassGroup.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag9 = row["ColumnPath"] != null;
				if (flag9)
				{
					ecb_ClassGroup.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassGroup;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000B958 File Offset: 0x00009B58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroup ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroup ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000BA60 File Offset: 0x00009C60
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassGroup ");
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

		// Token: 0x060000A3 RID: 163 RVA: 0x0000BAD0 File Offset: 0x00009CD0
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassGroup T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public bool ExistsByClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ClassGroup");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000BC00 File Offset: 0x00009E00
		public bool DeleteGroup(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroup ");
			stringBuilder.Append(" where ID=@ID ");
			stringBuilder.Append(" delete from ecb_ClassGroupConfig ");
			stringBuilder.Append("  where GroupId=@ID ");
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
