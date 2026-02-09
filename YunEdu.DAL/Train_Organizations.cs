using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002D RID: 45
	public class Train_Organizations
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0003076C File Offset: 0x0002F76C
		public bool Exists(Guid OrganizationID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrganizationID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrganizationID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Organizations_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000307D0 File Offset: 0x0002F7D0
		public void Add(Train_Organizations model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrganizationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgName", SqlDbType.NVarChar, 200),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgNo", SqlDbType.VarChar, 50),
				new SqlParameter("@OrgPwd", SqlDbType.VarChar, 200),
				new SqlParameter("@ParentUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgDesc", SqlDbType.Text),
				new SqlParameter("@OrgAddress", SqlDbType.NVarChar, 200),
				new SqlParameter("@OrgPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgPrincipal", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgPrincipalPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgWorker", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgWorkerPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgEmail", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgZipCode", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgHardware", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgSoftware", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgTeacharTeam", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@OrgLegal", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalPhone", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalMobile", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalDoc", SqlDbType.Text)
			};
			array[0].Value = model.OrganizationID;
			array[1].Value = model.OrgName;
			array[2].Value = model.UserId;
			array[3].Value = model.OrgNo;
			array[4].Value = model.OrgPwd;
			array[5].Value = model.ParentUser;
			array[6].Value = model.OrgDesc;
			array[7].Value = model.OrgAddress;
			array[8].Value = model.OrgPhone;
			array[9].Value = model.OrgPrincipal;
			array[10].Value = model.OrgPrincipalPhone;
			array[11].Value = model.OrgWorker;
			array[12].Value = model.OrgWorkerPhone;
			array[13].Value = model.OrgEmail;
			array[14].Value = model.OrgZipCode;
			array[15].Value = model.OrgHardware;
			array[16].Value = model.OrgSoftware;
			array[17].Value = model.OrgTeacharTeam;
			array[18].Value = model.IsPassed;
			array[19].Value = model.PassTime;
			array[20].Value = model.PassBy;
			array[21].Value = model.ColumnId;
			array[22].Value = model.ColumnPath;
			array[23].Value = model.OrgLegal;
			array[24].Value = model.OrgLegalPhone;
			array[25].Value = model.OrgLegalMobile;
			array[26].Value = model.OrgLegalDoc;
			int num;
			DbHelperSQL.RunProcedure("Train_Organizations_ADD", array, out num, null);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00030BB4 File Offset: 0x0002FBB4
		public bool Update(Train_Organizations model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrganizationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgName", SqlDbType.NVarChar, 200),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgNo", SqlDbType.VarChar, 50),
				new SqlParameter("@OrgPwd", SqlDbType.VarChar, 200),
				new SqlParameter("@ParentUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgDesc", SqlDbType.Text),
				new SqlParameter("@OrgAddress", SqlDbType.NVarChar, 200),
				new SqlParameter("@OrgPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgPrincipal", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgPrincipalPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgWorker", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgWorkerPhone", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgEmail", SqlDbType.VarChar, 200),
				new SqlParameter("@OrgZipCode", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgHardware", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgSoftware", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgTeacharTeam", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@OrgLegal", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalPhone", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalMobile", SqlDbType.VarChar, 20),
				new SqlParameter("@OrgLegalDoc", SqlDbType.Text)
			};
			array[0].Value = model.OrganizationID;
			array[1].Value = model.OrgName;
			array[2].Value = model.UserId;
			array[3].Value = model.OrgNo;
			array[4].Value = model.OrgPwd;
			array[5].Value = model.ParentUser;
			array[6].Value = model.OrgDesc;
			array[7].Value = model.OrgAddress;
			array[8].Value = model.OrgPhone;
			array[9].Value = model.OrgPrincipal;
			array[10].Value = model.OrgPrincipalPhone;
			array[11].Value = model.OrgWorker;
			array[12].Value = model.OrgWorkerPhone;
			array[13].Value = model.OrgEmail;
			array[14].Value = model.OrgZipCode;
			array[15].Value = model.OrgHardware;
			array[16].Value = model.OrgSoftware;
			array[17].Value = model.OrgTeacharTeam;
			array[18].Value = model.IsPassed;
			array[19].Value = model.PassTime;
			array[20].Value = model.PassBy;
			array[21].Value = model.ColumnId;
			array[22].Value = model.ColumnPath;
			array[23].Value = model.OrgLegal;
			array[24].Value = model.OrgLegalPhone;
			array[25].Value = model.OrgLegalMobile;
			array[26].Value = model.OrgLegalDoc;
			DbHelperSQL.RunProcedure("Train_Organizations_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00030FB4 File Offset: 0x0002FFB4
		public bool Delete(Guid OrganizationID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrganizationID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrganizationID;
			DbHelperSQL.RunProcedure("Train_Organizations_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00031014 File Offset: 0x00030014
		public bool DeleteList(string OrganizationIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Organizations ");
			stringBuilder.Append(" where OrganizationID in (" + OrganizationIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00031070 File Offset: 0x00030070
		public Train_Organizations GetModel(Guid OrganizationID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrganizationID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrganizationID;
			Train_Organizations train_Organizations = new Train_Organizations();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Organizations_GetModel", array, "ds", null);
			Train_Organizations result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["OrganizationID"].ToString() != "")
				{
					train_Organizations.OrganizationID = new Guid(dataSet.Tables[0].Rows[0]["OrganizationID"].ToString());
				}
				train_Organizations.OrgName = dataSet.Tables[0].Rows[0]["OrgName"].ToString();
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Organizations.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Organizations.OrgNo = dataSet.Tables[0].Rows[0]["OrgNo"].ToString();
				train_Organizations.OrgPwd = dataSet.Tables[0].Rows[0]["OrgPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentUser"].ToString() != "")
				{
					train_Organizations.ParentUser = new Guid(dataSet.Tables[0].Rows[0]["ParentUser"].ToString());
				}
				train_Organizations.OrgDesc = dataSet.Tables[0].Rows[0]["OrgDesc"].ToString();
				train_Organizations.OrgAddress = dataSet.Tables[0].Rows[0]["OrgAddress"].ToString();
				train_Organizations.OrgPhone = dataSet.Tables[0].Rows[0]["OrgPhone"].ToString();
				train_Organizations.OrgPrincipal = dataSet.Tables[0].Rows[0]["OrgPrincipal"].ToString();
				train_Organizations.OrgPrincipalPhone = dataSet.Tables[0].Rows[0]["OrgPrincipalPhone"].ToString();
				train_Organizations.OrgWorker = dataSet.Tables[0].Rows[0]["OrgWorker"].ToString();
				train_Organizations.OrgWorkerPhone = dataSet.Tables[0].Rows[0]["OrgWorkerPhone"].ToString();
				train_Organizations.OrgEmail = dataSet.Tables[0].Rows[0]["OrgEmail"].ToString();
				train_Organizations.OrgZipCode = dataSet.Tables[0].Rows[0]["OrgZipCode"].ToString();
				train_Organizations.OrgHardware = dataSet.Tables[0].Rows[0]["OrgHardware"].ToString();
				train_Organizations.OrgSoftware = dataSet.Tables[0].Rows[0]["OrgSoftware"].ToString();
				train_Organizations.OrgTeacharTeam = dataSet.Tables[0].Rows[0]["OrgTeacharTeam"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Organizations.IsPassed = true;
					}
					else
					{
						train_Organizations.IsPassed = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Organizations.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					train_Organizations.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Organizations.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Organizations.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegal"] != null && dataSet.Tables[0].Rows[0]["OrgLegal"].ToString() != "")
				{
					train_Organizations.OrgLegal = dataSet.Tables[0].Rows[0]["OrgLegal"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalPhone"] != null && dataSet.Tables[0].Rows[0]["OrgLegalPhone"].ToString() != "")
				{
					train_Organizations.OrgLegalPhone = dataSet.Tables[0].Rows[0]["OrgLegalPhone"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalMobile"] != null && dataSet.Tables[0].Rows[0]["OrgLegalMobile"].ToString() != "")
				{
					train_Organizations.OrgLegalMobile = dataSet.Tables[0].Rows[0]["OrgLegalMobile"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalDoc"] != null && dataSet.Tables[0].Rows[0]["OrgLegalDoc"].ToString() != "")
				{
					train_Organizations.OrgLegalDoc = dataSet.Tables[0].Rows[0]["OrgLegalDoc"].ToString();
				}
				result = train_Organizations;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000319E8 File Offset: 0x000309E8
		public Train_Organizations GetModel(string OrgNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgNo", SqlDbType.VarChar, 50)
			};
			array[0].Value = OrgNo;
			Train_Organizations train_Organizations = new Train_Organizations();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Organizations_GetModelByOrgNo", array, "ds", null);
			Train_Organizations result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["OrganizationID"].ToString() != "")
				{
					train_Organizations.OrganizationID = new Guid(dataSet.Tables[0].Rows[0]["OrganizationID"].ToString());
				}
				train_Organizations.OrgName = dataSet.Tables[0].Rows[0]["OrgName"].ToString();
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Organizations.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Organizations.OrgNo = dataSet.Tables[0].Rows[0]["OrgNo"].ToString();
				train_Organizations.OrgPwd = dataSet.Tables[0].Rows[0]["OrgPwd"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentUser"].ToString() != "")
				{
					train_Organizations.ParentUser = new Guid(dataSet.Tables[0].Rows[0]["ParentUser"].ToString());
				}
				train_Organizations.OrgDesc = dataSet.Tables[0].Rows[0]["OrgDesc"].ToString();
				train_Organizations.OrgAddress = dataSet.Tables[0].Rows[0]["OrgAddress"].ToString();
				train_Organizations.OrgPhone = dataSet.Tables[0].Rows[0]["OrgPhone"].ToString();
				train_Organizations.OrgPrincipal = dataSet.Tables[0].Rows[0]["OrgPrincipal"].ToString();
				train_Organizations.OrgPrincipalPhone = dataSet.Tables[0].Rows[0]["OrgPrincipalPhone"].ToString();
				train_Organizations.OrgWorker = dataSet.Tables[0].Rows[0]["OrgWorker"].ToString();
				train_Organizations.OrgWorkerPhone = dataSet.Tables[0].Rows[0]["OrgWorkerPhone"].ToString();
				train_Organizations.OrgEmail = dataSet.Tables[0].Rows[0]["OrgEmail"].ToString();
				train_Organizations.OrgZipCode = dataSet.Tables[0].Rows[0]["OrgZipCode"].ToString();
				train_Organizations.OrgHardware = dataSet.Tables[0].Rows[0]["OrgHardware"].ToString();
				train_Organizations.OrgSoftware = dataSet.Tables[0].Rows[0]["OrgSoftware"].ToString();
				train_Organizations.OrgTeacharTeam = dataSet.Tables[0].Rows[0]["OrgTeacharTeam"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Organizations.IsPassed = true;
					}
					else
					{
						train_Organizations.IsPassed = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Organizations.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					train_Organizations.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Organizations.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Organizations.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegal"] != null && dataSet.Tables[0].Rows[0]["OrgLegal"].ToString() != "")
				{
					train_Organizations.OrgLegal = dataSet.Tables[0].Rows[0]["OrgLegal"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalPhone"] != null && dataSet.Tables[0].Rows[0]["OrgLegalPhone"].ToString() != "")
				{
					train_Organizations.OrgLegalPhone = dataSet.Tables[0].Rows[0]["OrgLegalPhone"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalMobile"] != null && dataSet.Tables[0].Rows[0]["OrgLegalMobile"].ToString() != "")
				{
					train_Organizations.OrgLegalMobile = dataSet.Tables[0].Rows[0]["OrgLegalMobile"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgLegalDoc"] != null && dataSet.Tables[0].Rows[0]["OrgLegalDoc"].ToString() != "")
				{
					train_Organizations.OrgLegalDoc = dataSet.Tables[0].Rows[0]["OrgLegalDoc"].ToString();
				}
				result = train_Organizations;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0003235C File Offset: 0x0003135C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Organizations ");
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

		// Token: 0x06000259 RID: 601 RVA: 0x000323D0 File Offset: 0x000313D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *  ");
			stringBuilder.Append(" FROM Train_Organizations ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00032438 File Offset: 0x00031438
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_Organizations ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000324E4 File Offset: 0x000314E4
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "Train_Organizations";
			array[1].Value = "OrganizationID";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("up_Common_PageView", array, "ds", null);
		}
	}
}
