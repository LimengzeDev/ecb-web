using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000011 RID: 17
	public class OA_Finance_TravelInfo
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000D718 File Offset: 0x0000B918
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("TravelInfoID", "OA_Finance_TravelInfo");
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000D72C File Offset: 0x0000B92C
		public bool Exists(int TravelInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Finance_TravelInfo");
			stringBuilder.Append(" where TravelInfoID=@TravelInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelInfoID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000D78C File Offset: 0x0000B98C
		public int Add(OA_Finance_TravelInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Finance_TravelInfo(");
			stringBuilder.Append("TravelID,TravelInfoPlace,TravelInfoTime,TravelInfoMoney,TravelInfoUsedFor,CreateUser,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TravelID,@TravelInfoPlace,@TravelInfoTime,@TravelInfoMoney,@TravelInfoUsedFor,@CreateUser,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelID", SqlDbType.Int, 4),
				new SqlParameter("@TravelInfoPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@TravelInfoTime", SqlDbType.DateTime),
				new SqlParameter("@TravelInfoMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@TravelInfoUsedFor", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TravelID;
			array[1].Value = model.TravelInfoPlace;
			array[2].Value = model.TravelInfoTime;
			array[3].Value = model.TravelInfoMoney;
			array[4].Value = model.TravelInfoUsedFor;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		public bool Update(OA_Finance_TravelInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Finance_TravelInfo set ");
			stringBuilder.Append("TravelID=@TravelID,");
			stringBuilder.Append("TravelInfoPlace=@TravelInfoPlace,");
			stringBuilder.Append("TravelInfoTime=@TravelInfoTime,");
			stringBuilder.Append("TravelInfoMoney=@TravelInfoMoney,");
			stringBuilder.Append("TravelInfoUsedFor=@TravelInfoUsedFor,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where TravelInfoID=@TravelInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelID", SqlDbType.Int, 4),
				new SqlParameter("@TravelInfoPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@TravelInfoTime", SqlDbType.DateTime),
				new SqlParameter("@TravelInfoMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@TravelInfoUsedFor", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TravelInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TravelID;
			array[1].Value = model.TravelInfoPlace;
			array[2].Value = model.TravelInfoTime;
			array[3].Value = model.TravelInfoMoney;
			array[4].Value = model.TravelInfoUsedFor;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.TravelInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000DA90 File Offset: 0x0000BC90
		public bool Delete(int TravelInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_TravelInfo ");
			stringBuilder.Append(" where TravelInfoID=@TravelInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelInfoID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		public bool DeleteList(string TravelInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_TravelInfo ");
			stringBuilder.Append(" where TravelInfoID in (" + TravelInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000DB44 File Offset: 0x0000BD44
		public OA_Finance_TravelInfo GetModel(int TravelInfoID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TravelInfoID,TravelID,TravelInfoPlace,TravelInfoTime,TravelInfoMoney,TravelInfoUsedFor,CreateUser,CreateTime from OA_Finance_TravelInfo ");
			stringBuilder.Append(" where TravelInfoID=@TravelInfoID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelInfoID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelInfoID;
			new OA_Finance_TravelInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		public OA_Finance_TravelInfo DataRowToModel(DataRow row)
		{
			OA_Finance_TravelInfo oa_Finance_TravelInfo = new OA_Finance_TravelInfo();
			if (row != null)
			{
				if (row["TravelInfoID"] != null && row["TravelInfoID"].ToString() != "")
				{
					oa_Finance_TravelInfo.TravelInfoID = int.Parse(row["TravelInfoID"].ToString());
				}
				if (row["TravelID"] != null && row["TravelID"].ToString() != "")
				{
					oa_Finance_TravelInfo.TravelID = new int?(int.Parse(row["TravelID"].ToString()));
				}
				if (row["TravelInfoPlace"] != null)
				{
					oa_Finance_TravelInfo.TravelInfoPlace = row["TravelInfoPlace"].ToString();
				}
				if (row["TravelInfoTime"] != null && row["TravelInfoTime"].ToString() != "")
				{
					oa_Finance_TravelInfo.TravelInfoTime = new DateTime?(DateTime.Parse(row["TravelInfoTime"].ToString()));
				}
				if (row["TravelInfoMoney"] != null && row["TravelInfoMoney"].ToString() != "")
				{
					oa_Finance_TravelInfo.TravelInfoMoney = new decimal?(decimal.Parse(row["TravelInfoMoney"].ToString()));
				}
				if (row["TravelInfoUsedFor"] != null)
				{
					oa_Finance_TravelInfo.TravelInfoUsedFor = row["TravelInfoUsedFor"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Finance_TravelInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Finance_TravelInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_Finance_TravelInfo;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TravelInfoID,TravelID,TravelInfoPlace,TravelInfoTime,TravelInfoMoney,TravelInfoUsedFor,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Finance_TravelInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000DE4C File Offset: 0x0000C04C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TravelInfoID,TravelID,TravelInfoPlace,TravelInfoTime,TravelInfoMoney,TravelInfoUsedFor,CreateUser,CreateTime ");
			stringBuilder.Append(" FROM OA_Finance_TravelInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000DEE4 File Offset: 0x0000C0E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Finance_TravelInfo ");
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

		// Token: 0x060000C0 RID: 192 RVA: 0x0000DF40 File Offset: 0x0000C140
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
				stringBuilder.Append("order by T.TravelInfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Finance_TravelInfo T ");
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
