using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000012 RID: 18
	public class ecb_Update
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0000AE50 File Offset: 0x00009050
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

		// Token: 0x060000B8 RID: 184 RVA: 0x0000AF30 File Offset: 0x00009130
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

		// Token: 0x060000B9 RID: 185 RVA: 0x0000B010 File Offset: 0x00009210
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

		// Token: 0x060000BA RID: 186 RVA: 0x0000B08C File Offset: 0x0000928C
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

		// Token: 0x060000BB RID: 187 RVA: 0x0000B144 File Offset: 0x00009344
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

		// Token: 0x060000BC RID: 188 RVA: 0x0000B210 File Offset: 0x00009410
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

		// Token: 0x060000BD RID: 189 RVA: 0x0000B278 File Offset: 0x00009478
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

		// Token: 0x060000BE RID: 190 RVA: 0x0000B324 File Offset: 0x00009524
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

		// Token: 0x060000BF RID: 191 RVA: 0x0000B398 File Offset: 0x00009598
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
