using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000007 RID: 7
	public class ZB_DeviceInfo
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_DeviceInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006C08 File Offset: 0x00004E08
		public bool Add(ZB_DeviceInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_DeviceInfo(");
			stringBuilder.Append("Id,DeviceCode,DeviceName,ModelId,TypeId,ColumnPath,ColumnId,SiteId,SitePath,EquipTime,GuaranteePeriod,GuaranteeMonth,DeviceState,MaintenanceNum,QRCode,CreateTime,CreateUser,DevicePrice,BaoFeiTime,BaoFeiReason,MarkBaoFeiUser,MoneyPlace,IsBfPass,IsBfPassReason,AllocationId,ProjectId,IsSubmitCountry,WLStatus,EquipNo,QRCodeNo,Owner,AssignDate,Supplier,WaitStorageCreator,WaitStorageDate,AssignNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@DeviceCode,@DeviceName,@ModelId,@TypeId,@ColumnPath,@ColumnId,@SiteId,@SitePath,@EquipTime,@GuaranteePeriod,@GuaranteeMonth,@DeviceState,@MaintenanceNum,@QRCode,@CreateTime,@CreateUser,@DevicePrice,@BaoFeiTime,@BaoFeiReason,@MarkBaoFeiUser,@MoneyPlace,@IsBfPass,@IsBfPassReason,@AllocationId,@ProjectId,@IsSubmitCountry,@WLStatus,@EquipNo,@QRCodeNo,@Owner,@AssignDate,@Supplier,@WaitStorageCreator,@WaitStorageDate,@AssignNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeviceCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeviceName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ModelId", SqlDbType.Int, 4),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SiteId", SqlDbType.Int, 4),
				new SqlParameter("@SitePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@EquipTime", SqlDbType.DateTime),
				new SqlParameter("@GuaranteePeriod", SqlDbType.DateTime),
				new SqlParameter("@GuaranteeMonth", SqlDbType.Int, 4),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@MaintenanceNum", SqlDbType.Int, 4),
				new SqlParameter("@QRCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DevicePrice", SqlDbType.Decimal, 9),
				new SqlParameter("@BaoFeiTime", SqlDbType.DateTime),
				new SqlParameter("@BaoFeiReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@MarkBaoFeiUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MoneyPlace", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsBfPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsBfPassReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@AllocationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSubmitCountry", SqlDbType.Bit, 1),
				new SqlParameter("@WLStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@EquipNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@QRCodeNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Owner", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AssignDate", SqlDbType.DateTime),
				new SqlParameter("@Supplier", SqlDbType.NVarChar, 200),
				new SqlParameter("@WaitStorageCreator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WaitStorageDate", SqlDbType.DateTime),
				new SqlParameter("@AssignNo", SqlDbType.NVarChar, 20)
			};
			array[0].Value = model.Id;
			array[1].Value = model.DeviceCode;
			array[2].Value = model.DeviceName;
			array[3].Value = model.ModelId;
			array[4].Value = model.TypeId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.ColumnId;
			array[7].Value = model.SiteId;
			array[8].Value = model.SitePath;
			array[9].Value = model.EquipTime;
			array[10].Value = model.GuaranteePeriod;
			array[11].Value = model.GuaranteeMonth;
			array[12].Value = model.DeviceState;
			array[13].Value = model.MaintenanceNum;
			array[14].Value = model.QRCode;
			array[15].Value = model.CreateTime;
			array[16].Value = model.CreateUser;
			array[17].Value = model.DevicePrice;
			array[18].Value = model.BaoFeiTime;
			array[19].Value = model.BaoFeiReason;
			array[20].Value = model.MarkBaoFeiUser;
			array[21].Value = model.MoneyPlace;
			array[22].Value = model.IsBfPass;
			array[23].Value = model.IsBfPassReason;
			array[24].Value = model.AllocationId;
			array[25].Value = model.ProjectId;
			array[26].Value = model.IsSubmitCountry;
			array[27].Value = model.WLStatus;
			array[28].Value = model.EquipNo;
			array[29].Value = model.QRCodeNo;
			array[30].Value = model.Owner;
			array[31].Value = model.AssignDate;
			array[32].Value = model.Supplier;
			array[33].Value = model.WaitStorageCreator;
			array[34].Value = model.WaitStorageDate;
			array[35].Value = model.AssignNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000071AC File Offset: 0x000053AC
		public bool Update(ZB_DeviceInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DeviceInfo set ");
			stringBuilder.Append("DeviceCode=@DeviceCode,");
			stringBuilder.Append("DeviceName=@DeviceName,");
			stringBuilder.Append("ModelId=@ModelId,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("SiteId=@SiteId,");
			stringBuilder.Append("SitePath=@SitePath,");
			stringBuilder.Append("EquipTime=@EquipTime,");
			stringBuilder.Append("GuaranteePeriod=@GuaranteePeriod,");
			stringBuilder.Append("GuaranteeMonth=@GuaranteeMonth,");
			stringBuilder.Append("DeviceState=@DeviceState,");
			stringBuilder.Append("MaintenanceNum=@MaintenanceNum,");
			stringBuilder.Append("QRCode=@QRCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("DevicePrice=@DevicePrice,");
			stringBuilder.Append("BaoFeiTime=@BaoFeiTime,");
			stringBuilder.Append("BaoFeiReason=@BaoFeiReason,");
			stringBuilder.Append("MarkBaoFeiUser=@MarkBaoFeiUser,");
			stringBuilder.Append("MoneyPlace=@MoneyPlace,");
			stringBuilder.Append("IsBfPass=@IsBfPass,");
			stringBuilder.Append("IsBfPassReason=@IsBfPassReason,");
			stringBuilder.Append("AllocationId=@AllocationId,");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("IsSubmitCountry=@IsSubmitCountry,");
			stringBuilder.Append("WLStatus=@WLStatus,");
			stringBuilder.Append("EquipNo=@EquipNo,");
			stringBuilder.Append("QRCodeNo=@QRCodeNo,");
			stringBuilder.Append("Owner=@Owner,");
			stringBuilder.Append("AssignDate=@AssignDate,");
			stringBuilder.Append("Supplier=@Supplier,");
			stringBuilder.Append("WaitStorageCreator=@WaitStorageCreator,");
			stringBuilder.Append("WaitStorageDate=@WaitStorageDate,");
			stringBuilder.Append("AssignNo=@AssignNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeviceCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeviceName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ModelId", SqlDbType.Int, 4),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SiteId", SqlDbType.Int, 4),
				new SqlParameter("@SitePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@EquipTime", SqlDbType.DateTime),
				new SqlParameter("@GuaranteePeriod", SqlDbType.DateTime),
				new SqlParameter("@GuaranteeMonth", SqlDbType.Int, 4),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@MaintenanceNum", SqlDbType.Int, 4),
				new SqlParameter("@QRCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DevicePrice", SqlDbType.Decimal, 9),
				new SqlParameter("@BaoFeiTime", SqlDbType.DateTime),
				new SqlParameter("@BaoFeiReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@MarkBaoFeiUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MoneyPlace", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsBfPass", SqlDbType.Bit, 1),
				new SqlParameter("@IsBfPassReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@AllocationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSubmitCountry", SqlDbType.Bit, 1),
				new SqlParameter("@WLStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@EquipNo", SqlDbType.NVarChar, 10),
				new SqlParameter("@QRCodeNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Owner", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AssignDate", SqlDbType.DateTime),
				new SqlParameter("@Supplier", SqlDbType.NVarChar, 200),
				new SqlParameter("@WaitStorageCreator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WaitStorageDate", SqlDbType.DateTime),
				new SqlParameter("@AssignNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.DeviceCode;
			array[1].Value = model.DeviceName;
			array[2].Value = model.ModelId;
			array[3].Value = model.TypeId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ColumnId;
			array[6].Value = model.SiteId;
			array[7].Value = model.SitePath;
			array[8].Value = model.EquipTime;
			array[9].Value = model.GuaranteePeriod;
			array[10].Value = model.GuaranteeMonth;
			array[11].Value = model.DeviceState;
			array[12].Value = model.MaintenanceNum;
			array[13].Value = model.QRCode;
			array[14].Value = model.CreateTime;
			array[15].Value = model.CreateUser;
			array[16].Value = model.DevicePrice;
			array[17].Value = model.BaoFeiTime;
			array[18].Value = model.BaoFeiReason;
			array[19].Value = model.MarkBaoFeiUser;
			array[20].Value = model.MoneyPlace;
			array[21].Value = model.IsBfPass;
			array[22].Value = model.IsBfPassReason;
			array[23].Value = model.AllocationId;
			array[24].Value = model.ProjectId;
			array[25].Value = model.IsSubmitCountry;
			array[26].Value = model.WLStatus;
			array[27].Value = model.EquipNo;
			array[28].Value = model.QRCodeNo;
			array[29].Value = model.Owner;
			array[30].Value = model.AssignDate;
			array[31].Value = model.Supplier;
			array[32].Value = model.WaitStorageCreator;
			array[33].Value = model.WaitStorageDate;
			array[34].Value = model.AssignNo;
			array[35].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000078DC File Offset: 0x00005ADC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DeviceInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000795C File Offset: 0x00005B5C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DeviceInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000079B8 File Offset: 0x00005BB8
		public ZB_DeviceInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,DeviceCode,DeviceName,ModelId,TypeId,ColumnPath,ColumnId,SiteId,SitePath,EquipTime,GuaranteePeriod,GuaranteeMonth,DeviceState,MaintenanceNum,QRCode,CreateTime,CreateUser,DevicePrice,BaoFeiTime,BaoFeiReason,MarkBaoFeiUser,MoneyPlace,IsBfPass,IsBfPassReason,AllocationId,ProjectId,IsSubmitCountry,WLStatus,EquipNo,QRCodeNo,Owner,AssignDate,Supplier,WaitStorageCreator,WaitStorageDate,AssignNo from ZB_DeviceInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_DeviceInfo zb_DeviceInfo = new ZB_DeviceInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_DeviceInfo result;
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

		// Token: 0x0600004E RID: 78 RVA: 0x00007A70 File Offset: 0x00005C70
		public ZB_DeviceInfo DataRowToModel(DataRow row)
		{
			ZB_DeviceInfo zb_DeviceInfo = new ZB_DeviceInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_DeviceInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["DeviceCode"] != null)
				{
					zb_DeviceInfo.DeviceCode = row["DeviceCode"].ToString();
				}
				if (row["DeviceName"] != null)
				{
					zb_DeviceInfo.DeviceName = row["DeviceName"].ToString();
				}
				if (row["ModelId"] != null && row["ModelId"].ToString() != "")
				{
					zb_DeviceInfo.ModelId = new int?(int.Parse(row["ModelId"].ToString()));
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					zb_DeviceInfo.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_DeviceInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_DeviceInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["SiteId"] != null && row["SiteId"].ToString() != "")
				{
					zb_DeviceInfo.SiteId = new int?(int.Parse(row["SiteId"].ToString()));
				}
				if (row["SitePath"] != null)
				{
					zb_DeviceInfo.SitePath = row["SitePath"].ToString();
				}
				if (row["EquipTime"] != null && row["EquipTime"].ToString() != "")
				{
					zb_DeviceInfo.EquipTime = new DateTime?(DateTime.Parse(row["EquipTime"].ToString()));
				}
				if (row["GuaranteePeriod"] != null && row["GuaranteePeriod"].ToString() != "")
				{
					zb_DeviceInfo.GuaranteePeriod = new DateTime?(DateTime.Parse(row["GuaranteePeriod"].ToString()));
				}
				if (row["GuaranteeMonth"] != null && row["GuaranteeMonth"].ToString() != "")
				{
					zb_DeviceInfo.GuaranteeMonth = new int?(int.Parse(row["GuaranteeMonth"].ToString()));
				}
				if (row["DeviceState"] != null && row["DeviceState"].ToString() != "")
				{
					zb_DeviceInfo.DeviceState = new int?(int.Parse(row["DeviceState"].ToString()));
				}
				if (row["MaintenanceNum"] != null && row["MaintenanceNum"].ToString() != "")
				{
					zb_DeviceInfo.MaintenanceNum = new int?(int.Parse(row["MaintenanceNum"].ToString()));
				}
				if (row["QRCode"] != null)
				{
					zb_DeviceInfo.QRCode = row["QRCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_DeviceInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					zb_DeviceInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["DevicePrice"] != null && row["DevicePrice"].ToString() != "")
				{
					zb_DeviceInfo.DevicePrice = new decimal?(decimal.Parse(row["DevicePrice"].ToString()));
				}
				if (row["BaoFeiTime"] != null && row["BaoFeiTime"].ToString() != "")
				{
					zb_DeviceInfo.BaoFeiTime = new DateTime?(DateTime.Parse(row["BaoFeiTime"].ToString()));
				}
				if (row["BaoFeiReason"] != null)
				{
					zb_DeviceInfo.BaoFeiReason = row["BaoFeiReason"].ToString();
				}
				if (row["MarkBaoFeiUser"] != null && row["MarkBaoFeiUser"].ToString() != "")
				{
					zb_DeviceInfo.MarkBaoFeiUser = new Guid(row["MarkBaoFeiUser"].ToString());
				}
				if (row["MoneyPlace"] != null)
				{
					zb_DeviceInfo.MoneyPlace = row["MoneyPlace"].ToString();
				}
				if (row["IsBfPass"] != null && row["IsBfPass"].ToString() != "")
				{
					if (row["IsBfPass"].ToString() == "1" || row["IsBfPass"].ToString().ToLower() == "true")
					{
						zb_DeviceInfo.IsBfPass = new bool?(true);
					}
					else
					{
						zb_DeviceInfo.IsBfPass = new bool?(false);
					}
				}
				if (row["IsBfPassReason"] != null)
				{
					zb_DeviceInfo.IsBfPassReason = row["IsBfPassReason"].ToString();
				}
				if (row["AllocationId"] != null && row["AllocationId"].ToString() != "")
				{
					zb_DeviceInfo.AllocationId = new Guid(row["AllocationId"].ToString());
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					zb_DeviceInfo.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["IsSubmitCountry"] != null && row["IsSubmitCountry"].ToString() != "")
				{
					if (row["IsSubmitCountry"].ToString() == "1" || row["IsSubmitCountry"].ToString().ToLower() == "true")
					{
						zb_DeviceInfo.IsSubmitCountry = true;
					}
					else
					{
						zb_DeviceInfo.IsSubmitCountry = false;
					}
				}
				if (row["WLStatus"] != null)
				{
					zb_DeviceInfo.WLStatus = row["WLStatus"].ToString();
				}
				if (row["EquipNo"] != null)
				{
					zb_DeviceInfo.EquipNo = row["EquipNo"].ToString();
				}
				if (row["QRCodeNo"] != null)
				{
					zb_DeviceInfo.QRCodeNo = row["QRCodeNo"].ToString();
				}
				if (row["Owner"] != null && row["Owner"].ToString() != "")
				{
					zb_DeviceInfo.Owner = new Guid(row["Owner"].ToString());
				}
				if (row["AssignDate"] != null && row["AssignDate"].ToString() != "")
				{
					zb_DeviceInfo.AssignDate = new DateTime?(DateTime.Parse(row["AssignDate"].ToString()));
				}
				if (row["Supplier"] != null)
				{
					zb_DeviceInfo.Supplier = row["Supplier"].ToString();
				}
				if (row["WaitStorageCreator"] != null && row["WaitStorageCreator"].ToString() != "")
				{
					zb_DeviceInfo.WaitStorageCreator = new Guid(row["WaitStorageCreator"].ToString());
				}
				if (row["WaitStorageDate"] != null && row["WaitStorageDate"].ToString() != "")
				{
					zb_DeviceInfo.WaitStorageDate = new DateTime?(DateTime.Parse(row["WaitStorageDate"].ToString()));
				}
				if (row["AssignNo"] != null)
				{
					zb_DeviceInfo.AssignNo = row["AssignNo"].ToString();
				}
			}
			return zb_DeviceInfo;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000084C8 File Offset: 0x000066C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,DeviceCode,DeviceName,ModelId,TypeId,ColumnPath,ColumnId,SiteId,SitePath,EquipTime,GuaranteePeriod,GuaranteeMonth,DeviceState,MaintenanceNum,QRCode,CreateTime,CreateUser,DevicePrice,BaoFeiTime,BaoFeiReason,MarkBaoFeiUser,MoneyPlace,IsBfPass,IsBfPassReason,AllocationId,ProjectId,IsSubmitCountry,WLStatus,EquipNo,QRCodeNo,Owner,AssignDate,Supplier,WaitStorageCreator,WaitStorageDate,AssignNo ");
			stringBuilder.Append(" FROM ZB_DeviceInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00008530 File Offset: 0x00006730
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,DeviceCode,DeviceName,ModelId,TypeId,ColumnPath,ColumnId,SiteId,SitePath,EquipTime,GuaranteePeriod,GuaranteeMonth,DeviceState,MaintenanceNum,QRCode,CreateTime,CreateUser,DevicePrice,BaoFeiTime,BaoFeiReason,MarkBaoFeiUser,MoneyPlace,IsBfPass,IsBfPassReason,AllocationId,ProjectId,IsSubmitCountry,WLStatus,EquipNo,QRCodeNo,Owner,AssignDate,Supplier,WaitStorageCreator,WaitStorageDate,AssignNo ");
			stringBuilder.Append(" FROM ZB_DeviceInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000085DC File Offset: 0x000067DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_DeviceInfo ");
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

		// Token: 0x06000052 RID: 82 RVA: 0x00008650 File Offset: 0x00006850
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_DeviceInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00008714 File Offset: 0x00006914
		public DataSet GetSchoolsStat(int columnId, int parentTypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @begin_date datetime;\r\n                            declare @end_date datetime;\r\n                            declare @ColumnPath nvarchar(100);\r\n                            declare @ParentId int;\r\n                            select @ColumnPath=ColumnPath from BM_Areas a where a.ColumnID=@ColumnId;\r\n                            select @ParentId=ColumnID  from BM_Areas a where CHARINDEX(a.ColumnPath,@ColumnPath)>0 and ColumnDepth=3;\r\n                            --去年最后一天\r\n                            set @begin_date=dateadd(ms,-3,DATEADD(yy, DATEDIFF(yy,0,getdate()), 0));\r\n                            --明年的第一天\r\n                            set @end_date=DATEADD(yy, DATEDIFF(yy,0,getdate())+1, 0); \r\n                            with deviceAll as\r\n                            (\r\n                             select a.*,b.TypePath from ZB_DeviceInfo a left join ZB_TypeInfo b on a.TypeId=b.Id left join BM_Areas c on a.ColumnId=c.ColumnID where a.ColumnPath like @ColumnPath+'%'\r\n                            ),\r\n                            deviceInfos as--正常状态的装备列表\r\n                            (\r\n                              select a.*,b.TypePath from ZB_DeviceInfo a left join ZB_TypeInfo b on a.TypeId=b.Id left join BM_Areas c on a.ColumnId=c.ColumnID where a.DeviceState<>4 and a.ColumnPath like @ColumnPath+'%'\r\n                            ),\r\n                            deviceInfos_bf as--报废状态的装备列表\r\n                            (\r\n                              select a.*,b.TypePath from ZB_DeviceInfo a left join ZB_TypeInfo b on a.TypeId=b.Id left join BM_Areas c on a.ColumnId=c.ColumnID where a.DeviceState=4 and a.ColumnPath like @ColumnPath+'%'\r\n                            )\r\n                            select \r\n                            a.Id,a.TypeName,a.ModelSize 'XingHao',a.Units,a.Price 'Price',\r\n                            (select COUNT(b.Id) from deviceInfos b where b.TypeId=a.Id ) 'CurrentAmount',\r\n                            isnull((select sum(b.DevicePrice) from deviceInfos b where b.TypeId=a.Id ),0) 'CurrentTotalMoney',\r\n                            (select COUNT(c.Id) from deviceAll c where c.TypeId=a.Id ) 'AllAmount',\r\n                            isnull((select sum(c.DevicePrice) from deviceAll c where c.TypeId=a.Id ),0) 'AllTotalMoney',\r\n                            (select COUNT(d.Id) from deviceInfos d where d.TypeId=a.Id  and d.CreateTime>@begin_date and d.CreateTime<@end_date) 'AddAmount',\r\n                            isnull((select sum(d.DevicePrice) from deviceInfos d where d.TypeId=a.Id and d.CreateTime>@begin_date and d.CreateTime<@end_date),0) 'AddMoney',\r\n                            (select COUNT(e.Id) from deviceInfos_bf e where e.TypeId=a.Id  and e.BaoFeiTime>@begin_date and e.BaoFeiTime<@end_date) 'BFAmount',\r\n                            isnull((select sum(e.DevicePrice) from deviceInfos_bf e where e.TypeId=a.Id and e.BaoFeiTime>@begin_date and e.BaoFeiTime<@end_date),0) 'BFMoney'\r\n                             from ZB_TypeInfo a where a.ColumnId = @ParentId and ParentID=@ParentTypeId AND a.IsPublish=1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@ParentTypeId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = parentTypeId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00008788 File Offset: 0x00006988
		public DataSet GetReportCustom(List<int> columnIds, List<int> deviceTypes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string arg = string.Join<int>(",", columnIds);
			string text = string.Join<int>(",", deviceTypes);
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (int num in deviceTypes)
			{
				stringBuilder2.AppendFormat("[{0}],", num);
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				"\r\n            SELECT * FROM \r\n            (\r\n              select '学校' AreaName,TypeName,cast(Id as nvarchar(10)) TypeId from ZB_TypeInfo where Id in (",
				text,
				")\r\n            ) p PIVOT\r\n            (max(TypeName) FOR TypeId IN (",
				stringBuilder2.ToString(),
				")) a\r\n            union all\r\n            select a.AreaName,"
			}));
			int num2 = 1;
			foreach (int num in deviceTypes)
			{
				stringBuilder.AppendFormat("cast((select COUNT(1) from ZB_DeviceInfo b where b.ColumnId=a.ColumnID and b.TypeId={0} and b.DeviceState<>5) as nvarchar(20))  '{1}'", num, num);
				if (num2 < deviceTypes.Count)
				{
					stringBuilder.Append(",");
				}
				num2++;
			}
			stringBuilder.AppendFormat("from BM_Areas a where ColumnID in ({0})", arg);
			stringBuilder.Append(" union all ");
			stringBuilder.Append(" select '总计：',");
			num2 = 1;
			foreach (int num in deviceTypes)
			{
				stringBuilder.AppendFormat("cast((select COUNT(1) from ZB_DeviceInfo b where b.ColumnId in ({0}) and b.TypeId={1} and b.DeviceState<>5) as nvarchar(20))  '{2}'", arg, num, num);
				if (num2 < deviceTypes.Count)
				{
					stringBuilder.Append(",");
				}
				num2++;
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000089B8 File Offset: 0x00006BB8
		public DataSet GetAmountStat(int columnId, string propeCode, string parentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @begin_date datetime;\r\n                            declare @end_date datetime;\r\n                            declare @ParentId int;\r\n                            declare @ColumnPath nvarchar(100);\r\n                            select @ColumnPath=ColumnPath from BM_Areas a where a.ColumnID=@ColumnId;\r\n                            select @ParentId=ColumnID  from BM_Areas a where CHARINDEX(a.ColumnPath,@ColumnPath)>0 and ColumnDepth=3;\r\n                            --去年最后一天\r\n                            set @begin_date=dateadd(ms,-3,DATEADD(yy, DATEDIFF(yy,0,getdate()), 0));\r\n                            --明年的第一天\r\n                            set @end_date=DATEADD(yy, DATEDIFF(yy,0,getdate())+1, 0); \r\n                            with deviceInfos as--正常状态的装备列表\r\n                             ");
			if (parentId != "")
			{
				stringBuilder.Append("(select \r\n                            a.*,b.TypePath\r\n                            from ZB_DeviceInfo a \r\n\r\n                             LEFT JOIN dbo.ZB_TypeInfo b\r\n                             ON   ( a.TypeId=b.Id )\r\n                            where \r\n                            a.DeviceState<>4 and a.ColumnPath like @ColumnPath+'%'  AND TypeId IN(SELECT id FROM  ZB_TypeInfo WHERE EduStageCode = @PropeCode\r\n                            )),                      \r\n                            deviceInfos_bf as--报废状态的装备列表\r\n                            (\r\n                             select \r\n                            a.*,b.TypePath\r\n                            from ZB_DeviceInfo a \r\n\r\n                             LEFT JOIN dbo.ZB_TypeInfo b\r\n                             ON   ( a.TypeId=b.Id )\r\n\r\n                            where \r\n                            a.DeviceState=4 and a.ColumnPath like @ColumnPath+'%'  AND TypeId IN(SELECT id FROM  ZB_TypeInfo WHERE EduStageCode = @PropeCode\r\n                            )\r\n                            ");
			}
			else
			{
				stringBuilder.Append("(select \r\n                            a.*,b.TypePath\r\n                            from ZB_DeviceInfo a \r\n                             LEFT JOIN dbo.ZB_TypeInfo b\r\n                             ON  a.TypeId = b.Id \r\n\r\n\r\n                            where \r\n                            a.DeviceState<>4 and a.ColumnPath like @ColumnPath+'%' AND\r\n                           ( b.ColumnID =@ColumnId AND b.IsPublish=0)OR (b.ColumnId=@PID AND b.IsPublish=1) ),\r\n\r\n                    \r\n                            deviceInfos_bf as--报废状态的装备列表\r\n                           (select \r\n                            a.*,b.TypePath\r\n                            from ZB_DeviceInfo a \r\n                             LEFT JOIN dbo.ZB_TypeInfo b\r\n                             ON  a.TypeId = b.Id \r\n\r\n\r\n                            where \r\n                            a.DeviceState=4 and a.ColumnPath like @ColumnPath+'%' AND\r\n      ( b.ColumnID =@ColumnId AND b.IsPublish=0)OR (b.ColumnId=@PID AND b.IsPublish=1) \r\n ");
			}
			stringBuilder.Append(" ) select a.TypeName,\r\n                            (select COUNT(b.Id) from deviceInfos b where CHARINDEX(convert(nvarchar(20),a.Id),b.TypePath)>0) 'CurrentAmount',\r\n                            isnull((select sum(b.DevicePrice) from deviceInfos b where CHARINDEX(convert(nvarchar(20),a.Id),b.TypePath)>0),0) 'CurrentTotalMoney',\r\n                            (select COUNT(c.Id) from deviceInfos c where CHARINDEX(convert(nvarchar(20),a.Id),c.TypePath)>0 and c.CreateTime>@begin_date and c.CreateTime<@end_date) 'AddAmount',\r\n                            isnull((select sum(c.DevicePrice) from deviceInfos c where CHARINDEX(convert(nvarchar(20),a.Id),c.TypePath)>0 and c.CreateTime>@begin_date and c.CreateTime<@end_date),0) 'AddMoney',\r\n                            (select COUNT(d.Id) from deviceInfos_bf d where CHARINDEX(convert(nvarchar(20),a.Id),d.TypePath)>0 and d.BaoFeiTime>@begin_date and d.BaoFeiTime<@end_date) 'BFAmount',\r\n                            isnull((select sum(e.DevicePrice) from deviceInfos_bf e where CHARINDEX(convert(nvarchar(20),a.Id),e.TypePath)>0 and e.BaoFeiTime>@begin_date and e.BaoFeiTime<@end_date),0) 'BFMoney'\r\n                            from ZB_TypeInfo a\r\n                            where (ColumnId = @ParentId AND ParentID = 0 AND IsPublish=1 AND EduStageCode=@PropeCode ) OR (ColumnId = @ColumnId AND ParentID = 0 AND IsPublish=0 AND EduStageCode=@PropeCode) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@PropeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PID", SqlDbType.Int)
			};
			array[0].Value = columnId;
			array[1].Value = propeCode;
			array[2].Value = parentId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00008A84 File Offset: 0x00006C84
		public string GetBrandName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n\r\nSELECT BrandName,ParentID FROM dbo.ZB_BrandInfo WHERE ID = (SELECT ModelId FROM dbo.ZB_DeviceInfo  WHERE id = '" + id.ToString() + "')");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				string str = dataTable.Rows[0]["BrandName"].ToString();
				string str2 = dataTable.Rows[0]["ParentID"].ToString();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("SELECT BrandName FROM dbo.ZB_BrandInfo WHERE id= " + str2);
				string str3 = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0].Rows[0]["BrandName"].ToString();
				StringBuilder stringBuilder3 = new StringBuilder();
				result = stringBuilder3.Append(str3 + "-" + str).ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00008BA4 File Offset: 0x00006DA4
		public string GetTypeName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n\r\nSELECT TypeName,ParentID FROM dbo.ZB_TypeInfo WHERE ID = (SELECT TypeId FROM dbo.ZB_DeviceInfo  WHERE id = '" + id.ToString() + "')");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				string str = dataTable.Rows[0]["TypeName"].ToString();
				string str2 = dataTable.Rows[0]["ParentID"].ToString();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("SELECT TypeName FROM dbo.ZB_TypeInfo WHERE id= " + str2);
				string str3 = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0].Rows[0]["TypeName"].ToString();
				StringBuilder stringBuilder3 = new StringBuilder();
				result = stringBuilder3.Append(str3 + "-" + str).ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00008CC4 File Offset: 0x00006EC4
		public string GetSiteName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder.Append("\r\n\r\nSELECT SiteName,ParentID FROM dbo.ZB_SiteInfo WHERE ID = (SELECT SiteId FROM dbo.ZB_DeviceInfo  WHERE id = '" + id.ToString() + "')");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				string str = dataTable.Rows[0]["SiteName"].ToString();
				string str2 = dataTable.Rows[0]["ParentID"].ToString();
				stringBuilder2.Append("SELECT SiteName FROM dbo.ZB_SiteInfo WHERE id= " + str2);
				string str3 = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0].Rows[0]["SiteName"].ToString();
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append(str3 + "-" + str);
				result = stringBuilder3.ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00008DE8 File Offset: 0x00006FE8
		public string GetDeviceName(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n\r\nSELECT DeviceName FROM dbo.ZB_DeviceInfo  WHERE id = '" + id.ToString() + "' ");
			string result;
			if (DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0].Rows.Count > 0)
			{
				result = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0].Rows[0][0].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00008E88 File Offset: 0x00007088
		public bool DeleteAll(Guid Id)
		{
			ArrayList arrayList = new ArrayList();
			ZB_MaintainRecord zb_MaintainRecord = new ZB_MaintainRecord();
			string str = Id.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(SELECT MaintenanceId FROM dbo.ZB_MaintenanceInfo WHERE DeviceId = '" + str + "')");
			arrayList.Add(string.Format("delete from ZB_MaintainReview  where MaintainId IN {0}", stringBuilder));
			arrayList.Add(string.Format("delete from ZB_SettleMent where MaintainId IN {0}", stringBuilder));
			arrayList.Add(string.Format("delete from ZB_MaintainCost where MaintainId IN {0}", stringBuilder));
			arrayList.Add(string.Format("delete from ZB_Company_MaintainInfo where MaintainId IN {0}", stringBuilder));
			arrayList.Add(string.Format("delete from ZB_MaintainRecord where MaintainId IN {0}", stringBuilder));
			arrayList.Add(string.Format("delete from ZB_MaintenanceInfo where DeviceId='{0}'", Id));
			arrayList.Add(string.Format("delete from ZB_DeviceInfo where Id='{0}'", Id));
			int num = DbHelperSQL.ExecuteSqlTran(arrayList, null);
			return num > 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00008F7C File Offset: 0x0000717C
		public DataSet GetExportExcelData(string _where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT ");
			stringBuilder.Append("a.DeviceName  AS '设备名称', a.DeviceCode AS '设备编号',a.DeviceState AS '设备状态',c.TypeName AS '类型',b.BrandName AS '品牌',e.SiteName AS '地点',f.SiteName AS '楼栋',d.AreaName AS '所属区域',a.EquipNo '设备标识码',a.QRCodeNo '二维码编号',a.CreateTime AS '入库时间'");
			stringBuilder.Append(" FROM dbo.ZB_DeviceInfo a ");
			stringBuilder.Append(" LEFT JOIN ZB_BrandInfo b on a.ModelId=b.Id LEFT JOIN ZB_TypeInfo c on a.TypeId=c.Id LEFT JOIN dbo.BM_Areas d ON a.ColumnPath=d.ColumnPath LEFT JOIN dbo.ZB_SiteInfo e ON a.SiteId=e.Id LEFT JOIN dbo.ZB_SiteInfo f ON e.ParentID=f.Id ");
			if (!string.IsNullOrEmpty(_where.Trim()))
			{
				stringBuilder.Append(" WHERE " + _where);
			}
			stringBuilder.Append(" order by a.ColumnId,TypeOrder,b.[Order],a.CreateTime desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00009000 File Offset: 0x00007200
		public DataSet GetList(Guid projectId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.TypeName,c.BrandName Module,a.TypeId,a.ModelId from ZB_DeviceInfo a ");
			stringBuilder.Append("left join ZB_TypeInfo b on a.TypeId=b.Id ");
			stringBuilder.Append("left join ZB_BrandInfo c on a.ModelId=c.Id ");
			stringBuilder.Append("where ProjectId=@ProjectId ");
			stringBuilder.Append("group by a.TypeId,a.ModelId,b.TypeName,c.BrandName order by a.TypeId,a.ModelId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = projectId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000908C File Offset: 0x0000728C
		public bool Update(Guid DeviceId, string QRCodePath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DeviceInfo set ");
			stringBuilder.Append("QRCode=@QRCode");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@QRCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = QRCodePath;
			array[1].Value = DeviceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00009134 File Offset: 0x00007334
		public bool Update(Guid ProjectId, bool IsSubmitCountry, string MoneyPlace)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DeviceInfo set ");
			stringBuilder.Append(" MoneyPlace=@MoneyPlace,");
			stringBuilder.Append(" IsSubmitCountry=@IsSubmitCountry");
			stringBuilder.Append("  where ProjectId=@ProjectId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MoneyPlace", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsSubmitCountry", SqlDbType.Bit, 1),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MoneyPlace;
			array[1].Value = IsSubmitCountry;
			array[2].Value = ProjectId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00009208 File Offset: 0x00007408
		public ZB_DeviceInfo GetModel(string qrcodeno)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 * from ZB_DeviceInfo ");
			stringBuilder.Append(" where QRCodeNo=@QRCodeNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@QRCodeNo", SqlDbType.NVarChar, 20)
			};
			array[0].Value = qrcodeno;
			ZB_DeviceInfo zb_DeviceInfo = new ZB_DeviceInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_DeviceInfo result;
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

		// Token: 0x06000060 RID: 96 RVA: 0x000092BC File Offset: 0x000074BC
		public DataSet GetInsuranceList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SUM(DevicePrice) AS Total,COUNT(*) AS Amount,AreaName,a.ColumnID FROM dbo.BM_Areas a INNER JOIN dbo.ZB_DeviceInfo b ON( a.ColumnID=b.ColumnId)");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY AreaName,a.ColumnID ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00009324 File Offset: 0x00007524
		public DataSet GetStandard(string ColumnId, string EduStageCode, bool isStandard)
		{
			string str = "#zb_standard" + DateTime.Now.ToString("mmssfff");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT ZB_rept_config.ColumnId,ZB_TypeInfo.ParentID,\r\n                    (CASE \r\n                        WHEN(ZB_TypeInfo.EduStageCode=1 AND TypeName='藏书总量'AND RuleDesc='1类')THEN 30*StudentAmount \r\n                        WHEN(ZB_TypeInfo.EduStageCode=1 AND TypeName='藏书总量'AND RuleDesc='2类')THEN 15*StudentAmount \r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='学生用计算机')THEN StudentAmount/15\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='机房教师用计算机(服务器)、交换机')THEN NetworkFacility\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='专任教师用计算机')THEN MajorTeacherAmount\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='多媒体教学设备')THEN ClassroomAmount\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='电子白板')THEN MultimediaFacility/2\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='复读机')THEN CEMTeacherAmount\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='(学科类软件)录音带、CD')THEN CEMTeacherAmount\r\n                        WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='(学科类软件)VCD、DVD、录像带、CD-ROM、DVD-ROM')THEN SubjectAmount*GradeClassAmount/4\r\n                    ELSE ISNULL(Count,0)END)standardCount,\r\n                (SELECT COUNT(0) FROM ZB_DeviceInfo WHERE ColumnId=ZB_rept_config.ColumnId AND TypeId = dbo.ZB_TypeInfo.Id)existsCount \r\n                INTO " + str + "  FROM ZB_TypeInfo ");
			stringBuilder.AppendLine("\r\n                INNER JOIN ZB_rept_config ON CHARINDEX(ZB_TypeInfo.ColumnPath+'|',ZB_rept_config.ColumnPath)>0 AND ZB_rept_config.EduStageCode=ZB_TypeInfo.EduStageCode\r\n                INNER JOIN ZB_ReportRule ON TypeId=ParentID AND UpperLimitNum>=ClassAmount AND LowerLimitNum<=ClassAmount \r\n                LEFT JOIN ZB_BaseNum ON IsCustom=0 AND ZB_BaseNum.TypeId=ZB_TypeInfo.Id AND ConfigId IN(ZB_ReportRule.Id)\r\n                WHERE ZB_TypeInfo.ColumnId=" + ColumnId + " AND IsPublish=1 AND ZB_TypeInfo.EduStageCode=" + EduStageCode);
			stringBuilder.AppendLine("SELECT a.ColumnId,AreaName,a.ParentID,TypeName,CEILING(CAST(SUM(standardCount)AS DECIMAL))standardCount,CEILING(CAST(SUM(existsCount)AS DECIMAL))existsCount ");
			if (!isStandard)
			{
				stringBuilder.Append(",CEILING(CAST(SUM((CASE WHEN(standardCount-existsCount<0)THEN 0 ELSE standardCount-existsCount END))AS DECIMAL))balance ");
			}
			stringBuilder.Append("FROM " + str + " a");
			stringBuilder.Append(" INNER JOIN BM_Areas ON BM_Areas.ColumnID=a.ColumnId  INNER JOIN ZB_TypeInfo ON ZB_TypeInfo.Id=a.ParentID ");
			if (isStandard)
			{
				stringBuilder.Append(" WHERE a.ColumnId NOT IN (SELECT DISTINCT ColumnId FROM " + str + " WHERE standardCount-existsCount>0) ");
			}
			else
			{
				stringBuilder.Append(" WHERE a.ColumnId IN (SELECT DISTINCT ColumnId FROM " + str + " WHERE standardCount-existsCount>0) ");
			}
			stringBuilder.Append(" GROUP BY a.ColumnId,AreaName,a.ParentID,TypeName  ORDER BY a.ColumnId,a.ParentID ");
			stringBuilder.Append(" DROP TABLE " + str);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00009430 File Offset: 0x00007630
		public DataTable GetChildStandard(string ColumnId, string EduStageCode, string parentTypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT TypeName,");
			stringBuilder.Append("(CASE \r\n                                WHEN(ZB_TypeInfo.EduStageCode=1 AND TypeName='藏书总量'AND RuleDesc='1类')THEN 30*StudentAmount \r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=1 AND TypeName='藏书总量'AND RuleDesc='2类')THEN 15*StudentAmount \r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='学生用计算机')THEN CEILING(CAST(StudentAmount AS DECIMAL)/15)\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='机房教师用计算机(服务器)、交换机')THEN NetworkFacility\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='专任教师用计算机')THEN MajorTeacherAmount\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='多媒体教学设备')THEN ClassroomAmount\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='电子白板')THEN CEILING(CAST(MultimediaFacility AS DECIMAL)/2)\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='复读机')THEN CEMTeacherAmount\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='(学科类软件)录音带、CD')THEN CEMTeacherAmount\r\n\t                            WHEN(ZB_TypeInfo.EduStageCode=2 AND TypeName='(学科类软件)VCD、DVD、录像带、CD-ROM、DVD-ROM')THEN CEILING(CAST(SubjectAmount*GradeClassAmount AS DECIMAL)/4)\r\n                            ELSE ISNULL(Count,0)END)标准数量,");
			stringBuilder.Append("(SELECT COUNT(0) FROM ZB_DeviceInfo WHERE ColumnId=ZB_rept_config.ColumnId AND TypeId=ZB_TypeInfo.Id)现存数量 FROM ZB_TypeInfo ");
			stringBuilder.Append(" INNER JOIN ZB_rept_config ON CHARINDEX(ZB_TypeInfo.ColumnPath+'|',ZB_rept_config.ColumnPath)>0 AND ZB_rept_config.EduStageCode=ZB_TypeInfo.EduStageCode ");
			stringBuilder.Append(" INNER JOIN ZB_ReportRule ON TypeId=ParentID AND UpperLimitNum>=ClassAmount AND LowerLimitNum<=ClassAmount ");
			stringBuilder.Append(" LEFT JOIN ZB_BaseNum ON IsCustom=0 AND dbo.ZB_BaseNum.TypeId=ZB_TypeInfo.Id AND ConfigId IN(ZB_ReportRule.Id)");
			stringBuilder.Append(string.Concat(new string[]
			{
				"WHERE IsPublish=1 AND ZB_TypeInfo.EduStageCode=",
				EduStageCode,
				" AND ParentID=",
				parentTypeId,
				" AND dbo.ZB_rept_config.ColumnId=",
				ColumnId
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
