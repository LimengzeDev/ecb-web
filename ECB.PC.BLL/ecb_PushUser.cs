using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000029 RID: 41
	public class ecb_PushUser
	{
		// Token: 0x0600021B RID: 539 RVA: 0x0001EF48 File Offset: 0x0001D148
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_PushUser");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0001EFAC File Offset: 0x0001D1AC
		public bool Add(ecb_PushUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_PushUser(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@UserId,@TypeId,@GradeCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.NVarChar, -1),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.TypeId;
			array[5].Value = model.GradeCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0001F0E8 File Offset: 0x0001D2E8
		public bool Update(ecb_PushUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_PushUser set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("GradeCode=@GradeCode");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.NVarChar, -1),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.TypeId;
			array[4].Value = model.GradeCode;
			array[5].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0001F248 File Offset: 0x0001D448
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_PushUser ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_PushUser ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0001F318 File Offset: 0x0001D518
		public ecb_PushUser GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode from ecb_PushUser ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_PushUser ecb_PushUser = new ecb_PushUser();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_PushUser result;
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

		// Token: 0x06000221 RID: 545 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
		public ecb_PushUser DataRowToModel(DataRow row)
		{
			ecb_PushUser ecb_PushUser = new ecb_PushUser();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_PushUser.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_PushUser.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_PushUser.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["UserId"] != null;
				if (flag5)
				{
					ecb_PushUser.UserId = row["UserId"].ToString();
				}
				bool flag6 = row["TypeId"] != null && row["TypeId"].ToString() != "";
				if (flag6)
				{
					ecb_PushUser.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				bool flag7 = row["GradeCode"] != null;
				if (flag7)
				{
					ecb_PushUser.GradeCode = row["GradeCode"].ToString();
				}
			}
			return ecb_PushUser;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0001F564 File Offset: 0x0001D764
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode ");
			stringBuilder.Append(" FROM ecb_PushUser ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0001F5C8 File Offset: 0x0001D7C8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode ");
			stringBuilder.Append(" FROM ecb_PushUser ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0001F66C File Offset: 0x0001D86C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_PushUser ");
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

		// Token: 0x06000225 RID: 549 RVA: 0x0001F6DC File Offset: 0x0001D8DC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_PushUser T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0001F7A8 File Offset: 0x0001D9A8
		public DataSet GetList(string fileName, string tabName, string strWhere, string order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = order.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" Order By " + order);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0001F844 File Offset: 0x0001DA44
		public bool Delete(string GradeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_PushUser ");
			stringBuilder.Append(" where GradeCode=@GradeCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = GradeCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
