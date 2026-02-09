using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000016 RID: 22
	public class ZB_ReportRule
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00015660 File Offset: 0x00013860
		public bool Add(ZB_ReportRule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_ReportRule(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TypeId,RuleDesc,OrderId,UserId,CreateDate,UpperLimitNum,LowerLimitNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TypeId,@RuleDesc,@OrderId,@UserId,@CreateDate,@UpperLimitNum,@LowerLimitNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@RuleDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UpperLimitNum", SqlDbType.Int, 4),
				new SqlParameter("@LowerLimitNum", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TypeId;
			array[4].Value = model.RuleDesc;
			array[5].Value = model.OrderId;
			array[6].Value = model.UserId;
			array[7].Value = model.CreateDate;
			array[8].Value = model.UpperLimitNum;
			array[9].Value = model.LowerLimitNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0001583C File Offset: 0x00013A3C
		public ZB_ReportRule DataRowToModel(DataRow row)
		{
			ZB_ReportRule zb_ReportRule = new ZB_ReportRule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_ReportRule.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_ReportRule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_ReportRule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					zb_ReportRule.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["RuleDesc"] != null)
				{
					zb_ReportRule.RuleDesc = row["RuleDesc"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					zb_ReportRule.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_ReportRule.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_ReportRule.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["UpperLimitNum"] != null && row["UpperLimitNum"].ToString() != "")
				{
					zb_ReportRule.UpperLimitNum = int.Parse(row["UpperLimitNum"].ToString());
				}
				if (row["LowerLimitNum"] != null && row["LowerLimitNum"].ToString() != "")
				{
					zb_ReportRule.LowerLimitNum = int.Parse(row["LowerLimitNum"].ToString());
				}
			}
			return zb_ReportRule;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00015B4C File Offset: 0x00013D4C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_ReportRule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00015BCC File Offset: 0x00013DCC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_ReportRule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00015C28 File Offset: 0x00013E28
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_ReportRule");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00015C90 File Offset: 0x00013E90
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ZB_ReportRule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00015CF8 File Offset: 0x00013EF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ZB_ReportRule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00015DA4 File Offset: 0x00013FA4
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
			stringBuilder.Append(")AS Row, T.*  from ZB_ReportRule T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00015E68 File Offset: 0x00014068
		public ZB_ReportRule GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ZB_ReportRule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_ReportRule zb_ReportRule = new ZB_ReportRule();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_ReportRule result;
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

		// Token: 0x0600012C RID: 300 RVA: 0x00015F20 File Offset: 0x00014120
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_ReportRule ");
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

		// Token: 0x0600012D RID: 301 RVA: 0x00015F94 File Offset: 0x00014194
		public bool Update(ZB_ReportRule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_ReportRule set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("RuleDesc=@RuleDesc,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("UpperLimitNum=@UpperLimitNum,");
			stringBuilder.Append("LowerLimitNum=@LowerLimitNum");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@RuleDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UpperLimitNum", SqlDbType.Int, 4),
				new SqlParameter("@LowerLimitNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TypeId;
			array[3].Value = model.RuleDesc;
			array[4].Value = model.OrderId;
			array[5].Value = model.UserId;
			array[6].Value = model.CreateDate;
			array[7].Value = model.UpperLimitNum;
			array[8].Value = model.LowerLimitNum;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000161C4 File Offset: 0x000143C4
		public bool DeleteTran(string Id)
		{
			Guid guid;
			bool result;
			if (Guid.TryParse(Id, out guid))
			{
				DbHelperSQL.ExecuteSqlTran(new ArrayList
				{
					string.Format("DELETE FROM ZB_ReportRule WHERE ID='{0}'", guid),
					string.Format("  DELETE FROM ZB_BaseNum WHERE ConfigId='{0}'", guid)
				}, null);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00016228 File Offset: 0x00014428
		public DataTable GetRule(string ParentId, string ColumnId, string Stage, string TypeId)
		{
			string sqlstring = string.Format("SELECT a.Id RuleId,a.RuleDesc,b.*\r\n            FROM   ZB_ReportRule a ,\r\n                   (\r\n                       SELECT *\r\n                       FROM   ZB_rept_config\r\n                       WHERE  ColumnId = {0}\r\n                              AND EduStageCode = {1}\r\n                   ) b \r\n            WHERE  LowerLimitNum <= b.ClassAmount\r\n                   AND  b.ClassAmount<= a.UpperLimitNum\r\n                   AND a.ColumnId={3} AND a.TypeId={2}", new object[]
			{
				ColumnId,
				Stage,
				TypeId,
				ParentId
			});
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}
	}
}
