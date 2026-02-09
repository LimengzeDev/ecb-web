using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000063 RID: 99
	public class nxwrz_duty_users
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x00063D08 File Offset: 0x00061F08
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

		// Token: 0x0600069D RID: 1693 RVA: 0x00063D70 File Offset: 0x00061F70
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

		// Token: 0x0600069E RID: 1694 RVA: 0x00063EA0 File Offset: 0x000620A0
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

		// Token: 0x0600069F RID: 1695 RVA: 0x00063FE8 File Offset: 0x000621E8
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

		// Token: 0x060006A0 RID: 1696 RVA: 0x00064068 File Offset: 0x00062268
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_duty_users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000640C4 File Offset: 0x000622C4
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

		// Token: 0x060006A2 RID: 1698 RVA: 0x0006417C File Offset: 0x0006237C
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

		// Token: 0x060006A3 RID: 1699 RVA: 0x00064338 File Offset: 0x00062538
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select A.*,B.CName ");
			stringBuilder.Append(" FROM nxwrz_duty_users a left join aspnet_Membership b on a.UserId=B.UserId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000643A0 File Offset: 0x000625A0
		public DataSet GetallList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select A.*,B.CName,c.ID StudentId,b.Photo,c.Photo as stuphoto  ");
			stringBuilder.Append(" FROM nxwrz_duty_users a left join aspnet_Membership b on a.UserId=B.UserId LEFT JOIN dbo.JC_StudentInfos c ON a.UserId=c.ID");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00064408 File Offset: 0x00062608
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

		// Token: 0x060006A6 RID: 1702 RVA: 0x000644B4 File Offset: 0x000626B4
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

		// Token: 0x060006A7 RID: 1703 RVA: 0x00064528 File Offset: 0x00062728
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

		// Token: 0x060006A8 RID: 1704 RVA: 0x000645EC File Offset: 0x000627EC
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

		// Token: 0x060006A9 RID: 1705 RVA: 0x000646F8 File Offset: 0x000628F8
		public bool teacherSave(Guid Id, string Users, Guid Creator)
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
						if (this.Exists(Id, guid))
						{
							this.Delete(Id, guid, "");
						}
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

		// Token: 0x060006AA RID: 1706 RVA: 0x0006480C File Offset: 0x00062A0C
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

		// Token: 0x060006AB RID: 1707 RVA: 0x00064870 File Offset: 0x00062A70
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

		// Token: 0x060006AC RID: 1708 RVA: 0x0006490C File Offset: 0x00062B0C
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

		// Token: 0x060006AD RID: 1709 RVA: 0x000649A8 File Offset: 0x00062BA8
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

		// Token: 0x060006AE RID: 1710 RVA: 0x00064A58 File Offset: 0x00062C58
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

		// Token: 0x060006AF RID: 1711 RVA: 0x00064B08 File Offset: 0x00062D08
		public DataSet GetDutyGrade(Guid UserId, DateTime time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select b.*,c.ID GradeId,c.GradeName from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid left join JC_GradeInfos c on a.GradeId=c.ID where b.id is not null and b.UserId='",
				UserId,
				"' and a.StartTime <= '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00064B7C File Offset: 0x00062D7C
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

		// Token: 0x060006B1 RID: 1713 RVA: 0x00064BDC File Offset: 0x00062DDC
		public DataSet GetAllDutyClass(int columnid, DateTime time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select distinct c.ID ClassId,c.ClassName,c.OrderId  from nxwrz_dutys a  left join JC_ClassInfos c on a.GradeId=c.GradeId where a.ColumnId=",
				columnid,
				" and a.StartTime <= '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) AND c.ClassTypeCode<>4 and  TermId=(select TOP 1 ID from JC_TermInfos where  SchoolColumnId='",
				columnid,
				"' and IsCurrentTerm=1) order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00064C64 File Offset: 0x00062E64
		public DataSet GetDutyClass(Guid UserId, DateTime time, string columnid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select distinct c.ID ClassId,c.ClassName,c.OrderId  from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid left join JC_ClassInfos c on a.GradeId=c.GradeId where b.id is not null and b.UserId='",
				UserId,
				"' and a.StartTime <= '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) AND c.ClassTypeCode<>4 and  a.TermId=(select TOP 1 ID from JC_TermInfos where  SchoolColumnId='",
				columnid,
				"' and IsCurrentTerm=1) order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00064CE4 File Offset: 0x00062EE4
		public bool Delete(Guid DutyId, Guid UserId, string CreateUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_duty_users ");
			stringBuilder.Append(" where DutyId=@DutyId and UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyId;
			array[1].Value = UserId;
			if (CreateUserId != "")
			{
				stringBuilder.Append("and CreateUserId='" + CreateUserId + "' ");
			}
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00064DB0 File Offset: 0x00062FB0
		public bool Exists(Guid dutyId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_duty_users");
			stringBuilder.Append(" where DutyId=@DutyId AND UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = dutyId;
			array[1].Value = userId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00064E38 File Offset: 0x00063038
		public DataSet GetDutyClass(Guid UserId, DateTime time, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select c.ID ClassId,c.ClassName from nxwrz_dutys a left join nxwrz_duty_users b \r\n            on a.id = b.dutyid left join JC_ClassInfos c on a.GradeId=c.GradeId where b.id is not null and b.UserId='",
				UserId,
				"' and a.StartTime <= '",
				time,
				"' and '",
				time,
				"' < DATEADD(DAY,1,a.EndTime) AND a.GradeId='",
				GradeId,
				"' order by c.OrderId"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
