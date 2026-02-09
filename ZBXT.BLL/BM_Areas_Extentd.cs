using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBXT.Model;

namespace ZBXT.BLL
{
	// Token: 0x02000002 RID: 2
	public class BM_Areas_Extentd
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnId", "BM_Areas_Extentd");
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		public bool Exists(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BM_Areas_Extentd");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020CC File Offset: 0x000002CC
		public bool Add(BM_Areas_Extentd model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BM_Areas_Extentd(");
			stringBuilder.Append("ColumnId,ColumnPath,UnitName,UnitProp,UnitLeader,UnitAddr,Telphone,WX,WebUrl,TotalPeoNum,FarmPeoNum,TownNum,VillageNum,perGDP,perLFR,FarmIncome,CityIncome)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@UnitName,@UnitProp,@UnitLeader,@UnitAddr,@Telphone,@WX,@WebUrl,@TotalPeoNum,@FarmPeoNum,@TownNum,@VillageNum,@perGDP,@perLFR,@FarmIncome,@CityIncome)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@UnitName", SqlDbType.NVarChar, 255),
				new SqlParameter("@UnitProp", SqlDbType.NVarChar, 255),
				new SqlParameter("@UnitLeader", SqlDbType.NVarChar, 50),
				new SqlParameter("@UnitAddr", SqlDbType.NVarChar, 255),
				new SqlParameter("@Telphone", SqlDbType.NVarChar, 50),
				new SqlParameter("@WX", SqlDbType.NVarChar, 50),
				new SqlParameter("@WebUrl", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalPeoNum", SqlDbType.Decimal, 9),
				new SqlParameter("@FarmPeoNum", SqlDbType.Decimal, 9),
				new SqlParameter("@TownNum", SqlDbType.Int, 4),
				new SqlParameter("@VillageNum", SqlDbType.Int, 4),
				new SqlParameter("@perGDP", SqlDbType.Decimal, 9),
				new SqlParameter("@perLFR", SqlDbType.Decimal, 9),
				new SqlParameter("@FarmIncome", SqlDbType.Decimal, 9),
				new SqlParameter("@CityIncome", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UnitName;
			array[3].Value = model.UnitProp;
			array[4].Value = model.UnitLeader;
			array[5].Value = model.UnitAddr;
			array[6].Value = model.Telphone;
			array[7].Value = model.WX;
			array[8].Value = model.WebUrl;
			array[9].Value = model.TotalPeoNum;
			array[10].Value = model.FarmPeoNum;
			array[11].Value = model.TownNum;
			array[12].Value = model.VillageNum;
			array[13].Value = model.perGDP;
			array[14].Value = model.perLFR;
			array[15].Value = model.FarmIncome;
			array[16].Value = model.CityIncome;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002378 File Offset: 0x00000578
		public bool Update(BM_Areas_Extentd model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BM_Areas_Extentd set ");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UnitName=@UnitName,");
			stringBuilder.Append("UnitProp=@UnitProp,");
			stringBuilder.Append("UnitLeader=@UnitLeader,");
			stringBuilder.Append("UnitAddr=@UnitAddr,");
			stringBuilder.Append("Telphone=@Telphone,");
			stringBuilder.Append("WX=@WX,");
			stringBuilder.Append("WebUrl=@WebUrl,");
			stringBuilder.Append("TotalPeoNum=@TotalPeoNum,");
			stringBuilder.Append("FarmPeoNum=@FarmPeoNum,");
			stringBuilder.Append("TownNum=@TownNum,");
			stringBuilder.Append("VillageNum=@VillageNum,");
			stringBuilder.Append("perGDP=@perGDP,");
			stringBuilder.Append("perLFR=@perLFR,");
			stringBuilder.Append("FarmIncome=@FarmIncome,");
			stringBuilder.Append("CityIncome=@CityIncome");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@UnitName", SqlDbType.NVarChar, 255),
				new SqlParameter("@UnitProp", SqlDbType.NVarChar, 255),
				new SqlParameter("@UnitLeader", SqlDbType.NVarChar, 50),
				new SqlParameter("@UnitAddr", SqlDbType.NVarChar, 255),
				new SqlParameter("@Telphone", SqlDbType.NVarChar, 50),
				new SqlParameter("@WX", SqlDbType.NVarChar, 50),
				new SqlParameter("@WebUrl", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalPeoNum", SqlDbType.Decimal, 9),
				new SqlParameter("@FarmPeoNum", SqlDbType.Decimal, 9),
				new SqlParameter("@TownNum", SqlDbType.Int, 4),
				new SqlParameter("@VillageNum", SqlDbType.Int, 4),
				new SqlParameter("@perGDP", SqlDbType.Decimal, 9),
				new SqlParameter("@perLFR", SqlDbType.Decimal, 9),
				new SqlParameter("@FarmIncome", SqlDbType.Decimal, 9),
				new SqlParameter("@CityIncome", SqlDbType.Decimal, 9),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnPath;
			array[1].Value = model.UnitName;
			array[2].Value = model.UnitProp;
			array[3].Value = model.UnitLeader;
			array[4].Value = model.UnitAddr;
			array[5].Value = model.Telphone;
			array[6].Value = model.WX;
			array[7].Value = model.WebUrl;
			array[8].Value = model.TotalPeoNum;
			array[9].Value = model.FarmPeoNum;
			array[10].Value = model.TownNum;
			array[11].Value = model.VillageNum;
			array[12].Value = model.perGDP;
			array[13].Value = model.perLFR;
			array[14].Value = model.FarmIncome;
			array[15].Value = model.CityIncome;
			array[16].Value = model.ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000026CC File Offset: 0x000008CC
		public bool Delete(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BM_Areas_Extentd ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002734 File Offset: 0x00000934
		public bool DeleteList(string ColumnIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BM_Areas_Extentd ");
			stringBuilder.Append(" where ColumnId in (" + ColumnIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002780 File Offset: 0x00000980
		public BM_Areas_Extentd GetModel(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ColumnId,ColumnPath,UnitName,UnitProp,UnitLeader,UnitAddr,Telphone,WX,WebUrl,TotalPeoNum,FarmPeoNum,TownNum,VillageNum,perGDP,perLFR,FarmIncome,CityIncome from BM_Areas_Extentd ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			new BM_Areas_Extentd();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002820 File Offset: 0x00000A20
		public BM_Areas_Extentd DataRowToModel(DataRow row)
		{
			BM_Areas_Extentd bm_Areas_Extentd = new BM_Areas_Extentd();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bm_Areas_Extentd.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					bm_Areas_Extentd.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UnitName"] != null)
				{
					bm_Areas_Extentd.UnitName = row["UnitName"].ToString();
				}
				if (row["UnitProp"] != null)
				{
					bm_Areas_Extentd.UnitProp = row["UnitProp"].ToString();
				}
				if (row["UnitLeader"] != null)
				{
					bm_Areas_Extentd.UnitLeader = row["UnitLeader"].ToString();
				}
				if (row["UnitAddr"] != null)
				{
					bm_Areas_Extentd.UnitAddr = row["UnitAddr"].ToString();
				}
				if (row["Telphone"] != null)
				{
					bm_Areas_Extentd.Telphone = row["Telphone"].ToString();
				}
				if (row["WX"] != null)
				{
					bm_Areas_Extentd.WX = row["WX"].ToString();
				}
				if (row["WebUrl"] != null)
				{
					bm_Areas_Extentd.WebUrl = row["WebUrl"].ToString();
				}
				if (row["TotalPeoNum"] != null && row["TotalPeoNum"].ToString() != "")
				{
					bm_Areas_Extentd.TotalPeoNum = new decimal?(decimal.Parse(row["TotalPeoNum"].ToString()));
				}
				if (row["FarmPeoNum"] != null && row["FarmPeoNum"].ToString() != "")
				{
					bm_Areas_Extentd.FarmPeoNum = new decimal?(decimal.Parse(row["FarmPeoNum"].ToString()));
				}
				if (row["TownNum"] != null && row["TownNum"].ToString() != "")
				{
					bm_Areas_Extentd.TownNum = new int?(int.Parse(row["TownNum"].ToString()));
				}
				if (row["VillageNum"] != null && row["VillageNum"].ToString() != "")
				{
					bm_Areas_Extentd.VillageNum = new int?(int.Parse(row["VillageNum"].ToString()));
				}
				if (row["perGDP"] != null && row["perGDP"].ToString() != "")
				{
					bm_Areas_Extentd.perGDP = new decimal?(decimal.Parse(row["perGDP"].ToString()));
				}
				if (row["perLFR"] != null && row["perLFR"].ToString() != "")
				{
					bm_Areas_Extentd.perLFR = new decimal?(decimal.Parse(row["perLFR"].ToString()));
				}
				if (row["FarmIncome"] != null && row["FarmIncome"].ToString() != "")
				{
					bm_Areas_Extentd.FarmIncome = new decimal?(decimal.Parse(row["FarmIncome"].ToString()));
				}
				if (row["CityIncome"] != null && row["CityIncome"].ToString() != "")
				{
					bm_Areas_Extentd.CityIncome = new decimal?(decimal.Parse(row["CityIncome"].ToString()));
				}
			}
			return bm_Areas_Extentd;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnId,ColumnPath,UnitName,UnitProp,UnitLeader,UnitAddr,Telphone,WX,WebUrl,TotalPeoNum,FarmPeoNum,TownNum,VillageNum,perGDP,perLFR,FarmIncome,CityIncome ");
			stringBuilder.Append(" FROM BM_Areas_Extentd ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002C3C File Offset: 0x00000E3C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnId,ColumnPath,UnitName,UnitProp,UnitLeader,UnitAddr,Telphone,WX,WebUrl,TotalPeoNum,FarmPeoNum,TownNum,VillageNum,perGDP,perLFR,FarmIncome,CityIncome ");
			stringBuilder.Append(" FROM BM_Areas_Extentd ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BM_Areas_Extentd ");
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

		// Token: 0x0600000D RID: 13 RVA: 0x00002D30 File Offset: 0x00000F30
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
				stringBuilder.Append("order by T.ColumnId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BM_Areas_Extentd T ");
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
