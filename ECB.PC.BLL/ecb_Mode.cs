using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200001F RID: 31
	public class ecb_Mode
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00017C74 File Offset: 0x00015E74
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Mode");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00017CD8 File Offset: 0x00015ED8
		public bool Add(ecb_Mode model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Mode(");
			stringBuilder.Append("ID,ModeNam,ModePath,ModeType,ModeLevel)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ModeNam,@ModePath,@ModeType,@ModeLevel)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModeNam", SqlDbType.NVarChar, 500),
				new SqlParameter("@ModePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ModeType", SqlDbType.Int, 4),
				new SqlParameter("@ModeLevel", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ModeNam;
			array[2].Value = model.ModePath;
			array[3].Value = model.ModeType;
			array[4].Value = model.ModeLevel;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00017DF8 File Offset: 0x00015FF8
		public bool Update(ecb_Mode model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Mode set ");
			stringBuilder.Append("ModeNam=@ModeNam,");
			stringBuilder.Append("ModePath=@ModePath,");
			stringBuilder.Append("ModeType=@ModeType,");
			stringBuilder.Append("ModeLevel=@ModeLevel");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModeNam", SqlDbType.NVarChar, 500),
				new SqlParameter("@ModePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ModeType", SqlDbType.Int, 4),
				new SqlParameter("@ModeLevel", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ModeNam;
			array[1].Value = model.ModePath;
			array[2].Value = model.ModeType;
			array[3].Value = model.ModeLevel;
			array[4].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00017F30 File Offset: 0x00016130
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Mode ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00017FA8 File Offset: 0x000161A8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Mode ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00018000 File Offset: 0x00016200
		public ecb_Mode GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ModeNam,ModePath,ModeType,ModeLevel from ecb_Mode ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_Mode ecb_Mode = new ecb_Mode();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Mode result;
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

		// Token: 0x06000196 RID: 406 RVA: 0x000180B0 File Offset: 0x000162B0
		public ecb_Mode DataRowToModel(DataRow row)
		{
			ecb_Mode ecb_Mode = new ecb_Mode();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_Mode.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ModeNam"] != null;
				if (flag3)
				{
					ecb_Mode.ModeNam = row["ModeNam"].ToString();
				}
				bool flag4 = row["ModePath"] != null;
				if (flag4)
				{
					ecb_Mode.ModePath = row["ModePath"].ToString();
				}
				bool flag5 = row["ModeType"] != null && row["ModeType"].ToString() != "";
				if (flag5)
				{
					ecb_Mode.ModeType = int.Parse(row["ModeType"].ToString());
				}
				bool flag6 = row["ModeLevel"] != null && row["ModeLevel"].ToString() != "";
				if (flag6)
				{
					ecb_Mode.ModeLevel = int.Parse(row["ModeLevel"].ToString());
				}
			}
			return ecb_Mode;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00018218 File Offset: 0x00016418
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ModeNam,ModePath,ModeType,ModeLevel ");
			stringBuilder.Append(" FROM ecb_Mode ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0001827C File Offset: 0x0001647C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ModeNam,ModePath,ModeType,ModeLevel ");
			stringBuilder.Append(" FROM ecb_Mode ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00018320 File Offset: 0x00016520
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Mode ");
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

		// Token: 0x0600019A RID: 410 RVA: 0x00018390 File Offset: 0x00016590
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Mode T ");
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
