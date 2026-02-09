using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class ecb_iccard_bind
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00005544 File Offset: 0x00003744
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

		// Token: 0x06000048 RID: 72 RVA: 0x000055A8 File Offset: 0x000037A8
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

		// Token: 0x06000049 RID: 73 RVA: 0x00005720 File Offset: 0x00003920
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

		// Token: 0x0600004A RID: 74 RVA: 0x000058C8 File Offset: 0x00003AC8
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

		// Token: 0x0600004B RID: 75 RVA: 0x00005944 File Offset: 0x00003B44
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

		// Token: 0x0600004C RID: 76 RVA: 0x000059C4 File Offset: 0x00003BC4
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

		// Token: 0x0600004D RID: 77 RVA: 0x00005A80 File Offset: 0x00003C80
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

		// Token: 0x0600004E RID: 78 RVA: 0x00005C34 File Offset: 0x00003E34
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

		// Token: 0x0600004F RID: 79 RVA: 0x00005C9C File Offset: 0x00003E9C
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

		// Token: 0x06000050 RID: 80 RVA: 0x00005D20 File Offset: 0x00003F20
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

		// Token: 0x06000051 RID: 81 RVA: 0x00005D88 File Offset: 0x00003F88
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

		// Token: 0x06000052 RID: 82 RVA: 0x00005DFC File Offset: 0x00003FFC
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

		// Token: 0x06000053 RID: 83 RVA: 0x00005F18 File Offset: 0x00004118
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
