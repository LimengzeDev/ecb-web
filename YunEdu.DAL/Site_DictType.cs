using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000025 RID: 37
	public class Site_DictType
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00024D84 File Offset: 0x00023D84
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("DictTypeId", "Site_DictType");
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00024DA8 File Offset: 0x00023DA8
		public bool Exists(int DictTypeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Site_DictType_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00024E08 File Offset: 0x00023E08
		public void Add(Site_DictType model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeTitle", SqlDbType.VarChar, 50),
				new SqlParameter("@DictTypeNo", SqlDbType.VarChar, 50)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.DictTypeTitle;
			array[2].Value = model.DictTypeNo;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_DictType_ADD", array, out num, null);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00024E88 File Offset: 0x00023E88
		public void Update(Site_DictType model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4),
				new SqlParameter("@DictTypeTitle", SqlDbType.VarChar, 50),
				new SqlParameter("@DictTypeNo", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.DictTypeId;
			array[1].Value = model.DictTypeTitle;
			array[2].Value = model.DictTypeNo;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_DictType_Update", array, out num, null);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00024F14 File Offset: 0x00023F14
		public void Delete(int DictTypeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			int num;
			DbHelperSQL.RunProcedure("UP_Site_DictType_Delete", array, out num, null);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00024F58 File Offset: 0x00023F58
		public Site_DictType GetModel(int DictTypeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			Site_DictType site_DictType = new Site_DictType();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Site_DictType_GetModel", array, "ds", null);
			Site_DictType result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["DictTypeId"].ToString() != "")
				{
					site_DictType.DictTypeId = int.Parse(dataSet.Tables[0].Rows[0]["DictTypeId"].ToString());
				}
				site_DictType.DictTypeTitle = dataSet.Tables[0].Rows[0]["DictTypeTitle"].ToString();
				site_DictType.DictTypeNo = dataSet.Tables[0].Rows[0]["DictTypeNo"].ToString();
				result = site_DictType;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000250A0 File Offset: 0x000240A0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Site_DictType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00025108 File Offset: 0x00024108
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
			array[0].Value = "Site_DictType";
			array[1].Value = "DictTypeId";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPage", array, "ds", null);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0002520C File Offset: 0x0002420C
		public DataSet GetList(string strWhere, int TopNum, string OrderByCondition)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TopNum == 0)
			{
				stringBuilder.Append("SELECT ");
			}
			else
			{
				stringBuilder.Append("SELECT Top ");
				stringBuilder.Append(TopNum.ToString());
			}
			stringBuilder.Append(" *  from Site_DictType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (OrderByCondition.Trim() != "")
			{
				stringBuilder.Append(" order by ");
				stringBuilder.Append(OrderByCondition);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000252CC File Offset: 0x000242CC
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from Site_DictType");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), null).ToString());
		}
	}
}
