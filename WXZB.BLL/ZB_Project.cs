using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000010 RID: 16
	public class ZB_Project
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x0000FDD8 File Offset: 0x0000DFD8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Project");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000FE40 File Offset: 0x0000E040
		public bool Add(ZB_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Project(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ApplyCompanyId,ApplyTime,ProjectNo,ProjectName,BidDate,BidMoney,TenderManner,Supplier,DeliveryMethod,FundingSourceId,FundingInfo,PledgePeriodBegin,PledgePeriodEnd,GuaranteeMoney,DownPayment,DownPaymentDay,DownPaymentDesc,StagingRatio,StagingDesc,CheckStatus,CheckUserId,CheckTime,CheckComment,IsSubmit,GovernmentNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ApplyCompanyId,@ApplyTime,@ProjectNo,@ProjectName,@BidDate,@BidMoney,@TenderManner,@Supplier,@DeliveryMethod,@FundingSourceId,@FundingInfo,@PledgePeriodBegin,@PledgePeriodEnd,@GuaranteeMoney,@DownPayment,@DownPaymentDay,@DownPaymentDesc,@StagingRatio,@StagingDesc,@CheckStatus,@CheckUserId,@CheckTime,@CheckComment,@IsSubmit,@GovernmentNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ApplyCompanyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyTime", SqlDbType.DateTime),
				new SqlParameter("@ProjectNo", SqlDbType.NVarChar, 25),
				new SqlParameter("@ProjectName", SqlDbType.NVarChar, 200),
				new SqlParameter("@BidDate", SqlDbType.DateTime),
				new SqlParameter("@BidMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@TenderManner", SqlDbType.NVarChar, 25),
				new SqlParameter("@Supplier", SqlDbType.NVarChar, 200),
				new SqlParameter("@DeliveryMethod", SqlDbType.NVarChar, 1),
				new SqlParameter("@FundingSourceId", SqlDbType.NVarChar, 2),
				new SqlParameter("@FundingInfo", SqlDbType.NVarChar, 50),
				new SqlParameter("@PledgePeriodBegin", SqlDbType.DateTime),
				new SqlParameter("@PledgePeriodEnd", SqlDbType.DateTime),
				new SqlParameter("@GuaranteeMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@DownPayment", SqlDbType.Decimal, 9),
				new SqlParameter("@DownPaymentDay", SqlDbType.DateTime),
				new SqlParameter("@DownPaymentDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@StagingRatio", SqlDbType.Decimal, 9),
				new SqlParameter("@StagingDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@CheckStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckComment", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@GovernmentNo", SqlDbType.NVarChar, 25)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ApplyCompanyId;
			array[4].Value = model.ApplyTime;
			array[5].Value = model.ProjectNo;
			array[6].Value = model.ProjectName;
			array[7].Value = model.BidDate;
			array[8].Value = model.BidMoney;
			array[9].Value = model.TenderManner;
			array[10].Value = model.Supplier;
			array[11].Value = model.DeliveryMethod;
			array[12].Value = model.FundingSourceId;
			array[13].Value = model.FundingInfo;
			array[14].Value = model.PledgePeriodBegin;
			array[15].Value = model.PledgePeriodEnd;
			array[16].Value = model.GuaranteeMoney;
			array[17].Value = model.DownPayment;
			array[18].Value = model.DownPaymentDay;
			array[19].Value = model.DownPaymentDesc;
			array[20].Value = model.StagingRatio;
			array[21].Value = model.StagingDesc;
			array[22].Value = model.CheckStatus;
			array[23].Value = model.CheckUserId;
			array[24].Value = model.CheckTime;
			array[25].Value = model.CheckComment;
			array[26].Value = model.IsSubmit;
			array[27].Value = model.GovernmentNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000102B8 File Offset: 0x0000E4B8
		public bool Update(ZB_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Project set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ApplyCompanyId=@ApplyCompanyId,");
			stringBuilder.Append("ApplyTime=@ApplyTime,");
			stringBuilder.Append("ProjectNo=@ProjectNo,");
			stringBuilder.Append("ProjectName=@ProjectName,");
			stringBuilder.Append("BidDate=@BidDate,");
			stringBuilder.Append("BidMoney=@BidMoney,");
			stringBuilder.Append("TenderManner=@TenderManner,");
			stringBuilder.Append("Supplier=@Supplier,");
			stringBuilder.Append("DeliveryMethod=@DeliveryMethod,");
			stringBuilder.Append("FundingSourceId=@FundingSourceId,");
			stringBuilder.Append("FundingInfo=@FundingInfo,");
			stringBuilder.Append("PledgePeriodBegin=@PledgePeriodBegin,");
			stringBuilder.Append("PledgePeriodEnd=@PledgePeriodEnd,");
			stringBuilder.Append("GuaranteeMoney=@GuaranteeMoney,");
			stringBuilder.Append("DownPayment=@DownPayment,");
			stringBuilder.Append("DownPaymentDay=@DownPaymentDay,");
			stringBuilder.Append("DownPaymentDesc=@DownPaymentDesc,");
			stringBuilder.Append("StagingRatio=@StagingRatio,");
			stringBuilder.Append("StagingDesc=@StagingDesc,");
			stringBuilder.Append("CheckStatus=@CheckStatus,");
			stringBuilder.Append("CheckUserId=@CheckUserId,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("CheckComment=@CheckComment,");
			stringBuilder.Append("IsSubmit=@IsSubmit,");
			stringBuilder.Append("GovernmentNo=@GovernmentNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ApplyCompanyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyTime", SqlDbType.DateTime),
				new SqlParameter("@ProjectNo", SqlDbType.NVarChar, 25),
				new SqlParameter("@ProjectName", SqlDbType.NVarChar, 200),
				new SqlParameter("@BidDate", SqlDbType.DateTime),
				new SqlParameter("@BidMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@TenderManner", SqlDbType.NVarChar, 25),
				new SqlParameter("@Supplier", SqlDbType.NVarChar, 200),
				new SqlParameter("@DeliveryMethod", SqlDbType.NVarChar, 1),
				new SqlParameter("@FundingSourceId", SqlDbType.NVarChar, 2),
				new SqlParameter("@FundingInfo", SqlDbType.NVarChar, 50),
				new SqlParameter("@PledgePeriodBegin", SqlDbType.DateTime),
				new SqlParameter("@PledgePeriodEnd", SqlDbType.DateTime),
				new SqlParameter("@GuaranteeMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@DownPayment", SqlDbType.Decimal, 9),
				new SqlParameter("@DownPaymentDay", SqlDbType.DateTime),
				new SqlParameter("@DownPaymentDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@StagingRatio", SqlDbType.Decimal, 9),
				new SqlParameter("@StagingDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@CheckStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckComment", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@GovernmentNo", SqlDbType.NVarChar, 25),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ApplyCompanyId;
			array[3].Value = model.ApplyTime;
			array[4].Value = model.ProjectNo;
			array[5].Value = model.ProjectName;
			array[6].Value = model.BidDate;
			array[7].Value = model.BidMoney;
			array[8].Value = model.TenderManner;
			array[9].Value = model.Supplier;
			array[10].Value = model.DeliveryMethod;
			array[11].Value = model.FundingSourceId;
			array[12].Value = model.FundingInfo;
			array[13].Value = model.PledgePeriodBegin;
			array[14].Value = model.PledgePeriodEnd;
			array[15].Value = model.GuaranteeMoney;
			array[16].Value = model.DownPayment;
			array[17].Value = model.DownPaymentDay;
			array[18].Value = model.DownPaymentDesc;
			array[19].Value = model.StagingRatio;
			array[20].Value = model.StagingDesc;
			array[21].Value = model.CheckStatus;
			array[22].Value = model.CheckUserId;
			array[23].Value = model.CheckTime;
			array[24].Value = model.CheckComment;
			array[25].Value = model.IsSubmit;
			array[26].Value = model.GovernmentNo;
			array[27].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001085C File Offset: 0x0000EA5C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Project ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000108B8 File Offset: 0x0000EAB8
		public ZB_Project GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ApplyCompanyId,ApplyTime,ProjectNo,ProjectName,BidDate,BidMoney,TenderManner,Supplier,DeliveryMethod,FundingSourceId,FundingInfo,PledgePeriodBegin,PledgePeriodEnd,GuaranteeMoney,DownPayment,DownPaymentDay,DownPaymentDesc,StagingRatio,StagingDesc,CheckStatus,CheckUserId,CheckTime,CheckComment,IsSubmit,GovernmentNo from ZB_Project ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_Project zb_Project = new ZB_Project();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Project result;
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

		// Token: 0x060000D7 RID: 215 RVA: 0x00010970 File Offset: 0x0000EB70
		public ZB_Project DataRowToModel(DataRow row)
		{
			ZB_Project zb_Project = new ZB_Project();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Project.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Project.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Project.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ApplyCompanyId"] != null && row["ApplyCompanyId"].ToString() != "")
				{
					zb_Project.ApplyCompanyId = new Guid(row["ApplyCompanyId"].ToString());
				}
				if (row["ApplyTime"] != null && row["ApplyTime"].ToString() != "")
				{
					zb_Project.ApplyTime = new DateTime?(DateTime.Parse(row["ApplyTime"].ToString()));
				}
				if (row["ProjectNo"] != null)
				{
					zb_Project.ProjectNo = row["ProjectNo"].ToString();
				}
				if (row["ProjectName"] != null)
				{
					zb_Project.ProjectName = row["ProjectName"].ToString();
				}
				if (row["BidDate"] != null && row["BidDate"].ToString() != "")
				{
					zb_Project.BidDate = new DateTime?(DateTime.Parse(row["BidDate"].ToString()));
				}
				if (row["BidMoney"] != null && row["BidMoney"].ToString() != "")
				{
					zb_Project.BidMoney = new decimal?(decimal.Parse(row["BidMoney"].ToString()));
				}
				if (row["TenderManner"] != null)
				{
					zb_Project.TenderManner = row["TenderManner"].ToString();
				}
				if (row["Supplier"] != null)
				{
					zb_Project.Supplier = row["Supplier"].ToString();
				}
				if (row["DeliveryMethod"] != null)
				{
					zb_Project.DeliveryMethod = row["DeliveryMethod"].ToString();
				}
				if (row["FundingSourceId"] != null)
				{
					zb_Project.FundingSourceId = row["FundingSourceId"].ToString();
				}
				if (row["FundingInfo"] != null)
				{
					zb_Project.FundingInfo = row["FundingInfo"].ToString();
				}
				if (row["PledgePeriodBegin"] != null && row["PledgePeriodBegin"].ToString() != "")
				{
					zb_Project.PledgePeriodBegin = new DateTime?(DateTime.Parse(row["PledgePeriodBegin"].ToString()));
				}
				if (row["PledgePeriodEnd"] != null && row["PledgePeriodEnd"].ToString() != "")
				{
					zb_Project.PledgePeriodEnd = new DateTime?(DateTime.Parse(row["PledgePeriodEnd"].ToString()));
				}
				if (row["GuaranteeMoney"] != null && row["GuaranteeMoney"].ToString() != "")
				{
					zb_Project.GuaranteeMoney = new decimal?(decimal.Parse(row["GuaranteeMoney"].ToString()));
				}
				if (row["DownPayment"] != null && row["DownPayment"].ToString() != "")
				{
					zb_Project.DownPayment = new decimal?(decimal.Parse(row["DownPayment"].ToString()));
				}
				if (row["DownPaymentDay"] != null && row["DownPaymentDay"].ToString() != "")
				{
					zb_Project.DownPaymentDay = new DateTime?(DateTime.Parse(row["DownPaymentDay"].ToString()));
				}
				if (row["DownPaymentDesc"] != null)
				{
					zb_Project.DownPaymentDesc = row["DownPaymentDesc"].ToString();
				}
				if (row["StagingRatio"] != null && row["StagingRatio"].ToString() != "")
				{
					zb_Project.StagingRatio = new decimal?(decimal.Parse(row["StagingRatio"].ToString()));
				}
				if (row["StagingDesc"] != null)
				{
					zb_Project.StagingDesc = row["StagingDesc"].ToString();
				}
				if (row["CheckStatus"] != null)
				{
					zb_Project.CheckStatus = row["CheckStatus"].ToString();
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					zb_Project.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					zb_Project.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["CheckComment"] != null)
				{
					zb_Project.CheckComment = row["CheckComment"].ToString();
				}
				if (row["IsSubmit"] != null && row["IsSubmit"].ToString() != "")
				{
					if (row["IsSubmit"].ToString() == "1" || row["IsSubmit"].ToString().ToLower() == "true")
					{
						zb_Project.IsSubmit = true;
					}
					else
					{
						zb_Project.IsSubmit = false;
					}
				}
				if (row["GovernmentNo"] != null)
				{
					zb_Project.GovernmentNo = row["GovernmentNo"].ToString();
				}
			}
			return zb_Project;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000110E8 File Offset: 0x0000F2E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ApplyCompanyId,ApplyTime,ProjectNo,ProjectName,BidDate,BidMoney,TenderManner,Supplier,DeliveryMethod,FundingSourceId,FundingInfo,PledgePeriodBegin,PledgePeriodEnd,GuaranteeMoney,DownPayment,DownPaymentDay,DownPaymentDesc,StagingRatio,StagingDesc,CheckStatus,CheckUserId,CheckTime,CheckComment,IsSubmit,GovernmentNo ");
			stringBuilder.Append(" FROM ZB_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00011150 File Offset: 0x0000F350
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ApplyCompanyId,ApplyTime,ProjectNo,ProjectName,BidDate,BidMoney,TenderManner,Supplier,DeliveryMethod,FundingSourceId,FundingInfo,PledgePeriodBegin,PledgePeriodEnd,GuaranteeMoney,DownPayment,DownPaymentDay,DownPaymentDesc,StagingRatio,StagingDesc,CheckStatus,CheckUserId,CheckTime,CheckComment,IsSubmit,GovernmentNo ");
			stringBuilder.Append(" FROM ZB_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000111FC File Offset: 0x0000F3FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Project ");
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

		// Token: 0x060000DB RID: 219 RVA: 0x00011270 File Offset: 0x0000F470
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
			stringBuilder.Append(")AS Row, T.*  from ZB_Project T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00011334 File Offset: 0x0000F534
		public bool Exists(string ProjectNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Project");
			stringBuilder.Append(" where ProjectNo=@ProjectNo AND ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectNo", SqlDbType.NVarChar, 25),
				new SqlParameter("@ColumnId", SqlDbType.Int, 32)
			};
			array[0].Value = ProjectNo;
			array[1].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public bool Delete(Guid Id)
		{
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
			ZB_Qrcode_Order zb_Qrcode_Order2 = new ZB_Qrcode_Order();
			bool result;
			if (!zb_Qrcode_Order2.ExistsByProjectId(Id))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("BEGIN TRANSACTION");
				stringBuilder.Append("  DECLARE @errorSum INT SET @errorSum=0");
				stringBuilder.Append("  DELETE FROM dbo.ZB_DeviceInfo");
				stringBuilder.Append("  WHERE ProjectId=@Id ");
				stringBuilder.Append("  SET @errorSum=@errorSum+@@error");
				stringBuilder.Append("  DELETE FROM dbo.ZB_Project");
				stringBuilder.Append("  WHERE Id=@Id ");
				stringBuilder.Append("  SET @errorSum=@errorSum+@@error ");
				stringBuilder.Append("  IF @errorSum<>0");
				stringBuilder.Append("  BEGIN ROLLBACK TRANSACTION END");
				stringBuilder.Append("  ELSE BEGIN COMMIT TRANSACTION END");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
				};
				array[0].Value = Id;
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
				result = (num > 0);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000114C8 File Offset: 0x0000F6C8
		public bool CheckProject(ZB_Project model, string wlstatus)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BEGIN TRAN up_check_project ");
			stringBuilder.Append("DECLARE @tran_error int; ");
			stringBuilder.Append("SET @tran_error = 0; ");
			stringBuilder.Append(" BEGIN TRY         \r\n                 update ZB_Project set CheckStatus=@CheckStatus,CheckUserId=@CheckUserId,CheckTime=@CheckTime,CheckComment=@CheckComment where ID=@ID \r\n                 SET @tran_error = @tran_error + @@ERROR\r\n                 if @CheckStatus='1'\r\n                   begin\r\n                     UPDATE ZB_DeviceInfo SET WLStatus=@WLStatus where ProjectId=@ID \r\n                     SET @tran_error = @tran_error + @@ERROR \r\n                   end \r\n                 END TRY \r\n                 BEGIN CATCH \r\n                 SET @tran_error = @tran_error + 1 \r\n                 END CATCH");
			stringBuilder.Append(" IF(@tran_error > 0) \r\n                   BEGIN \r\n                     ROLLBACK TRAN; \r\n                   END \r\n                 ELSE \r\n                   BEGIN \r\n                     COMMIT TRAN; \r\n                   END");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime, 8),
				new SqlParameter("@CheckComment", SqlDbType.NVarChar, 200),
				new SqlParameter("@CheckStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@WLStatus", SqlDbType.NVarChar, 1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.CheckUserId;
			array[2].Value = model.CheckTime;
			array[3].Value = model.CheckComment;
			array[4].Value = model.CheckStatus;
			array[5].Value = wlstatus;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
