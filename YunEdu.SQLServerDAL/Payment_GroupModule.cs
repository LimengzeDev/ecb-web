using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004B RID: 75
	public class Payment_GroupModule : IPayment_GroupModule
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x00049308 File Offset: 0x00047508
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Payment_GroupModule_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0004936C File Offset: 0x0004756C
		public bool Add(Payment_GroupModule model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ModuleCodes", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Img", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sortid", SqlDbType.Int)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ModuleCodes;
			array[4].Value = model.IsEnable;
			array[5].Value = model.Price;
			array[6].Value = model.GroupName;
			array[7].Value = model.Description;
			array[8].Value = model.StartTime;
			array[9].Value = model.EndTime;
			array[10].Value = model.Img;
			array[11].Value = model.Sortid;
			int num;
			DbHelperSQL.RunProcedure("UP_Payment_GroupModule_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00049548 File Offset: 0x00047748
		public bool Update(Payment_GroupModule model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ModuleCodes", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Img", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sortid", SqlDbType.Int)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ModuleCodes;
			array[4].Value = model.IsEnable;
			array[5].Value = model.Price;
			array[6].Value = model.GroupName;
			array[7].Value = model.Description;
			array[8].Value = model.StartTime;
			array[9].Value = model.EndTime;
			array[10].Value = model.Img;
			array[11].Value = model.Sortid;
			DbHelperSQL.RunProcedure("UP_Payment_GroupModule_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00049728 File Offset: 0x00047928
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_Payment_GroupModule_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00049788 File Offset: 0x00047988
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_GroupModule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000497E4 File Offset: 0x000479E4
		public Payment_GroupModule GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Payment_GroupModule payment_GroupModule = new Payment_GroupModule();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Payment_GroupModule_GetModel", array, "ds", null);
			Payment_GroupModule result;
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

		// Token: 0x06000432 RID: 1074 RVA: 0x00049880 File Offset: 0x00047A80
		public Payment_GroupModule DataRowToModel(DataRow row)
		{
			Payment_GroupModule payment_GroupModule = new Payment_GroupModule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					payment_GroupModule.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					payment_GroupModule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					payment_GroupModule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ModuleCodes"] != null)
				{
					payment_GroupModule.ModuleCodes = row["ModuleCodes"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						payment_GroupModule.IsEnable = true;
					}
					else
					{
						payment_GroupModule.IsEnable = false;
					}
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					payment_GroupModule.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["GroupName"] != null)
				{
					payment_GroupModule.GroupName = row["GroupName"].ToString();
				}
				if (row["Description"] != null)
				{
					payment_GroupModule.Description = row["Description"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					payment_GroupModule.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					payment_GroupModule.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["Img"] != null && row["Img"].ToString() != "")
				{
					payment_GroupModule.Img = row["Img"].ToString();
				}
				if (row["Sortid"] != null && row["Sortid"].ToString() != "")
				{
					payment_GroupModule.Sortid = int.Parse(row["Sortid"].ToString());
				}
			}
			return payment_GroupModule;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00049C24 File Offset: 0x00047E24
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Payment_GroupModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00049C8C File Offset: 0x00047E8C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Payment_GroupModule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00049D38 File Offset: 0x00047F38
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Payment_GroupModule ");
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

		// Token: 0x06000436 RID: 1078 RVA: 0x00049DAC File Offset: 0x00047FAC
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
			stringBuilder.Append(")AS Row, T.*  from Payment_GroupModule T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00049E70 File Offset: 0x00048070
		public bool Update(string strSet, string strWhere)
		{
			bool result = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (strSet.Trim() != string.Empty)
			{
				stringBuilder.Append("UPDATE dbo.Payment_GroupModule ");
				stringBuilder.Append(" SET " + strSet);
				if (strWhere.Trim() != string.Empty)
				{
					stringBuilder.Append(" WHERE " + strWhere);
				}
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
				result = (num > 0);
			}
			return result;
		}
	}
}
