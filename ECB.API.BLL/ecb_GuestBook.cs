using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000021 RID: 33
	public class ecb_GuestBook
	{
		// Token: 0x06000234 RID: 564 RVA: 0x000241A0 File Offset: 0x000223A0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_GuestBook");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00024208 File Offset: 0x00022408
		public bool Add(ecb_GuestBook model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_GuestBook(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,SendUserId,ReceiveUserId,Content,SendTime,MsgType,TimeSpan)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@SendUserId,@ReceiveUserId,@Content,@SendTime,@MsgType,@TimeSpan)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiveUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@MsgType", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SendUserId;
			array[4].Value = model.ReceiveUserId;
			array[5].Value = model.Content;
			array[6].Value = model.SendTime;
			array[7].Value = model.TimeSpan;
			array[8].Value = model.MsgType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000243C4 File Offset: 0x000225C4
		public bool Update(ecb_GuestBook model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_GuestBook set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SendUserId=@SendUserId,");
			stringBuilder.Append("ReceiveUserId=@ReceiveUserId,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("SendTime=@SendTime,");
			stringBuilder.Append("MsgType=@MsgType,");
			stringBuilder.Append("TimeSpan=@TimeSpan");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@SendUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiveUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@MsgType", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SendUserId;
			array[3].Value = model.ReceiveUserId;
			array[4].Value = model.Content;
			array[5].Value = model.SendTime;
			array[6].Value = model.MsgType;
			array[7].Value = model.ID;
			array[8].Value = model.TimeSpan;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000245C8 File Offset: 0x000227C8
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GuestBook ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00024648 File Offset: 0x00022848
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_GuestBook ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000246A4 File Offset: 0x000228A4
		public ecb_GuestBook GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_GuestBook ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_GuestBook ecb_GuestBook = new ecb_GuestBook();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_GuestBook result;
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

		// Token: 0x0600023A RID: 570 RVA: 0x0002475C File Offset: 0x0002295C
		public ecb_GuestBook DataRowToModel(DataRow row)
		{
			ecb_GuestBook ecb_GuestBook = new ecb_GuestBook();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_GuestBook.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_GuestBook.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_GuestBook.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SendUserId"] != null && row["SendUserId"].ToString() != "")
				{
					ecb_GuestBook.SendUserId = new Guid(row["SendUserId"].ToString());
				}
				if (row["ReceiveUserId"] != null && row["ReceiveUserId"].ToString() != "")
				{
					ecb_GuestBook.ReceiveUserId = new Guid(row["ReceiveUserId"].ToString());
				}
				if (row["Content"] != null)
				{
					ecb_GuestBook.Content = row["Content"].ToString();
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					ecb_GuestBook.SendTime = (DateTime)row["SendTime"];
				}
				if (row["MsgType"] != null && row["MsgType"].ToString() != "")
				{
					ecb_GuestBook.MsgType = int.Parse(row["MsgType"].ToString());
				}
				if (row["TimeSpan"] != null && row["TimeSpan"].ToString() != "")
				{
					ecb_GuestBook.TimeSpan = int.Parse(row["TimeSpan"].ToString());
				}
			}
			return ecb_GuestBook;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00024A04 File Offset: 0x00022C04
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_GuestBook ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00024A6C File Offset: 0x00022C6C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_GuestBook ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00024B18 File Offset: 0x00022D18
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_GuestBook ");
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

		// Token: 0x0600023E RID: 574 RVA: 0x00024B8C File Offset: 0x00022D8C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_GuestBook T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00024C50 File Offset: 0x00022E50
		public DataSet GetPreList(int count, Guid userId, Guid guestId, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select top " + count + " a.*,b.CName SendUserName,c.CName ReceiveUserName ");
			stringBuilder.AppendLine("from ecb_GuestBook a left join aspnet_Membership b on a.SendUserId=b.UserId left join aspnet_Membership c on a.ReceiveUserId=c.UserId ");
			stringBuilder.AppendLine("where (a.SendUserId=@UserId or a.ReceiveUserId=@UserId) and SendTime<=@EndTime and ID<>@GuestId ");
			stringBuilder.Append("order by a.SendTime desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GuestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = userId;
			array[1].Value = guestId;
			array[2].Value = EndTime;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00024D1C File Offset: 0x00022F1C
		public DataSet GetAfterList(int count, Guid userId, Guid guestId, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (count > 0)
			{
				stringBuilder.AppendLine("select top " + count + " ");
			}
			else
			{
				stringBuilder.AppendLine("select ");
			}
			stringBuilder.AppendLine("a.*,b.CName SendUserName,c.CName ReceiveUserName ");
			stringBuilder.AppendLine("from ecb_GuestBook a left join aspnet_Membership b on a.SendUserId=b.UserId left join aspnet_Membership c on a.ReceiveUserId=c.UserId ");
			stringBuilder.AppendLine("where (a.SendUserId=@UserId or a.ReceiveUserId=@UserId) and SendTime>=@EndTime and ID<>@GuestId ");
			stringBuilder.Append("order by a.SendTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GuestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = userId;
			array[1].Value = guestId;
			array[2].Value = EndTime;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00024E18 File Offset: 0x00023018
		public DataSet GetList(Guid userId, DateTime begin, DateTime end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select a.*,b.CName SendUserName,c.CName ReceiveUserName ");
			stringBuilder.AppendLine("from ecb_GuestBook a left join aspnet_Membership b on a.SendUserId=b.UserId left join aspnet_Membership c on a.ReceiveUserId=c.UserId ");
			stringBuilder.AppendLine("where (a.SendUserId=@UserId or a.ReceiveUserId=@UserId) and SendTime>@BeginTime and SendTime<@EndTime ");
			stringBuilder.Append("order by a.SendTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = userId;
			array[1].Value = begin;
			array[2].Value = end;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00024ED0 File Offset: 0x000230D0
		public DataSet GetPreListWithReceiveUser(int count, Guid userId, string ReceiveUserId, Guid guestId, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select top " + count + " a.*,b.CName SendUserName,c.CName ReceiveUserName ");
			stringBuilder.AppendLine("from ecb_GuestBook a left join aspnet_Membership b on a.SendUserId=b.UserId left join aspnet_Membership c on a.ReceiveUserId=c.UserId ");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"where ((a.SendUserId='",
				userId,
				"' and a.ReceiveUserId in ",
				ReceiveUserId,
				") or (a.SendUserId in  ",
				ReceiveUserId,
				" and a.ReceiveUserId='",
				userId,
				"')) and SendTime<='",
				EndTime.ToString("yyyy-MM-dd HH:mm:ss.fff"),
				"' and ID<> '",
				guestId,
				"' "
			}));
			stringBuilder.Append("order by a.SendTime desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00024FAC File Offset: 0x000231AC
		public DataSet GetAfterListWithReceiveUser(int count, Guid userId, string ReceiveUserId, Guid guestId, DateTime EndTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (count > 0)
			{
				stringBuilder.AppendLine("select top " + count + " ");
			}
			else
			{
				stringBuilder.AppendLine("select ");
			}
			stringBuilder.AppendLine("a.*,b.CName SendUserName,c.CName ReceiveUserName ");
			stringBuilder.AppendLine("from ecb_GuestBook a left join aspnet_Membership b on a.SendUserId=b.UserId left join aspnet_Membership c on a.ReceiveUserId=c.UserId ");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"where ((a.SendUserId='",
				userId,
				"' and a.ReceiveUserId in ",
				ReceiveUserId,
				") or (a.SendUserId in  ",
				ReceiveUserId,
				" and a.ReceiveUserId='",
				userId,
				"')) and SendTime>='",
				EndTime.ToString("yyyy-MM-dd HH:mm:ss.fff"),
				"' and ID<> '",
				guestId,
				"' "
			}));
			stringBuilder.Append("order by a.SendTime ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
