using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000030 RID: 48
	public class ecb_PushUser
	{
		// Token: 0x06000357 RID: 855 RVA: 0x00034328 File Offset: 0x00032528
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

		// Token: 0x06000358 RID: 856 RVA: 0x00034390 File Offset: 0x00032590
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

		// Token: 0x06000359 RID: 857 RVA: 0x000344D8 File Offset: 0x000326D8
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

		// Token: 0x0600035A RID: 858 RVA: 0x00034644 File Offset: 0x00032844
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

		// Token: 0x0600035B RID: 859 RVA: 0x000346C4 File Offset: 0x000328C4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_PushUser ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00034720 File Offset: 0x00032920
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
			ecb_PushUser result;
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

		// Token: 0x0600035D RID: 861 RVA: 0x000347D8 File Offset: 0x000329D8
		public ecb_PushUser DataRowToModel(DataRow row)
		{
			ecb_PushUser ecb_PushUser = new ecb_PushUser();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_PushUser.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_PushUser.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_PushUser.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null)
				{
					ecb_PushUser.UserId = row["UserId"].ToString();
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					ecb_PushUser.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["GradeCode"] != null)
				{
					ecb_PushUser.GradeCode = row["GradeCode"].ToString();
				}
			}
			return ecb_PushUser;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00034974 File Offset: 0x00032B74
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode ");
			stringBuilder.Append(" FROM ecb_PushUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000349DC File Offset: 0x00032BDC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode ");
			stringBuilder.Append(" FROM ecb_PushUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00034A88 File Offset: 0x00032C88
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_PushUser ");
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

		// Token: 0x06000361 RID: 865 RVA: 0x00034AFC File Offset: 0x00032CFC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_PushUser T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00034BC0 File Offset: 0x00032DC0
		public ecb_PushUser GetModelbygrade(string GradeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,UserId,TypeId,GradeCode from ecb_PushUser ");
			stringBuilder.Append(" where GradeCode=@GradeCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 2)
			};
			array[0].Value = GradeCode;
			ecb_PushUser ecb_PushUser = new ecb_PushUser();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_PushUser result;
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
	}
}
