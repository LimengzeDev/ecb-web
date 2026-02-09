using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002A RID: 42
	public class Train_ExpertsInfos
	{
		// Token: 0x0600022B RID: 555 RVA: 0x0002A944 File Offset: 0x00029944
		public bool Exists(Guid ExpertInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertInfoID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_ExpertsInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0002A9A8 File Offset: 0x000299A8
		public void Add(Train_ExpertsInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertInfoID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ExpertInfoID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ExpertID;
			array[3].Value = model.ProjectId;
			array[4].Value = model.CreateTime;
			int num;
			DbHelperSQL.RunProcedure("Train_ExpertsInfos_ADD", array, out num, null);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0002AA84 File Offset: 0x00029A84
		public bool Update(Train_ExpertsInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertInfoID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ExpertInfoID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ExpertID;
			array[3].Value = model.ProjectId;
			array[4].Value = model.CreateTime;
			DbHelperSQL.RunProcedure("Train_ExpertsInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0002AB78 File Offset: 0x00029B78
		public bool Delete(Guid ExpertInfoID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertInfoID;
			DbHelperSQL.RunProcedure("Train_ExpertsInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002ABD8 File Offset: 0x00029BD8
		public bool DeleteList(string ExpertInfoIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_ExpertsInfos ");
			stringBuilder.Append(" where ExpertInfoID in (" + ExpertInfoIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0002AC34 File Offset: 0x00029C34
		public Train_ExpertsInfos GetModel(Guid ExpertInfoID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertInfoID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertInfoID;
			Train_ExpertsInfos train_ExpertsInfos = new Train_ExpertsInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_ExpertsInfos_GetModel", array, "ds", null);
			Train_ExpertsInfos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ExpertInfoID"].ToString() != "")
				{
					train_ExpertsInfos.ExpertInfoID = new Guid(dataSet.Tables[0].Rows[0]["ExpertInfoID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					train_ExpertsInfos.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ExpertID"].ToString() != "")
				{
					train_ExpertsInfos.ExpertID = new Guid(dataSet.Tables[0].Rows[0]["ExpertID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_ExpertsInfos.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					train_ExpertsInfos.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
				result = train_ExpertsInfos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0002AEDC File Offset: 0x00029EDC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_ExpertsInfos ");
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

		// Token: 0x06000232 RID: 562 RVA: 0x0002AF50 File Offset: 0x00029F50
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_ExpertsInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0002AFB8 File Offset: 0x00029FB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_ExpertsInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
