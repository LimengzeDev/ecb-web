using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004C RID: 76
	public class Payment_Module : IPayment_Module
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x00049F20 File Offset: 0x00048120
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Payment_Module_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00049F84 File Offset: 0x00048184
		public bool Add(Payment_Module model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@IsFree", SqlDbType.Bit, 1),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsTry", SqlDbType.Bit, 1),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryDays", SqlDbType.Int, 4),
				new SqlParameter("@Img", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sortid", SqlDbType.Int)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ModuleCode;
			array[2].Value = model.ModuleName;
			array[3].Value = model.ParentCode;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.IsEnable;
			array[7].Value = model.IsFree;
			array[8].Value = model.Price;
			array[9].Value = model.Description;
			array[10].Value = model.IsTry;
			array[11].Value = model.TryTimes;
			array[12].Value = model.TryDays;
			array[13].Value = model.Img;
			array[14].Value = model.Sortid;
			int num;
			DbHelperSQL.RunProcedure("UP_Payment_Module_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0004A1CC File Offset: 0x000483CC
		public bool Update(Payment_Module model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@IsFree", SqlDbType.Bit, 1),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsTry", SqlDbType.Bit, 1),
				new SqlParameter("@TryTimes", SqlDbType.Int, 4),
				new SqlParameter("@TryDays", SqlDbType.Int, 4),
				new SqlParameter("@Img", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sortid", SqlDbType.Int)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ModuleCode;
			array[2].Value = model.ModuleName;
			array[3].Value = model.ParentCode;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.IsEnable;
			array[7].Value = model.IsFree;
			array[8].Value = model.Price;
			array[9].Value = model.Description;
			array[10].Value = model.IsTry;
			array[11].Value = model.TryTimes;
			array[12].Value = model.TryDays;
			array[13].Value = model.Img;
			array[14].Value = model.Sortid;
			DbHelperSQL.RunProcedure("UP_Payment_Module_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0004A418 File Offset: 0x00048618
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_Payment_Module_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0004A478 File Offset: 0x00048678
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Module ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0004A4D4 File Offset: 0x000486D4
		public Payment_Module GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Payment_Module payment_Module = new Payment_Module();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Payment_Module_GetModel", array, "ds", null);
			Payment_Module result;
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

		// Token: 0x0600043F RID: 1087 RVA: 0x0004A570 File Offset: 0x00048770
		public Payment_Module DataRowToModel(DataRow row)
		{
			Payment_Module payment_Module = new Payment_Module();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					payment_Module.Id = new Guid(row["Id"].ToString());
				}
				if (row["ModuleCode"] != null)
				{
					payment_Module.ModuleCode = row["ModuleCode"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					payment_Module.ModuleName = row["ModuleName"].ToString();
				}
				if (row["ParentCode"] != null)
				{
					payment_Module.ParentCode = row["ParentCode"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					payment_Module.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					payment_Module.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						payment_Module.IsEnable = true;
					}
					else
					{
						payment_Module.IsEnable = false;
					}
				}
				if (row["IsFree"] != null && row["IsFree"].ToString() != "")
				{
					if (row["IsFree"].ToString() == "1" || row["IsFree"].ToString().ToLower() == "true")
					{
						payment_Module.IsFree = true;
					}
					else
					{
						payment_Module.IsFree = false;
					}
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					payment_Module.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["Description"] != null)
				{
					payment_Module.Description = row["Description"].ToString();
				}
				if (row["IsTry"] != null && row["IsTry"].ToString() != "")
				{
					if (row["IsTry"].ToString() == "1" || row["IsTry"].ToString().ToLower() == "true")
					{
						payment_Module.IsTry = true;
					}
					else
					{
						payment_Module.IsTry = false;
					}
				}
				if (row["TryTimes"] != null && row["TryTimes"].ToString() != "")
				{
					payment_Module.TryTimes = new int?(int.Parse(row["TryTimes"].ToString()));
				}
				if (row["TryDays"] != null && row["TryDays"].ToString() != "")
				{
					payment_Module.TryDays = new int?(int.Parse(row["TryDays"].ToString()));
				}
				if (row["Img"] != null && row["Img"].ToString() != "")
				{
					payment_Module.Img = row["Img"].ToString();
				}
				if (row["Sortid"] != null && row["Sortid"].ToString() != "")
				{
					payment_Module.Sortid = int.Parse(row["Sortid"].ToString());
				}
			}
			return payment_Module;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0004AA5C File Offset: 0x00048C5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Payment_Module ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0004AAC4 File Offset: 0x00048CC4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Payment_Module ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0004AB70 File Offset: 0x00048D70
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Payment_Module ");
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

		// Token: 0x06000443 RID: 1091 RVA: 0x0004ABE4 File Offset: 0x00048DE4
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
			stringBuilder.Append(")AS Row, T.*  from Payment_Module T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0004ACA8 File Offset: 0x00048EA8
		public string GetMaxModuleCode()
		{
			string sqlstring = "select max(moduleCode) from Payment_Module";
			object single = DbHelperSQL.GetSingle(sqlstring, null);
			string result = string.Empty;
			if (single != null)
			{
				result = single.ToString();
			}
			else
			{
				result = "00";
			}
			return result;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0004ACEC File Offset: 0x00048EEC
		public Payment_Module GetModel(string moduleCode)
		{
			string sqlstring = "select * from Payment_Module where moduleCode=@moduleCode";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@moduleCode", SqlDbType.NVarChar, 50)
			};
			array[0].Value = moduleCode;
			Payment_Module payment_Module = new Payment_Module();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			Payment_Module result;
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
	}
}
