using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000040 RID: 64
	public class OA_KYXM_ProjectHeng
	{
		// Token: 0x06000361 RID: 865 RVA: 0x00039DA4 File Offset: 0x00037FA4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_ProjectHeng");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00039E04 File Offset: 0x00038004
		public bool Add(OA_KYXM_ProjectHeng model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_ProjectHeng(");
			stringBuilder.Append("ID,ProjectId,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ProjectId,@NameJia,@HeTongNum,@HeTongMoney,@YaoQiu,@MoneyState)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NameJia", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongNum", SqlDbType.NVarChar, 100),
				new SqlParameter("@HeTongMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@YaoQiu", SqlDbType.NVarChar, -1),
				new SqlParameter("@MoneyState", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ProjectId;
			array[2].Value = model.NameJia;
			array[3].Value = model.HeTongNum;
			array[4].Value = model.HeTongMoney;
			array[5].Value = model.YaoQiu;
			array[6].Value = model.MoneyState;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00039F50 File Offset: 0x00038150
		public bool Update(OA_KYXM_ProjectHeng model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_ProjectHeng set ");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("NameJia=@NameJia,");
			stringBuilder.Append("HeTongNum=@HeTongNum,");
			stringBuilder.Append("HeTongMoney=@HeTongMoney,");
			stringBuilder.Append("YaoQiu=@YaoQiu,");
			stringBuilder.Append("MoneyState=@MoneyState");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NameJia", SqlDbType.NVarChar, 50),
				new SqlParameter("@HeTongNum", SqlDbType.NVarChar, 100),
				new SqlParameter("@HeTongMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@YaoQiu", SqlDbType.NVarChar, -1),
				new SqlParameter("@MoneyState", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ProjectId;
			array[1].Value = model.NameJia;
			array[2].Value = model.HeTongNum;
			array[3].Value = model.HeTongMoney;
			array[4].Value = model.YaoQiu;
			array[5].Value = model.MoneyState;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0003A0CC File Offset: 0x000382CC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_ProjectHeng ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0003A134 File Offset: 0x00038334
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_ProjectHeng ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0003A180 File Offset: 0x00038380
		public OA_KYXM_ProjectHeng GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ProjectId,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState from OA_KYXM_ProjectHeng ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new OA_KYXM_ProjectHeng();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0003A220 File Offset: 0x00038420
		public OA_KYXM_ProjectHeng DataRowToModel(DataRow row)
		{
			OA_KYXM_ProjectHeng oa_KYXM_ProjectHeng = new OA_KYXM_ProjectHeng();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_KYXM_ProjectHeng.ID = new Guid(row["ID"].ToString());
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					oa_KYXM_ProjectHeng.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["NameJia"] != null)
				{
					oa_KYXM_ProjectHeng.NameJia = row["NameJia"].ToString();
				}
				if (row["HeTongNum"] != null)
				{
					oa_KYXM_ProjectHeng.HeTongNum = row["HeTongNum"].ToString();
				}
				if (row["HeTongMoney"] != null && row["HeTongMoney"].ToString() != "")
				{
					oa_KYXM_ProjectHeng.HeTongMoney = new decimal?(decimal.Parse(row["HeTongMoney"].ToString()));
				}
				if (row["YaoQiu"] != null)
				{
					oa_KYXM_ProjectHeng.YaoQiu = row["YaoQiu"].ToString();
				}
				if (row["MoneyState"] != null && row["MoneyState"].ToString() != "")
				{
					oa_KYXM_ProjectHeng.MoneyState = new int?(int.Parse(row["MoneyState"].ToString()));
				}
			}
			return oa_KYXM_ProjectHeng;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0003A3C0 File Offset: 0x000385C0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ProjectId,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState ");
			stringBuilder.Append(" FROM OA_KYXM_ProjectHeng ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0003A41C File Offset: 0x0003861C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ProjectId,NameJia,HeTongNum,HeTongMoney,YaoQiu,MoneyState ");
			stringBuilder.Append(" FROM OA_KYXM_ProjectHeng ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0003A4B4 File Offset: 0x000386B4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_ProjectHeng ");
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

		// Token: 0x0600036B RID: 875 RVA: 0x0003A510 File Offset: 0x00038710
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
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_ProjectHeng T ");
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
