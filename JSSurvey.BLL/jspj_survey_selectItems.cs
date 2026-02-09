using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using JSSurvey.Model;
using YunEdu.DBUtility;

namespace JSSurvey.BLL
{
	// Token: 0x02000008 RID: 8
	public class jspj_survey_selectItems
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00005CC8 File Offset: 0x00003EC8
		public bool Add(jspj_survey_selectItems model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into jspj_survey_selectItems(");
			stringBuilder.Append("ID,SelectItemId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SelectItemId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SelectItemId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005D8C File Offset: 0x00003F8C
		public bool Update(jspj_survey_selectItems model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update jspj_survey_selectItems set ");
			stringBuilder.Append("ID=@ID,");
			stringBuilder.Append("SelectItemId=@SelectItemId");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SelectItemId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005E50 File Offset: 0x00004050
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from jspj_survey_selectItems ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00005ED0 File Offset: 0x000040D0
		public jspj_survey_selectItems GetModel()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SelectItemId from jspj_survey_selectItems ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			jspj_survey_selectItems jspj_survey_selectItems = new jspj_survey_selectItems();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
			jspj_survey_selectItems result;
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

		// Token: 0x06000056 RID: 86 RVA: 0x00005F64 File Offset: 0x00004164
		public jspj_survey_selectItems DataRowToModel(DataRow row)
		{
			jspj_survey_selectItems jspj_survey_selectItems = new jspj_survey_selectItems();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jspj_survey_selectItems.ID = new Guid(row["ID"].ToString());
				}
				if (row["SelectItemId"] != null && row["SelectItemId"].ToString() != "")
				{
					jspj_survey_selectItems.SelectItemId = new Guid(row["SelectItemId"].ToString());
				}
			}
			return jspj_survey_selectItems;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000602C File Offset: 0x0000422C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SelectItemId ");
			stringBuilder.Append(" FROM jspj_survey_selectItems ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006094 File Offset: 0x00004294
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SelectItemId ");
			stringBuilder.Append(" FROM jspj_survey_selectItems ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006140 File Offset: 0x00004340
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM jspj_survey_selectItems ");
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

		// Token: 0x0600005A RID: 90 RVA: 0x000061B4 File Offset: 0x000043B4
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
			stringBuilder.Append(")AS Row, T.*  from jspj_survey_selectItems T ");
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
