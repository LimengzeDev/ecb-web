using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000014 RID: 20
	public class Train_XueDuanColumns
	{
		// Token: 0x060000FB RID: 251 RVA: 0x00015928 File Offset: 0x00014928
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnID", "Train_XueDuanColumns");
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0001594C File Offset: 0x0001494C
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000159AC File Offset: 0x000149AC
		public int Add(Train_XueDuanColumns model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnIntro", SqlDbType.NVarChar, 1000),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPic", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrlTarget", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnDock", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentNum", SqlDbType.Int),
				new SqlParameter("@ColumnType", SqlDbType.Int),
				new SqlParameter("@SubColumnId", SqlDbType.Int),
				new SqlParameter("@SubAppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRelated", SqlDbType.Bit, 1),
				new SqlParameter("@ListStyle", SqlDbType.Int)
			};
			array[0].Value = model.ColumnName;
			array[1].Value = model.ParentID;
			array[2].Value = model.ColumnIntro;
			array[3].Value = model.ApplicationId;
			array[4].Value = model.ColumnPic;
			array[5].Value = model.ColumnUrl;
			array[6].Value = model.ColumnUrlTarget;
			array[7].Value = model.ColumnStyle;
			array[8].Value = model.ColumnDock;
			array[9].Value = model.ContentNum;
			array[10].Value = model.ColumnType;
			array[11].Value = model.SubColumnId;
			array[12].Value = model.SubAppId;
			array[13].Value = model.IsRelated;
			array[14].Value = model.ListStyle;
			int num;
			return DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_ADD", array, out num, null);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00015BE0 File Offset: 0x00014BE0
		public void Update(Train_XueDuanColumns model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnIntro", SqlDbType.NVarChar, 1000),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPic", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnUrlTarget", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ColumnDock", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentNum", SqlDbType.Int),
				new SqlParameter("@ColumnOrderId", SqlDbType.Int),
				new SqlParameter("@CountNum", SqlDbType.Int),
				new SqlParameter("@ColumnType", SqlDbType.Int),
				new SqlParameter("@SubColumnId", SqlDbType.Int),
				new SqlParameter("@SubAppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRelated", SqlDbType.Bit, 1),
				new SqlParameter("@ListStyle", SqlDbType.Int)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnName;
			array[2].Value = model.ParentID;
			array[3].Value = model.ColumnIntro;
			array[4].Value = model.ApplicationId;
			array[5].Value = model.ColumnPic;
			array[6].Value = model.ColumnUrl;
			array[7].Value = model.ColumnUrlTarget;
			array[8].Value = model.ColumnStyle;
			array[9].Value = model.ColumnDock;
			array[10].Value = model.ContentNum;
			array[11].Value = model.ColumnOrderId;
			array[12].Value = model.CountNum;
			array[13].Value = model.ColumnType;
			array[14].Value = model.SubColumnId;
			array[15].Value = model.SubAppId;
			array[16].Value = model.IsRelated;
			array[17].Value = model.ListStyle;
			int num;
			DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_Update", array, out num, null);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00015E7C File Offset: 0x00014E7C
		public int Delete(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num;
			return DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_Delete", array, out num, null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00015EC4 File Offset: 0x00014EC4
		public Train_XueDuanColumns GetModelByColumnName(Guid ApplicationId, string ColumnName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnName", SqlDbType.VarChar, 100)
			};
			array[0].Value = ApplicationId;
			array[1].Value = ColumnName;
			Train_XueDuanColumns train_XueDuanColumns = new Train_XueDuanColumns();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_GetModelByColumnName", array, "ds", null);
			Train_XueDuanColumns result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				train_XueDuanColumns.ColumnName = dataSet.Tables[0].Rows[0]["ColumnName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					train_XueDuanColumns.ParentID = int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString());
				}
				train_XueDuanColumns.ColumnIntro = dataSet.Tables[0].Rows[0]["ColumnIntro"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					train_XueDuanColumns.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				train_XueDuanColumns.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_XueDuanColumns.ColumnPic = dataSet.Tables[0].Rows[0]["ColumnPic"].ToString();
				train_XueDuanColumns.ColumnUrl = dataSet.Tables[0].Rows[0]["ColumnUrl"].ToString();
				train_XueDuanColumns.ColumnUrlTarget = dataSet.Tables[0].Rows[0]["ColumnUrlTarget"].ToString();
				train_XueDuanColumns.ColumnDock = dataSet.Tables[0].Rows[0]["ColumnDock"].ToString();
				train_XueDuanColumns.ColumnStyle = dataSet.Tables[0].Rows[0]["ColumnStyle"].ToString();
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					train_XueDuanColumns.ChildNum = int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ContentNum"].ToString() != "")
				{
					train_XueDuanColumns.ContentNum = int.Parse(dataSet.Tables[0].Rows[0]["ContentNum"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					train_XueDuanColumns.ColumnOrder = int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ListStyle"].ToString() != "")
				{
					train_XueDuanColumns.ListStyle = int.Parse(dataSet.Tables[0].Rows[0]["ListStyle"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnType"].ToString() != "")
				{
					train_XueDuanColumns.ColumnType = int.Parse(dataSet.Tables[0].Rows[0]["ColumnType"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubAppId"].ToString() != "")
				{
					train_XueDuanColumns.SubAppId = new Guid(dataSet.Tables[0].Rows[0]["SubAppId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubColumnId"].ToString() != "")
				{
					train_XueDuanColumns.SubColumnId = int.Parse(dataSet.Tables[0].Rows[0]["SubColumnId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRelated"].ToString().ToLower() == "true")
					{
						train_XueDuanColumns.IsRelated = true;
					}
					else
					{
						train_XueDuanColumns.IsRelated = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					train_XueDuanColumns.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				result = train_XueDuanColumns;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000165D4 File Offset: 0x000155D4
		public Train_XueDuanColumns GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			Train_XueDuanColumns train_XueDuanColumns = new Train_XueDuanColumns();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_GetModel", array, "ds", null);
			Train_XueDuanColumns result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				train_XueDuanColumns.ColumnName = dataSet.Tables[0].Rows[0]["ColumnName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					train_XueDuanColumns.ParentID = int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString());
				}
				train_XueDuanColumns.ColumnIntro = dataSet.Tables[0].Rows[0]["ColumnIntro"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					train_XueDuanColumns.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				train_XueDuanColumns.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				train_XueDuanColumns.ColumnPic = dataSet.Tables[0].Rows[0]["ColumnPic"].ToString();
				train_XueDuanColumns.ColumnUrl = dataSet.Tables[0].Rows[0]["ColumnUrl"].ToString();
				train_XueDuanColumns.ColumnUrlTarget = dataSet.Tables[0].Rows[0]["ColumnUrlTarget"].ToString();
				train_XueDuanColumns.ColumnDock = dataSet.Tables[0].Rows[0]["ColumnDock"].ToString();
				train_XueDuanColumns.ColumnStyle = dataSet.Tables[0].Rows[0]["ColumnStyle"].ToString();
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					train_XueDuanColumns.ChildNum = int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ContentNum"].ToString() != "")
				{
					train_XueDuanColumns.ContentNum = int.Parse(dataSet.Tables[0].Rows[0]["ContentNum"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					train_XueDuanColumns.ColumnOrder = int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ListStyle"].ToString() != "")
				{
					train_XueDuanColumns.ListStyle = int.Parse(dataSet.Tables[0].Rows[0]["ListStyle"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnType"].ToString() != "")
				{
					train_XueDuanColumns.ColumnType = int.Parse(dataSet.Tables[0].Rows[0]["ColumnType"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubAppId"].ToString() != "")
				{
					train_XueDuanColumns.SubAppId = new Guid(dataSet.Tables[0].Rows[0]["SubAppId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SubColumnId"].ToString() != "")
				{
					train_XueDuanColumns.SubColumnId = int.Parse(dataSet.Tables[0].Rows[0]["SubColumnId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsRelated"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRelated"].ToString().ToLower() == "true")
					{
						train_XueDuanColumns.IsRelated = true;
					}
					else
					{
						train_XueDuanColumns.IsRelated = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					train_XueDuanColumns.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				result = train_XueDuanColumns;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00016CC8 File Offset: 0x00015CC8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_XueDuanColumns ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by ColumnOrder asc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00016D3C File Offset: 0x00015D3C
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
			stringBuilder.Append(" *  from Train_XueDuanColumns ");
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

		// Token: 0x06000104 RID: 260 RVA: 0x00016DFC File Offset: 0x00015DFC
		public int MoveUpOrDown(int ColumnID, bool UpOrDown)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int),
				new SqlParameter("@UpOrDown", SqlDbType.Bit, 1)
			};
			array[0].Value = ColumnID;
			array[1].Value = UpOrDown;
			int num;
			return DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_MoveUpDown", array, out num, null);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00016E60 File Offset: 0x00015E60
		public int DeleteAll(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int)
			};
			array[0].Value = ColumnID;
			int num;
			return DbHelperSQL.RunProcedure("UP_Train_XueDuanColumns_DeleteAll", array, out num, null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00016EA8 File Offset: 0x00015EA8
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from Train_XueDuanColumns");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), null).ToString());
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00016F10 File Offset: 0x00015F10
		public DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string strWhere, bool orderType, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.VarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.VarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.VarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.VarChar, 1000),
				new SqlParameter("@PageCount", SqlDbType.Int),
				new SqlParameter("@Where", SqlDbType.VarChar, 1000)
			};
			array[0].Value = tblName;
			array[1].Value = pkFieldName;
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = "";
			array[5].Value = orderConditon;
			array[6].Direction = ParameterDirection.Output;
			array[7].Value = strWhere;
			return DbHelperSQL.RunProcedure("up_Common_PageView", array, "ds", null);
		}
	}
}
