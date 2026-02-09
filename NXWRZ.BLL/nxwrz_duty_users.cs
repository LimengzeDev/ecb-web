using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000007 RID: 7
	public class nxwrz_duty_users
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00005D38 File Offset: 0x00003F38
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_duty_users");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005DA0 File Offset: 0x00003FA0
		public bool Add(nxwrz_duty_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_duty_users(");
			stringBuilder.Append("Id,DutyId,UserId,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@DutyId,@UserId,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.DutyId;
			array[2].Value = model.UserId;
			array[3].Value = model.CreateTime;
			array[4].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005ED0 File Offset: 0x000040D0
		public bool Update(nxwrz_duty_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_duty_users set ");
			stringBuilder.Append("DutyId=@DutyId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.DutyId;
			array[1].Value = model.UserId;
			array[2].Value = model.CreateTime;
			array[3].Value = model.CreateUserId;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006018 File Offset: 0x00004218
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_duty_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006098 File Offset: 0x00004298
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_duty_users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000060F4 File Offset: 0x000042F4
		public nxwrz_duty_users GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,DutyId,UserId,CreateTime,CreateUserId from nxwrz_duty_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_duty_users nxwrz_duty_users = new nxwrz_duty_users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_duty_users result;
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

		// Token: 0x06000055 RID: 85 RVA: 0x000061AC File Offset: 0x000043AC
		public nxwrz_duty_users DataRowToModel(DataRow row)
		{
			nxwrz_duty_users nxwrz_duty_users = new nxwrz_duty_users();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_duty_users.Id = new Guid(row["Id"].ToString());
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					nxwrz_duty_users.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_duty_users.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_duty_users.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					nxwrz_duty_users.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return nxwrz_duty_users;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006368 File Offset: 0x00004568
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select A.*,B.CName,c.StudentCode ");
			stringBuilder.Append(" FROM nxwrz_duty_users a left join aspnet_Membership b on a.UserId=B.UserId LEFT JOIN dbo.JC_StudentInfos c ON a.UserId=c.ID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000063D0 File Offset: 0x000045D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,DutyId,UserId,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM nxwrz_duty_users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000647C File Offset: 0x0000467C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_duty_users ");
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

		// Token: 0x06000059 RID: 89 RVA: 0x000064F0 File Offset: 0x000046F0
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from nxwrz_duty_users T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000065B4 File Offset: 0x000047B4
		public bool Save(Guid Id, string Users, Guid Creator)
		{
			if (Id != Guid.Empty)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add("delete from nxwrz_duty_users where dutyId='" + Id + "'");
				foreach (string input in Users.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					Guid guid;
					if (Guid.TryParse(input, out guid))
					{
						arrayList.Add(string.Format("INSERT INTO [nxwrz_duty_users]([ID],[dutyId],[UserId],[CreateTime],[CreateUserId]) values (\r\n                     '{0}','{1}','{2}','{3}','{4}') ", new object[]
						{
							Guid.NewGuid(),
							Id,
							guid,
							DateTime.Now,
							Creator
						}));
					}
				}
				if (DbHelperSQL.ExecuteSqlTran(arrayList, null) > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000066C0 File Offset: 0x000048C0
		public bool SaveStudent(Guid Id, string Users, Guid Creator)
		{
			if (Id != Guid.Empty)
			{
				ArrayList arrayList = new ArrayList();
				foreach (string input in Users.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					Guid guid;
					if (Guid.TryParse(input, out guid))
					{
						arrayList.Add(string.Format("INSERT INTO [nxwrz_duty_users]([ID],[dutyId],[UserId],[CreateTime],[CreateUserId]) values (\r\n                     '{0}','{1}','{2}','{3}','{4}') ", new object[]
						{
							Guid.NewGuid(),
							Id,
							guid,
							DateTime.Now,
							Creator
						}));
					}
				}
				if (DbHelperSQL.ExecuteSqlTran(arrayList, null) > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000067B0 File Offset: 0x000049B0
		public DataSet GetDutyUsers(DateTime time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.* from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid where a.StartTime < '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) and b.id is not null"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00006814 File Offset: 0x00004A14
		public nxwrz_duty_users GetDutyId(DateTime time, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.* from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid where a.StartTime < '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) and b.id is not null and b.UserId='",
				UserId,
				"'"
			}));
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			DataRow row = dataSet.Tables[0].Rows[0];
			return this.DataRowToModel(row);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000068B0 File Offset: 0x00004AB0
		public bool ExsitAuth(DateTime time, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.* from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid where a.StartTime < '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) and b.id is not null and b.UserId='",
				UserId,
				"'"
			}));
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			return dataSet.Tables[0].Rows.Count > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000694C File Offset: 0x00004B4C
		public nxwrz_duty_users GetGradeDutyId(DateTime time, Guid GradeId, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.* from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid where a.StartTime < '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) and b.id is not null and a.GradeId='",
				GradeId,
				"' and b.UserId='",
				UserId,
				"'"
			}));
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			DataRow row = dataSet.Tables[0].Rows[0];
			return this.DataRowToModel(row);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000069FC File Offset: 0x00004BFC
		public bool ExsitAuth(DateTime time, Guid GradeId, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.* from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid where a.StartTime < '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) and b.id is not null and a.GradeId='",
				GradeId,
				"' and b.UserId='",
				UserId,
				"'"
			}));
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			return dataSet.Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006AAC File Offset: 0x00004CAC
		public DataSet GetDutyGrade(int ColumnId, Guid UserId, DateTime time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.*,c.ID GradeId,c.GradeName from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid left join JC_GradeInfos c on a.GradeId=c.ID where b.id is not null and b.UserId='",
				UserId,
				"' and a.ColumnId=",
				ColumnId,
				" and a.StartTime <= '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006B34 File Offset: 0x00004D34
		public DataSet GetDutyGrade(int ColumnId, string SchoolYear)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select distinct c.ID GradeId,c.GradeName,c.OrderId from nxwrz_dutys a left join JC_GradeInfos c on a.GradeId=c.ID where c.ID is not NULL and a.ColumnId=",
				ColumnId,
				" and c.SchoolYear='",
				SchoolYear,
				"' order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
