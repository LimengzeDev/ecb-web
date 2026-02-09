using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000029 RID: 41
	public class OA_Goods_Repair
	{
		// Token: 0x0600020C RID: 524 RVA: 0x00027784 File Offset: 0x00025984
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

		// Token: 0x0600020D RID: 525 RVA: 0x000277E4 File Offset: 0x000259E4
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
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00027CA0 File Offset: 0x00025EA0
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

		// Token: 0x0600020F RID: 527 RVA: 0x000282CC File Offset: 0x000264CC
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

		// Token: 0x06000210 RID: 528 RVA: 0x00028334 File Offset: 0x00026534
		public bool DeleteList(string RepairIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Repair ");
			stringBuilder.Append(" where RepairID in (" + RepairIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00028380 File Offset: 0x00026580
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
			new OA_Goods_Repair();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00028420 File Offset: 0x00026620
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

		// Token: 0x06000213 RID: 531 RVA: 0x00028C0C File Offset: 0x00026E0C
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

		// Token: 0x06000214 RID: 532 RVA: 0x00028C68 File Offset: 0x00026E68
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

		// Token: 0x06000215 RID: 533 RVA: 0x00028D00 File Offset: 0x00026F00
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

		// Token: 0x06000216 RID: 534 RVA: 0x00028DB8 File Offset: 0x00026FB8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_Repair ");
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

		// Token: 0x06000217 RID: 535 RVA: 0x00028E14 File Offset: 0x00027014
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

		// Token: 0x06000218 RID: 536 RVA: 0x00028EC8 File Offset: 0x000270C8
		public string GetStatus(string p, bool color)
		{
			string format = string.Empty;
			CommonEnum.GoodRepairStatus goodRepairStatus = (CommonEnum.GoodRepairStatus)Enum.Parse(typeof(CommonEnum.GoodRepairStatus), p);
			string description = EnumDescription.GetDescription(goodRepairStatus);
			switch (goodRepairStatus)
			{
			case CommonEnum.GoodRepairStatus.reject:
				format = "<font color=red>{0}</font>";
				break;
			case CommonEnum.GoodRepairStatus.toaudit:
				format = "<font color=black>{0}</font>";
				break;
			case CommonEnum.GoodRepairStatus.toapply:
				format = "<font color=blue>{0}</font>";
				break;
			case CommonEnum.GoodRepairStatus.maintained:
				format = "<font color=green>{0}</font>";
				break;
			case CommonEnum.GoodRepairStatus.todelivery:
				format = "<font color=blue>{0}</font>";
				break;
			default:
				format = "{0}";
				break;
			}
			return string.Format(format, description);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00028F54 File Offset: 0x00027154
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

		// Token: 0x0600021A RID: 538 RVA: 0x0002902C File Offset: 0x0002722C
		public void SetOver(int repairId)
		{
			OA_Goods_Repair model = this.GetModel(repairId);
			if (model != null)
			{
				model.Status = new int?(2);
				this.Update(model);
			}
		}
	}
}
