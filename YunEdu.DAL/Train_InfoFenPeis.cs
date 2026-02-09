using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002B RID: 43
	public class Train_InfoFenPeis
	{
		// Token: 0x06000235 RID: 565 RVA: 0x0002B070 File Offset: 0x0002A070
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("FenPeiId", "Train_InfoFenPeis");
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0002B094 File Offset: 0x0002A094
		public bool Exists(int FenPeiId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FenPeiId", SqlDbType.Int, 4)
			};
			array[0].Value = FenPeiId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_InfoFenPeis_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0002B0F4 File Offset: 0x0002A0F4
		public int Add(Train_InfoFenPeis model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FenPeiId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FenPeiNum", SqlDbType.Int, 4),
				new SqlParameter("@FenPeiStyle", SqlDbType.Int, 4),
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@Summary", SqlDbType.VarChar, 200),
				new SqlParameter("@ParentProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FenPeiCreateDate", SqlDbType.DateTime)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ProjectId;
			array[3].Value = model.FenPeiNum;
			array[4].Value = model.FenPeiStyle;
			array[5].Value = model.ToUserId;
			array[6].Value = model.FromUserId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.Summary;
			array[9].Value = model.ParentProjectId;
			array[10].Value = model.FenPeiCreateDate;
			int num;
			DbHelperSQL.RunProcedure("Train_InfoFenPeis_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002B2B0 File Offset: 0x0002A2B0
		public bool Update(Train_InfoFenPeis model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FenPeiId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FenPeiNum", SqlDbType.Int, 4),
				new SqlParameter("@FenPeiStyle", SqlDbType.Int, 4),
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@Summary", SqlDbType.VarChar, 200),
				new SqlParameter("@ParentProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FenPeiCreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.FenPeiId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ProjectId;
			array[3].Value = model.FenPeiNum;
			array[4].Value = model.FenPeiStyle;
			array[5].Value = model.ToUserId;
			array[6].Value = model.FromUserId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.Summary;
			array[9].Value = model.ParentProjectId;
			array[10].Value = model.FenPeiCreateDate;
			DbHelperSQL.RunProcedure("Train_InfoFenPeis_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0002B480 File Offset: 0x0002A480
		public bool Delete(int FenPeiId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FenPeiId", SqlDbType.Int, 4)
			};
			array[0].Value = FenPeiId;
			DbHelperSQL.RunProcedure("Train_InfoFenPeis_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002B4E0 File Offset: 0x0002A4E0
		public bool DeleteList(string FenPeiIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_InfoFenPeis ");
			stringBuilder.Append(" where FenPeiId in (" + FenPeiIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0002B53C File Offset: 0x0002A53C
		public Train_InfoFenPeis GetModelByToUserId(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ToUserId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = UserId;
			Train_InfoFenPeis train_InfoFenPeis = new Train_InfoFenPeis();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_InfoFenPeis_GetModelByToUserId", array, "ds", null);
			Train_InfoFenPeis result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["FenPeiId"] != null && dataSet.Tables[0].Rows[0]["FenPeiId"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiId = int.Parse(dataSet.Tables[0].Rows[0]["FenPeiId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_InfoFenPeis.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiNum"] != null && dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiStyle"] != null && dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiCreateDate"] != null && dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiCreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					train_InfoFenPeis.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FromUserId"] != null && dataSet.Tables[0].Rows[0]["FromUserId"].ToString() != "")
				{
					train_InfoFenPeis.FromUserId = new Guid(dataSet.Tables[0].Rows[0]["FromUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				train_InfoFenPeis.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_InfoFenPeis.Summary = dataSet.Tables[0].Rows[0]["Summary"].ToString();
				result = train_InfoFenPeis;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0002BB60 File Offset: 0x0002AB60
		public Train_InfoFenPeis GetModel(int FenPeiId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FenPeiId", SqlDbType.Int, 4)
			};
			array[0].Value = FenPeiId;
			Train_InfoFenPeis train_InfoFenPeis = new Train_InfoFenPeis();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_InfoFenPeis_GetModel", array, "ds", null);
			Train_InfoFenPeis result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["FenPeiId"] != null && dataSet.Tables[0].Rows[0]["FenPeiId"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiId = int.Parse(dataSet.Tables[0].Rows[0]["FenPeiId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_InfoFenPeis.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiNum"] != null && dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiStyle"] != null && dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiCreateDate"] != null && dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiCreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					train_InfoFenPeis.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FromUserId"] != null && dataSet.Tables[0].Rows[0]["FromUserId"].ToString() != "")
				{
					train_InfoFenPeis.FromUserId = new Guid(dataSet.Tables[0].Rows[0]["FromUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				train_InfoFenPeis.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_InfoFenPeis.Summary = dataSet.Tables[0].Rows[0]["Summary"].ToString();
				result = train_InfoFenPeis;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002C184 File Offset: 0x0002B184
		public Train_InfoFenPeis GetModelByToUserIdAndProjectId(Guid ToUserId, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ToUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ToUserId;
			array[1].Value = ProjectId;
			Train_InfoFenPeis train_InfoFenPeis = new Train_InfoFenPeis();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_InfoFenPeis_GetModelByToUserIdAndProjectId", array, "ds", null);
			Train_InfoFenPeis result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["FenPeiId"] != null && dataSet.Tables[0].Rows[0]["FenPeiId"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiId = int.Parse(dataSet.Tables[0].Rows[0]["FenPeiId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_InfoFenPeis.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiNum"] != null && dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiStyle"] != null && dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiCreateDate"] != null && dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiCreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					train_InfoFenPeis.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FromUserId"] != null && dataSet.Tables[0].Rows[0]["FromUserId"].ToString() != "")
				{
					train_InfoFenPeis.FromUserId = new Guid(dataSet.Tables[0].Rows[0]["FromUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				train_InfoFenPeis.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_InfoFenPeis.Summary = dataSet.Tables[0].Rows[0]["Summary"].ToString();
				result = train_InfoFenPeis;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002C7CC File Offset: 0x0002B7CC
		public Train_InfoFenPeis GetModelByColumnPathAndProjectId(string Columnpath, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Columnpath", SqlDbType.VarChar, 200),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Columnpath;
			array[1].Value = ProjectId;
			Train_InfoFenPeis train_InfoFenPeis = new Train_InfoFenPeis();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_InfoFenPeis_GetModelByColumnPathAndProjectId", array, "ds", null);
			Train_InfoFenPeis result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["FenPeiId"] != null && dataSet.Tables[0].Rows[0]["FenPeiId"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiId = int.Parse(dataSet.Tables[0].Rows[0]["FenPeiId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_InfoFenPeis.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"] != null && dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiNum"] != null && dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiStyle"] != null && dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["FenPeiStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["FenPeiCreateDate"] != null && dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString() != "")
				{
					train_InfoFenPeis.FenPeiCreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["FenPeiCreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ToUserId"] != null && dataSet.Tables[0].Rows[0]["ToUserId"].ToString() != "")
				{
					train_InfoFenPeis.ToUserId = new Guid(dataSet.Tables[0].Rows[0]["ToUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["FromUserId"] != null && dataSet.Tables[0].Rows[0]["FromUserId"].ToString() != "")
				{
					train_InfoFenPeis.FromUserId = new Guid(dataSet.Tables[0].Rows[0]["FromUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentProjectId"] != null && dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString() != "")
				{
					train_InfoFenPeis.ParentProjectId = new Guid(dataSet.Tables[0].Rows[0]["ParentProjectId"].ToString());
				}
				train_InfoFenPeis.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_InfoFenPeis.Summary = dataSet.Tables[0].Rows[0]["Summary"].ToString();
				result = train_InfoFenPeis;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0002CE10 File Offset: 0x0002BE10
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_InfoFenPeis ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0002CE78 File Offset: 0x0002BE78
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_InfoFenPeis ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002CF24 File Offset: 0x0002BF24
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_InfoFenPeis ");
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

		// Token: 0x06000242 RID: 578 RVA: 0x0002CF98 File Offset: 0x0002BF98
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
				stringBuilder.Append("order by T.FenPeiId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_InfoFenPeis T ");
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
