using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200003E RID: 62
	public class ecb_Update
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x0003F5C4 File Offset: 0x0003D7C4
		public bool Add(ecb_Update model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Update(");
			stringBuilder.Append("VersionCode,UpdateContent,DownLoadUrl)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@VersionCode,@UpdateContent,@DownLoadUrl)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@VersionCode", SqlDbType.Int, 4),
				new SqlParameter("@UpdateContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@DownLoadUrl", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.VersionCode;
			array[1].Value = model.UpdateContent;
			array[2].Value = model.DownLoadUrl;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0003F6A4 File Offset: 0x0003D8A4
		public bool Update(ecb_Update model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Update set ");
			stringBuilder.Append("UpdateContent=@UpdateContent,");
			stringBuilder.Append("DownLoadUrl=@DownLoadUrl");
			stringBuilder.Append(" where VersionCode=@VersionCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@VersionCode", SqlDbType.Int, 4),
				new SqlParameter("@UpdateContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@DownLoadUrl", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.VersionCode;
			array[1].Value = model.UpdateContent;
			array[2].Value = model.DownLoadUrl;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0003F784 File Offset: 0x0003D984
		public bool Delete(int VersionCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Update ");
			stringBuilder.Append(" where VersionCode=@VersionCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@VersionCode", SqlDbType.Int, 4)
			};
			array[0].Value = VersionCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0003F800 File Offset: 0x0003DA00
		public ecb_Update GetModel(int VersionCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 VersionCode,UpdateContent,DownLoadUrl from ecb_Update ");
			stringBuilder.Append(" where VersionCode=@VersionCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@VersionCode", SqlDbType.Int, 4)
			};
			array[0].Value = VersionCode;
			ecb_Update ecb_Update = new ecb_Update();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Update result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0003F8B8 File Offset: 0x0003DAB8
		public ecb_Update DataRowToModel(DataRow row)
		{
			ecb_Update ecb_Update = new ecb_Update();
			if (row != null)
			{
				if (row["VersionCode"] != null && row["VersionCode"].ToString() != "")
				{
					ecb_Update.VersionCode = int.Parse(row["VersionCode"].ToString());
				}
				if (row["UpdateContent"] != null)
				{
					ecb_Update.UpdateContent = row["UpdateContent"].ToString();
				}
				if (row["DownLoadUrl"] != null)
				{
					ecb_Update.DownLoadUrl = row["DownLoadUrl"].ToString();
				}
			}
			return ecb_Update;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0003F984 File Offset: 0x0003DB84
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select VersionCode,UpdateContent,DownLoadUrl ");
			stringBuilder.Append(" FROM ecb_Update ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0003F9EC File Offset: 0x0003DBEC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" VersionCode,UpdateContent,DownLoadUrl ");
			stringBuilder.Append(" FROM ecb_Update ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0003FA98 File Offset: 0x0003DC98
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Update ");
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

		// Token: 0x06000433 RID: 1075 RVA: 0x0003FB0C File Offset: 0x0003DD0C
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Update T ");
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
