using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002B RID: 43
	public class ecb_reboot_once
	{
		// Token: 0x0600023A RID: 570 RVA: 0x000206A0 File Offset: 0x0001E8A0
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

		// Token: 0x0600023B RID: 571 RVA: 0x00020704 File Offset: 0x0001E904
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

		// Token: 0x0600023C RID: 572 RVA: 0x000208B0 File Offset: 0x0001EAB0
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

		// Token: 0x0600023D RID: 573 RVA: 0x00020AA4 File Offset: 0x0001ECA4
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

		// Token: 0x0600023E RID: 574 RVA: 0x00020B1C File Offset: 0x0001ED1C
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_once ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00020B74 File Offset: 0x0001ED74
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_once result;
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

		// Token: 0x06000240 RID: 576 RVA: 0x00020C24 File Offset: 0x0001EE24
		public ecb_reboot_once DataRowToModel(DataRow row)
		{
			ecb_reboot_once ecb_reboot_once = new ecb_reboot_once();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null && row["id"].ToString() != "";
				if (flag2)
				{
					ecb_reboot_once.id = new Guid(row["id"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					ecb_reboot_once.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_reboot_once.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["RuleName"] != null;
				if (flag5)
				{
					ecb_reboot_once.RuleName = row["RuleName"].ToString();
				}
				bool flag6 = row["BeginDate"] != null && row["BeginDate"].ToString() != "";
				if (flag6)
				{
					ecb_reboot_once.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				bool flag7 = row["EndDate"] != null && row["EndDate"].ToString() != "";
				if (flag7)
				{
					ecb_reboot_once.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				bool flag8 = row["Ids"] != null;
				if (flag8)
				{
					ecb_reboot_once.Ids = row["Ids"].ToString();
				}
				bool flag9 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag9)
				{
					ecb_reboot_once.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				bool flag10 = row["LastEditor"] != null && row["LastEditor"].ToString() != "";
				if (flag10)
				{
					ecb_reboot_once.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return ecb_reboot_once;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00020EB8 File Offset: 0x0001F0B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_once ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00020F1C File Offset: 0x0001F11C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor ");
			stringBuilder.Append(" FROM ecb_reboot_once ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00020FC0 File Offset: 0x0001F1C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_once ");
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

		// Token: 0x06000244 RID: 580 RVA: 0x00021030 File Offset: 0x0001F230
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_once T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000210FC File Offset: 0x0001F2FC
		public DataSet GetAllList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from ( ");
			stringBuilder.Append(" select id,ColumnID,ColumnPath,RuleName,Ids,CONVERT(nvarchar(100),BeginDate,23) as BeginDate ,CONVERT(nvarchar(100),EndDate,23) EndDate,LastEditTime from ecb_reboot_once ");
			stringBuilder.Append(" union ");
			stringBuilder.Append(" select  id,ColumnID,ColumnPath,RuleName,Ids,'' BeginDate,'' EndDate,LastEditTime from  ecb_reboot_rule ");
			stringBuilder.Append(" ) tt");
			bool flag = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00021184 File Offset: 0x0001F384
		public DataSet GetAllListByPage(string strWhere, string orderby, int startIndex, int endIndex)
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_once T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00021250 File Offset: 0x0001F450
		public DataSet GetRebootByDay(DateTime date, Guid ClassId, int BrandsType, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select MIN(REPLACE(CONVERT(char(24),BootTime,21),CONVERT(char(10),BootTime,23),CONVERT(char(10),BeginDate,23))) as BootTime, ");
			stringBuilder.Append(" MAX(REPLACE(CONVERT(char(24),OffTime,21),CONVERT(char(10),OffTime,23),CONVERT(char(10),EndDate,23))) as OffTime from ecb_reboot_rule a  ");
			stringBuilder.Append(" left join ecb_reboot_once b on a.Id=b.RuleId ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where BeginDate<='",
				date.ToString(),
				"' and '",
				date.ToString(),
				"'<=EndDate and a.ColumnId='",
				columnId.ToString(),
				"' AND "
			}));
			StringBuilder stringBuilder2 = stringBuilder;
			string[] array = new string[5];
			array[0] = " (CHARINDEX(cast('";
			int num = 1;
			Guid guid = ClassId;
			array[num] = guid.ToString();
			array[2] = "' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(";
			array[3] = BrandsType.ToString();
			array[4] = " as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') ";
			stringBuilder2.Append(string.Concat(array));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
