using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002F RID: 47
	public class Train_Panl
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0003323C File Offset: 0x0003223C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("PanlID", "Train_Panl");
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00033260 File Offset: 0x00032260
		public bool Exists(int PanlID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PanlID", SqlDbType.Int, 4)
			};
			array[0].Value = PanlID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Panl_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000332C0 File Offset: 0x000322C0
		public void Add(Train_Panl model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PanlID", SqlDbType.Int, 4),
				new SqlParameter("@PanlTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@PanlSummary", SqlDbType.NVarChar, 500),
				new SqlParameter("@PanlScore", SqlDbType.Int, 4)
			};
			array[0].Value = model.PanlID;
			array[1].Value = model.PanlTitle;
			array[2].Value = model.PanlSummary;
			array[3].Value = model.PanlScore;
			int num;
			DbHelperSQL.RunProcedure("Train_Panl_ADD", array, out num, null);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00033370 File Offset: 0x00032370
		public bool Update(Train_Panl model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PanlID", SqlDbType.Int, 4),
				new SqlParameter("@PanlTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@PanlSummary", SqlDbType.NVarChar, 500),
				new SqlParameter("@PanlScore", SqlDbType.Int, 4)
			};
			array[0].Value = model.PanlID;
			array[1].Value = model.PanlTitle;
			array[2].Value = model.PanlSummary;
			array[3].Value = model.PanlScore;
			DbHelperSQL.RunProcedure("Train_Panl_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0003343C File Offset: 0x0003243C
		public bool Delete(int PanlID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PanlID", SqlDbType.Int, 4)
			};
			array[0].Value = PanlID;
			DbHelperSQL.RunProcedure("Train_Panl_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0003349C File Offset: 0x0003249C
		public bool DeleteList(string PanlIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Panl ");
			stringBuilder.Append(" where PanlID in (" + PanlIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x000334F8 File Offset: 0x000324F8
		public Train_Panl GetModel(int PanlID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PanlID", SqlDbType.Int, 4)
			};
			array[0].Value = PanlID;
			Train_Panl train_Panl = new Train_Panl();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Panl_GetModel", array, "ds", null);
			Train_Panl result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["PanlID"].ToString() != "")
				{
					train_Panl.PanlID = int.Parse(dataSet.Tables[0].Rows[0]["PanlID"].ToString());
				}
				train_Panl.PanlTitle = dataSet.Tables[0].Rows[0]["PanlTitle"].ToString();
				train_Panl.PanlSummary = dataSet.Tables[0].Rows[0]["PanlSummary"].ToString();
				if (dataSet.Tables[0].Rows[0]["PanlScore"].ToString() != "")
				{
					train_Panl.PanlScore = int.Parse(dataSet.Tables[0].Rows[0]["PanlScore"].ToString());
				}
				result = train_Panl;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000336AC File Offset: 0x000326AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Panl ");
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

		// Token: 0x06000271 RID: 625 RVA: 0x00033720 File Offset: 0x00032720
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select PanlID,PanlTitle,PanlSummary,PanlScore ");
			stringBuilder.Append(" FROM Train_Panl ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00033788 File Offset: 0x00032788
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" PanlID,PanlTitle,PanlSummary,PanlScore ");
			stringBuilder.Append(" FROM Train_Panl ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
