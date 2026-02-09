using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000020 RID: 32
	public class ecb_Mode_Config
	{
		// Token: 0x0600019C RID: 412 RVA: 0x0001845C File Offset: 0x0001665C
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Mode_Config");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000184C0 File Offset: 0x000166C0
		public bool Add(ecb_Mode_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Mode_Config(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,ModeId,ShowType,WeekDays,StaTime,EndTime,ClassIds)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@ModeId,@ShowType,@WeekDays,@StaTime,@EndTime,@ClassIds)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ShowType", SqlDbType.Int, 4),
				new SqlParameter("@WeekDays", SqlDbType.NVarChar, 50),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ClassIds", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ModeId;
			array[4].Value = model.ShowType;
			array[5].Value = model.WeekDays;
			array[6].Value = model.StaTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.ClassIds;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00018668 File Offset: 0x00016868
		public bool Update(ecb_Mode_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Mode_Config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ModeId=@ModeId,");
			stringBuilder.Append("ShowType=@ShowType,");
			stringBuilder.Append("WeekDays=@WeekDays,");
			stringBuilder.Append("StaTime=@StaTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("ClassIds=@ClassIds");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ShowType", SqlDbType.Int, 4),
				new SqlParameter("@WeekDays", SqlDbType.NVarChar, 50),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@ClassIds", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ModeId;
			array[3].Value = model.ShowType;
			array[4].Value = model.WeekDays;
			array[5].Value = model.StaTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.ClassIds;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00018858 File Offset: 0x00016A58
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Mode_Config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000188D0 File Offset: 0x00016AD0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Mode_Config ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00018928 File Offset: 0x00016B28
		public ecb_Mode_Config GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,ModeId,ShowType,WeekDays,StaTime,EndTime,ClassIds from ecb_Mode_Config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_Mode_Config ecb_Mode_Config = new ecb_Mode_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Mode_Config result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000189D8 File Offset: 0x00016BD8
		public ecb_Mode_Config DataRowToModel(DataRow row)
		{
			ecb_Mode_Config ecb_Mode_Config = new ecb_Mode_Config();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_Mode_Config.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Mode_Config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Mode_Config.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ModeId"] != null && row["ModeId"].ToString() != "";
				if (flag5)
				{
					ecb_Mode_Config.ModeId = new Guid(row["ModeId"].ToString());
				}
				bool flag6 = row["ShowType"] != null && row["ShowType"].ToString() != "";
				if (flag6)
				{
					ecb_Mode_Config.ShowType = int.Parse(row["ShowType"].ToString());
				}
				bool flag7 = row["WeekDays"] != null;
				if (flag7)
				{
					ecb_Mode_Config.WeekDays = row["WeekDays"].ToString();
				}
				bool flag8 = row["StaTime"] != null && row["StaTime"].ToString() != "";
				if (flag8)
				{
					ecb_Mode_Config.StaTime = DateTime.Parse(row["StaTime"].ToString());
				}
				bool flag9 = row["EndTime"] != null && row["EndTime"].ToString() != "";
				if (flag9)
				{
					ecb_Mode_Config.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				bool flag10 = row["ClassIds"] != null;
				if (flag10)
				{
					ecb_Mode_Config.ClassIds = row["ClassIds"].ToString();
				}
			}
			return ecb_Mode_Config;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00018C58 File Offset: 0x00016E58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,ModeId,ShowType,WeekDays,StaTime,EndTime,ClassIds ");
			stringBuilder.Append(" FROM ecb_Mode_Config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00018CBC File Offset: 0x00016EBC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,ModeId,ShowType,WeekDays,StaTime,EndTime,ClassIds ");
			stringBuilder.Append(" FROM ecb_Mode_Config ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00018D60 File Offset: 0x00016F60
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Mode_Config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00018DD0 File Offset: 0x00016FD0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Mode_Config T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
