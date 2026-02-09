using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000039 RID: 57
	public class ecb_Update
	{
		// Token: 0x0600030B RID: 779 RVA: 0x0002BC48 File Offset: 0x00029E48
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

		// Token: 0x0600030C RID: 780 RVA: 0x0002BD1C File Offset: 0x00029F1C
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

		// Token: 0x0600030D RID: 781 RVA: 0x0002BDF0 File Offset: 0x00029FF0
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

		// Token: 0x0600030E RID: 782 RVA: 0x0002BE68 File Offset: 0x0002A068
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Update result;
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

		// Token: 0x0600030F RID: 783 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ecb_Update DataRowToModel(DataRow row)
		{
			ecb_Update ecb_Update = new ecb_Update();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["VersionCode"] != null && row["VersionCode"].ToString() != "";
				if (flag2)
				{
					ecb_Update.VersionCode = int.Parse(row["VersionCode"].ToString());
				}
				bool flag3 = row["UpdateContent"] != null;
				if (flag3)
				{
					ecb_Update.UpdateContent = row["UpdateContent"].ToString();
				}
				bool flag4 = row["DownLoadUrl"] != null;
				if (flag4)
				{
					ecb_Update.DownLoadUrl = row["DownLoadUrl"].ToString();
				}
			}
			return ecb_Update;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0002BFE4 File Offset: 0x0002A1E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select VersionCode,UpdateContent,DownLoadUrl ");
			stringBuilder.Append(" FROM ecb_Update ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0002C048 File Offset: 0x0002A248
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" VersionCode,UpdateContent,DownLoadUrl ");
			stringBuilder.Append(" FROM ecb_Update ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0002C0EC File Offset: 0x0002A2EC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Update ");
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

		// Token: 0x06000313 RID: 787 RVA: 0x0002C15C File Offset: 0x0002A35C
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Update T ");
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
