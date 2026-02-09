using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000009 RID: 9
	public class sh_users
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00007FE8 File Offset: 0x000061E8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_users");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00008050 File Offset: 0x00006250
		public bool Add(sh_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into sh_users(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RoomId,@UserId,@IsLeader)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsLeader", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RoomId;
			array[4].Value = model.UserId;
			array[5].Value = model.IsLeader;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000081A0 File Offset: 0x000063A0
		public bool Update(sh_users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update sh_users set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("IsLeader=@IsLeader");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsLeader", SqlDbType.Bit, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RoomId;
			array[3].Value = model.UserId;
			array[4].Value = model.IsLeader;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00008314 File Offset: 0x00006514
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sh_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00008394 File Offset: 0x00006594
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sh_users ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000083F0 File Offset: 0x000065F0
		public sh_users GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader from sh_users ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			sh_users sh_users = new sh_users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_users result;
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

		// Token: 0x06000062 RID: 98 RVA: 0x000084A8 File Offset: 0x000066A8
		public sh_users DataRowToModel(DataRow row)
		{
			sh_users sh_users = new sh_users();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sh_users.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sh_users.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sh_users.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					sh_users.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sh_users.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["IsLeader"] != null && row["IsLeader"].ToString() != "")
				{
					if (row["IsLeader"].ToString() == "1" || row["IsLeader"].ToString().ToLower() == "true")
					{
						sh_users.IsLeader = true;
					}
					else
					{
						sh_users.IsLeader = false;
					}
				}
			}
			return sh_users;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000086CC File Offset: 0x000068CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader ");
			stringBuilder.Append(" FROM sh_users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008734 File Offset: 0x00006934
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader ");
			stringBuilder.Append(" FROM sh_users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000087E0 File Offset: 0x000069E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_users ");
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

		// Token: 0x06000066 RID: 102 RVA: 0x00008854 File Offset: 0x00006A54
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
			stringBuilder.Append(")AS Row, T.*  from sh_users T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008918 File Offset: 0x00006B18
		public DataSet GetList(string character, Guid roomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (character == "1")
			{
				stringBuilder.Append("select a.*,b.StudentName CName,c.ClassName other");
				stringBuilder.Append(" FROM dbo.sh_users a LEFT JOIN dbo.JC_StudentInfos b ON a.UserId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON b.ClassID=c.ID where RoomId='" + roomId + "'");
			}
			else
			{
				stringBuilder.Append("SELECT a.*,b.TName CName,b.UserNo other FROM dbo.sh_users a LEFT JOIN dbo.UserInfos b ON a.UserId=b.UserID where RoomId='" + roomId + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008998 File Offset: 0x00006B98
		public bool UserExists(Guid userId, Guid roomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_users");
			stringBuilder.Append(" where UserId=@UserId and RoomId<>@RoomId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			array[1].Value = roomId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008A20 File Offset: 0x00006C20
		public bool UserExists(Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_users");
			stringBuilder.Append(" where UserId=@UserId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
