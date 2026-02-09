using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000B RID: 11
	public class ZB_MaintainCost
	{
		// Token: 0x0600008D RID: 141 RVA: 0x0000B328 File Offset: 0x00009528
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("CostId", "ZB_MaintainCost");
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000B34C File Offset: 0x0000954C
		public bool Exists(int CostId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintainCost");
			stringBuilder.Append(" where CostId=@CostId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CostId", SqlDbType.Int, 4)
			};
			array[0].Value = CostId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B3B0 File Offset: 0x000095B0
		public int Add(ZB_MaintainCost model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_MaintainCost(");
			stringBuilder.Append("CostType,CostName,DeviceBrand,DeviceModel,Quantity,Unit,Money,Warranty,Remark,CreateDate,CreateUser,MaintainId,UnitCost)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@CostType,@CostName,@DeviceBrand,@DeviceModel,@Quantity,@Unit,@Money,@Warranty,@Remark,@CreateDate,@CreateUser,@MaintainId,@UnitCost)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CostType", SqlDbType.Int, 4),
				new SqlParameter("@CostName", SqlDbType.VarChar, 100),
				new SqlParameter("@DeviceBrand", SqlDbType.VarChar, 50),
				new SqlParameter("@DeviceModel", SqlDbType.VarChar, 50),
				new SqlParameter("@Quantity", SqlDbType.Int, 4),
				new SqlParameter("@Unit", SqlDbType.Int, 4),
				new SqlParameter("@Money", SqlDbType.Decimal, 9),
				new SqlParameter("@Warranty", SqlDbType.Decimal, 9),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UnitCost", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.CostType;
			array[1].Value = model.CostName;
			array[2].Value = model.DeviceBrand;
			array[3].Value = model.DeviceModel;
			array[4].Value = model.Quantity;
			array[5].Value = model.Unit;
			array[6].Value = model.Money;
			array[7].Value = model.Warranty;
			array[8].Value = model.Remark;
			array[9].Value = model.CreateDate;
			array[10].Value = model.CreateUser;
			array[11].Value = model.MaintainId;
			array[12].Value = model.UnitCost;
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

		// Token: 0x06000090 RID: 144 RVA: 0x0000B60C File Offset: 0x0000980C
		public bool Update(ZB_MaintainCost model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_MaintainCost set ");
			stringBuilder.Append("CostType=@CostType,");
			stringBuilder.Append("CostName=@CostName,");
			stringBuilder.Append("DeviceBrand=@DeviceBrand,");
			stringBuilder.Append("DeviceModel=@DeviceModel,");
			stringBuilder.Append("Quantity=@Quantity,");
			stringBuilder.Append("Unit=@Unit,");
			stringBuilder.Append("Money=@Money,");
			stringBuilder.Append("Warranty=@Warranty,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("MaintainId=@MaintainId,");
			stringBuilder.Append("UnitCost=@UnitCost");
			stringBuilder.Append(" where CostId=@CostId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CostType", SqlDbType.Int, 4),
				new SqlParameter("@CostName", SqlDbType.VarChar, 100),
				new SqlParameter("@DeviceBrand", SqlDbType.VarChar, 50),
				new SqlParameter("@DeviceModel", SqlDbType.VarChar, 50),
				new SqlParameter("@Quantity", SqlDbType.Int, 4),
				new SqlParameter("@Unit", SqlDbType.Int, 4),
				new SqlParameter("@Money", SqlDbType.Decimal, 9),
				new SqlParameter("@Warranty", SqlDbType.Decimal, 9),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UnitCost", SqlDbType.Decimal, 9),
				new SqlParameter("@CostId", SqlDbType.Int, 4)
			};
			array[0].Value = model.CostType;
			array[1].Value = model.CostName;
			array[2].Value = model.DeviceBrand;
			array[3].Value = model.DeviceModel;
			array[4].Value = model.Quantity;
			array[5].Value = model.Unit;
			array[6].Value = model.Money;
			array[7].Value = model.Warranty;
			array[8].Value = model.Remark;
			array[9].Value = model.CreateDate;
			array[10].Value = model.CreateUser;
			array[11].Value = model.MaintainId;
			array[12].Value = model.UnitCost;
			array[13].Value = model.CostId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000B904 File Offset: 0x00009B04
		public bool Delete(int CostId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainCost ");
			stringBuilder.Append(" where CostId=@CostId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CostId", SqlDbType.Int, 4)
			};
			array[0].Value = CostId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000B980 File Offset: 0x00009B80
		public bool DeleteList(string CostIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainCost ");
			stringBuilder.Append(" where CostId in (" + CostIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000B9DC File Offset: 0x00009BDC
		public ZB_MaintainCost GetModel(int CostId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 CostId,CostType,CostName,DeviceBrand,DeviceModel,Quantity,Unit,Money,Warranty,Remark,CreateDate,CreateUser,MaintainId,UnitCost from ZB_MaintainCost ");
			stringBuilder.Append(" where CostId=@CostId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CostId", SqlDbType.Int, 4)
			};
			array[0].Value = CostId;
			ZB_MaintainCost zb_MaintainCost = new ZB_MaintainCost();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_MaintainCost result;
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

		// Token: 0x06000094 RID: 148 RVA: 0x0000BA94 File Offset: 0x00009C94
		public ZB_MaintainCost DataRowToModel(DataRow row)
		{
			ZB_MaintainCost zb_MaintainCost = new ZB_MaintainCost();
			if (row != null)
			{
				if (row["CostId"] != null && row["CostId"].ToString() != "")
				{
					zb_MaintainCost.CostId = int.Parse(row["CostId"].ToString());
				}
				if (row["CostType"] != null && row["CostType"].ToString() != "")
				{
					zb_MaintainCost.CostType = new int?(int.Parse(row["CostType"].ToString()));
				}
				if (row["CostName"] != null)
				{
					zb_MaintainCost.CostName = row["CostName"].ToString();
				}
				if (row["DeviceBrand"] != null)
				{
					zb_MaintainCost.DeviceBrand = row["DeviceBrand"].ToString();
				}
				if (row["DeviceModel"] != null)
				{
					zb_MaintainCost.DeviceModel = row["DeviceModel"].ToString();
				}
				if (row["Quantity"] != null && row["Quantity"].ToString() != "")
				{
					zb_MaintainCost.Quantity = new int?(int.Parse(row["Quantity"].ToString()));
				}
				if (row["Unit"] != null && row["Unit"].ToString() != "")
				{
					zb_MaintainCost.Unit = new int?(int.Parse(row["Unit"].ToString()));
				}
				if (row["Money"] != null && row["Money"].ToString() != "")
				{
					zb_MaintainCost.Money = new decimal?(decimal.Parse(row["Money"].ToString()));
				}
				if (row["Warranty"] != null && row["Warranty"].ToString() != "")
				{
					zb_MaintainCost.Warranty = new decimal?(decimal.Parse(row["Warranty"].ToString()));
				}
				if (row["Remark"] != null)
				{
					zb_MaintainCost.Remark = row["Remark"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_MaintainCost.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					zb_MaintainCost.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["MaintainId"] != null && row["MaintainId"].ToString() != "")
				{
					zb_MaintainCost.MaintainId = new Guid(row["MaintainId"].ToString());
				}
				if (row["UnitCost"] != null && row["UnitCost"].ToString() != "")
				{
					zb_MaintainCost.UnitCost = new decimal?(decimal.Parse(row["UnitCost"].ToString()));
				}
			}
			return zb_MaintainCost;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER(ORDER BY CreateDate) NO,CostId,CostType,CostName,DeviceBrand,DeviceModel,Quantity,Unit,Money,Warranty,Remark,CreateDate,CreateUser,MaintainId,UnitCost ");
			stringBuilder.Append(" FROM ZB_MaintainCost ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000BF14 File Offset: 0x0000A114
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CostId,CostType,CostName,DeviceBrand,DeviceModel,Quantity,Unit,Money,Warranty,Remark,CreateDate,CreateUser,MaintainId,UnitCost ");
			stringBuilder.Append(" FROM ZB_MaintainCost ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_MaintainCost ");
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

		// Token: 0x06000098 RID: 152 RVA: 0x0000C034 File Offset: 0x0000A234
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
				stringBuilder.Append("order by T.CostId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_MaintainCost T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public DataSet ExeclOut(int Top, string _where, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" RepairCode AS 序号,(c.DeviceName) AS 设备名称,(c.DeviceCode) AS 设备编码,a.RepairTime AS 报修时间,\r\n               (\r\n                   CASE WHEN a.MaintenanceType = 1 THEN (\r\n                            SELECT e.Name\r\n                            FROM   ZB_Company_MaintainInfo d\r\n                                   LEFT JOIN dbo.ZB_Companiess e\r\n                                        ON  d.CompaniessId = e.Id\r\n                            WHERE  d.MaintainId = a.MaintenanceId\r\n                        )\r\n                        ELSE (\r\n                                 SELECT AreaName\r\n                                 FROM   dbo.BM_Areas\r\n                                 WHERE  ColumnId = a.ColumnId\r\n                             )\r\n                   END\r\n               ) AS 维修单位,\r\n              (SELECT SUM(Money) FROM dbo.ZB_MaintainCost WHERE MaintainId=a.MaintenanceId AND CostType=3) AS 上门费, (SELECT SUM(Money) FROM dbo.ZB_MaintainCost WHERE MaintainId=a.MaintenanceId AND CostType=2) AS 配件,(SELECT SUM(Money) FROM dbo.ZB_MaintainCost WHERE MaintainId=a.MaintenanceId AND CostType=1) AS 服务费, (SELECT SUM(Money) FROM dbo.ZB_MaintainCost WHERE MaintainId=a.MaintenanceId) AS 总费用,a.MaintenanceFinishTime AS 完成时间  FROM dbo.ZB_MaintenanceInfo a\r\n              Left JOIN dbo.ZB_MaintainCost b ON (a.MaintenanceId=b.MaintainId)\r\n              Left JOIN dbo.ZB_DeviceInfo c ON (a.DeviceId=c.Id)   ");
			if (_where.Trim() != "")
			{
				stringBuilder.Append(" where " + _where);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000C198 File Offset: 0x0000A398
		public DataTable GetSchoolMaintainCostRank(string ColumnPath, DateTime startTime, DateTime endTime)
		{
			int num = 1;
			int num2 = 3;
			int num3 = 2;
			string text = string.Concat(new object[]
			{
				"ISNULL([",
				num,
				"],0)+ISNULL([",
				num2,
				"],0)+ISNULL([",
				num3,
				"],0)"
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"SELECT ROW_NUMBER()OVER(ORDER BY ",
				text,
				"  desc)排名,学校名称,[",
				num,
				"]服务费,[",
				num2,
				"]上门费,[",
				num3,
				"]配件费,",
				text,
				"维修总费用 FROM("
			}));
			stringBuilder.Append("  SELECT AreaName 学校名称,CostType,SUM(Money)Money FROM ZB_MaintainCost ");
			stringBuilder.Append("  INNER JOIN ZB_MaintenanceInfo ON MaintenanceId=ZB_MaintainCost.MaintainId AND ApplyClearingState=" + 4);
			stringBuilder.Append("  INNER JOIN ZB_SettleMent ON ZB_SettleMent.MaintainId=MaintenanceId AND IsSettlement=1");
			stringBuilder.Append("  LEFT JOIN BM_Areas ON BM_Areas.ColumnID=ZB_MaintenanceInfo.ColumnId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  WHERE CHARINDEX('",
				ColumnPath,
				"',ZB_MaintenanceInfo.ColumnPath)>0 AND SettlementTime>='",
				startTime,
				"'AND SettlementTime<='",
				endTime,
				"'"
			}));
			stringBuilder.Append("  GROUP BY AreaName,CostType");
			stringBuilder.Append(")a ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"PIVOT(max(Money) FOR a.CostType IN([",
				num,
				"],[",
				num2,
				"],[",
				num3,
				"]))b"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000C3A4 File Offset: 0x0000A5A4
		public DataSet GetSchoolMaintainCostStuAvgRank(string ColumnPath, DateTime startTime, DateTime endTime)
		{
			int num = 1;
			int num2 = 3;
			int num3 = 2;
			string text = string.Concat(new object[]
			{
				"ISNULL([",
				num,
				"],0)+ISNULL([",
				num2,
				"],0)+ISNULL([",
				num3,
				"],0)"
			});
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"SELECT ROW_NUMBER()OVER(ORDER BY ",
				text,
				"  desc)排名,学校名称,[",
				num,
				"]服务费,[",
				num2,
				"]上门费,[",
				num3,
				"]配件费,",
				text,
				"维修总费用,学生数量,",
				text,
				"/学生数量 生均费用 FROM("
			}));
			stringBuilder.Append("  SELECT AreaName 学校名称,CostType,SUM(Money)Money,ISNULL(StudentAmount,0) 学生数量 FROM ZB_MaintainCost ");
			stringBuilder.Append("  INNER JOIN ZB_MaintenanceInfo ON MaintenanceId=ZB_MaintainCost.MaintainId AND ApplyClearingState=" + 4);
			stringBuilder.Append("  INNER JOIN ZB_SettleMent ON ZB_SettleMent.MaintainId=MaintenanceId AND IsSettlement=1");
			stringBuilder.Append("  LEFT JOIN BM_Areas ON BM_Areas.ColumnID=ZB_MaintenanceInfo.ColumnId ");
			stringBuilder.Append("  LEFT JOIN dbo.ZB_rept_config ON ZB_MaintenanceInfo.ColumnId=ZB_rept_config.ColumnId");
			stringBuilder.Append(string.Concat(new object[]
			{
				"  WHERE CHARINDEX('",
				ColumnPath,
				"',ZB_MaintenanceInfo.ColumnPath)>0 AND SettlementTime>='",
				startTime,
				"'AND SettlementTime<='",
				endTime,
				"'"
			}));
			stringBuilder.Append("  GROUP BY AreaName,CostType,StudentAmount");
			stringBuilder.Append(")a ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"PIVOT(max(Money) FOR a.CostType IN([",
				num,
				"],[",
				num2,
				"],[",
				num3,
				"]))b"
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		public DataSet GetServerCosts(Guid maintenaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CostId,CostName,Quantity,b.DictText UnitName,UnitCost,Remark,Money from ZB_MaintainCost a left join Site_Dictionary b on b.DictTypeId=88 and a.Unit=b.DictValue where a.MaintainId=@MaintainId and a.CostType=@CostType ORDER BY a.CreateDate desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CostType", SqlDbType.Int, 4)
			};
			array[0].Value = maintenaceId;
			array[1].Value = 1;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000C638 File Offset: 0x0000A838
		public DataSet GetPJCosts(Guid maintenaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CostId,CostName,Quantity,b.DictText UnitName,UnitCost,Remark,Money from ZB_MaintainCost a left join Site_Dictionary b on b.DictTypeId=88 and a.Unit=b.DictValue where a.MaintainId=@MaintainId and a.CostType=@CostType ORDER BY a.CreateDate desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CostType", SqlDbType.Int, 4)
			};
			array[0].Value = maintenaceId;
			array[1].Value = 2;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
