using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000033 RID: 51
	public class ecb_reboot_rule
	{
		// Token: 0x06000383 RID: 899 RVA: 0x000366D4 File Offset: 0x000348D4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_rule");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0003673C File Offset: 0x0003493C
		public bool Add(ecb_reboot_rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_rule(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RuleName,@Ids,@LastEditTime,@LastEditor)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RuleName;
			array[4].Value = model.Ids;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.LastEditor;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000368AC File Offset: 0x00034AAC
		public bool Update(ecb_reboot_rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_reboot_rule set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RuleName=@RuleName,");
			stringBuilder.Append("Ids=@Ids,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("LastEditor=@LastEditor");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RuleName;
			array[3].Value = model.Ids;
			array[4].Value = model.LastEditTime;
			array[5].Value = model.LastEditor;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00036A4C File Offset: 0x00034C4C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_rule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00036ACC File Offset: 0x00034CCC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_rule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00036B28 File Offset: 0x00034D28
		public ecb_reboot_rule GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor from ecb_reboot_rule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_reboot_rule ecb_reboot_rule = new ecb_reboot_rule();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_reboot_rule result;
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

		// Token: 0x06000389 RID: 905 RVA: 0x00036BE0 File Offset: 0x00034DE0
		public ecb_reboot_rule DataRowToModel(DataRow row)
		{
			ecb_reboot_rule ecb_reboot_rule = new ecb_reboot_rule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_reboot_rule.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_reboot_rule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_reboot_rule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RuleName"] != null)
				{
					ecb_reboot_rule.RuleName = row["RuleName"].ToString();
				}
				if (row["Ids"] != null)
				{
					ecb_reboot_rule.Ids = row["Ids"].ToString();
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					ecb_reboot_rule.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					ecb_reboot_rule.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_reboot_rule;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00036DD4 File Offset: 0x00034FD4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_rule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00036E3C File Offset: 0x0003503C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,RuleName,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_rule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00036EE8 File Offset: 0x000350E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_rule ");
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

		// Token: 0x0600038D RID: 909 RVA: 0x00036F5C File Offset: 0x0003515C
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_rule T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00037020 File Offset: 0x00035220
		public DataSet GetList(string tabName, string fileName, string strWhere, string orderName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (orderName.Trim() != "")
			{
				stringBuilder.Append(" ORDER BY  " + orderName);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
