using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000032 RID: 50
	public class ecb_reboot_once
	{
		// Token: 0x06000374 RID: 884 RVA: 0x00035A0C File Offset: 0x00033C0C
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_once");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00035A74 File Offset: 0x00033C74
		public bool Add(ecb_reboot_once model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_once(");
			stringBuilder.Append("id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@ColumnID,@ColumnPath,@RuleName,@BeginDate,@EndDate,@Ids,@LastEditTime,@LastEditor)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RuleName;
			array[4].Value = model.BeginDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.Ids;
			array[7].Value = model.LastEditTime;
			array[8].Value = model.LastEditor;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00035C2C File Offset: 0x00033E2C
		public bool Update(ecb_reboot_once model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_reboot_once set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RuleName=@RuleName,");
			stringBuilder.Append("BeginDate=@BeginDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("Ids=@Ids,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("LastEditor=@LastEditor");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RuleName;
			array[3].Value = model.BeginDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.Ids;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.LastEditor;
			array[8].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00035E2C File Offset: 0x0003402C
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_once ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00035EAC File Offset: 0x000340AC
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_once ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00035F08 File Offset: 0x00034108
		public ecb_reboot_once GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor from ecb_reboot_once ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			ecb_reboot_once ecb_reboot_once = new ecb_reboot_once();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_reboot_once result;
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

		// Token: 0x0600037A RID: 890 RVA: 0x00035FC0 File Offset: 0x000341C0
		public ecb_reboot_once DataRowToModel(DataRow row)
		{
			ecb_reboot_once ecb_reboot_once = new ecb_reboot_once();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					ecb_reboot_once.id = new Guid(row["id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					ecb_reboot_once.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_reboot_once.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RuleName"] != null)
				{
					ecb_reboot_once.RuleName = row["RuleName"].ToString();
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					ecb_reboot_once.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					ecb_reboot_once.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["Ids"] != null)
				{
					ecb_reboot_once.Ids = row["Ids"].ToString();
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					ecb_reboot_once.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					ecb_reboot_once.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_reboot_once;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0003625C File Offset: 0x0003445C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_once ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000362C4 File Offset: 0x000344C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_once ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00036370 File Offset: 0x00034570
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_once ");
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

		// Token: 0x0600037E RID: 894 RVA: 0x000363E4 File Offset: 0x000345E4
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_once T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000364A8 File Offset: 0x000346A8
		public DataSet GetAllList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from ( ");
			stringBuilder.Append(" select id,ColumnID,ColumnPath,RuleName,Ids,CONVERT(nvarchar(100),BeginDate,23) as BeginDate ,CONVERT(nvarchar(100),EndDate,23) EndDate,LastEditTime from ecb_reboot_once ");
			stringBuilder.Append(" union ");
			stringBuilder.Append(" select  id,ColumnID,ColumnPath,RuleName,Ids,'' BeginDate,'' EndDate,LastEditTime from  ecb_reboot_rule ");
			stringBuilder.Append(" ) tt");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0003652C File Offset: 0x0003472C
		public DataSet GetAllListByPage(string strWhere, string orderby, int startIndex, int endIndex)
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_once T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000365F0 File Offset: 0x000347F0
		public DataSet GetRebootByDay(DateTime date, Guid ClassId, int BrandsType, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select MIN(REPLACE(CONVERT(char(24),BootTime,21),CONVERT(char(10),BootTime,23),CONVERT(char(10),BeginDate,23))) as BootTime, ");
			stringBuilder.Append(" MAX(REPLACE(CONVERT(char(24),OffTime,21),CONVERT(char(10),OffTime,23),CONVERT(char(10),EndDate,23))) as OffTime from ecb_reboot_once a  ");
			stringBuilder.Append(" left join ecb_reboot_time b on a.Id=b.RuleId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where BeginDate<='",
				date,
				"' and '",
				date,
				"'<=EndDate and a.ColumnId='",
				columnId,
				"' AND "
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				" (CHARINDEX(cast('",
				ClassId,
				"' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(",
				BrandsType,
				" as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
