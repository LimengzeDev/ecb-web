using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000044 RID: 68
	public class OA_MailConfig
	{
		// Token: 0x06000397 RID: 919 RVA: 0x0003C5FC File Offset: 0x0003A7FC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_OA_MailConfig_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0003C648 File Offset: 0x0003A848
		public bool Add(OA_MailConfig model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FileType", SqlDbType.NVarChar, -1),
				new SqlParameter("@FileSize", SqlDbType.Decimal, 9),
				new SqlParameter("@MailSize", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FileType;
			array[4].Value = model.FileSize;
			array[5].Value = model.MailSize;
			array[6].Value = model.CreateTime;
			int num;
			DbHelperSQL.RunProcedure("UP_OA_MailConfig_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0003C760 File Offset: 0x0003A960
		public bool Update(OA_MailConfig model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FileType", SqlDbType.NVarChar, -1),
				new SqlParameter("@FileSize", SqlDbType.Decimal, 9),
				new SqlParameter("@MailSize", SqlDbType.Decimal, 9),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FileType;
			array[4].Value = model.FileSize;
			array[5].Value = model.MailSize;
			array[6].Value = model.CreateTime;
			DbHelperSQL.RunProcedure("UP_OA_MailConfig_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0003C878 File Offset: 0x0003AA78
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_OA_MailConfig_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0003C8C8 File Offset: 0x0003AAC8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0003C914 File Offset: 0x0003AB14
		public OA_MailConfig GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new OA_MailConfig();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_OA_MailConfig_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0003C99C File Offset: 0x0003AB9C
		public OA_MailConfig DataRowToModel(DataRow row)
		{
			OA_MailConfig oa_MailConfig = new OA_MailConfig();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_MailConfig.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_MailConfig.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_MailConfig.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FileType"] != null)
				{
					oa_MailConfig.FileType = row["FileType"].ToString();
				}
				if (row["FileSize"] != null && row["FileSize"].ToString() != "")
				{
					oa_MailConfig.FileSize = new decimal?(decimal.Parse(row["FileSize"].ToString()));
				}
				if (row["MailSize"] != null && row["MailSize"].ToString() != "")
				{
					oa_MailConfig.MailSize = new decimal?(decimal.Parse(row["MailSize"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_MailConfig.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return oa_MailConfig;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0003CB64 File Offset: 0x0003AD64
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,ColumnPath,FileType,FileSize,MailSize,CreateTime ");
			stringBuilder.Append(" FROM OA_MailConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0003CBC0 File Offset: 0x0003ADC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,ColumnPath,FileType,FileSize,MailSize,CreateTime ");
			stringBuilder.Append(" FROM OA_MailConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0003CC58 File Offset: 0x0003AE58
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MailConfig ");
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

		// Token: 0x060003A1 RID: 929 RVA: 0x0003CCB4 File Offset: 0x0003AEB4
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MailConfig T ");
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
