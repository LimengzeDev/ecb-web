using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000006 RID: 6
	public class ZB_Company_MaintainInfo
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00005DC0 File Offset: 0x00003FC0
		public bool Add(ZB_Company_MaintainInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Company_MaintainInfo(");
			stringBuilder.Append("Id,MaintainId,IsApprove,ApproveUser,ApproveTime,ApproveIdea,CompanyId,SubmitCompanyTime,IsCountyApprove,CountyApproveTime,CountyApproveUser,CountyApproveIdea,CompaniessId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MaintainId,@IsApprove,@ApproveUser,@ApproveTime,@ApproveIdea,@CompanyId,@SubmitCompanyTime,@IsCountyApprove,@CountyApproveTime,@CountyApproveUser,@CountyApproveIdea,@CompaniessId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsApprove", SqlDbType.Bit, 1),
				new SqlParameter("@ApproveUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApproveTime", SqlDbType.DateTime),
				new SqlParameter("@ApproveIdea", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyId", SqlDbType.Int, 4),
				new SqlParameter("@SubmitCompanyTime", SqlDbType.DateTime),
				new SqlParameter("@IsCountyApprove", SqlDbType.Bit, 1),
				new SqlParameter("@CountyApproveTime", SqlDbType.DateTime),
				new SqlParameter("@CountyApproveUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyApproveIdea", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompaniessId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.MaintainId;
			array[2].Value = model.IsApprove;
			array[3].Value = model.ApproveUser;
			array[4].Value = model.ApproveTime;
			array[5].Value = model.ApproveIdea;
			array[6].Value = model.CompanyId;
			array[7].Value = model.SubmitCompanyTime;
			array[8].Value = model.IsCountyApprove;
			array[9].Value = model.CountyApproveTime;
			array[10].Value = model.CountyApproveUser;
			array[11].Value = model.CountyApproveIdea;
			array[12].Value = model.CompaniessId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00006014 File Offset: 0x00004214
		public bool Update(ZB_Company_MaintainInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Company_MaintainInfo set ");
			stringBuilder.Append("MaintainId=@MaintainId,");
			stringBuilder.Append("IsApprove=@IsApprove,");
			stringBuilder.Append("ApproveUser=@ApproveUser,");
			stringBuilder.Append("ApproveTime=@ApproveTime,");
			stringBuilder.Append("ApproveIdea=@ApproveIdea,");
			stringBuilder.Append("CompanyId=@CompanyId,");
			stringBuilder.Append("SubmitCompanyTime=@SubmitCompanyTime,");
			stringBuilder.Append("IsCountyApprove=@IsCountyApprove,");
			stringBuilder.Append("CountyApproveTime=@CountyApproveTime,");
			stringBuilder.Append("CountyApproveUser=@CountyApproveUser,");
			stringBuilder.Append("CountyApproveIdea=@CountyApproveIdea,");
			stringBuilder.Append("CompaniessId=@CompaniessId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsApprove", SqlDbType.Bit, 1),
				new SqlParameter("@ApproveUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApproveTime", SqlDbType.DateTime),
				new SqlParameter("@ApproveIdea", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyId", SqlDbType.Int, 4),
				new SqlParameter("@SubmitCompanyTime", SqlDbType.DateTime),
				new SqlParameter("@IsCountyApprove", SqlDbType.Bit, 1),
				new SqlParameter("@CountyApproveTime", SqlDbType.DateTime),
				new SqlParameter("@CountyApproveUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyApproveIdea", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompaniessId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MaintainId;
			array[1].Value = model.IsApprove;
			array[2].Value = model.ApproveUser;
			array[3].Value = model.ApproveTime;
			array[4].Value = model.ApproveIdea;
			array[5].Value = model.CompanyId;
			array[6].Value = model.SubmitCompanyTime;
			array[7].Value = model.IsCountyApprove;
			array[8].Value = model.CountyApproveTime;
			array[9].Value = model.CountyApproveUser;
			array[10].Value = model.CountyApproveIdea;
			array[11].Value = model.CompaniessId;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000062E0 File Offset: 0x000044E0
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Company_MaintainInfo ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006360 File Offset: 0x00004560
		public ZB_Company_MaintainInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MaintainId,IsApprove,ApproveUser,ApproveTime,ApproveIdea,CompanyId,SubmitCompanyTime,IsCountyApprove,CountyApproveTime,CountyApproveUser,CountyApproveIdea,CompaniessId from ZB_Company_MaintainInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_Company_MaintainInfo zb_Company_MaintainInfo = new ZB_Company_MaintainInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Company_MaintainInfo result;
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

		// Token: 0x06000041 RID: 65 RVA: 0x00006418 File Offset: 0x00004618
		public ZB_Company_MaintainInfo DataRowToModel(DataRow row)
		{
			ZB_Company_MaintainInfo zb_Company_MaintainInfo = new ZB_Company_MaintainInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Company_MaintainInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["MaintainId"] != null && row["MaintainId"].ToString() != "")
				{
					zb_Company_MaintainInfo.MaintainId = new Guid(row["MaintainId"].ToString());
				}
				if (row["IsApprove"] != null && row["IsApprove"].ToString() != "")
				{
					if (row["IsApprove"].ToString() == "1" || row["IsApprove"].ToString().ToLower() == "true")
					{
						zb_Company_MaintainInfo.IsApprove = true;
					}
					else
					{
						zb_Company_MaintainInfo.IsApprove = false;
					}
				}
				if (row["ApproveUser"] != null && row["ApproveUser"].ToString() != "")
				{
					zb_Company_MaintainInfo.ApproveUser = new Guid(row["ApproveUser"].ToString());
				}
				if (row["ApproveTime"] != null && row["ApproveTime"].ToString() != "")
				{
					zb_Company_MaintainInfo.ApproveTime = new DateTime?(DateTime.Parse(row["ApproveTime"].ToString()));
				}
				if (row["ApproveIdea"] != null)
				{
					zb_Company_MaintainInfo.ApproveIdea = row["ApproveIdea"].ToString();
				}
				if (row["CompanyId"] != null && row["CompanyId"].ToString() != "")
				{
					zb_Company_MaintainInfo.CompanyId = new int?(int.Parse(row["CompanyId"].ToString()));
				}
				if (row["SubmitCompanyTime"] != null && row["SubmitCompanyTime"].ToString() != "")
				{
					zb_Company_MaintainInfo.SubmitCompanyTime = new DateTime?(DateTime.Parse(row["SubmitCompanyTime"].ToString()));
				}
				if (row["IsCountyApprove"] != null && row["IsCountyApprove"].ToString() != "")
				{
					if (row["IsCountyApprove"].ToString() == "1" || row["IsCountyApprove"].ToString().ToLower() == "true")
					{
						zb_Company_MaintainInfo.IsCountyApprove = true;
					}
					else
					{
						zb_Company_MaintainInfo.IsCountyApprove = false;
					}
				}
				if (row["CountyApproveTime"] != null && row["CountyApproveTime"].ToString() != "")
				{
					zb_Company_MaintainInfo.CountyApproveTime = new DateTime?(DateTime.Parse(row["CountyApproveTime"].ToString()));
				}
				if (row["CountyApproveUser"] != null && row["CountyApproveUser"].ToString() != "")
				{
					zb_Company_MaintainInfo.CountyApproveUser = new Guid(row["CountyApproveUser"].ToString());
				}
				if (row["CountyApproveIdea"] != null)
				{
					zb_Company_MaintainInfo.CountyApproveIdea = row["CountyApproveIdea"].ToString();
				}
				if (row["CompaniessId"] != null && row["CompaniessId"].ToString() != "")
				{
					zb_Company_MaintainInfo.CompaniessId = new Guid(row["CompaniessId"].ToString());
				}
			}
			return zb_Company_MaintainInfo;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006898 File Offset: 0x00004A98
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MaintainId,IsApprove,ApproveUser,ApproveTime,ApproveIdea,CompanyId,SubmitCompanyTime,IsCountyApprove,CountyApproveTime,CountyApproveUser,CountyApproveIdea,CompaniessId ");
			stringBuilder.Append(" FROM ZB_Company_MaintainInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006900 File Offset: 0x00004B00
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MaintainId,IsApprove,ApproveUser,ApproveTime,ApproveIdea,CompanyId,SubmitCompanyTime,IsCountyApprove,CountyApproveTime,CountyApproveUser,CountyApproveIdea,CompaniessId ");
			stringBuilder.Append(" FROM ZB_Company_MaintainInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000069AC File Offset: 0x00004BAC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Company_MaintainInfo ");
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

		// Token: 0x06000045 RID: 69 RVA: 0x00006A20 File Offset: 0x00004C20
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
			stringBuilder.Append(")AS Row, T.*  from ZB_Company_MaintainInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006AE4 File Offset: 0x00004CE4
		public ZB_Company_MaintainInfo GetModelByMaintainId(Guid MaintenanceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MaintainId,IsApprove,ApproveUser,ApproveTime,ApproveIdea,CompanyId,SubmitCompanyTime,IsCountyApprove,CountyApproveTime,CountyApproveUser,CountyApproveIdea,CompaniessId  from ZB_Company_MaintainInfo ");
			stringBuilder.Append(" where MaintainId=@MaintainId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintenanceId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Company_MaintainInfo result;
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
	}
}
