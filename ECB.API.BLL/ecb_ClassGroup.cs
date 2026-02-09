using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000015 RID: 21
	public class ecb_ClassGroup
	{
		// Token: 0x06000185 RID: 389 RVA: 0x0001ACD8 File Offset: 0x00018ED8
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

		// Token: 0x06000186 RID: 390 RVA: 0x0001AD40 File Offset: 0x00018F40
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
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

		// Token: 0x06000187 RID: 391 RVA: 0x0001AED4 File Offset: 0x000190D4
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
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

		// Token: 0x06000188 RID: 392 RVA: 0x0001B0A4 File Offset: 0x000192A4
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

		// Token: 0x06000189 RID: 393 RVA: 0x0001B124 File Offset: 0x00019324
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroup ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001B180 File Offset: 0x00019380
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
			ecb_ClassGroup result;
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

		// Token: 0x0600018B RID: 395 RVA: 0x0001B238 File Offset: 0x00019438
		public ecb_ClassGroup DataRowToModel(DataRow row)
		{
			ecb_ClassGroup ecb_ClassGroup = new ecb_ClassGroup();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_ClassGroup.ID = new Guid(row["ID"].ToString());
				}
				if (row["GroupName"] != null)
				{
					ecb_ClassGroup.GroupName = row["GroupName"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_ClassGroup.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					ecb_ClassGroup.OrderId = int.Parse(row["OrderId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					ecb_ClassGroup.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					ecb_ClassGroup.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_ClassGroup.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_ClassGroup.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return ecb_ClassGroup;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001B494 File Offset: 0x00019694
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001B4FC File Offset: 0x000196FC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,GroupName,ClassId,OrderId,CreateDate,CreateUserId,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM ecb_ClassGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001B5A8 File Offset: 0x000197A8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ClassGroup ");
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

		// Token: 0x0600018F RID: 399 RVA: 0x0001B61C File Offset: 0x0001981C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ClassGroup T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001B6E0 File Offset: 0x000198E0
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

		// Token: 0x06000191 RID: 401 RVA: 0x0001B748 File Offset: 0x00019948
		public bool DeleteGroup(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ClassGroup ");
			stringBuilder.Append(" where ID=@ID ");
			stringBuilder.Append(" delete from ecb_ClassGrouAPIonfig ");
			stringBuilder.Append("  where GroupId=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0001B7E0 File Offset: 0x000199E0
		public DataSet ExistsGroupList(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select 1 from ecb_ClassGroup where ClassId='" + ClassId + "' ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001B81C File Offset: 0x00019A1C
		public DataSet GetClassGroupList(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.StudentId,b.ID as ConfigId,c.StudentName,c.Photo,case when b.StudentId is not null then 1 else 0 end as HaveData from ecb_ClassGroup a left join ecb_ClassGroupConfig b on a.ID=b.GroupId and b.Type=1 ");
			stringBuilder.Append(" left join JC_StudentInfos c on b.StudentId=c.ID ");
			stringBuilder.Append(" where a.ClassId='" + ClassId + "' ");
			stringBuilder.Append(" order by HaveData desc,a.OrderId,b.StudentId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
