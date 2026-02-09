using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class ecb_iccard_bind
	{
		// Token: 0x06000245 RID: 581 RVA: 0x000250BC File Offset: 0x000232BC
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

		// Token: 0x06000246 RID: 582 RVA: 0x00025120 File Offset: 0x00023320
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

		// Token: 0x06000247 RID: 583 RVA: 0x00025298 File Offset: 0x00023498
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

		// Token: 0x06000248 RID: 584 RVA: 0x00025440 File Offset: 0x00023640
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

		// Token: 0x06000249 RID: 585 RVA: 0x000254BC File Offset: 0x000236BC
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

		// Token: 0x0600024A RID: 586 RVA: 0x0002553C File Offset: 0x0002373C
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
			ecb_iccard_bind result;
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

		// Token: 0x0600024B RID: 587 RVA: 0x000255F8 File Offset: 0x000237F8
		public ecb_iccard_bind DataRowToModel(DataRow row)
		{
			ecb_iccard_bind ecb_iccard_bind = new ecb_iccard_bind();
			if (row != null)
			{
				if (row["Id"] != null)
				{
					ecb_iccard_bind.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_iccard_bind.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_iccard_bind.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null)
				{
					ecb_iccard_bind.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CardNo"] != null)
				{
					ecb_iccard_bind.CardNo = row["CardNo"].ToString();
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					ecb_iccard_bind.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["UpdateUser"] != null)
				{
					ecb_iccard_bind.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
			}
			return ecb_iccard_bind;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000257AC File Offset: 0x000239AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_iccard_bind] ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00025814 File Offset: 0x00023A14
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

		// Token: 0x0600024E RID: 590 RVA: 0x00025898 File Offset: 0x00023A98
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

		// Token: 0x0600024F RID: 591 RVA: 0x00025900 File Offset: 0x00023B00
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

		// Token: 0x06000250 RID: 592 RVA: 0x00025974 File Offset: 0x00023B74
		public DataSet List(string strWhere, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER ( ");
			stringBuilder.Append(" ORDER BY Dep DESC )AS Row,T.* FROM(");
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append(" SELECT CardNo,UpdateTime,b.CName UpdateUser,b.TeacherNo,c.TName,d.StudentName, ");
			stringBuilder.Append(" CASE WHEN c.UserNo is null and d.StudentCode is not null THEN '学生' WHEN c.UserNo is not null and d.StudentCode is null THEN '教师' END AS Position, ");
			stringBuilder.Append(" CASE WHEN c.UserNo is null and d.StudentCode is not null THEN (SELECT ClassName FROM JC_ClassInfos WHERE ID=d.ClassID) ");
			stringBuilder.Append(" WHEN c.UserNo is not null and d.StudentCode is null THEN (SELECT STUFF((SELECT ',' + CAST(y.DeptName AS VARCHAR) FROM JC_TeacherDept x LEFT JOIN JC_Department y ON x.DeptId=y.ID WHERE x.TeacherNo=b.TeacherNo FOR XML PATH('')),1,1,'')) ");
			stringBuilder.Append(" END AS Dep ");
			stringBuilder.Append(" FROM ecb_iccard_bind a ");
			stringBuilder.Append(" LEFT JOIN aspnet_Membership b ON a.UserId=b.UserID ");
			stringBuilder.Append(" LEFT JOIN UserInfos c ON a.UserId=c.UserId ");
			stringBuilder.Append(" LEFT JOIN JC_StudentInfos d ON a.UserId=d.ID ");
			stringBuilder.Append(" ) A ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" )T ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1} ", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00025A90 File Offset: 0x00023C90
		public DataSet List(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append(" SELECT CardNo,UpdateTime,b.CName UpdateUser,b.TeacherNo,c.TName,d.StudentName, ");
			stringBuilder.Append(" CASE WHEN c.UserNo is null and d.StudentCode is not null THEN '学生' WHEN c.UserNo is not null and d.StudentCode is null THEN '教师' END AS Position, ");
			stringBuilder.Append(" CASE WHEN c.UserNo is null and d.StudentCode is not null THEN (SELECT ClassName FROM JC_ClassInfos WHERE ID=d.ClassID) ");
			stringBuilder.Append(" WHEN c.UserNo is not null and d.StudentCode is null THEN (SELECT STUFF((SELECT ',' + CAST(y.DeptName AS VARCHAR) FROM JC_TeacherDept x LEFT JOIN JC_Department y ON x.DeptId=y.ID WHERE x.TeacherNo=b.TeacherNo FOR XML PATH('')),1,1,'')) ");
			stringBuilder.Append(" END AS Dep ");
			stringBuilder.Append(" FROM ecb_iccard_bind a ");
			stringBuilder.Append(" LEFT JOIN aspnet_Membership b ON a.UserId=b.UserID ");
			stringBuilder.Append(" LEFT JOIN UserInfos c ON a.UserId=c.UserId ");
			stringBuilder.Append(" LEFT JOIN JC_StudentInfos d ON a.UserId=d.ID ");
			stringBuilder.Append(" ) A ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
