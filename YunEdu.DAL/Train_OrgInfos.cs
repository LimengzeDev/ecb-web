using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002E RID: 46
	public class Train_OrgInfos
	{
		// Token: 0x0600025D RID: 605 RVA: 0x000325F4 File Offset: 0x000315F4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_OrgInfos ");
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

		// Token: 0x0600025E RID: 606 RVA: 0x00032668 File Offset: 0x00031668
		public bool Exists(Guid OrgInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrgInfoID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_OrgInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000326CC File Offset: 0x000316CC
		public int Add(Train_OrgInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgInfoID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ParentProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.OrgInfoID;
			array[1].Value = model.OrgID;
			array[2].Value = model.ProjectId;
			array[3].Value = model.ParentProjectId;
			array[4].Value = model.CreateTime;
			int num;
			return DbHelperSQL.RunProcedure("Train_OrgInfos_ADD", array, out num, null);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000327AC File Offset: 0x000317AC
		public bool Update(Train_OrgInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgInfoID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrgID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ParentProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.OrgInfoID;
			array[1].Value = model.OrgID;
			array[2].Value = model.ProjectId;
			array[3].Value = model.ParentProjectId;
			array[4].Value = model.CreateTime;
			DbHelperSQL.RunProcedure("Train_OrgInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000328A4 File Offset: 0x000318A4
		public bool Delete(Guid OrgInfoID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrgInfoID;
			DbHelperSQL.RunProcedure("Train_OrgInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00032904 File Offset: 0x00031904
		public bool DeleteList(string OrgInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_OrgInfos ");
			stringBuilder.Append(" where OrgInfoID in (" + OrgInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00032960 File Offset: 0x00031960
		public Train_OrgInfos GetModel(Guid OrgInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrgInfoID;
			Train_OrgInfos train_OrgInfos = new Train_OrgInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_OrgInfos_GetModel", array, "ds", null);
			Train_OrgInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["OrgInfoID"] != null && dataSet.Tables[0].Rows[0]["OrgInfoID"].ToString() != "")
				{
					train_OrgInfos.OrgInfoID = new Guid(dataSet.Tables[0].Rows[0]["OrgInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["OrgID"] != null && dataSet.Tables[0].Rows[0]["OrgID"].ToString() != "")
				{
					train_OrgInfos.OrgID = new Guid(dataSet.Tables[0].Rows[0]["OrgID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_OrgInfos.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					train_OrgInfos.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_OrgInfos.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				result = train_OrgInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00032CCC File Offset: 0x00031CCC
		public Train_OrgInfos GetModel(Guid OrgID, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrgID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = OrgID;
			array[1].Value = ProjectId;
			Train_OrgInfos train_OrgInfos = new Train_OrgInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_OrgInfos_GetModelByOrgIdProjectId", array, "ds", null);
			Train_OrgInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["OrgInfoID"] != null && dataSet.Tables[0].Rows[0]["OrgInfoID"].ToString() != "")
				{
					train_OrgInfos.OrgInfoID = new Guid(dataSet.Tables[0].Rows[0]["OrgInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["OrgID"] != null && dataSet.Tables[0].Rows[0]["OrgID"].ToString() != "")
				{
					train_OrgInfos.OrgID = new Guid(dataSet.Tables[0].Rows[0]["OrgID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_OrgInfos.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					train_OrgInfos.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_OrgInfos.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				result = train_OrgInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00033058 File Offset: 0x00032058
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select OrgInfoID,OrgID,ProjectId,CreateTime,ParentProjectId ");
			stringBuilder.Append(" FROM Train_OrgInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000330C0 File Offset: 0x000320C0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" OrgInfoID,OrgID,ProjectId,CreateTime,ParentProjectId ");
			stringBuilder.Append(" FROM Train_OrgInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0003316C File Offset: 0x0003216C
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
				stringBuilder.Append("order by T.OrgInfoID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_OrgInfos T ");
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
