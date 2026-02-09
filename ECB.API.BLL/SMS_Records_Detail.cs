using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000075 RID: 117
	public class SMS_Records_Detail
	{
		// Token: 0x060007B9 RID: 1977 RVA: 0x000777A0 File Offset: 0x000759A0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_Records_Detail_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00077804 File Offset: 0x00075A04
		public bool Add(SMS_Records_Detail model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@SendContent", SqlDbType.NVarChar, 256),
				new SqlParameter("@SendStatus", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RecordId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.UserId;
			array[5].Value = model.Name;
			array[6].Value = model.Phone;
			array[7].Value = model.SendContent;
			array[8].Value = model.SendStatus;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_Records_Detail_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0007797C File Offset: 0x00075B7C
		public bool Update(SMS_Records_Detail model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@SendContent", SqlDbType.NVarChar, 256),
				new SqlParameter("@SendStatus", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.RecordId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.UserId;
			array[5].Value = model.Name;
			array[6].Value = model.Phone;
			array[7].Value = model.SendContent;
			array[8].Value = model.SendStatus;
			DbHelperSQL.RunProcedure("UP_SMS_Records_Detail_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00077AF8 File Offset: 0x00075CF8
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_Records_Detail_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00077B58 File Offset: 0x00075D58
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_Records_Detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00077BB4 File Offset: 0x00075DB4
		public SMS_Records_Detail GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_Records_Detail sms_Records_Detail = new SMS_Records_Detail();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_Records_Detail_GetModel", array, "ds", null);
			SMS_Records_Detail result;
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

		// Token: 0x060007BF RID: 1983 RVA: 0x00077C50 File Offset: 0x00075E50
		public SMS_Records_Detail DataRowToModel(DataRow row)
		{
			SMS_Records_Detail sms_Records_Detail = new SMS_Records_Detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_Records_Detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					sms_Records_Detail.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_Records_Detail.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					sms_Records_Detail.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sms_Records_Detail.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Name"] != null)
				{
					sms_Records_Detail.Name = row["Name"].ToString();
				}
				if (row["Phone"] != null)
				{
					sms_Records_Detail.Phone = row["Phone"].ToString();
				}
				if (row["SendContent"] != null)
				{
					sms_Records_Detail.SendContent = row["SendContent"].ToString();
				}
				if (row["SendStatus"] != null && row["SendStatus"].ToString() != "")
				{
					sms_Records_Detail.SendStatus = new int?(int.Parse(row["SendStatus"].ToString()));
				}
			}
			return sms_Records_Detail;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00077EBC File Offset: 0x000760BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,RecordId,ColumnId,ColumnPath,UserId,Name,Phone,SendContent,SendStatus ");
			stringBuilder.Append(" FROM SMS_Records_Detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00077F24 File Offset: 0x00076124
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,RecordId,ColumnId,ColumnPath,UserId,Name,Phone,SendContent,SendStatus ");
			stringBuilder.Append(" FROM SMS_Records_Detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00077FD0 File Offset: 0x000761D0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_Records_Detail ");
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

		// Token: 0x060007C3 RID: 1987 RVA: 0x00078044 File Offset: 0x00076244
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
			stringBuilder.Append(")AS Row, T.*  from SMS_Records_Detail T ");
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
