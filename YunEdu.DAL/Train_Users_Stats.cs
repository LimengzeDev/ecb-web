using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000013 RID: 19
	public class Train_Users_Stats
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00014608 File Offset: 0x00013608
		public bool Exists(Guid TrainUserStatId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserStatId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserStatId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Users_Stats_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0001466C File Offset: 0x0001366C
		public void Add(Train_Users_Stats model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserStatId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.VarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 200),
				new SqlParameter("@TName", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@StatNum1", SqlDbType.Int, 4),
				new SqlParameter("@StatNum2", SqlDbType.Int, 4),
				new SqlParameter("@StatNum3", SqlDbType.Int, 4),
				new SqlParameter("@StatNum4", SqlDbType.Int, 4),
				new SqlParameter("@StatNum5", SqlDbType.Int, 4),
				new SqlParameter("@StatNum6", SqlDbType.Int, 4),
				new SqlParameter("@StatNum7", SqlDbType.Int, 4),
				new SqlParameter("@StatNumSum", SqlDbType.Int, 4),
				new SqlParameter("@StatYear", SqlDbType.Int, 4),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserNo;
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.AreaName;
			array[4].Value = model.TName;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.StatNum1;
			array[8].Value = model.StatNum2;
			array[9].Value = model.StatNum3;
			array[10].Value = model.StatNum4;
			array[11].Value = model.StatNum5;
			array[12].Value = model.StatNum6;
			array[13].Value = model.StatNum7;
			array[14].Value = model.StatNumSum;
			array[15].Value = model.StatYear;
			array[16].Value = model.LastUpdateTime;
			int num;
			DbHelperSQL.RunProcedure("Train_Users_Stats_ADD", array, out num, null);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000148F4 File Offset: 0x000138F4
		public bool Update(Train_Users_Stats model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserStatId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.VarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaName", SqlDbType.VarChar, 200),
				new SqlParameter("@TName", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@StatNum1", SqlDbType.Int, 4),
				new SqlParameter("@StatNum2", SqlDbType.Int, 4),
				new SqlParameter("@StatNum3", SqlDbType.Int, 4),
				new SqlParameter("@StatNum4", SqlDbType.Int, 4),
				new SqlParameter("@StatNum5", SqlDbType.Int, 4),
				new SqlParameter("@StatNum6", SqlDbType.Int, 4),
				new SqlParameter("@StatNum7", SqlDbType.Int, 4),
				new SqlParameter("@StatNumSum", SqlDbType.Int, 4),
				new SqlParameter("@StatYear", SqlDbType.Int, 4),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainUserStatId;
			array[1].Value = model.UserNo;
			array[2].Value = model.UserId;
			array[3].Value = model.AreaName;
			array[4].Value = model.TName;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.StatNum1;
			array[8].Value = model.StatNum2;
			array[9].Value = model.StatNum3;
			array[10].Value = model.StatNum4;
			array[11].Value = model.StatNum5;
			array[12].Value = model.StatNum6;
			array[13].Value = model.StatNum7;
			array[14].Value = model.StatNumSum;
			array[15].Value = model.StatYear;
			array[16].Value = model.LastUpdateTime;
			DbHelperSQL.RunProcedure("Train_Users_Stats_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00014B98 File Offset: 0x00013B98
		public bool Delete(Guid TrainUserStatId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserStatId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserStatId;
			DbHelperSQL.RunProcedure("Train_Users_Stats_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00014BF8 File Offset: 0x00013BF8
		public bool DeleteList(string TrainUserStatIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Users_Stats ");
			stringBuilder.Append(" where TrainUserStatId in (" + TrainUserStatIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00014C54 File Offset: 0x00013C54
		public Train_Users_Stats GetModel(Guid TrainUserStatId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserStatId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserStatId;
			Train_Users_Stats train_Users_Stats = new Train_Users_Stats();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Users_Stats_GetModel", array, "ds", null);
			Train_Users_Stats result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainUserStatId"] != null && dataSet.Tables[0].Rows[0]["TrainUserStatId"].ToString() != "")
				{
					train_Users_Stats.TrainUserStatId = new Guid(dataSet.Tables[0].Rows[0]["TrainUserStatId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserNo"] != null && dataSet.Tables[0].Rows[0]["UserNo"].ToString() != "")
				{
					train_Users_Stats.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserId"] != null && dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Users_Stats.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["AreaName"] != null && dataSet.Tables[0].Rows[0]["AreaName"].ToString() != "")
				{
					train_Users_Stats.AreaName = dataSet.Tables[0].Rows[0]["AreaName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["TName"] != null && dataSet.Tables[0].Rows[0]["TName"].ToString() != "")
				{
					train_Users_Stats.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Users_Stats.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Users_Stats.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["StatNum1"] != null && dataSet.Tables[0].Rows[0]["StatNum1"].ToString() != "")
				{
					train_Users_Stats.StatNum1 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum1"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum2"] != null && dataSet.Tables[0].Rows[0]["StatNum2"].ToString() != "")
				{
					train_Users_Stats.StatNum2 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum2"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum3"] != null && dataSet.Tables[0].Rows[0]["StatNum3"].ToString() != "")
				{
					train_Users_Stats.StatNum3 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum3"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum4"] != null && dataSet.Tables[0].Rows[0]["StatNum4"].ToString() != "")
				{
					train_Users_Stats.StatNum4 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum4"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum5"] != null && dataSet.Tables[0].Rows[0]["StatNum5"].ToString() != "")
				{
					train_Users_Stats.StatNum5 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum5"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum6"] != null && dataSet.Tables[0].Rows[0]["StatNum6"].ToString() != "")
				{
					train_Users_Stats.StatNum6 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum6"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNum7"] != null && dataSet.Tables[0].Rows[0]["StatNum7"].ToString() != "")
				{
					train_Users_Stats.StatNum7 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNum7"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatNumSum"] != null && dataSet.Tables[0].Rows[0]["StatNumSum"].ToString() != "")
				{
					train_Users_Stats.StatNumSum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatNumSum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StatYear"] != null && dataSet.Tables[0].Rows[0]["StatYear"].ToString() != "")
				{
					train_Users_Stats.StatYear = new int?(int.Parse(dataSet.Tables[0].Rows[0]["StatYear"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["LastUpdateTime"] != null && dataSet.Tables[0].Rows[0]["LastUpdateTime"].ToString() != "")
				{
					train_Users_Stats.LastUpdateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["LastUpdateTime"].ToString()));
				}
				result = train_Users_Stats;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000156D0 File Offset: 0x000146D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TrainUserStatId,UserNo,UserId,AreaName,TName,ColumnId,ColumnPath,StatNum1,StatNum2,StatNum3,StatNum4,StatNum5,StatNum6,StatNum7,StatNumSum,StatYear,LastUpdateTime ");
			stringBuilder.Append(" FROM Train_Users_Stats ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00015738 File Offset: 0x00014738
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TrainUserStatId,UserNo,UserId,AreaName,TName,ColumnId,ColumnPath,StatNum1,StatNum2,StatNum3,StatNum4,StatNum5,StatNum6,StatNum7,StatNumSum,StatYear,LastUpdateTime ");
			stringBuilder.Append(" FROM Train_Users_Stats ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000157E4 File Offset: 0x000147E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Users_Stats ");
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

		// Token: 0x060000F9 RID: 249 RVA: 0x00015858 File Offset: 0x00014858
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
				stringBuilder.Append("order by T.TrainUserStatId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_Users_Stats T ");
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
