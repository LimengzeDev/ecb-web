using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000068 RID: 104
	public class OA_Goods_Repair
	{
		// Token: 0x06000700 RID: 1792 RVA: 0x00069340 File Offset: 0x00067540
		public bool Exists(int RepairID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_Repair");
			stringBuilder.Append(" where RepairID=@RepairID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000693A4 File Offset: 0x000675A4
		public int Add(OA_Goods_Repair model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_Repair(");
			stringBuilder.Append("RepairNo,RepairName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,RepairMarks,RepairTypeID,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath,MaintenanceName,MaintenancePhone,Place,MaintenanceUserId,MaintenanceResult,MaintenanceDesc,CreatorPhone,IsMaintenance,MaintenanceDate,RepairImg,ConfirmMaintenanceTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@RepairNo,@RepairName,@CreateUser,@UserName,@CreateTime,@PlanTime,@DeptID,@DeptName,@RepairMarks,@RepairTypeID,@TotalCount,@TotalPrice,@Status,@IsCheck,@CheckUser,@CheckTime,@Remark,@IsOver,@AreaId,@AreaPath,@MaintenanceName,@MaintenancePhone,@Place,@MaintenanceUserId,@MaintenanceResult,@MaintenanceDesc,@CreatorPhone,@IsMaintenance,@MaintenanceDate,@RepairImg,@ConfirmMaintenanceTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairNo", SqlDbType.VarChar, 50),
				new SqlParameter("@RepairName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@RepairMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@RepairTypeID", SqlDbType.Int, 4),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@MaintenanceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaintenancePhone", SqlDbType.VarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 256),
				new SqlParameter("@MaintenanceUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintenanceResult", SqlDbType.Bit, 1),
				new SqlParameter("@MaintenanceDesc", SqlDbType.NVarChar),
				new SqlParameter("@CreatorPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsMaintenance", SqlDbType.Bit, 1),
				new SqlParameter("@MaintenanceDate", SqlDbType.DateTime),
				new SqlParameter("@RepairImg", SqlDbType.NVarChar),
				new SqlParameter("@ConfirmMaintenanceTime", SqlDbType.DateTime)
			};
			array[0].Value = model.RepairNo;
			array[1].Value = model.RepairName;
			array[2].Value = model.CreateUser;
			array[3].Value = model.UserName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.PlanTime;
			array[6].Value = model.DeptID;
			array[7].Value = model.DeptName;
			array[8].Value = model.RepairMarks;
			array[9].Value = model.RepairTypeID;
			array[10].Value = model.TotalCount;
			array[11].Value = model.TotalPrice;
			array[12].Value = model.Status;
			array[13].Value = model.IsCheck;
			array[14].Value = model.CheckUser;
			array[15].Value = model.CheckTime;
			array[16].Value = model.Remark;
			array[17].Value = model.IsOver;
			array[18].Value = model.AreaId;
			array[19].Value = model.AreaPath;
			array[20].Value = model.MaintenanceName;
			array[21].Value = model.MaintenancePhone;
			array[22].Value = model.Place;
			if (model.MaintenanceUserId == Guid.Empty)
			{
				array[23].Value = DBNull.Value;
			}
			else
			{
				array[23].Value = model.MaintenanceUserId;
			}
			array[24].Value = model.MaintenanceResult;
			array[25].Value = model.MaintenanceDesc;
			array[26].Value = model.CreatorPhone;
			array[27].Value = model.IsMaintenance;
			array[28].Value = model.MaintenanceDate;
			array[29].Value = model.RepairImg;
			array[30].Value = model.ConfirmMaintenanceTime;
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

		// Token: 0x06000702 RID: 1794 RVA: 0x000698C0 File Offset: 0x00067AC0
		public bool Update(OA_Goods_Repair model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_Repair set ");
			stringBuilder.Append("RepairNo=@RepairNo,");
			stringBuilder.Append("RepairName=@RepairName,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("PlanTime=@PlanTime,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("RepairMarks=@RepairMarks,");
			stringBuilder.Append("RepairTypeID=@RepairTypeID,");
			stringBuilder.Append("TotalCount=@TotalCount,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsCheck=@IsCheck,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("MaintenanceName=@MaintenanceName,");
			stringBuilder.Append("MaintenancePhone=@MaintenancePhone,");
			stringBuilder.Append("Place=@Place,");
			stringBuilder.Append("MaintenanceUserId=@MaintenanceUserId,");
			stringBuilder.Append("MaintenanceResult=@MaintenanceResult,");
			stringBuilder.Append("MaintenanceDesc=@MaintenanceDesc,");
			stringBuilder.Append("CreatorPhone=@CreatorPhone,");
			stringBuilder.Append("IsMaintenance=@IsMaintenance,");
			stringBuilder.Append("MaintenanceDate=@MaintenanceDate,");
			stringBuilder.Append("RepairImg=@RepairImg,");
			stringBuilder.Append("ConfirmMaintenanceTime=@ConfirmMaintenanceTime");
			stringBuilder.Append(" where RepairID=@RepairID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairNo", SqlDbType.VarChar, 50),
				new SqlParameter("@RepairName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@RepairMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@RepairTypeID", SqlDbType.Int, 4),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@MaintenanceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaintenancePhone", SqlDbType.VarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 256),
				new SqlParameter("@MaintenanceUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintenanceResult", SqlDbType.Bit, 1),
				new SqlParameter("@MaintenanceDesc", SqlDbType.NVarChar),
				new SqlParameter("@CreatorPhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsMaintenance", SqlDbType.Bit, 1),
				new SqlParameter("@MaintenanceDate", SqlDbType.DateTime),
				new SqlParameter("@RepairImg", SqlDbType.NVarChar),
				new SqlParameter("@RepairID", SqlDbType.Int, 4),
				new SqlParameter("@ConfirmMaintenanceTime", SqlDbType.DateTime)
			};
			array[0].Value = model.RepairNo;
			array[1].Value = model.RepairName;
			array[2].Value = model.CreateUser;
			array[3].Value = model.UserName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.PlanTime;
			array[6].Value = model.DeptID;
			array[7].Value = model.DeptName;
			array[8].Value = model.RepairMarks;
			array[9].Value = model.RepairTypeID;
			array[10].Value = model.TotalCount;
			array[11].Value = model.TotalPrice;
			array[12].Value = model.Status;
			array[13].Value = model.IsCheck;
			array[14].Value = model.CheckUser;
			array[15].Value = model.CheckTime;
			array[16].Value = model.Remark;
			array[17].Value = model.IsOver;
			array[18].Value = model.AreaId;
			array[19].Value = model.AreaPath;
			array[20].Value = model.MaintenanceName;
			array[21].Value = model.MaintenancePhone;
			array[22].Value = model.Place;
			if (model.MaintenanceUserId == Guid.Empty)
			{
				array[23].Value = DBNull.Value;
			}
			else
			{
				array[23].Value = model.MaintenanceUserId;
			}
			array[24].Value = model.MaintenanceResult;
			array[25].Value = model.MaintenanceDesc;
			array[26].Value = model.CreatorPhone;
			array[27].Value = model.IsMaintenance;
			array[28].Value = model.MaintenanceDate;
			array[29].Value = model.RepairImg;
			array[30].Value = model.RepairID;
			array[31].Value = model.ConfirmMaintenanceTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00069F4C File Offset: 0x0006814C
		public bool Delete(int RepairID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Repair ");
			stringBuilder.Append(" where RepairID=@RepairID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00069FC8 File Offset: 0x000681C8
		public bool DeleteList(string RepairIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Repair ");
			stringBuilder.Append(" where RepairID in (" + RepairIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0006A024 File Offset: 0x00068224
		public OA_Goods_Repair GetModel(int RepairID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 RepairID,RepairNo,RepairName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,RepairMarks,RepairTypeID,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath,MaintenanceName,MaintenancePhone,Place,MaintenanceUserId,MaintenanceResult,MaintenanceDesc,CreatorPhone,IsMaintenance,MaintenanceDate,RepairImg,ConfirmMaintenanceTime from OA_Goods_Repair ");
			stringBuilder.Append(" where RepairID=@RepairID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RepairID", SqlDbType.Int, 4)
			};
			array[0].Value = RepairID;
			OA_Goods_Repair oa_Goods_Repair = new OA_Goods_Repair();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			OA_Goods_Repair result;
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

		// Token: 0x06000706 RID: 1798 RVA: 0x0006A0DC File Offset: 0x000682DC
		public OA_Goods_Repair DataRowToModel(DataRow row)
		{
			OA_Goods_Repair oa_Goods_Repair = new OA_Goods_Repair();
			if (row != null)
			{
				if (row["RepairID"] != null && row["RepairID"].ToString() != "")
				{
					oa_Goods_Repair.RepairID = int.Parse(row["RepairID"].ToString());
				}
				if (row["RepairNo"] != null)
				{
					oa_Goods_Repair.RepairNo = row["RepairNo"].ToString();
				}
				if (row["RepairName"] != null)
				{
					oa_Goods_Repair.RepairName = row["RepairName"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_Repair.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_Goods_Repair.UserName = row["UserName"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_Repair.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["PlanTime"] != null && row["PlanTime"].ToString() != "")
				{
					oa_Goods_Repair.PlanTime = new DateTime?(DateTime.Parse(row["PlanTime"].ToString()));
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Goods_Repair.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["DeptName"] != null)
				{
					oa_Goods_Repair.DeptName = row["DeptName"].ToString();
				}
				if (row["RepairMarks"] != null)
				{
					oa_Goods_Repair.RepairMarks = row["RepairMarks"].ToString();
				}
				if (row["RepairTypeID"] != null && row["RepairTypeID"].ToString() != "")
				{
					oa_Goods_Repair.RepairTypeID = new int?(int.Parse(row["RepairTypeID"].ToString()));
				}
				if (row["TotalCount"] != null && row["TotalCount"].ToString() != "")
				{
					oa_Goods_Repair.TotalCount = new int?(int.Parse(row["TotalCount"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_Repair.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					oa_Goods_Repair.Status = new int?(int.Parse(row["Status"].ToString()));
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_Goods_Repair.IsCheck = true;
					}
					else
					{
						oa_Goods_Repair.IsCheck = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Goods_Repair.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Goods_Repair.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["Remark"] != null)
				{
					oa_Goods_Repair.Remark = row["Remark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Goods_Repair.IsOver = true;
					}
					else
					{
						oa_Goods_Repair.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Goods_Repair.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Goods_Repair.AreaPath = row["AreaPath"].ToString();
				}
				if (row["MaintenanceName"] != null)
				{
					oa_Goods_Repair.MaintenanceName = row["MaintenanceName"].ToString();
				}
				if (row["MaintenancePhone"] != null)
				{
					oa_Goods_Repair.MaintenancePhone = row["MaintenancePhone"].ToString();
				}
				if (row["Place"] != null)
				{
					oa_Goods_Repair.Place = row["Place"].ToString();
				}
				if (row["MaintenanceUserId"] != null && row["MaintenanceUserId"].ToString() != "")
				{
					oa_Goods_Repair.MaintenanceUserId = new Guid(row["MaintenanceUserId"].ToString());
				}
				if (row["MaintenanceResult"] != null && row["MaintenanceResult"].ToString() != "")
				{
					if (row["MaintenanceResult"].ToString() == "1" || row["MaintenanceResult"].ToString().ToLower() == "true")
					{
						oa_Goods_Repair.MaintenanceResult = true;
					}
					else
					{
						oa_Goods_Repair.MaintenanceResult = false;
					}
				}
				if (row["MaintenanceDesc"] != null)
				{
					oa_Goods_Repair.MaintenanceDesc = row["MaintenanceDesc"].ToString();
				}
				if (row["CreatorPhone"] != null)
				{
					oa_Goods_Repair.CreatorPhone = row["CreatorPhone"].ToString();
				}
				if (row["IsMaintenance"] != null && row["IsMaintenance"].ToString() != "")
				{
					if (row["IsMaintenance"].ToString() == "1" || row["IsMaintenance"].ToString().ToLower() == "true")
					{
						oa_Goods_Repair.IsMaintenance = true;
					}
					else
					{
						oa_Goods_Repair.IsMaintenance = false;
					}
				}
				if (row["MaintenanceDate"] != null && row["MaintenanceDate"].ToString() != "")
				{
					oa_Goods_Repair.MaintenanceDate = new DateTime?(DateTime.Parse(row["MaintenanceDate"].ToString()));
				}
				if (row["RepairImg"] != null)
				{
					oa_Goods_Repair.RepairImg = row["RepairImg"].ToString();
				}
				if (row["ConfirmMaintenanceTime"] != null && row["ConfirmMaintenanceTime"].ToString() != "")
				{
					oa_Goods_Repair.ConfirmMaintenanceTime = new DateTime?(DateTime.Parse(row["ConfirmMaintenanceTime"].ToString()));
				}
			}
			return oa_Goods_Repair;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0006AA58 File Offset: 0x00068C58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select RepairID,RepairNo,RepairName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,RepairMarks,RepairTypeID,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath,MaintenanceName,MaintenancePhone,Place,MaintenanceUserId,MaintenanceResult,MaintenanceDesc,CreatorPhone,IsMaintenance,MaintenanceDate,RepairImg,ConfirmMaintenanceTime ");
			stringBuilder.Append(" FROM OA_Goods_Repair ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0006AAC0 File Offset: 0x00068CC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" RepairID,RepairNo,RepairName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,RepairMarks,RepairTypeID,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath,MaintenanceName,MaintenancePhone,Place,MaintenanceUserId,MaintenanceResult,MaintenanceDesc,CreatorPhone,IsMaintenance,MaintenanceDate,RepairImg,ConfirmMaintenanceTime ");
			stringBuilder.Append(" FROM OA_Goods_Repair ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0006AB6C File Offset: 0x00068D6C
		public DataSet GetList(int Top, string strWhere, string fileds, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			if (string.IsNullOrEmpty(fileds))
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(" " + fileds + " ");
			}
			stringBuilder.Append(" FROM OA_Goods_Repair ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0006AC44 File Offset: 0x00068E44
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_Repair ");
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

		// Token: 0x0600070B RID: 1803 RVA: 0x0006ACB8 File Offset: 0x00068EB8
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
				stringBuilder.Append("order by T.RepairID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_Repair T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0006AD7C File Offset: 0x00068F7C
		public string GetStatus(string p, bool color)
		{
			string format = string.Empty;
			CommonEnums.GoodRepairStatus goodRepairStatus = (CommonEnums.GoodRepairStatus)Enum.Parse(typeof(CommonEnums.GoodRepairStatus), p);
			string description = EnumDescription.GetDescription(goodRepairStatus);
			switch (goodRepairStatus)
			{
			case CommonEnums.GoodRepairStatus.reject:
				format = "<font color=red>{0}</font>";
				break;
			case CommonEnums.GoodRepairStatus.toaudit:
				format = "<font color=black>{0}</font>";
				break;
			case CommonEnums.GoodRepairStatus.toapply:
				format = "<font color=blue>{0}</font>";
				break;
			case CommonEnums.GoodRepairStatus.maintained:
				format = "<font color=green>{0}</font>";
				break;
			case CommonEnums.GoodRepairStatus.todelivery:
				format = "<font color=blue>{0}</font>";
				break;
			default:
				format = "{0}";
				break;
			}
			return string.Format(format, description);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0006AE10 File Offset: 0x00069010
		public void DeleteApplyInfos(int p)
		{
			OA_Goods_Repair model = this.GetModel(p);
			OA_Goods_RepairInfos oa_Goods_RepairInfos = new OA_Goods_RepairInfos();
			string text = "";
			foreach (object obj in oa_Goods_RepairInfos.GetList("RepairNo='" + model.RepairNo + "'").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["RepairInfoID"].ToString() + ",";
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 1);
			}
			if (!string.IsNullOrEmpty(text))
			{
				oa_Goods_RepairInfos.DeleteList(text);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0006AF08 File Offset: 0x00069108
		public void SetOver(int repairId)
		{
			OA_Goods_Repair model = this.GetModel(repairId);
			if (model != null)
			{
				model.Status = new int?(2);
				this.Update(model);
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0006AF40 File Offset: 0x00069140
		public string GetAutoNumber(string initalKey, string tableName, string fieldName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@InitalKey", SqlDbType.VarChar, 10),
				new SqlParameter("@TableName", SqlDbType.VarChar, 30),
				new SqlParameter("@FieldName", SqlDbType.VarChar, 20)
			};
			array[0].Value = initalKey;
			array[1].Value = tableName;
			array[2].Value = fieldName;
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_AutoTableNumbers", array, "ds", null);
			string result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}
	}
}
