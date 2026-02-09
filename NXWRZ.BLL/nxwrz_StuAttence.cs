using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000012 RID: 18
	public class nxwrz_StuAttence
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_StuAttence");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public bool Add(nxwrz_StuAttence model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_StuAttence(");
			stringBuilder.Append("ID,ClassId,DutyMonthId,LeftCount,Reason,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ClassId,@DutyMonthId,@LeftCount,@Reason,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LeftCount", SqlDbType.Int, 4),
				new SqlParameter("@Reason", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ClassId;
			array[2].Value = model.DutyMonthId;
			array[3].Value = model.LeftCount;
			array[4].Value = model.Reason;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000EB8C File Offset: 0x0000CD8C
		public bool Update(nxwrz_StuAttence model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_StuAttence set ");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("DutyMonthId=@DutyMonthId,");
			stringBuilder.Append("LeftCount=@LeftCount,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LeftCount", SqlDbType.Int, 4),
				new SqlParameter("@Reason", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ClassId;
			array[1].Value = model.DutyMonthId;
			array[2].Value = model.LeftCount;
			array[3].Value = model.Reason;
			array[4].Value = model.CreateTime;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000ED30 File Offset: 0x0000CF30
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_StuAttence ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_StuAttence ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000EE0C File Offset: 0x0000D00C
		public nxwrz_StuAttence GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ClassId,DutyMonthId,LeftCount,Reason,CreateTime,CreateUserId from nxwrz_StuAttence ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			nxwrz_StuAttence nxwrz_StuAttence = new nxwrz_StuAttence();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_StuAttence result;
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

		// Token: 0x060000FB RID: 251 RVA: 0x0000EEC4 File Offset: 0x0000D0C4
		public nxwrz_StuAttence DataRowToModel(DataRow row)
		{
			nxwrz_StuAttence nxwrz_StuAttence = new nxwrz_StuAttence();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					nxwrz_StuAttence.ID = new Guid(row["ID"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_StuAttence.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["DutyMonthId"] != null && row["DutyMonthId"].ToString() != "")
				{
					nxwrz_StuAttence.DutyMonthId = new Guid(row["DutyMonthId"].ToString());
				}
				if (row["LeftCount"] != null && row["LeftCount"].ToString() != "")
				{
					nxwrz_StuAttence.LeftCount = new int?(int.Parse(row["LeftCount"].ToString()));
				}
				if (row["Reason"] != null)
				{
					nxwrz_StuAttence.Reason = row["Reason"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_StuAttence.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					nxwrz_StuAttence.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return nxwrz_StuAttence;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000F100 File Offset: 0x0000D300
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ClassId,DutyMonthId,LeftCount,Reason,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM nxwrz_StuAttence ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000F168 File Offset: 0x0000D368
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ClassId,DutyMonthId,LeftCount,Reason,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM nxwrz_StuAttence ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000F214 File Offset: 0x0000D414
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_StuAttence ");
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

		// Token: 0x060000FF RID: 255 RVA: 0x0000F288 File Offset: 0x0000D488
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_StuAttence T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000F34C File Offset: 0x0000D54C
		public bool ExistsByClass(string dataTime, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_StuAttence");
			stringBuilder.Append(" where CreateTime >=@dataTime AND CreateTime<'" + Convert.ToDateTime(dataTime).AddDays(1.0) + "' and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@dataTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = dataTime;
			array[1].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public nxwrz_StuAttence GetModel(string dataTime, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_StuAttence ");
			stringBuilder.Append(" where CreateTime >=@dataTime AND CreateTime<'" + Convert.ToDateTime(dataTime).AddDays(1.0) + "' and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@dataTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = dataTime;
			array[1].Value = ClassId;
			nxwrz_StuAttence nxwrz_StuAttence = new nxwrz_StuAttence();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_StuAttence result;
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

		// Token: 0x06000102 RID: 258 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		public bool Delete(Guid DutyMonthId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_StuAttence ");
			stringBuilder.Append(" where DutyMonthId=@DutyMonthId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyMonthId;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
