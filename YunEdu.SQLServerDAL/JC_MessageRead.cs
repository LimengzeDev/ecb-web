using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001E RID: 30
	public class JC_MessageRead : IJC_MessageRead
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0001A624 File Offset: 0x00018824
		public bool Exists(Guid MessageId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_MessageRead_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001A6A8 File Offset: 0x000188A8
		public bool Add(JC_MessageRead model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.MessageId;
			array[1].Value = model.UserId;
			array[2].Value = model.IsRead;
			array[3].Value = model.ReadTime;
			if (model.RoleId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.RoleId;
			}
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001A82C File Offset: 0x00018A2C
		public bool Update(JC_MessageRead model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.MessageId;
			array[1].Value = model.UserId;
			array[2].Value = model.IsRead;
			array[3].Value = model.ReadTime;
			if (model.RoleId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.RoleId;
			}
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		public bool Delete(Guid MessageId, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001AA30 File Offset: 0x00018C30
		public JC_MessageRead GetModel(Guid MessageId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			JC_MessageRead jc_MessageRead = new JC_MessageRead();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_MessageRead_GetModel", array, "ds", null);
			JC_MessageRead result;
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

		// Token: 0x060001A9 RID: 425 RVA: 0x0001AAEC File Offset: 0x00018CEC
		public JC_MessageRead DataRowToModel(DataRow row)
		{
			JC_MessageRead jc_MessageRead = new JC_MessageRead();
			if (row != null)
			{
				if (row["MessageId"] != null && row["MessageId"].ToString() != "")
				{
					jc_MessageRead.MessageId = new Guid(row["MessageId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_MessageRead.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					if (row["IsRead"].ToString() == "1" || row["IsRead"].ToString().ToLower() == "true")
					{
						jc_MessageRead.IsRead = true;
					}
					else
					{
						jc_MessageRead.IsRead = false;
					}
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					jc_MessageRead.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					jc_MessageRead.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_MessageRead.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_MessageRead.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_MessageRead.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_MessageRead;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001AD94 File Offset: 0x00018F94
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MessageId,UserId,IsRead,ReadTime,RoleId,ColumnID,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001ADFC File Offset: 0x00018FFC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MessageId,UserId,IsRead,ReadTime,RoleId,ColumnID,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001AEA8 File Offset: 0x000190A8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_MessageRead ");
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

		// Token: 0x060001AD RID: 429 RVA: 0x0001AF1C File Offset: 0x0001911C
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_MessageRead T ");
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
