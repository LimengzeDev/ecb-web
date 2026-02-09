using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000028 RID: 40
	public class ecb_ProminentTeacher
	{
		// Token: 0x0600020E RID: 526 RVA: 0x0001E580 File Offset: 0x0001C780
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_ProminentTeacher");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0001E5E4 File Offset: 0x0001C7E4
		public bool Add(ecb_ProminentTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_ProminentTeacher(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@TeacherID,@TeacherName,@CreateUserId,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherName", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TeacherID;
			array[4].Value = model.TeacherName;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0001E74C File Offset: 0x0001C94C
		public bool Update(ecb_ProminentTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_ProminentTeacher set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherID=@TeacherID,");
			stringBuilder.Append("TeacherName=@TeacherName,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherName", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TeacherID;
			array[3].Value = model.TeacherName;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001E960 File Offset: 0x0001CB60
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0001E9B8 File Offset: 0x0001CBB8
		public ecb_ProminentTeacher GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime from ecb_ProminentTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_ProminentTeacher ecb_ProminentTeacher = new ecb_ProminentTeacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_ProminentTeacher result;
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

		// Token: 0x06000214 RID: 532 RVA: 0x0001EA68 File Offset: 0x0001CC68
		public ecb_ProminentTeacher DataRowToModel(DataRow row)
		{
			ecb_ProminentTeacher ecb_ProminentTeacher = new ecb_ProminentTeacher();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_ProminentTeacher.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_ProminentTeacher.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_ProminentTeacher.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TeacherID"] != null && row["TeacherID"].ToString() != "";
				if (flag5)
				{
					ecb_ProminentTeacher.TeacherID = new Guid(row["TeacherID"].ToString());
				}
				bool flag6 = row["TeacherName"] != null;
				if (flag6)
				{
					ecb_ProminentTeacher.TeacherName = row["TeacherName"].ToString();
				}
				bool flag7 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag7)
				{
					ecb_ProminentTeacher.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag8 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag8)
				{
					ecb_ProminentTeacher.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_ProminentTeacher;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0001EC6C File Offset: 0x0001CE6C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_ProminentTeacher ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0001ECD0 File Offset: 0x0001CED0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,TeacherID,TeacherName,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_ProminentTeacher ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0001ED74 File Offset: 0x0001CF74
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_ProminentTeacher ");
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

		// Token: 0x06000218 RID: 536 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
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
			stringBuilder.Append(")AS Row, T.*  from ecb_ProminentTeacher T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		public bool Delete(int ColumnId, Guid TeacherID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_ProminentTeacher ");
			stringBuilder.Append(" where TeacherID=@TeacherID and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = TeacherID;
			array[1].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
