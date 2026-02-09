using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000053 RID: 83
	public class OA_DictType
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x0004890C File Offset: 0x00046B0C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("DictTypeId", "OA_DictType");
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00048920 File Offset: 0x00046B20
		public bool Exists(int DictTypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_DictType");
			stringBuilder.Append(" where DictTypeId=@DictTypeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00048980 File Offset: 0x00046B80
		public int Add(OA_DictType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_DictType(");
			stringBuilder.Append("DictTypeTitle,DictTypeNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@DictTypeTitle,@DictTypeNo)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictTypeNo", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.DictTypeTitle;
			array[1].Value = model.DictTypeNo;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00048A30 File Offset: 0x00046C30
		public bool Update(OA_DictType model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_DictType set ");
			stringBuilder.Append("DictTypeTitle=@DictTypeTitle,");
			stringBuilder.Append("DictTypeNo=@DictTypeNo");
			stringBuilder.Append(" where DictTypeId=@DictTypeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@DictTypeNo", SqlDbType.VarChar, 50),
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = model.DictTypeTitle;
			array[1].Value = model.DictTypeNo;
			array[2].Value = model.DictTypeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00048AF4 File Offset: 0x00046CF4
		public bool Delete(int DictTypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_DictType ");
			stringBuilder.Append(" where DictTypeId=@DictTypeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00048B5C File Offset: 0x00046D5C
		public bool DeleteList(string DictTypeIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_DictType ");
			stringBuilder.Append(" where DictTypeId in (" + DictTypeIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00048BA8 File Offset: 0x00046DA8
		public OA_DictType GetModel(int DictTypeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 DictTypeId,DictTypeTitle,DictTypeNo from OA_DictType ");
			stringBuilder.Append(" where DictTypeId=@DictTypeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DictTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = DictTypeId;
			new OA_DictType();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00048C48 File Offset: 0x00046E48
		public OA_DictType DataRowToModel(DataRow row)
		{
			OA_DictType oa_DictType = new OA_DictType();
			if (row != null)
			{
				if (row["DictTypeId"] != null && row["DictTypeId"].ToString() != "")
				{
					oa_DictType.DictTypeId = int.Parse(row["DictTypeId"].ToString());
				}
				if (row["DictTypeTitle"] != null)
				{
					oa_DictType.DictTypeTitle = row["DictTypeTitle"].ToString();
				}
				if (row["DictTypeNo"] != null)
				{
					oa_DictType.DictTypeNo = row["DictTypeNo"].ToString();
				}
			}
			return oa_DictType;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00048CEC File Offset: 0x00046EEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DictTypeId,DictTypeTitle,DictTypeNo ");
			stringBuilder.Append(" FROM OA_DictType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00048D48 File Offset: 0x00046F48
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" DictTypeId,DictTypeTitle,DictTypeNo ");
			stringBuilder.Append(" FROM OA_DictType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00048DE0 File Offset: 0x00046FE0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_DictType ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00048E3C File Offset: 0x0004703C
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
				stringBuilder.Append("order by T.DictTypeId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_DictType T ");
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
