using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000036 RID: 54
	public class UserInfo_ChangeRecords
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x00041338 File Offset: 0x00040338
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from UserInfo_ChangeRecords");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000413A0 File Offset: 0x000403A0
		public bool Add(UserInfo_ChangeRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into UserInfo_ChangeRecords(");
			stringBuilder.Append("ID,UserID,BeginTime,EndTime,DanWei,Comments)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@UserID,@BeginTime,@EndTime,@DanWei,@Comments)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@DanWei", SqlDbType.NVarChar, 255),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserID;
			array[2].Value = model.BeginTime;
			array[3].Value = model.EndTime;
			array[4].Value = model.DanWei;
			array[5].Value = model.Comments;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x000414EC File Offset: 0x000404EC
		public bool Update(UserInfo_ChangeRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update UserInfo_ChangeRecords set ");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("DanWei=@DanWei,");
			stringBuilder.Append("Comments=@Comments");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@DanWei", SqlDbType.NVarChar, 255),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.BeginTime;
			array[2].Value = model.EndTime;
			array[3].Value = model.DanWei;
			array[4].Value = model.Comments;
			array[5].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0004165C File Offset: 0x0004065C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfo_ChangeRecords ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000416DC File Offset: 0x000406DC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfo_ChangeRecords ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00041738 File Offset: 0x00040738
		public UserInfo_ChangeRecords GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,UserID,BeginTime,EndTime,DanWei,Comments from UserInfo_ChangeRecords ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			UserInfo_ChangeRecords userInfo_ChangeRecords = new UserInfo_ChangeRecords();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			UserInfo_ChangeRecords result;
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

		// Token: 0x060002BE RID: 702 RVA: 0x000417F0 File Offset: 0x000407F0
		public UserInfo_ChangeRecords DataRowToModel(DataRow row)
		{
			UserInfo_ChangeRecords userInfo_ChangeRecords = new UserInfo_ChangeRecords();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					userInfo_ChangeRecords.ID = new Guid(row["ID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					userInfo_ChangeRecords.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					userInfo_ChangeRecords.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					userInfo_ChangeRecords.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["DanWei"] != null)
				{
					userInfo_ChangeRecords.DanWei = row["DanWei"].ToString();
				}
				if (row["Comments"] != null)
				{
					userInfo_ChangeRecords.Comments = row["Comments"].ToString();
				}
			}
			return userInfo_ChangeRecords;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000419B8 File Offset: 0x000409B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,UserID,BeginTime,EndTime,DanWei,Comments ");
			stringBuilder.Append(" FROM UserInfo_ChangeRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00041A20 File Offset: 0x00040A20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,UserID,BeginTime,EndTime,DanWei,Comments ");
			stringBuilder.Append(" FROM UserInfo_ChangeRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00041ACC File Offset: 0x00040ACC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserInfo_ChangeRecords ");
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

		// Token: 0x060002C2 RID: 706 RVA: 0x00041B40 File Offset: 0x00040B40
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
			stringBuilder.Append(")AS Row, T.*  from UserInfo_ChangeRecords T ");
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
