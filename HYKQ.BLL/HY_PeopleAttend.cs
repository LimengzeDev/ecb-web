using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using HYKQ.Model;
using YunEdu.DBUtility;

namespace HYKQ.BLL
{
	// Token: 0x02000004 RID: 4
	public class HY_PeopleAttend
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00005228 File Offset: 0x00003428
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_PeopleAttend");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005290 File Offset: 0x00003490
		public bool Add(HY_PeopleAttend model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into HY_PeopleAttend(");
			stringBuilder.Append("Id,MeetingId,UserId,Name)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MeetingId,@UserId,@Name)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MeetingId;
			array[2].Value = model.UserId;
			array[3].Value = model.Name;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005398 File Offset: 0x00003598
		public bool Update(HY_PeopleAttend model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update HY_PeopleAttend set ");
			stringBuilder.Append("MeetingId=@MeetingId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Name=@Name");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MeetingId;
			array[1].Value = model.UserId;
			array[2].Value = model.Name;
			array[3].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000054AC File Offset: 0x000036AC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_PeopleAttend ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000552C File Offset: 0x0000372C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_PeopleAttend ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005588 File Offset: 0x00003788
		public HY_PeopleAttend GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MeetingId,UserId,Name from HY_PeopleAttend ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			HY_PeopleAttend hy_PeopleAttend = new HY_PeopleAttend();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_PeopleAttend result;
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

		// Token: 0x06000024 RID: 36 RVA: 0x00005640 File Offset: 0x00003840
		public HY_PeopleAttend DataRowToModel(DataRow row)
		{
			HY_PeopleAttend hy_PeopleAttend = new HY_PeopleAttend();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					hy_PeopleAttend.Id = new Guid(row["Id"].ToString());
				}
				if (row["MeetingId"] != null && row["MeetingId"].ToString() != "")
				{
					hy_PeopleAttend.MeetingId = new Guid(row["MeetingId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					hy_PeopleAttend.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Name"] != null)
				{
					hy_PeopleAttend.Name = row["Name"].ToString();
				}
			}
			return hy_PeopleAttend;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00005784 File Offset: 0x00003984
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from (select a.Id,a.MeetingId,a.UserId,Name,[SignIn],[SignInTime],[SignInStatus],[SignOut],[SignOutTime],[SignOutStatus],c.Mobile ");
			stringBuilder.Append(" FROM HY_PeopleAttend a left join HY_PeopleSign b  on a.MeetingId=b.MeetingId and a.UserId=b.UserId left join WX_Users c on a.UserId=c.UserId)x");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere + " order by Name");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000057F0 File Offset: 0x000039F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MeetingId,UserId,Name ");
			stringBuilder.Append(" FROM HY_PeopleAttend ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000589C File Offset: 0x00003A9C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM HY_PeopleAttend ");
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

		// Token: 0x06000028 RID: 40 RVA: 0x00005910 File Offset: 0x00003B10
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
			stringBuilder.Append(")AS Row, T.*  from HY_PeopleAttend T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
