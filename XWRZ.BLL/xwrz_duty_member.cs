using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x02000006 RID: 6
	public class xwrz_duty_member
	{
		// Token: 0x06000022 RID: 34 RVA: 0x000033E4 File Offset: 0x000015E4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_duty_member");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003444 File Offset: 0x00001644
		public bool Add(xwrz_duty_member model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_duty_member(");
			stringBuilder.Append("Id,dutyId,UserId,CName,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@dutyId,@UserId,@CName,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@dutyId", SqlDbType.Int, 8),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.dutyId;
			array[2].Value = model.CName;
			array[3].Value = model.CName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003570 File Offset: 0x00001770
		public bool Update(xwrz_duty_member model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_duty_member set ");
			stringBuilder.Append("dutyId=@dutyId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CName=@CName,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@dutyId", SqlDbType.Int, 8),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.dutyId;
			array[1].Value = model.UserId;
			array[2].Value = model.CName;
			array[3].Value = model.CreateTime;
			array[4].Value = model.CreateUserId;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000036C4 File Offset: 0x000018C4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_duty_member ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000372C File Offset: 0x0000192C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_duty_member ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003778 File Offset: 0x00001978
		public xwrz_duty_member GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,dutyId,UserId,CName,CreateTime,CreateUserId from xwrz_duty_member ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new xwrz_duty_member();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003818 File Offset: 0x00001A18
		public xwrz_duty_member DataRowToModel(DataRow row)
		{
			xwrz_duty_member xwrz_duty_member = new xwrz_duty_member();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_duty_member.Id = new Guid(row["Id"].ToString());
				}
				if (row["dutyId"] != null && row["dutyId"].ToString() != "")
				{
					xwrz_duty_member.dutyId = int.Parse(row["dutyId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					xwrz_duty_member.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CName"] != null)
				{
					xwrz_duty_member.CName = row["CName"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					xwrz_duty_member.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					xwrz_duty_member.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return xwrz_duty_member;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000039B0 File Offset: 0x00001BB0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,dutyId,UserId,CName,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM xwrz_duty_member ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003A0C File Offset: 0x00001C0C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,dutyId,UserId,CName,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM xwrz_duty_member ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003AA4 File Offset: 0x00001CA4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_duty_member ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003B00 File Offset: 0x00001D00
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_duty_member T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003BB4 File Offset: 0x00001DB4
		public bool Save(int Id, string Users, Guid Creator)
		{
			if (Id != 0)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add("delete from xwrz_duty_member where dutyId=" + Id);
				foreach (string input in Users.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					Guid guid;
					if (Guid.TryParse(input, out guid))
					{
						arrayList.Add(string.Format("INSERT INTO [xwrz_duty_member]([ID],[dutyId],[UserId],[Cname],[CreateTime],[CreateUserId]) SELECT\r\n                     '{0}','{1}','{2}',TName,'{3}','{4}' FROM userinfos WHERE UserID='{2}'", new object[]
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
	}
}
