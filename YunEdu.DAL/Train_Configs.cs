using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000027 RID: 39
	public class Train_Configs
	{
		// Token: 0x06000209 RID: 521 RVA: 0x00025C0C File Offset: 0x00024C0C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("TrainConfigId", "Train_Configs");
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00025C30 File Offset: 0x00024C30
		public bool Exists(int TrainConfigId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainConfigId", SqlDbType.Int, 4)
			};
			array[0].Value = TrainConfigId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Configs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00025C90 File Offset: 0x00024C90
		public int Add(Train_Configs model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainConfigId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 400),
				new SqlParameter("@CreditNum", SqlDbType.Int, 4),
				new SqlParameter("@CreditNumOption", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Year", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@IsCheckDate", SqlDbType.DateTime)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CreditNum;
			array[4].Value = model.CreditNumOption;
			array[5].Value = model.CreateDate;
			array[6].Value = model.Year;
			array[7].Value = model.IsCheck;
			array[8].Value = model.IsCheckDate;
			int num;
			DbHelperSQL.RunProcedure("Train_Configs_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00025DF8 File Offset: 0x00024DF8
		public bool Update(Train_Configs model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainConfigId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 400),
				new SqlParameter("@CreditNum", SqlDbType.Int, 4),
				new SqlParameter("@CreditNumOption", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Year", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@IsCheckDate", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainConfigId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CreditNum;
			array[4].Value = model.CreditNumOption;
			array[5].Value = model.CreateDate;
			array[6].Value = model.Year;
			array[7].Value = model.IsCheck;
			array[8].Value = model.IsCheckDate;
			DbHelperSQL.RunProcedure("Train_Configs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00025F74 File Offset: 0x00024F74
		public bool Delete(int TrainConfigId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainConfigId", SqlDbType.Int, 4)
			};
			array[0].Value = TrainConfigId;
			DbHelperSQL.RunProcedure("Train_Configs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00025FD4 File Offset: 0x00024FD4
		public bool DeleteList(string TrainConfigIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Configs ");
			stringBuilder.Append(" where TrainConfigId in (" + TrainConfigIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00026030 File Offset: 0x00025030
		public Train_Configs GetModel(int TrainConfigId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainConfigId", SqlDbType.Int, 4)
			};
			array[0].Value = TrainConfigId;
			Train_Configs train_Configs = new Train_Configs();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Configs_GetModel", array, "ds", null);
			Train_Configs result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainConfigId"] != null && dataSet.Tables[0].Rows[0]["TrainConfigId"].ToString() != "")
				{
					train_Configs.TrainConfigId = int.Parse(dataSet.Tables[0].Rows[0]["TrainConfigId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Configs.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Configs.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreditNum"] != null && dataSet.Tables[0].Rows[0]["CreditNum"].ToString() != "")
				{
					train_Configs.CreditNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CreditNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreditNumOption"] != null && dataSet.Tables[0].Rows[0]["CreditNumOption"].ToString() != "")
				{
					train_Configs.CreditNumOption = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CreditNumOption"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"] != null && dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Configs.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Year"] != null && dataSet.Tables[0].Rows[0]["Year"].ToString() != "")
				{
					train_Configs.Year = new int?(int.Parse(dataSet.Tables[0].Rows[0]["Year"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCheck"] != null && dataSet.Tables[0].Rows[0]["IsCheck"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCheck"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCheck"].ToString().ToLower() == "true")
					{
						train_Configs.IsCheck = new bool?(true);
					}
					else
					{
						train_Configs.IsCheck = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckDate"] != null && dataSet.Tables[0].Rows[0]["IsCheckDate"].ToString() != "")
				{
					train_Configs.IsCheckDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCheckDate"].ToString()));
				}
				result = train_Configs;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00026664 File Offset: 0x00025664
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TrainConfigId,ColumnId,ColumnPath,CreditNum,CreditNumOption,CreateDate,Year,IsCheck,IsCheckDate ");
			stringBuilder.Append(" FROM Train_Configs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000266CC File Offset: 0x000256CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TrainConfigId,ColumnId,ColumnPath,CreditNum,CreditNumOption,CreateDate,Year,IsCheck,IsCheckDate ");
			stringBuilder.Append(" FROM Train_Configs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00026778 File Offset: 0x00025778
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Configs ");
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

		// Token: 0x06000213 RID: 531 RVA: 0x000267EC File Offset: 0x000257EC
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
				stringBuilder.Append("order by T.TrainConfigId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_Configs T ");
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
