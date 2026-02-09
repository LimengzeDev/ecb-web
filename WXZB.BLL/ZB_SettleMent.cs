using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000018 RID: 24
	public class ZB_SettleMent
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000171CC File Offset: 0x000153CC
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("SettleMentId", "ZB_SettleMent");
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000171F0 File Offset: 0x000153F0
		public bool Exists(int SettleMentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_SettleMent");
			stringBuilder.Append(" where SettleMentId=@SettleMentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SettleMentId", SqlDbType.Int, 4)
			};
			array[0].Value = SettleMentId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00017254 File Offset: 0x00015454
		public int Add(ZB_SettleMent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_SettleMent(");
			stringBuilder.Append("MaintainId,TotalMoney,ExamineUser,IsExamine,ExamineIdea,ExamineTime,IsSettlement,SettlementTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MaintainId,@TotalMoney,@ExamineUser,@IsExamine,@ExamineIdea,@ExamineTime,@IsSettlement,@SettlementTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TotalMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@ExamineUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsExamine", SqlDbType.Bit, 1),
				new SqlParameter("@ExamineIdea", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamineTime", SqlDbType.DateTime),
				new SqlParameter("@IsSettlement", SqlDbType.Bit, 1),
				new SqlParameter("@SettlementTime", SqlDbType.DateTime)
			};
			array[0].Value = model.MaintainId;
			array[1].Value = model.TotalMoney;
			array[2].Value = model.ExamineUser;
			array[3].Value = model.IsExamine;
			array[4].Value = model.ExamineIdea;
			array[5].Value = model.ExamineTime;
			array[6].Value = model.IsSettlement;
			array[7].Value = model.SettlementTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000142 RID: 322 RVA: 0x000173FC File Offset: 0x000155FC
		public bool Update(ZB_SettleMent model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_SettleMent set ");
			stringBuilder.Append("MaintainId=@MaintainId,");
			stringBuilder.Append("TotalMoney=@TotalMoney,");
			stringBuilder.Append("ExamineUser=@ExamineUser,");
			stringBuilder.Append("IsExamine=@IsExamine,");
			stringBuilder.Append("ExamineIdea=@ExamineIdea,");
			stringBuilder.Append("ExamineTime=@ExamineTime,");
			stringBuilder.Append("IsSettlement=@IsSettlement,");
			stringBuilder.Append("SettlementTime=@SettlementTime");
			stringBuilder.Append(" where SettleMentId=@SettleMentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TotalMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@ExamineUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsExamine", SqlDbType.Bit, 1),
				new SqlParameter("@ExamineIdea", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExamineTime", SqlDbType.DateTime),
				new SqlParameter("@IsSettlement", SqlDbType.Bit, 1),
				new SqlParameter("@SettlementTime", SqlDbType.DateTime),
				new SqlParameter("@SettleMentId", SqlDbType.Int, 4)
			};
			array[0].Value = model.MaintainId;
			array[1].Value = model.TotalMoney;
			array[2].Value = model.ExamineUser;
			array[3].Value = model.IsExamine;
			array[4].Value = model.ExamineIdea;
			array[5].Value = model.ExamineTime;
			array[6].Value = model.IsSettlement;
			array[7].Value = model.SettlementTime;
			array[8].Value = model.SettleMentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00017600 File Offset: 0x00015800
		public bool Delete(int SettleMentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_SettleMent ");
			stringBuilder.Append(" where SettleMentId=@SettleMentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SettleMentId", SqlDbType.Int, 4)
			};
			array[0].Value = SettleMentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0001767C File Offset: 0x0001587C
		public bool DeleteList(string SettleMentIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_SettleMent ");
			stringBuilder.Append(" where SettleMentId in (" + SettleMentIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000176D8 File Offset: 0x000158D8
		public ZB_SettleMent GetModel(int SettleMentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SettleMentId,MaintainId,TotalMoney,ExamineUser,IsExamine,ExamineIdea,ExamineTime,IsSettlement,SettlementTime from ZB_SettleMent ");
			stringBuilder.Append(" where SettleMentId=@SettleMentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SettleMentId", SqlDbType.Int, 4)
			};
			array[0].Value = SettleMentId;
			ZB_SettleMent zb_SettleMent = new ZB_SettleMent();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_SettleMent result;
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

		// Token: 0x06000146 RID: 326 RVA: 0x00017790 File Offset: 0x00015990
		public ZB_SettleMent DataRowToModel(DataRow row)
		{
			ZB_SettleMent zb_SettleMent = new ZB_SettleMent();
			if (row != null)
			{
				if (row["SettleMentId"] != null && row["SettleMentId"].ToString() != "")
				{
					zb_SettleMent.SettleMentId = int.Parse(row["SettleMentId"].ToString());
				}
				if (row["MaintainId"] != null && row["MaintainId"].ToString() != "")
				{
					zb_SettleMent.MaintainId = new Guid(row["MaintainId"].ToString());
				}
				if (row["TotalMoney"] != null && row["TotalMoney"].ToString() != "")
				{
					zb_SettleMent.TotalMoney = new decimal?(decimal.Parse(row["TotalMoney"].ToString()));
				}
				if (row["ExamineUser"] != null && row["ExamineUser"].ToString() != "")
				{
					zb_SettleMent.ExamineUser = new Guid(row["ExamineUser"].ToString());
				}
				if (row["IsExamine"] != null && row["IsExamine"].ToString() != "")
				{
					if (row["IsExamine"].ToString() == "1" || row["IsExamine"].ToString().ToLower() == "true")
					{
						zb_SettleMent.IsExamine = true;
					}
					else
					{
						zb_SettleMent.IsExamine = false;
					}
				}
				if (row["ExamineIdea"] != null)
				{
					zb_SettleMent.ExamineIdea = row["ExamineIdea"].ToString();
				}
				if (row["ExamineTime"] != null && row["ExamineTime"].ToString() != "")
				{
					zb_SettleMent.ExamineTime = new DateTime?(DateTime.Parse(row["ExamineTime"].ToString()));
				}
				if (row["IsSettlement"] != null && row["IsSettlement"].ToString() != "")
				{
					if (row["IsSettlement"].ToString() == "1" || row["IsSettlement"].ToString().ToLower() == "true")
					{
						zb_SettleMent.IsSettlement = true;
					}
					else
					{
						zb_SettleMent.IsSettlement = false;
					}
				}
				if (row["SettlementTime"] != null && row["SettlementTime"].ToString() != "")
				{
					zb_SettleMent.SettlementTime = new DateTime?(DateTime.Parse(row["SettlementTime"].ToString()));
				}
			}
			return zb_SettleMent;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00017AF0 File Offset: 0x00015CF0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SettleMentId,MaintainId,TotalMoney,ExamineUser,IsExamine,ExamineIdea,ExamineTime,IsSettlement,SettlementTime ");
			stringBuilder.Append(" FROM ZB_SettleMent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00017B58 File Offset: 0x00015D58
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SettleMentId,MaintainId,TotalMoney,ExamineUser,IsExamine,ExamineIdea,ExamineTime,IsSettlement,SettlementTime ");
			stringBuilder.Append(" FROM ZB_SettleMent ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00017C04 File Offset: 0x00015E04
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_SettleMent ");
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

		// Token: 0x0600014A RID: 330 RVA: 0x00017C78 File Offset: 0x00015E78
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
				stringBuilder.Append("order by T.SettleMentId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_SettleMent T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00017D3C File Offset: 0x00015F3C
		public ZB_SettleMent GetModelByMaintainId(Guid MaintainId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SettleMentId,MaintainId,IsExamine,ExamineUser,ExamineIdea,ExamineTime,IsSettlement,SettlementTime,TotalMoney from ZB_SettleMent ");
			stringBuilder.Append(" where MaintainId=@MaintainId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintainId;
			ZB_SettleMent zb_SettleMent = new ZB_SettleMent();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_SettleMent result;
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

		// Token: 0x0600014C RID: 332 RVA: 0x00017DF4 File Offset: 0x00015FF4
		public bool Exists(Guid MaintainId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintainCost");
			stringBuilder.Append(" where MaintainId=@MaintainId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintainId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00017E5C File Offset: 0x0001605C
		public decimal GetMoneyCount(Guid MaintainId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(Money) FROM ZB_MaintainCost ");
			stringBuilder.Append(" where  MaintainId= '" + MaintainId + "'");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			decimal result;
			if (single == null)
			{
				result = 0m;
			}
			else
			{
				result = Convert.ToDecimal(single);
			}
			return result;
		}
	}
}
