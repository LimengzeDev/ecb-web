using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class ecb_iccard_bind
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00016838 File Offset: 0x00014A38
		public bool Exists(string CardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_iccard_bind]");
			stringBuilder.Append(" where CardNo=@CardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500)
			};
			array[0].Value = CardNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001689C File Offset: 0x00014A9C
		public bool Add(ecb_iccard_bind model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [ecb_iccard_bind] (");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,CardNo,UpdateTime,UpdateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@CardNo,@UpdateTime,@UpdateUser)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.CardNo;
			array[5].Value = model.UpdateTime;
			array[6].Value = model.UpdateUser;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00016A08 File Offset: 0x00014C08
		public bool Update(ecb_iccard_bind model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [ecb_iccard_bind] set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CardNo=@CardNo,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("UpdateUser=@UpdateUser");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.CardNo;
			array[4].Value = model.UpdateTime;
			array[5].Value = model.UpdateUser;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00016BA4 File Offset: 0x00014DA4
		public bool Delete(string CardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [ecb_iccard_bind] ");
			stringBuilder.Append(" where CardNo=@CardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500)
			};
			array[0].Value = CardNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00016C1C File Offset: 0x00014E1C
		public bool Delete(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [ecb_iccard_bind] ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00016C94 File Offset: 0x00014E94
		public ecb_iccard_bind GetModel(string CardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,CardNo,UpdateTime,UpdateUser ");
			stringBuilder.Append(" FROM [ecb_iccard_bind] ");
			stringBuilder.Append(" where CardNo=@CardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500)
			};
			array[0].Value = CardNo;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_iccard_bind result;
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

		// Token: 0x0600017A RID: 378 RVA: 0x00016D48 File Offset: 0x00014F48
		public ecb_iccard_bind DataRowToModel(DataRow row)
		{
			ecb_iccard_bind ecb_iccard_bind = new ecb_iccard_bind();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null;
				if (flag2)
				{
					ecb_iccard_bind.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_iccard_bind.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_iccard_bind.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["UserId"] != null;
				if (flag5)
				{
					ecb_iccard_bind.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag6 = row["CardNo"] != null;
				if (flag6)
				{
					ecb_iccard_bind.CardNo = row["CardNo"].ToString();
				}
				bool flag7 = row["UpdateTime"] != null && row["UpdateTime"].ToString() != "";
				if (flag7)
				{
					ecb_iccard_bind.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				bool flag8 = row["UpdateUser"] != null;
				if (flag8)
				{
					ecb_iccard_bind.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
			}
			return ecb_iccard_bind;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00016F00 File Offset: 0x00015100
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_iccard_bind] ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00016F64 File Offset: 0x00015164
		public bool Exists(string CardNo, Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_iccard_bind]");
			stringBuilder.Append(" where CardNo=@CardNo and Id!=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CardNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = CardNo;
			array[1].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00016FE4 File Offset: 0x000151E4
		public bool ExistsUser(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_iccard_bind]");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00017048 File Offset: 0x00015248
		public DataSet GetCName(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [aspnet_Membership] ");
			stringBuilder.Append(" where UserId=@UserId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000170B8 File Offset: 0x000152B8
		public DataSet List(string strWhere, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER ( ");
			stringBuilder.Append(" ORDER BY shenfn,CardNo )AS Row,T.* FROM(");
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append("SELECT a.ColumnId,ClassID,c.GradeId,DeptId, CardNo,UpdateTime,CName , ISNULL(ClassName, DeptName) _name,CASE WHEN c.ID IS NOT  NULL THEN '学生' ELSE '教师' END 'shenfn' FROM ecb_iccard_bind a ");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership b ON a.UserId = b.UserId ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_StudentInfos c ON a.UserId = c.ID ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos d ON d.ID = c.ClassID ");
			stringBuilder.Append(" LEFT JOIN JC_TeacherDept e ON b.UserName = e.TeacherNo ");
			stringBuilder.Append(" LEFT JOIN JC_Department f ON e.DeptId = f.ID where b.UserId is not null");
			stringBuilder.Append(" ) A ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" )T ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1} ", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000171AC File Offset: 0x000153AC
		public DataSet List(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append("SELECT a.ColumnId,ClassID,c.GradeId,DeptId, CardNo,UpdateTime,CName , ISNULL(ClassName, DeptName) _name,CASE WHEN c.ID IS NOT  NULL THEN '学生' ELSE '教师' END 'shenfn' FROM ecb_iccard_bind a ");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership b ON a.UserId = b.UserId ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_StudentInfos c ON a.UserId = c.ID ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos d ON d.ID = c.ClassID ");
			stringBuilder.Append(" LEFT JOIN JC_TeacherDept e ON b.UserName = e.TeacherNo ");
			stringBuilder.Append(" LEFT JOIN JC_Department f ON e.DeptId = f.ID where b.UserId is not null");
			stringBuilder.Append(" ) A ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00017258 File Offset: 0x00015458
		public DataSet ExportList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select  CName ,CardNo,_name from (");
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append("SELECT a.ColumnId,ClassID,c.GradeId,DeptId, CardNo,UpdateTime,CName , ISNULL(ClassName, DeptName) _name,CASE WHEN c.ID IS NOT  NULL THEN '学生' ELSE '教师' END 'shenfn' FROM ecb_iccard_bind a ");
			stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership b ON a.UserId = b.UserId ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_StudentInfos c ON a.UserId = c.ID ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_ClassInfos d ON d.ID = c.ClassID ");
			stringBuilder.Append(" LEFT JOIN JC_TeacherDept e ON b.UserName = e.TeacherNo ");
			stringBuilder.Append(" LEFT JOIN JC_Department f ON e.DeptId = f.ID where b.UserId is not null");
			stringBuilder.Append(" ) A ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) B order by _name,CName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
