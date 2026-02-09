using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000052 RID: 82
	public class xy_scan
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x0003F908 File Offset: 0x0003DB08
		public bool Exists(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_scan");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0003F96C File Offset: 0x0003DB6C
		public bool Add(xy_scan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_scan(");
			stringBuilder.Append("sid,user_id,token,stype,s_time,c_time,isok,memo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@sid,@user_id,@token,@stype,@s_time,@c_time,@isok,@memo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.user_id;
			array[2].Value = model.token;
			array[3].Value = model.stype;
			array[4].Value = model.s_time;
			array[5].Value = model.c_time;
			array[6].Value = model.isok;
			array[7].Value = model.memo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0003FAEC File Offset: 0x0003DCEC
		public bool Update(xy_scan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_scan set ");
			stringBuilder.Append("user_id=@user_id,");
			stringBuilder.Append("token=@token,");
			stringBuilder.Append("stype=@stype,");
			stringBuilder.Append("s_time=@s_time,");
			stringBuilder.Append("c_time=@c_time,");
			stringBuilder.Append("isok=@isok,");
			stringBuilder.Append("memo=@memo");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.user_id;
			array[1].Value = model.token;
			array[2].Value = model.stype;
			array[3].Value = model.s_time;
			array[4].Value = model.c_time;
			array[5].Value = model.isok;
			array[6].Value = model.memo;
			array[7].Value = model.sid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0003FCA8 File Offset: 0x0003DEA8
		public bool Delete(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_scan ");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0003FD20 File Offset: 0x0003DF20
		public bool DeleteList(string sidlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_scan ");
			stringBuilder.Append(" where sid in (" + sidlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0003FD78 File Offset: 0x0003DF78
		public xy_scan GetModel(Guid sid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 sid,user_id,token,stype,s_time,c_time,isok,memo from xy_scan ");
			stringBuilder.Append(" where sid=@sid ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = sid;
			xy_scan xy_scan = new xy_scan();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			xy_scan result;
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

		// Token: 0x0600046E RID: 1134 RVA: 0x0003FE28 File Offset: 0x0003E028
		public xy_scan DataRowToModel(DataRow row)
		{
			xy_scan xy_scan = new xy_scan();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["sid"] != null && row["sid"].ToString() != "";
				if (flag2)
				{
					xy_scan.sid = new Guid(row["sid"].ToString());
				}
				bool flag3 = row["user_id"] != null && row["user_id"].ToString() != "";
				if (flag3)
				{
					xy_scan.user_id = new Guid(row["user_id"].ToString());
				}
				bool flag4 = row["token"] != null;
				if (flag4)
				{
					xy_scan.token = row["token"].ToString();
				}
				bool flag5 = row["stype"] != null;
				if (flag5)
				{
					xy_scan.stype = row["stype"].ToString();
				}
				bool flag6 = row["s_time"] != null && row["s_time"].ToString() != "";
				if (flag6)
				{
					xy_scan.s_time = new DateTime?(DateTime.Parse(row["s_time"].ToString()));
				}
				bool flag7 = row["c_time"] != null && row["c_time"].ToString() != "";
				if (flag7)
				{
					xy_scan.c_time = new DateTime?(DateTime.Parse(row["c_time"].ToString()));
				}
				bool flag8 = row["isok"] != null && row["isok"].ToString() != "";
				if (flag8)
				{
					xy_scan.isok = new int?(int.Parse(row["isok"].ToString()));
				}
				bool flag9 = row["memo"] != null;
				if (flag9)
				{
					xy_scan.memo = row["memo"].ToString();
				}
			}
			return xy_scan;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00040068 File Offset: 0x0003E268
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select sid,user_id,token,stype,s_time,c_time,isok,memo ");
			stringBuilder.Append(" FROM xy_scan ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000400CC File Offset: 0x0003E2CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" sid,user_id,token,stype,s_time,c_time,isok,memo ");
			stringBuilder.Append(" FROM xy_scan ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00040170 File Offset: 0x0003E370
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_scan ");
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

		// Token: 0x06000472 RID: 1138 RVA: 0x000401E0 File Offset: 0x0003E3E0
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
				stringBuilder.Append("order by T.sid desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_scan T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
